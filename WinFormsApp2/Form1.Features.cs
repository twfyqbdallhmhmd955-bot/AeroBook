using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp2
{
    // Second half of Form1 (same class, different file).
    // Contains: GDI+ seat map logic, Dashboard page (charts + bookings list),
    // and the new Windows Forms controls (DateTimePicker, NumericUpDown, ListView, ContextMenuStrip, ToolTip ...)
    public partial class Form1
    {
        // ---------- fields ----------
        private SeatMap seatMap;
        private Point? selectedPos;

        // bookings of each user (shown in the Dashboard)
        private readonly Dictionary<string, List<BookingInfo>> historyByUser =
            new Dictionary<string, List<BookingInfo>>(StringComparer.OrdinalIgnoreCase);

        // Dashboard page (the page itself is pageStats, made in StatsPage.Designer.cs)
        private BarChart barChart;
        private DonutChart donut;
        private Label lblDonutTitle, lblKpi;
        private ListView lvBookings;
        private ContextMenuStrip bookingsMenu;
        private string statsFlight;

        private List<BookingInfo> MyBookings()
        {
            string u = currentUser ?? "";
            List<BookingInfo> list;
            if (!historyByUser.TryGetValue(u, out list))
            {
                list = new List<BookingInfo>();
                historyByUser[u] = list;
            }
            return list;
        }

        // =====================================================
        //  Home page: new controls
        // =====================================================
        // Event handlers of the home page (called at the end of WireHomePage).
        // The tooltips are set in the Designer (homeTips in HomePage.Designer.cs).
        private void WireHomeEvents()
        {
            // Return date can never be before the departure date
            txtRetDate.MinDate = txtDepDate.Value;
            txtDepDate.ValueChanged += (s, e) =>
            {
                if (txtRetDate.Value < txtDepDate.Value) txtRetDate.Value = txtDepDate.Value;
                txtRetDate.MinDate = txtDepDate.Value;
            };

            // "From" and "To" can not be the same city
            cmbFrom.SelectedIndexChanged += (s, e) =>
            {
                if (cmbFrom.SelectedIndex > 0 && cmbFrom.SelectedIndex == cmbTo.SelectedIndex)
                    cmbTo.SelectedIndex = 0;
            };
            cmbTo.SelectedIndexChanged += (s, e) =>
            {
                if (cmbTo.SelectedIndex > 0 && cmbFrom.SelectedIndex == cmbTo.SelectedIndex)
                    cmbFrom.SelectedIndex = 0;
            };
        }

        // =====================================================
        //  Seat map (GDI+) logic - replaces the old Button grid
        // =====================================================
        private bool IsBooked(Point p)
        {
            return GetSeatState(currentFlight)[p.X, p.Y];
        }

        private void SeatMap_SeatClicked(Point p)
        {
            selectedPos = p;
            lblSelectedSeat.Text = string.Format("Selected seat: {0} ({1})",
                SeatMap.SeatName(p), IsBooked(p) ? "Booked" : "Available");
        }

        private void OnFlightChanged()
        {
            selectedPos = null;

            if (dgvFlights.CurrentRow == null)
            {
                currentFlight = null;
                seatMap.Visible = false;
                lblFlightTitle.Text = "No flights found";
                lblSelectedSeat.Text = "Selected seat: none";
                lblStatus.Text = "No flights available for this route.";
                return;
            }

            var row = dgvFlights.CurrentRow;
            currentFlight = row.Cells["FlightNo"].Value.ToString();
            lblFlightTitle.Text = string.Format("{0}:  {1}  \u2192  {2}",
                currentFlight, row.Cells["From"].Value, row.Cells["To"].Value);
            seatMap.Visible = true;
            seatMap.LoadSeats(GetSeatState(currentFlight));
            lblSelectedSeat.Text = "Selected seat: none";
            lblStatus.Text = "Flight " + currentFlight + " selected. Click a seat (or use the arrow keys).";
            OnFlightChangedNetwork();   // live seats from the server (Form1.Network.cs)
        }

        // "Book Seat" opens the passenger page. The seat becomes booked after the payment step.
        private void BookSeat()
        {
            if (!selectedPos.HasValue)
            {
                MessageBox.Show("Please select a seat first.", BrandName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (IsBooked(selectedPos.Value))
            {
                MessageBox.Show("Seat " + SeatMap.SeatName(selectedPos.Value) + " is already booked.",
                    BrandName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenPassengerPage();
        }

        private async void CancelSeat()
        {
            if (!selectedPos.HasValue)
            {
                MessageBox.Show("Please select a seat first.", BrandName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Point p = selectedPos.Value;
            string name = SeatMap.SeatName(p);
            if (!IsBooked(p))
            {
                MessageBox.Show("Seat " + name + " is not booked.", BrandName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string flight = currentFlight;
            if (!await CancelOnServerAsync(flight, p)) return;     // online: the server must agree first
            GetSeatState(flight)[p.X, p.Y] = false;
            MyBookings().RemoveAll(b => b.FlightNo == flight && b.SeatPos == p);   // keep the dashboard list in sync
            seatMap.Invalidate();
            lblSelectedSeat.Text = "Selected seat: " + name + " (Available)";
            lblStatus.Text = "Booking for seat " + name + " cancelled.";
        }

        // Called from "Book Seat": remembers flight + seat, then opens the passenger page
        private void OpenPassengerPage()
        {
            var row = dgvFlights.CurrentRow;
            Point pos = selectedPos.Value;
            pending = new BookingInfo
            {
                FlightNo = currentFlight,
                From = row.Cells["From"].Value.ToString(),
                To = row.Cells["To"].Value.ToString(),
                Time = row.Cells["Time"].Value.ToString(),
                Price = int.Parse(row.Cells["Price"].Value.ToString().TrimStart('$')),
                Date = txtDepDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                Seat = SeatMap.SeatName(pos),
                SeatPos = pos
            };

            lblPassFlight.Text = string.Format("{0}  \u00B7  {1} \u2192 {2}  \u00B7  Seat {3}  \u00B7  ${4}",
                pending.FlightNo, pending.From, pending.To, pending.Seat, pending.Price);
            lblPassError.Text = "";

            // Use the email typed on the home page if the field is still empty
            if (txtPassEmail.Text == "" && txtEmail.ForeColor == HomeInk)
                txtPassEmail.Text = txtEmail.Text.Trim();

            ShowPage(pagePassenger);
        }

        // The seat becomes "Booked" only here, after the payment step is done
        private void CompleteBooking()
        {
            pending.Reference = NewReference();

            GetSeatState(pending.FlightNo)[pending.SeatPos.X, pending.SeatPos.Y] = true;
            MyBookings().Add(pending);
            seatMap.Invalidate();
            lblSelectedSeat.Text = "Selected seat: " + pending.Seat + " (Booked)";
            lblStatus.Text = string.Format("Seat {0} booked successfully by {1}.", pending.Seat, currentUser);

            FillSummary(pending);
            ClearBookingForms();

            navStack.Clear();                  // booking finished: Back must not return to the payment page
            ShowPage(pageSummary, false);
        }

        // =====================================================
        //  Dashboard page (charts + bookings list)
        // =====================================================
        private void WireStatsPage()
        {
            var p = pageStats;
            barChart = p.barChart;
            donut = p.donut;
            lblDonutTitle = p.lblDonutTitle;
            lblKpi = p.lblKpi;
            lvBookings = p.lvBookings;
            bookingsMenu = p.bookingsMenu;

            // the columns share the width of the list
            lvBookings.SizeChanged += (s, e) =>
            {
                int w = lvBookings.ClientSize.Width;
                if (w <= 0) return;
                lvBookings.Columns[0].Width = (int)(w * 0.24);
                lvBookings.Columns[1].Width = (int)(w * 0.30);
                lvBookings.Columns[2].Width = (int)(w * 0.18);
                lvBookings.Columns[3].Width = (int)(w * 0.12);
                lvBookings.Columns[4].Width = (int)(w * 0.16);
            };

            // Events: selecting a booking updates the donut, right-click / Delete cancels it
            lvBookings.SelectedIndexChanged += (s, e) =>
            {
                if (lvBookings.SelectedItems.Count == 0) return;
                statsFlight = ((BookingInfo)lvBookings.SelectedItems[0].Tag).FlightNo;
                UpdateDonut();
            };
            lvBookings.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete) CancelSelectedBooking();
            };
            p.mnuCancelBooking.Click += (s, e) => CancelSelectedBooking();
            bookingsMenu.Opening += (s, e) => e.Cancel = lvBookings.SelectedItems.Count == 0;
        }

        private void ShowDashboard()
        {
            if (currentUser == null) return;
            statsFlight = currentFlight;
            ShowPage(pageStats);
            RefreshStats();
        }

        private static int CountBooked(bool[,] st)
        {
            int n = 0;
            foreach (bool b in st) if (b) n++;
            return n;
        }

        private void RefreshStats()
        {
            // Bar chart: the flights of the last search (or a sample if nothing was searched yet)
            var nos = new List<string>();
            foreach (DataGridViewRow r in dgvFlights.Rows) nos.Add(Convert.ToString(r.Cells["FlightNo"].Value));
            if (nos.Count == 0) nos.AddRange(BuildFlights("Any", "Any").Select(f => f.No));
            nos = nos.Take(8).ToList();

            var vals = new List<float>();
            foreach (string no in nos)
                vals.Add(100f * CountBooked(GetSeatState(no)) / (Rows * 6));

            if (statsFlight == null) statsFlight = nos[0];
            barChart.Highlight = statsFlight;
            barChart.SetData(nos, vals);

            // Bookings list
            var mine = MyBookings();
            lvBookings.BeginUpdate();
            lvBookings.Items.Clear();
            int revenue = 0;
            foreach (var b in mine)
            {
                var item = new ListViewItem(new[] { b.Reference, b.FullName, b.FlightNo, b.Seat, "$" + b.Price }) { Tag = b };
                lvBookings.Items.Add(item);
                revenue += b.Price;
            }
            lvBookings.EndUpdate();
            lblKpi.Text = string.Format("My bookings  \u00B7  {0}  \u00B7  ${1}", mine.Count, revenue);

            UpdateDonut();
        }

        private void UpdateDonut()
        {
            if (statsFlight == null) return;
            donut.SetData(CountBooked(GetSeatState(statsFlight)), Rows * 6);
            lblDonutTitle.Text = "Seat status  \u00B7  " + statsFlight;
            barChart.Highlight = statsFlight;
            barChart.Invalidate();
        }

        private async void CancelSelectedBooking()
        {
            if (lvBookings.SelectedItems.Count == 0) return;
            var b = (BookingInfo)lvBookings.SelectedItems[0].Tag;

            var answer = MessageBox.Show(
                string.Format("Cancel booking {0} (seat {1} on {2})?", b.Reference, b.Seat, b.FlightNo),
                BrandName, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            if (!await CancelOnServerAsync(b.FlightNo, b.SeatPos)) return;

            GetSeatState(b.FlightNo)[b.SeatPos.X, b.SeatPos.Y] = false;
            MyBookings().Remove(b);
            if (seatMap != null) seatMap.Invalidate();
            statsFlight = b.FlightNo;
            RefreshStats();
        }
    }
}
