using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using AeroBook.Net;

namespace AeroBook.Server
{
    // Small read-only copy of a connected client, used by the GUI (ListView)
    public class ClientInfo
    {
        public int Id;
        public string User;
        public string Address;
        public DateTime ConnectedAt;
        public int Messages;
    }

    // =====================================================
    //  AeroServer: the multi-client TCP server (no GUI code in here).
    //
    //  Threads / tasks:
    //   - AcceptLoopAsync   waits for new clients (one loop for the whole server)
    //   - one ClientSession.RunAsync task PER client (reads that client's messages)
    //   - WatchdogLoopAsync closes clients that stopped sending (dead connections)
    //  Because all these run at the same time, the shared data is protected with lock:
    //   - sessionsLock  -> the list of connected clients
    //   - seatsLock     -> the seats of every flight (so a seat can never be booked twice)
    //
    //  The events below are raised on BACKGROUND threads.
    //  The form must use Invoke / BeginInvoke before touching its controls.
    // =====================================================
    public class AeroServer
    {
        public event Action<string> Log;
        public event Action ClientsChanged;
        public event Action StatsChanged;

        public const string ServerName = "AeroBook Server";

        private TcpListener listener;
        private CancellationTokenSource cts;

        private readonly List<ClientSession> sessions = new List<ClientSession>();
        private readonly object sessionsLock = new object();

        private readonly Dictionary<string, bool[,]> flights = new Dictionary<string, bool[,]>();
        private readonly Dictionary<string, string> owners = new Dictionary<string, string>();
        private readonly object seatsLock = new object();

        private int nextClientId;
        private int bookingsOk, bookingsDenied, cancellations;
        private long messagesIn;

        public bool IsRunning { get; private set; }
        public int Port { get; private set; }
        public int BookingsOk { get { return Volatile.Read(ref bookingsOk); } }
        public int BookingsDenied { get { return Volatile.Read(ref bookingsDenied); } }
        public int Cancellations { get { return Volatile.Read(ref cancellations); } }
        public long MessagesIn { get { return Interlocked.Read(ref messagesIn); } }

        // ---------------- start / stop ----------------
        public void Start(int port)
        {
            if (IsRunning) return;
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();                       // throws SocketException if the port is already used
            Port = port;
            IsRunning = true;
            cts = new CancellationTokenSource();

            Task.Run(() => AcceptLoopAsync(cts.Token));
            Task.Run(() => WatchdogLoopAsync(cts.Token));
            OnLog("Server started on port " + port + ". Waiting for clients...");
            OnStatsChanged();
        }

        public void Stop()
        {
            if (!IsRunning) return;
            IsRunning = false;
            cts.Cancel();
            listener.Stop();                        // makes AcceptTcpClientAsync throw -> the accept loop ends

            // NOTICE (not KICK): the clients will try to reconnect when the server starts again
            foreach (var s in SnapshotSessions())
            {
                s.SendNow(Protocol.Make(Protocol.Notice, "The server is shutting down. The app will reconnect automatically."));
                s.Close();
            }
            lock (sessionsLock) sessions.Clear();
            OnLog("Server stopped.");
            OnClientsChanged();
            OnStatsChanged();
        }

        // ---------------- accept loop (runs on a thread-pool thread) ----------------
        private async Task AcceptLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient tcp;
                try
                {
                    tcp = await listener.AcceptTcpClientAsync();
                }
                catch (ObjectDisposedException) { break; }          // listener stopped
                catch (SocketException) { if (token.IsCancellationRequested) break; continue; }
                catch (InvalidOperationException) { break; }

                tcp.NoDelay = true;
                var session = new ClientSession(this, tcp, Interlocked.Increment(ref nextClientId));
                lock (sessionsLock) sessions.Add(session);
                OnLog(string.Format("Client #{0} connected from {1}", session.Id, session.Address));
                OnClientsChanged();

                // every client gets its own task, so many clients are served at the same time
                Task.Run(() => session.RunAsync(token));
            }
        }

        // Closes clients that did not send anything (not even PING) for TimeoutSeconds
        private async Task WatchdogLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try { await Task.Delay(TimeSpan.FromSeconds(Protocol.HeartbeatSeconds), token); }
                catch (TaskCanceledException) { break; }

                DateTime limit = DateTime.Now.AddSeconds(-Protocol.TimeoutSeconds);
                foreach (var s in SnapshotSessions())
                    if (s.LastSeen < limit)
                    {
                        OnLog(string.Format("Client #{0} ({1}) timed out (no heartbeat).", s.Id, s.User));
                        s.Close();
                    }
            }
        }

        // ---------------- called by the sessions ----------------
        internal void Handle(ClientSession s, string line)
        {
            Interlocked.Increment(ref messagesIn);
            string[] p = Protocol.Parse(line);
            string cmd = p[0];

            if (cmd == Protocol.Ping) { s.Send(Protocol.Pong); return; }

            if (cmd == Protocol.Hello && p.Length >= 2)
            {
                s.User = string.IsNullOrWhiteSpace(p[1]) ? "guest" : p[1].Trim();
                s.Send(Protocol.Make(Protocol.Welcome, s.Id, ServerName));
                OnLog(string.Format("Client #{0} is \"{1}\"", s.Id, s.User));
                OnClientsChanged();
                BroadcastOnline();
            }
            else if (cmd == Protocol.Watch && p.Length >= 2)
            {
                string bits;
                lock (seatsLock) bits = Protocol.SeatsToBits(GetFlight(p[1]));
                s.Send(Protocol.Make(Protocol.Seats, p[1], bits));
            }
            else if (cmd == Protocol.Book && p.Length >= 5)
            {
                HandleBook(s, p);
            }
            else if (cmd == Protocol.Cancel && p.Length >= 5)
            {
                HandleCancel(s, p);
            }
            else if (cmd == Protocol.Chat && p.Length >= 2)
            {
                OnLog(string.Format("[chat] {0}: {1}", s.User, p[1]));
                Broadcast(Protocol.Make(Protocol.Chat, s.User, p[1]));
            }
            else if (cmd == Protocol.Bye)
            {
                s.Close();
            }
            else
            {
                OnLog(string.Format("Client #{0} sent an unknown message: {1}", s.Id, line));
            }
            OnStatsChanged();
        }

        private void HandleBook(ClientSession s, string[] p)
        {
            string req = p[1], flight = p[2];
            int r, c;
            if (!TryGetSeat(p[3], p[4], out r, out c))
            {
                s.Send(Protocol.Make(Protocol.Result, req, "FAIL", "Invalid seat"));
                return;
            }

            bool ok;
            // lock: if two clients book the same seat at the same moment, only ONE can win
            lock (seatsLock)
            {
                bool[,] seats = GetFlight(flight);
                ok = !seats[r, c];
                if (ok)
                {
                    seats[r, c] = true;
                    owners[flight + ":" + r + ":" + c] = s.User;
                }
            }

            string seat = Protocol.SeatName(r, c);
            if (ok)
            {
                Interlocked.Increment(ref bookingsOk);
                s.Send(Protocol.Make(Protocol.Result, req, "OK"));
                Broadcast(Protocol.Make(Protocol.Seat, flight, r, c, 1, s.User, s.Id));
                OnLog(string.Format("{0} booked seat {1} on {2}", s.User, seat, flight));
            }
            else
            {
                Interlocked.Increment(ref bookingsDenied);
                s.Send(Protocol.Make(Protocol.Result, req, "FAIL", "Seat " + seat + " was just booked by another passenger."));
                OnLog(string.Format("{0} tried seat {1} on {2}: already booked -> denied", s.User, seat, flight));
            }
        }

        private void HandleCancel(ClientSession s, string[] p)
        {
            string req = p[1], flight = p[2];
            int r, c;
            if (!TryGetSeat(p[3], p[4], out r, out c))
            {
                s.Send(Protocol.Make(Protocol.Result, req, "FAIL", "Invalid seat"));
                return;
            }

            bool ok;
            lock (seatsLock)
            {
                bool[,] seats = GetFlight(flight);
                ok = seats[r, c];
                if (ok)
                {
                    seats[r, c] = false;
                    owners.Remove(flight + ":" + r + ":" + c);
                }
            }

            string seat = Protocol.SeatName(r, c);
            if (ok)
            {
                Interlocked.Increment(ref cancellations);
                s.Send(Protocol.Make(Protocol.Result, req, "OK"));
                Broadcast(Protocol.Make(Protocol.Seat, flight, r, c, 0, s.User, s.Id));
                OnLog(string.Format("{0} cancelled seat {1} on {2}", s.User, seat, flight));
            }
            else
            {
                s.Send(Protocol.Make(Protocol.Result, req, "FAIL", "Seat " + seat + " is not booked."));
            }
        }

        internal void Remove(ClientSession s, string reason)
        {
            bool removed;
            lock (sessionsLock) removed = sessions.Remove(s);
            if (!removed) return;
            OnLog(string.Format("Client #{0} ({1}) disconnected: {2}", s.Id, s.User, reason));
            OnClientsChanged();
            BroadcastOnline();
            OnStatsChanged();
        }

        // ---------------- used by the GUI ----------------
        public List<ClientInfo> GetClients()
        {
            return SnapshotSessions().Select(s => new ClientInfo
            {
                Id = s.Id, User = s.User, Address = s.Address, ConnectedAt = s.ConnectedAt, Messages = s.Messages
            }).ToList();
        }

        public int ClientCount { get { lock (sessionsLock) return sessions.Count; } }

        public int BookedSeatCount
        {
            get
            {
                lock (seatsLock)
                {
                    int n = 0;
                    foreach (var f in flights.Values)
                        foreach (bool b in f) if (b) n++;
                    return n;
                }
            }
        }

        public int FlightCount { get { lock (seatsLock) return flights.Count; } }

        public void SendNotice(string text)
        {
            Broadcast(Protocol.Make(Protocol.Notice, text));
            OnLog("[notice] " + text);
        }

        public void SendServerChat(string text)
        {
            Broadcast(Protocol.Make(Protocol.Chat, "Server", text));
            OnLog("[chat] Server: " + text);
        }

        public void Kick(int clientId)
        {
            var s = SnapshotSessions().FirstOrDefault(x => x.Id == clientId);
            if (s == null) return;
            s.SendNow(Protocol.Make(Protocol.Kick, "Disconnected by the server operator"));
            OnLog(string.Format("Client #{0} ({1}) was kicked.", s.Id, s.User));
            s.Close();
        }

        // Makes every seat of a flight free again (used before the stress test)
        public void ResetFlight(string flight)
        {
            string bits;
            lock (seatsLock)
            {
                flights[flight] = new bool[Protocol.Rows, Protocol.Cols];
                foreach (var k in owners.Keys.Where(k => k.StartsWith(flight + ":")).ToList()) owners.Remove(k);
                bits = Protocol.SeatsToBits(flights[flight]);
            }
            Broadcast(Protocol.Make(Protocol.Seats, flight, bits));
            OnLog("All seats of " + flight + " are free again.");
            OnStatsChanged();
        }

        // ---------------- helpers ----------------
        private void Broadcast(string line)
        {
            foreach (var s in SnapshotSessions()) s.Send(line);
        }

        private void BroadcastOnline()
        {
            var list = SnapshotSessions();
            Broadcast(Protocol.Make(Protocol.Online, list.Count, string.Join(",", list.Select(x => x.User + " #" + x.Id))));
        }

        // copy of the list, so we never loop over it while another thread changes it
        private List<ClientSession> SnapshotSessions()
        {
            lock (sessionsLock) return sessions.ToList();
        }

        // must be called inside lock (seatsLock)
        private bool[,] GetFlight(string flight)
        {
            bool[,] seats;
            if (!flights.TryGetValue(flight, out seats))
            {
                // first time: the same flight always starts with the same booked seats
                seats = new bool[Protocol.Rows, Protocol.Cols];
                var rnd = new Random(StableHash(flight));
                for (int r = 0; r < Protocol.Rows; r++)
                    for (int c = 0; c < Protocol.Cols; c++)
                        seats[r, c] = rnd.Next(100) < 25;
                flights[flight] = seats;
            }
            return seats;
        }

        private static int StableHash(string s)
        {
            unchecked
            {
                int h = 17;
                foreach (char ch in s) h = h * 31 + ch;
                return h;
            }
        }

        private static bool TryGetSeat(string rs, string cs, out int r, out int c)
        {
            c = 0;
            return int.TryParse(rs, out r) && int.TryParse(cs, out c) &&
                   r >= 0 && r < Protocol.Rows && c >= 0 && c < Protocol.Cols;
        }

        internal void OnLog(string text)
        {
            var h = Log;
            if (h != null) h(DateTime.Now.ToString("HH:mm:ss") + "  " + text);
        }

        private void OnClientsChanged() { var h = ClientsChanged; if (h != null) h(); }
        private void OnStatsChanged() { var h = StatsChanged; if (h != null) h(); }
    }

    // =====================================================
    //  One connected client.
    //   - RunAsync        reads this client's messages until it disconnects
    //   - WriterLoopAsync sends the queued messages IN ORDER (producer / consumer):
    //     any thread can call Send(), which only puts the line in the outbox queue.
    // =====================================================
    internal class ClientSession
    {
        private readonly AeroServer server;
        private readonly TcpClient tcp;
        private readonly StreamReader reader;
        private readonly StreamWriter writer;
        private readonly ConcurrentQueue<string> outbox = new ConcurrentQueue<string>();
        private readonly SemaphoreSlim outboxSignal = new SemaphoreSlim(0);
        private int closed;
        private int messages;

        public int Id { get; private set; }
        public string User { get; set; }
        public string Address { get; private set; }
        public DateTime ConnectedAt { get; private set; }
        public DateTime LastSeen { get; private set; }
        public int Messages { get { return Volatile.Read(ref messages); } }

        public ClientSession(AeroServer server, TcpClient tcp, int id)
        {
            this.server = server;
            this.tcp = tcp;
            Id = id;
            User = "(connecting)";
            Address = tcp.Client.RemoteEndPoint != null ? tcp.Client.RemoteEndPoint.ToString() : "?";
            ConnectedAt = LastSeen = DateTime.Now;
            NetworkStream stream = tcp.GetStream();
            reader = new StreamReader(stream, new System.Text.UTF8Encoding(false));
            writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)) { NewLine = "\n", AutoFlush = false };
        }

        public async Task RunAsync(CancellationToken token)
        {
            var writerTask = Task.Run(() => WriterLoopAsync());
            string reason = "connection closed";
            try
            {
                while (!token.IsCancellationRequested)
                {
                    string line = await reader.ReadLineAsync();
                    if (line == null) break;                 // the client closed the connection
                    LastSeen = DateTime.Now;
                    Interlocked.Increment(ref messages);
                    server.Handle(this, line);
                }
            }
            catch (IOException) { reason = "connection lost"; }
            catch (ObjectDisposedException) { reason = "closed"; }
            catch (Exception ex) { reason = "error: " + ex.Message; }
            finally
            {
                Close();
                server.Remove(this, reason);
            }
        }

        // Can be called from ANY thread: the line is queued and sent by the writer loop
        public void Send(string line)
        {
            if (Volatile.Read(ref closed) == 1) return;
            outbox.Enqueue(line);
            outboxSignal.Release();
        }

        // Sends a last message (e.g. KICK), waits a moment so it leaves, then closes
        public void SendNow(string line)
        {
            Send(line);
            for (int i = 0; i < 20 && !outbox.IsEmpty; i++) Thread.Sleep(25);
            Thread.Sleep(50);
        }

        private async Task WriterLoopAsync()
        {
            try
            {
                while (Volatile.Read(ref closed) == 0)
                {
                    await outboxSignal.WaitAsync();
                    string line;
                    while (outbox.TryDequeue(out line))
                        await writer.WriteLineAsync(line);
                    await writer.FlushAsync();
                }
            }
            catch (Exception)
            {
                Close();     // the read loop notices and removes the session
            }
        }

        public void Close()
        {
            if (Interlocked.Exchange(ref closed, 1) == 1) return;
            outboxSignal.Release();          // wake the writer loop so it can end
            try { tcp.Close(); } catch { }
        }
    }
}
