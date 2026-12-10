using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp2
{
    // =====================================================
    //  "Live server" window: connect to the AeroBook Server, see who is online,
    //  chat with everybody, and watch the network log.
    //  Layout: LiveServerForm.Designer.cs   -   Network code: Net/AeroClient.cs
    // =====================================================
    public partial class LiveServerForm : Form
    {
        private static readonly Color Online = Color.FromArgb(102, 214, 130);
        private static readonly Color Warn = Color.FromArgb(255, 190, 120);
        private static readonly Color Bad = Color.FromArgb(255, 138, 128);
        private static readonly Color Accent = Color.FromArgb(41, 171, 255);

        private readonly AeroClient net;
        private readonly Func<string> getUser;
        private CancellationTokenSource connectCts;      // not null while connecting (Connect button = Cancel)

        public LiveServerForm(AeroClient net, Func<string> getUser, Image background)
        {
            InitializeComponent();
            this.net = net;
            this.getUser = getUser;
            DoubleBuffered = true;
            root.Photo = background;

            // the client raises its events on the UI thread, so the controls can be changed directly
            net.StateChanged += Net_StateChanged;
            net.Log += Net_Log;
            net.ChatReceived += Net_ChatReceived;
            net.NoticeReceived += Net_NoticeReceived;
            net.OnlineChanged += Net_OnlineChanged;
            Disposed += (s, e) =>
            {
                net.StateChanged -= Net_StateChanged;
                net.Log -= Net_Log;
                net.ChatReceived -= Net_ChatReceived;
                net.NoticeReceived -= Net_NoticeReceived;
                net.OnlineChanged -= Net_OnlineChanged;
            };

            btnConnect.Click += async (s, e) => await ConnectOrCancelAsync();
            btnDisconnect.Click += (s, e) => net.Disconnect();
            btnSend.Click += async (s, e) => await SendChatAsync();
            txtChat.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await SendChatAsync(); }
            };
            txtPort.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };

            // closing the window only hides it (the connection and the chat history stay)
            FormClosing += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
            };

            ShowState(net.State, net.State == NetState.Online ? "Connected to " + net.Host + ":" + net.Port : "Offline");
            AddChatLine("AeroBook", "Connect to the server, then type a message below. Everybody who is online will see it.", Warn);
        }

        // ---------------- connect (async, with Cancel) ----------------
        private async Task ConnectOrCancelAsync()
        {
            if (connectCts != null)
            {
                connectCts.Cancel();            // the same button cancels a running connect
                return;
            }

            int port;
            string host = txtHost.Text.Trim();
            if (host.Length == 0) { ShowError("Please enter the server address (for example 127.0.0.1)."); return; }
            if (!int.TryParse(txtPort.Text, out port) || port < 1 || port > 65535) { ShowError("The port must be a number from 1 to 65535."); return; }

            connectCts = new CancellationTokenSource();
            btnConnect.Text = "Cancel";
            btnConnect.Glyph = "✕";
            btnConnect.Fill = Color.FromArgb(214, 66, 66);
            btnConnect.Invalidate();
            progressConnect.Visible = true;
            try
            {
                // await: the window keeps working while the connection is being made
                await net.ConnectAsync(host, port, getUser(), connectCts.Token);
            }
            catch (Exception)
            {
                // the reason is already shown by Net_StateChanged
            }
            finally
            {
                connectCts.Dispose();
                connectCts = null;
                btnConnect.Text = "Connect";
                btnConnect.Glyph = "⇄";
                btnConnect.Fill = Color.FromArgb(46, 160, 90);
                btnConnect.Invalidate();
                ShowState(net.State, null);
            }
        }

        private async Task SendChatAsync()
        {
            string text = txtChat.Text.Trim();
            if (text.Length == 0) return;
            if (!net.IsOnline)
            {
                AddChatLine("AeroBook", "You are offline. Connect to the server first.", Bad);
                return;
            }
            try
            {
                await net.SendChatAsync(text);
                txtChat.Clear();
            }
            catch (Exception ex)
            {
                AddChatLine("AeroBook", "The message was not sent: " + ex.Message, Bad);
            }
        }

        // ---------------- events from AeroClient (already on the UI thread) ----------------
        private void Net_StateChanged(NetState state, string message)
        {
            ShowState(state, message);
            if (state != NetState.Online)
            {
                lstUsers.Items.Clear();
                lblUsersTitle.Text = "Online now";
            }
        }

        private void Net_Log(string line)
        {
            lstLog.Items.Add(line);
            while (lstLog.Items.Count > 300) lstLog.Items.RemoveAt(0);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void Net_ChatReceived(string from, string text)
        {
            AddChatLine(from, text, from == "Server" ? Warn : Accent);
        }

        private void Net_NoticeReceived(string text)
        {
            AddChatLine("📢 Announcement", text, Warn);
        }

        private void Net_OnlineChanged(int count, string[] users)
        {
            lblUsersTitle.Text = "Online now  (" + count + ")";
            lstUsers.BeginUpdate();
            lstUsers.Items.Clear();
            foreach (string u in users) lstUsers.Items.Add("●  " + u);
            lstUsers.EndUpdate();
        }

        // ---------------- helpers ----------------
        private void ShowState(NetState state, string message)
        {
            bool busy = state == NetState.Connecting || state == NetState.Reconnecting;
            progressConnect.Visible = busy;
            btnDisconnect.Enabled = state != NetState.Offline;
            txtHost.Enabled = txtPort.Enabled = state == NetState.Offline;

            if (message == null) return;
            switch (state)
            {
                case NetState.Online: lblNetStatus.ForeColor = Online; break;
                case NetState.Offline: lblNetStatus.ForeColor = Bad; break;
                default: lblNetStatus.ForeColor = Warn; break;
            }
            lblNetStatus.Text = "●  " + message;
        }

        private void ShowError(string text)
        {
            lblNetStatus.ForeColor = Bad;
            lblNetStatus.Text = "●  " + text;
        }

        private void AddChatLine(string from, string text, Color nameColor)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = Color.FromArgb(130, 145, 175);
            rtbChat.AppendText(DateTime.Now.ToString("HH:mm") + "  ");
            rtbChat.SelectionColor = nameColor;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
            rtbChat.AppendText(from + ":  ");
            rtbChat.SelectionColor = Color.White;
            rtbChat.SelectionFont = rtbChat.Font;
            rtbChat.AppendText(text + Environment.NewLine);
            rtbChat.ScrollToCaret();
        }
    }
}
