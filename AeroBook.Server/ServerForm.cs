using System;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AeroBook.Server
{
    // =====================================================
    //  Server window. Layout: ServerForm.Designer.cs   -   Server logic: Core/AeroServer.cs
    //
    //  AeroServer raises its events on BACKGROUND threads (one per client).
    //  WinForms controls may only be touched by the UI thread, so every event goes
    //  through RunOnUi(): InvokeRequired -> BeginInvoke (thread-safe GUI update).
    // =====================================================
    public partial class ServerForm : Form
    {
        private static readonly Color Good = Color.FromArgb(102, 214, 130);
        private static readonly Color Bad = Color.FromArgb(255, 138, 128);

        private readonly AeroServer server = new AeroServer();
        private CancellationTokenSource stressCts;
        private int logLines;

        public ServerForm()
        {
            InitializeComponent();

            server.Log += line => RunOnUi(() => AppendLog(line));
            server.ClientsChanged += () => RunOnUi(RefreshClients);
            // StatsChanged can fire hundreds of times per second, so the numbers are refreshed by the timer

            btnStart.Click += (s, e) => StartServer();
            btnStop.Click += async (s, e) => await StopServerAsync();
            btnKick.Click += (s, e) => KickSelected();
            btnNotice.Click += (s, e) => SendToAll(true);
            btnChat.Click += (s, e) => SendToAll(false);
            txtBroadcast.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SendToAll(false); }
            };
            btnStress.Click += async (s, e) => await RunStressTestAsync();
            btnCancelStress.Click += (s, e) => { if (stressCts != null) stressCts.Cancel(); };
            refreshTimer.Tick += (s, e) => { RefreshStats(); RefreshMessageCounts(); };
            refreshTimer.Start();

            FormClosing += (s, e) =>
            {
                if (stressCts != null) stressCts.Cancel();
                if (server.IsRunning) server.Stop();
            };

            UpdateButtons();
            AppendLog("Press Start, then connect the AeroBook apps (Live server > Connect).");
        }

        // ---------------- thread-safe GUI update ----------------
        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(action); }          // queue it for the UI thread, do not wait
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
            else
            {
                action();
            }
        }

        // ---------------- start / stop ----------------
        private void StartServer()
        {
            try
            {
                server.Start((int)numPort.Value);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("The server could not start on port " + numPort.Value + ":\n" + ex.Message +
                                "\n\nMaybe another program (or another AeroBook Server) already uses this port.",
                                "AeroBook Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UpdateButtons();
        }

        private async Task StopServerAsync()
        {
            btnStop.Enabled = false;
            if (stressCts != null) stressCts.Cancel();
            await Task.Run(() => server.Stop());     // Stop says goodbye to every client: do it off the UI thread
            UpdateButtons();
            RefreshClients();
        }

        private void UpdateButtons()
        {
            bool running = server.IsRunning;
            btnStart.Enabled = !running;
            btnStop.Enabled = running;
            numPort.Enabled = !running;
            btnStress.Enabled = running && stressCts == null;
            btnCancelStress.Enabled = stressCts != null;
            btnKick.Enabled = btnNotice.Enabled = btnChat.Enabled = running;

            if (running)
            {
                lblState.ForeColor = Good;
                lblState.Text = "●  Running on port " + server.Port + "\n     " + LocalAddresses();
            }
            else
            {
                lblState.ForeColor = Bad;
                lblState.Text = "●  Stopped";
            }
        }

        // IPv4 addresses of this PC (other devices on the same Wi-Fi connect to one of these)
        private static string LocalAddresses()
        {
            try
            {
                var ips = Dns.GetHostAddresses(Dns.GetHostName())
                             .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                             .Select(a => a.ToString()).ToList();
                return "This PC: 127.0.0.1" + (ips.Count > 0 ? "  ·  LAN: " + string.Join(", ", ips) : "");
            }
            catch
            {
                return "This PC: 127.0.0.1";
            }
        }

        // ---------------- clients ----------------
        private void RefreshClients()
        {
            int? selected = SelectedClientId();
            lvClients.BeginUpdate();
            lvClients.Items.Clear();
            foreach (var c in server.GetClients())
            {
                var item = new ListViewItem(c.Id.ToString());
                item.SubItems.Add(c.User);
                item.SubItems.Add(c.Address);
                item.SubItems.Add(c.ConnectedAt.ToString("HH:mm:ss"));
                item.SubItems.Add(c.Messages.ToString());
                item.Tag = c.Id;
                if (selected == c.Id) item.Selected = true;
                lvClients.Items.Add(item);
            }
            lvClients.EndUpdate();
            RefreshStats();
        }

        private void RefreshMessageCounts()
        {
            var counts = server.GetClients().ToDictionary(c => c.Id, c => c.Messages);
            foreach (ListViewItem item in lvClients.Items)
            {
                int n;
                if (counts.TryGetValue((int)item.Tag, out n) && item.SubItems[4].Text != n.ToString())
                    item.SubItems[4].Text = n.ToString();
            }
        }

        private int? SelectedClientId()
        {
            if (lvClients.SelectedItems.Count == 0) return null;
            return (int)lvClients.SelectedItems[0].Tag;
        }

        private void KickSelected()
        {
            int? id = SelectedClientId();
            if (id == null)
            {
                MessageBox.Show("Select a client in the list first.", "AeroBook Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Task.Run(() => server.Kick(id.Value));
        }

        private void SendToAll(bool announcement)
        {
            string text = txtBroadcast.Text.Trim();
            if (text.Length == 0 || !server.IsRunning) return;
            if (announcement) server.SendNotice(text);
            else server.SendServerChat(text);
            txtBroadcast.Clear();
        }

        private void RefreshStats()
        {
            lblStatClients.Text = server.ClientCount.ToString();
            lblStatMessages.Text = server.MessagesIn.ToString();
            lblStatBooked.Text = server.BookingsOk.ToString();
            lblStatDenied.Text = server.BookingsDenied.ToString();
            lblStatSeats.Text = server.BookedSeatCount + "  (" + server.FlightCount + " flights)";
        }

        private void AppendLog(string line)
        {
            if (logLines > 3000)
            {
                txtLog.Clear();
                logLines = 0;
            }
            txtLog.AppendText(line + Environment.NewLine);
            logLines++;
        }

        // ---------------- stress test (async + progress + cancel) ----------------
        private async Task RunStressTestAsync()
        {
            if (!server.IsRunning || stressCts != null) return;
            string flight = txtFlight.Text.Trim().ToUpperInvariant();
            if (flight.Length == 0)
            {
                MessageBox.Show("Enter a flight number (for example MS120).", "AeroBook Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bots = (int)numBots.Value, attempts = (int)numAttempts.Value;
            if (chkReset.Checked) server.ResetFlight(flight);

            stressCts = new CancellationTokenSource();
            UpdateButtons();
            progressStress.Maximum = bots * attempts;
            progressStress.Value = 0;
            lblStressResult.ForeColor = Color.FromArgb(150, 165, 195);
            lblStressResult.Text = string.Format("{0} bots are connecting ...", bots);

            // Progress<T> is created on the UI thread -> the lambda runs on the UI thread
            var progress = new Progress<int>(n =>
            {
                progressStress.Value = Math.Min(progressStress.Maximum, Math.Max(progressStress.Value, n));
                lblStressResult.Text = string.Format("{0} / {1} booking attempts ...", n, progressStress.Maximum);
            });

            try
            {
                StressResult r = await StressTest.RunAsync("127.0.0.1", server.Port, flight, bots, attempts, progress, stressCts.Token);
                bool ok = r.DoubleBookings == 0;
                lblStressResult.ForeColor = ok ? Good : Bad;
                lblStressResult.Text = string.Format(
                    "{0} in {1:0.0} s  ·  {2} bots  ·  {3} attempts  ·  {4} booked  ·  {5} denied (seat already taken)  ·  {6} errors\n{7}",
                    r.Cancelled ? "Cancelled" : "Finished", r.Elapsed.TotalSeconds, r.Bots, r.Attempts, r.Booked, r.Denied, r.Errors,
                    ok ? "✔  No seat was booked twice: the lock in AeroServer.HandleBook works."
                       : "✘  " + r.DoubleBookings + " seats were booked twice!");
            }
            catch (Exception ex)
            {
                lblStressResult.ForeColor = Bad;
                lblStressResult.Text = "Stress test failed: " + ex.Message;
            }
            finally
            {
                stressCts.Dispose();
                stressCts = null;
                UpdateButtons();
            }
        }
    }
}
