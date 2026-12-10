using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using AeroBook.Net;

namespace AeroBook.Server
{
    public class StressResult
    {
        public int Bots, Attempts, Booked, Denied, Errors, DoubleBookings;
        public TimeSpan Elapsed;
        public bool Cancelled;
    }

    // =====================================================
    //  Stress test: N "bot" clients connect to the server over TCP at the SAME time
    //  and all try to book random seats of the same flight.
    //  At the end we check that no seat was given to two bots
    //  (this proves the lock in AeroServer.HandleBook works).
    //
    //  Shows: many tasks in parallel, Interlocked counters, a lock-protected shared set,
    //         IProgress<T> (progress bar) and CancellationToken (Cancel button).
    // =====================================================
    public static class StressTest
    {
        public static async Task<StressResult> RunAsync(string host, int port, string flight, int bots, int attemptsPerBot,
                                                        IProgress<int> progress, CancellationToken token)
        {
            var result = new StressResult { Bots = bots };
            var won = new List<string>();          // every seat a bot got ("2C", "5F", ...)
            var wonLock = new object();
            int done = 0;
            var watch = Stopwatch.StartNew();

            var tasks = Enumerable.Range(1, bots).Select(i => Task.Run(async () =>
            {
                var rnd = new Random(Guid.NewGuid().GetHashCode());
                using (var tcp = new TcpClient())
                using (token.Register(() => tcp.Close()))      // Cancel closes the socket at once
                {
                    try
                    {
                        await tcp.ConnectAsync(host, port);
                        var stream = tcp.GetStream();
                        var reader = new StreamReader(stream);
                        var writer = new StreamWriter(stream) { NewLine = "\n", AutoFlush = true };
                        await writer.WriteLineAsync(Protocol.Make(Protocol.Hello, "Bot-" + i));

                        for (int a = 0; a < attemptsPerBot && !token.IsCancellationRequested; a++)
                        {
                            int r = rnd.Next(Protocol.Rows), c = rnd.Next(Protocol.Cols);
                            string req = i + "-" + a;
                            await writer.WriteLineAsync(Protocol.Make(Protocol.Book, req, flight, r, c, "Bot-" + i));

                            // read until OUR answer arrives (other lines are broadcasts)
                            string line;
                            while ((line = await reader.ReadLineAsync()) != null)
                            {
                                string[] p = Protocol.Parse(line);
                                if (p[0] == Protocol.Result && p.Length >= 3 && p[1] == req)
                                {
                                    Interlocked.Increment(ref result.Attempts);
                                    if (p[2] == "OK")
                                    {
                                        Interlocked.Increment(ref result.Booked);
                                        lock (wonLock) won.Add(Protocol.SeatName(r, c));
                                    }
                                    else Interlocked.Increment(ref result.Denied);
                                    break;
                                }
                            }
                            if (line == null) throw new IOException("Server closed the connection");

                            progress.Report(Interlocked.Increment(ref done));
                            await Task.Delay(rnd.Next(60, 180));   // a short random pause, like real users
                        }
                        await writer.WriteLineAsync(Protocol.Bye);
                    }
                    catch (Exception)
                    {
                        if (!token.IsCancellationRequested) Interlocked.Increment(ref result.Errors);
                    }
                }
            })).ToArray();

            await Task.WhenAll(tasks);
            watch.Stop();

            result.Elapsed = watch.Elapsed;
            result.Cancelled = token.IsCancellationRequested;
            lock (wonLock) result.DoubleBookings = won.Count - won.Distinct().Count();
            return result;
        }
    }
}
