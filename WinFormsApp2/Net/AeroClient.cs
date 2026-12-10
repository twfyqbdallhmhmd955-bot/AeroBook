using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using AeroBook.Net;

namespace WinFormsApp2
{
    public enum NetState { Offline, Connecting, Online, Reconnecting }

    // =====================================================
    //  AeroClient: the TCP client used by the AeroBook app.
    //
    //  - ConnectAsync      async connect with a 5 s timeout + CancellationToken (Cancel button)
    //  - ReceiveLoop       runs on its OWN background Thread and reads the server messages
    //  - Heartbeat         a Timer sends PING every 5 s; no message for 15 s = dead connection
    //  - ReconnectLoopAsync after a lost connection it tries again (2 s, 4 s, 8 s, 10 s ...)
    //  - RequestAsync      sends BOOK / CANCEL and awaits the matching RESULT (TaskCompletionSource)
    //  - SendAsync         SemaphoreSlim makes sure only one thread writes to the socket at a time
    //
    //  Thread-safe GUI updates: the events are raised through the SynchronizationContext of
    //  the UI thread (captured in the constructor), so the form can update its controls directly.
    // =====================================================
    public class AeroClient : IDisposable
    {
        public event Action<NetState, string> StateChanged;
        public event Action<string, string> SeatsReceived;                 // flight, bits
        public event Action<string, int, int, bool, string, bool> SeatChanged;   // flight, row, col, booked, by user, by me
        public event Action<string, string> ChatReceived;                  // from, text
        public event Action<string> NoticeReceived;                        // announcement
        public event Action<int, string[]> OnlineChanged;                  // count, users
        public event Action<string> Log;

        private readonly SynchronizationContext ui;
        private readonly SemaphoreSlim writeLock = new SemaphoreSlim(1, 1);
        private readonly ConcurrentDictionary<string, TaskCompletionSource<string>> requests =
            new ConcurrentDictionary<string, TaskCompletionSource<string>>();

        private TcpClient tcp;
        private StreamReader reader;
        private StreamWriter writer;
        private Thread receiveThread;
        private System.Threading.Timer heartbeat;
        private CancellationTokenSource lifetime;     // cancelled when the user presses Disconnect
        private long lastReceivedTicks;
        private int connectionVersion;                // changes on every (re)connect / disconnect
        private int requestCounter;
        private volatile bool kicked;
        private string kickReason;

        public NetState State { get; private set; }
        public string Host { get; private set; }
        public int Port { get; private set; }
        public string User { get; private set; }
        public string WatchedFlight { get; private set; }
        public string ClientId { get; private set; }        // given by the server in WELCOME
        public bool IsOnline { get { return State == NetState.Online; } }

        public AeroClient()
        {
            // must be created on the UI thread: this is how events get back to the UI thread later
            ui = SynchronizationContext.Current ?? new SynchronizationContext();
            State = NetState.Offline;
        }

        // ---------------- connect / disconnect ----------------
        public async Task ConnectAsync(string host, int port, string user, CancellationToken token)
        {
            Disconnect(false);
            Host = host;
            Port = port;
            User = string.IsNullOrWhiteSpace(user) ? "guest" : user;
            kicked = false;
            lifetime = new CancellationTokenSource();

            SetState(NetState.Connecting, string.Format("Connecting to {0}:{1} ...", host, port));
            try
            {
                using (var linked = CancellationTokenSource.CreateLinkedTokenSource(token, lifetime.Token))
                    await OpenAsync(linked.Token);
            }
            catch (OperationCanceledException)
            {
                SetState(NetState.Offline, "Connection cancelled.");
                throw;
            }
            catch (Exception ex)
            {
                SetState(NetState.Offline, "Could not connect: " + FriendlyError(ex));
                throw;
            }
        }

        public void Disconnect()
        {
            Disconnect(true);
        }

        private void Disconnect(bool notify)
        {
            if (lifetime != null) lifetime.Cancel();       // stops a running reconnect loop
            Interlocked.Increment(ref connectionVersion);   // the receive thread of the old socket is ignored now
            if (writer != null && writeLock.Wait(200))
            {
                try { writer.WriteLine(Protocol.Bye); writer.Flush(); } catch { }
                finally { writeLock.Release(); }
            }
            CloseSocket();
            FailRequests("Disconnected");
            if (notify && State != NetState.Offline) SetState(NetState.Offline, "Disconnected.");
        }

        // Opens the socket, starts the receive thread and the heartbeat, sends HELLO
        private async Task OpenAsync(CancellationToken token)
        {
            var client = new TcpClient { NoDelay = true };
            Task connect = client.ConnectAsync(Host, Port);
            Task timeout = Task.Delay(TimeSpan.FromSeconds(5), token);

            if (await Task.WhenAny(connect, timeout) != connect)
            {
                client.Close();
                connect.ContinueWith(t => { var ignore = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
                token.ThrowIfCancellationRequested();
                throw new TimeoutException("The server did not answer in 5 seconds.");
            }
            await connect;                                   // throws SocketException (e.g. server not running)

            NetworkStream stream = client.GetStream();
            tcp = client;
            reader = new StreamReader(stream, new System.Text.UTF8Encoding(false));
            writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)) { NewLine = "\n" };
            Interlocked.Exchange(ref lastReceivedTicks, DateTime.Now.Ticks);
            int version = Interlocked.Increment(ref connectionVersion);

            // a dedicated background thread reads the messages, so the UI never waits for the network
            StreamReader r = reader;
            receiveThread = new Thread(() => ReceiveLoop(r, version)) { IsBackground = true, Name = "AeroBook receive" };
            receiveThread.Start();

            await SendAsync(Protocol.Make(Protocol.Hello, User));
            if (WatchedFlight != null) await SendAsync(Protocol.Make(Protocol.Watch, WatchedFlight));

            heartbeat = new System.Threading.Timer(Heartbeat, version, Protocol.HeartbeatSeconds * 1000, Protocol.HeartbeatSeconds * 1000);
            SetState(NetState.Online, string.Format("Connected to {0}:{1}", Host, Port));
        }

        // ---------------- receive thread ----------------
        private void ReceiveLoop(StreamReader r, int version)
        {
            string reason = "The server closed the connection.";
            try
            {
                string line;
                while ((line = r.ReadLine()) != null)       // blocks this thread, not the UI
                {
                    Interlocked.Exchange(ref lastReceivedTicks, DateTime.Now.Ticks);
                    Dispatch(line);
                }
            }
            catch (IOException) { reason = "The connection to the server was lost."; }
            catch (ObjectDisposedException) { reason = "The connection was closed."; }
            catch (Exception ex) { reason = "Network error: " + ex.Message; }

            ConnectionLost(version, reason);
        }

        private void Dispatch(string line)
        {
            string[] p = Protocol.Parse(line);
            switch (p[0])
            {
                case Protocol.Result:
                    // the answer of BOOK / CANCEL: wake up the task that is waiting for it
                    TaskCompletionSource<string> tcs;
                    if (p.Length >= 3 && requests.TryRemove(p[1], out tcs))
                        tcs.TrySetResult(p[2] == "OK" ? null : (p.Length >= 4 ? p[3] : "Refused by the server."));
                    break;
                case Protocol.Seats:
                    if (p.Length >= 3) Post(() => { var h = SeatsReceived; if (h != null) h(p[1], p[2]); });
                    break;
                case Protocol.Seat:
                    int row, col;
                    if (p.Length >= 6 && int.TryParse(p[2], out row) && int.TryParse(p[3], out col))
                    {
                        bool byMe = p.Length >= 7 && p[6] == ClientId;
                        Post(() => { var h = SeatChanged; if (h != null) h(p[1], row, col, p[4] == "1", p[5], byMe); });
                    }
                    break;
                case Protocol.Chat:
                    if (p.Length >= 3) Post(() => { var h = ChatReceived; if (h != null) h(p[1], p[2]); });
                    break;
                case Protocol.Notice:
                    if (p.Length >= 2) Post(() => { var h = NoticeReceived; if (h != null) h(p[1]); });
                    break;
                case Protocol.Online:
                    int count;
                    if (p.Length >= 3 && int.TryParse(p[1], out count))
                    {
                        string[] users = p[2].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        Post(() => { var h = OnlineChanged; if (h != null) h(count, users); });
                    }
                    break;
                case Protocol.Welcome:
                    ClientId = p.Length > 1 ? p[1] : null;
                    WriteLog("Server says welcome. Your client id is #" + (p.Length > 1 ? p[1] : "?"));
                    break;
                case Protocol.Kick:
                    kicked = true;
                    kickReason = p.Length > 1 ? p[1] : "Disconnected by the server";
                    break;
                case Protocol.Pong:
                    break;
            }
        }

        // Called on the receive thread when the socket stops working
        private void ConnectionLost(int version, string reason)
        {
            if (version != Volatile.Read(ref connectionVersion)) return;   // old socket, already replaced
            CloseSocket();
            FailRequests(reason);

            if (kicked)
            {
                SetState(NetState.Offline, kickReason);
                return;
            }
            if (lifetime == null || lifetime.IsCancellationRequested) return;   // the user pressed Disconnect

            WriteLog(reason);
            Task.Run(() => ReconnectLoopAsync(lifetime.Token));
        }

        private async Task ReconnectLoopAsync(CancellationToken token)
        {
            int attempt = 0;
            int delay = 2;
            while (!token.IsCancellationRequested)
            {
                attempt++;
                SetState(NetState.Reconnecting, string.Format("Connection lost. Reconnecting in {0} s (try {1}) ...", delay, attempt));
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(delay), token);
                    await OpenAsync(token);
                    WriteLog("Reconnected after " + attempt + " tr" + (attempt == 1 ? "y." : "ies."));
                    return;
                }
                catch (OperationCanceledException) { return; }
                catch (Exception ex)
                {
                    WriteLog("Reconnect failed: " + FriendlyError(ex));
                    delay = Math.Min(delay * 2, 10);
                }
            }
        }

        // Timer callback (thread-pool thread)
        private void Heartbeat(object state)
        {
            if ((int)state != Volatile.Read(ref connectionVersion)) return;
            var silence = DateTime.Now - new DateTime(Interlocked.Read(ref lastReceivedTicks));
            if (silence.TotalSeconds > Protocol.TimeoutSeconds)
            {
                WriteLog("No answer from the server for " + (int)silence.TotalSeconds + " s.");
                CloseSocket();                 // ReadLine fails -> ConnectionLost -> reconnect
                return;
            }
            SendAsync(Protocol.Ping).ContinueWith(t => { var ignore = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
        }

        // ---------------- sending ----------------
        public async Task SendAsync(string line)
        {
            StreamWriter w = writer;
            if (w == null) throw new InvalidOperationException("Not connected to the server.");
            await writeLock.WaitAsync();
            try
            {
                await w.WriteLineAsync(line);
                await w.FlushAsync();
            }
            finally
            {
                writeLock.Release();
            }
        }

        // Sends a request and waits for its RESULT. Returns null when OK, otherwise the reason.
        private async Task<string> RequestAsync(string command, params object[] parts)
        {
            if (!IsOnline) throw new InvalidOperationException("Not connected to the server.");
            string id = Interlocked.Increment(ref requestCounter).ToString();
            var tcs = new TaskCompletionSource<string>();
            requests[id] = tcs;
            try
            {
                await SendAsync(Protocol.Make(command, new object[] { id }.Concat(parts).ToArray()));
                if (await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(5))) != tcs.Task)
                    throw new TimeoutException("The server did not answer in time.");
                return await tcs.Task;
            }
            finally
            {
                TaskCompletionSource<string> ignore;
                requests.TryRemove(id, out ignore);
            }
        }

        public Task<string> BookAsync(string flight, int row, int col, string passenger)
        {
            return RequestAsync(Protocol.Book, flight, row, col, passenger);
        }

        public Task<string> CancelSeatAsync(string flight, int row, int col)
        {
            return RequestAsync(Protocol.Cancel, flight, row, col);
        }

        // Asks the server for the seats of this flight (and remembers it for reconnects)
        public void Watch(string flight)
        {
            WatchedFlight = flight;
            if (IsOnline && flight != null)
                SendAsync(Protocol.Make(Protocol.Watch, flight)).ContinueWith(t => { var ignore = t.Exception; },
                                                                             TaskContinuationOptions.OnlyOnFaulted);
        }

        public Task SendChatAsync(string text)
        {
            return SendAsync(Protocol.Make(Protocol.Chat, text));
        }

        // ---------------- helpers ----------------
        private void CloseSocket()
        {
            System.Threading.Timer h = Interlocked.Exchange(ref heartbeat, null);
            if (h != null) h.Dispose();
            TcpClient t = Interlocked.Exchange(ref tcp, null);
            writer = null;
            reader = null;
            if (t != null) { try { t.Close(); } catch { } }
        }

        private void FailRequests(string reason)
        {
            foreach (var key in requests.Keys.ToList())
            {
                TaskCompletionSource<string> tcs;
                if (requests.TryRemove(key, out tcs)) tcs.TrySetException(new IOException(reason));
            }
        }

        private void SetState(NetState state, string message)
        {
            State = state;
            WriteLog(message);
            Post(() => { var h = StateChanged; if (h != null) h(state, message); });
        }

        private void WriteLog(string text)
        {
            string line = DateTime.Now.ToString("HH:mm:ss") + "  " + text;
            Post(() => { var h = Log; if (h != null) h(line); });
        }

        // Runs the action on the UI thread (thread-safe GUI update)
        private void Post(Action action)
        {
            ui.Post(_ => action(), null);
        }

        public static string FriendlyError(Exception ex)
        {
            var se = ex as SocketException ?? ex.InnerException as SocketException;
            if (se != null)
            {
                if (se.SocketErrorCode == SocketError.ConnectionRefused) return "the server is not running (connection refused).";
                if (se.SocketErrorCode == SocketError.HostNotFound) return "the host name was not found.";
                return se.Message;
            }
            return ex.Message;
        }

        public void Dispose()
        {
            Disconnect(false);
        }
    }
}
