using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AeroBook.Net;

namespace WinFormsApp2
{
    // =====================================================
    //  Phase 3: network features of the main window
    //   - live seats: the seat map follows the AeroBook Server (other users' bookings appear at once)
    //   - a booking is confirmed by the server first (it refuses a seat that was just taken)
    //   - status on the home page, pop-ups for announcements / chat / lost connection
    //  Without a server the app works exactly like before (offline mode).
    // =====================================================
    public partial class Form1
    {
        private AeroClient net;
        private LiveServerForm liveForm;
        private Label lblNet;
        private NetState lastNetState = NetState.Offline;

        private static readonly Color NetGood = Color.FromArgb(120, 230, 150);
        private static readonly Color NetWarn = Color.FromArgb(255, 190, 120);
        private static readonly Color NetBad = Color.FromArgb(255, 150, 140);

        private void WireNetwork()
        {
            net = new AeroClient();       // created on the UI thread -> its events come back on the UI thread
            net.StateChanged += Net_StateChanged;
            net.SeatsReceived += Net_SeatsReceived;
            net.SeatChanged += Net_SeatChanged;
            net.NoticeReceived += text => Toast.Show(this, "📢  Announcement", text, Color.FromArgb(255, 170, 60));
            net.ChatReceived += (from, text) =>
            {
                // show chat as a pop-up only when the chat window is not open
                if (liveForm == null || !liveForm.Visible)
                    Toast.Show(this, "💬  " + from, text, Accent);
            };

            lblNet = pageHome.lblNet;
            lblNet.Click += (s, e) => ShowLiveServer();
            StyleNav(pageHome.navServer, ShowLiveServer);
            FormClosed += (s, e) => net.Dispose();
            UpdateNetLabel(NetState.Offline, null);
        }

        private void ShowLiveServer()
        {
            if (liveForm == null || liveForm.IsDisposed)
                liveForm = new LiveServerForm(net, () => currentUser, background);
            if (!liveForm.Visible) liveForm.Show(this);
            liveForm.Activate();
        }

        private void DisconnectFromServer()
        {
            if (net != null) net.Disconnect();
            if (liveForm != null && !liveForm.IsDisposed) liveForm.Hide();
        }

        // ---------------- connection state ----------------
        private void Net_StateChanged(NetState state, string message)
        {
            UpdateNetLabel(state, message);

            if (state == NetState.Reconnecting && lastNetState == NetState.Online)
                Toast.Show(this, "Connection lost", "The app keeps trying to reconnect. You can keep working offline.", NetBad);
            else if (state == NetState.Online && lastNetState == NetState.Reconnecting)
                Toast.Show(this, "Back online", "Reconnected to the AeroBook server.", NetGood);
            else if (state == NetState.Offline && lastNetState != NetState.Offline && message != null &&
                     message.IndexOf("operator", StringComparison.OrdinalIgnoreCase) >= 0)
                Toast.Show(this, "Disconnected", message, NetBad);

            lastNetState = state;
            UpdateFlightTitle();
        }

        private void UpdateNetLabel(NetState state, string message)
        {
            if (lblNet == null) return;
            switch (state)
            {
                case NetState.Online:
                    lblNet.ForeColor = NetGood;
                    lblNet.Text = "●  Live  ·  connected to " + net.Host + ":" + net.Port;
                    break;
                case NetState.Connecting:
                    lblNet.ForeColor = NetWarn;
                    lblNet.Text = "●  Connecting ...";
                    break;
                case NetState.Reconnecting:
                    lblNet.ForeColor = NetWarn;
                    lblNet.Text = "●  Connection lost  ·  reconnecting ...";
                    break;
                default:
                    lblNet.ForeColor = NetBad;
                    lblNet.Text = "●  Offline  ·  click to connect to the live server";
                    break;
            }
        }

        // Called at the end of OnFlightChanged: ask the server for this flight's seats
        private void OnFlightChangedNetwork()
        {
            if (net == null) return;
            net.Watch(currentFlight);
            UpdateFlightTitle();
        }

        private void UpdateFlightTitle()
        {
            if (currentFlight == null || dgvFlights.CurrentRow == null) return;
            var row = dgvFlights.CurrentRow;
            lblFlightTitle.Text = string.Format("{0}:  {1}  →  {2}{3}", currentFlight, row.Cells["From"].Value,
                row.Cells["To"].Value, net != null && net.IsOnline ? "   ·   ● LIVE" : "");
        }

        // ---------------- live seats ----------------
        // The whole seat list of a flight (answer to WATCH)
        private void Net_SeatsReceived(string flight, string bits)
        {
            Protocol.BitsToSeats(bits, GetSeatState(flight));     // update in place: the SeatMap keeps its reference
            RefreshSeatViews(flight);
        }

        // One seat changed (somebody booked or cancelled)
        private void Net_SeatChanged(string flight, int row, int col, bool booked, string user, bool byMe)
        {
            GetSeatState(flight)[row, col] = booked;
            RefreshSeatViews(flight);
            if (byMe) return;

            string seat = Protocol.SeatName(row, col);
            if (flight == currentFlight && currentPage == pageBooking)
                lblStatus.Text = string.Format("Live: seat {0} was just {1} by {2}.", seat, booked ? "booked" : "freed", user);

            // the seat you are booking right now was taken by someone else
            if (booked && pending != null && pending.FlightNo == flight && pending.SeatPos == new Point(row, col) &&
                (currentPage == pagePassenger || currentPage == pagePayment))
            {
                Toast.Show(this, "Seat " + seat + " was just taken", user + " booked it first. Please go back and choose another seat.", NetBad);
                if (currentPage == pagePassenger) lblPassError.Text = "Seat " + seat + " was just booked by " + user + ". Go back and choose another seat.";
                else lblPayError.Text = "Seat " + seat + " was just booked by " + user + ". Go back and choose another seat.";
            }
        }

        private void RefreshSeatViews(string flight)
        {
            if (flight == currentFlight && seatMap != null)
            {
                seatMap.Invalidate();
                if (selectedPos.HasValue)
                    lblSelectedSeat.Text = string.Format("Selected seat: {0} ({1})",
                        SeatMap.SeatName(selectedPos.Value), IsBooked(selectedPos.Value) ? "Booked" : "Available");
            }
            if (currentPage == pageStats) RefreshStats();
        }

        // ---------------- booking / cancelling through the server ----------------
        // Last step of the payment: online -> the server must accept the seat first
        private async void ConfirmBookingAsync()
        {
            if (net == null || !net.IsOnline)
            {
                CompleteBooking();           // offline mode: same as before
                return;
            }

            string oldText = btnPay.Text;
            btnPay.Enabled = false;
            btnPay.Text = "Confirming with the server ...";
            btnPay.Invalidate();
            lblPayError.Text = "";
            BookingInfo b = pending;
            string refused;
            try
            {
                // await: the window stays responsive while we wait for the server's answer
                refused = await net.BookAsync(b.FlightNo, b.SeatPos.X, b.SeatPos.Y, b.FullName);
            }
            catch (Exception ex)
            {
                lblPayError.Text = "The server did not confirm the booking: " + ex.Message + " Please try again.";
                return;
            }
            finally
            {
                btnPay.Enabled = true;
                btnPay.Text = oldText;
                btnPay.Invalidate();
            }

            if (refused == null)
            {
                CompleteBooking();
                return;
            }

            // another user was faster: back to the seat map
            MessageBox.Show(refused + "\nPlease choose another seat.", BrandName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            selectedPos = null;
            seatMap.SetSelected(null);
            navStack.Clear();
            navStack.Push(pageHome);
            ShowPage(pageBooking, false);
            lblSelectedSeat.Text = "Selected seat: none";
            lblStatus.Text = "Seat " + b.Seat + " was taken by another user. Please choose another seat.";
        }

        // Cancel a seat on the server. Returns true when the local state may be changed too.
        private async Task<bool> CancelOnServerAsync(string flight, Point seat)
        {
            if (net == null || !net.IsOnline) return true;      // offline mode
            try
            {
                string refused = await net.CancelSeatAsync(flight, seat.X, seat.Y);
                if (refused == null) return true;
                MessageBox.Show(refused, BrandName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The server did not answer: " + ex.Message, BrandName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return false;
        }
    }
}
