using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace WinFormsApp2
{
    public class TicketData
    {
        public string Reference, FlightNo, Route, Seat, Passenger, Passport, Date, PayMethod;
        public int Price;
    }

    public class ExportProgress
    {
        public int Done, Total;
        public string Current;
    }

    public class ExportResult
    {
        public int Written, Total;
        public bool Cancelled;
        public TimeSpan Elapsed;
        public string Folder;
    }

    // =====================================================
    //  Exports one PNG boarding pass per booking + an index.csv, in the BACKGROUND.
    //
    //  - Task.Run          the whole job runs on thread-pool threads (the UI never freezes)
    //  - Parallel.ForEach  several boarding passes are drawn at the same time
    //  - IProgress<T>      reports "x of y" to the progress bar (Progress<T> runs it on the UI thread)
    //  - CancellationToken the Cancel button stops the job between two tickets
    //  - Interlocked / lock the counter and the shared CSV list are changed by many threads
    // =====================================================
    public static class BoardingPassExporter
    {
        public static Task<ExportResult> ExportAsync(IList<TicketData> tickets, string folder,
                                                     IProgress<ExportProgress> progress, CancellationToken token)
        {
            return Task.Run(() =>
            {
                var watch = Stopwatch.StartNew();
                Directory.CreateDirectory(folder);

                int done = 0;
                var csvLines = new List<string>();
                var csvLock = new object();
                bool cancelled = false;

                var options = new ParallelOptions
                {
                    MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount / 2),
                    CancellationToken = token
                };

                try
                {
                    Parallel.ForEach(tickets, options, t =>
                    {
                        string path = Path.Combine(folder, Safe(t.Reference) + ".png");
                        using (Bitmap bmp = Render(t))
                            bmp.Save(path, ImageFormat.Png);

                        Thread.Sleep(150);   // a small pause so the progress bar can be seen in the demo

                        lock (csvLock)
                            csvLines.Add(string.Join(",", Csv(t.Reference), Csv(t.Passenger), Csv(t.FlightNo),
                                                     Csv(t.Route), Csv(t.Seat), Csv(t.Date), t.Price.ToString()));

                        int n = Interlocked.Increment(ref done);
                        if (progress != null)
                            progress.Report(new ExportProgress { Done = n, Total = tickets.Count, Current = t.Reference });
                    });
                }
                catch (OperationCanceledException)
                {
                    cancelled = true;
                }

                // the CSV lists every boarding pass that was finished (also after Cancel)
                List<string> rows;
                lock (csvLock) rows = csvLines.OrderBy(x => x).ToList();
                rows.Insert(0, "Reference,Passenger,Flight,Route,Seat,Date,Price");
                File.WriteAllLines(Path.Combine(folder, "index.csv"), rows);

                watch.Stop();
                return new ExportResult
                {
                    Written = Volatile.Read(ref done), Total = tickets.Count, Cancelled = cancelled,
                    Elapsed = watch.Elapsed, Folder = folder
                };
            });
        }

        // Draws one boarding pass (each thread uses its own Bitmap, so this is thread-safe)
        public static Bitmap Render(TicketData t)
        {
            const int W = 900, H = 320;
            var bmp = new Bitmap(W, H);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var title = new Font("Segoe UI", 20, FontStyle.Bold))
            using (var big = new Font("Segoe UI", 30, FontStyle.Bold))
            using (var cap = new Font("Segoe UI", 9))
            using (var val = new Font("Segoe UI", 13, FontStyle.Bold))
            using (var white = new SolidBrush(Color.White))
            using (var soft = new SolidBrush(Color.FromArgb(170, 190, 225)))
            using (var accent = new SolidBrush(Color.FromArgb(41, 171, 255)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using (var back = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(18, 32, 74), Color.FromArgb(38, 37, 156), 0f))
                    g.FillRectangle(back, 0, 0, W, H);

                g.DrawString("✈  AeroBook", title, white, 30, 22);
                g.DrawString("BOARDING PASS", cap, soft, 32, 64);

                string[] cities = (t.Route ?? "").Split(new[] { "->" }, StringSplitOptions.None);
                string from = cities.Length > 0 ? cities[0].Trim() : "";
                string to = cities.Length > 1 ? cities[1].Trim() : "";
                g.DrawString(from, big, white, 30, 96);
                SizeF fs = g.MeasureString(from, big);
                g.DrawString("→", big, accent, 40 + fs.Width, 96);
                g.DrawString(to, big, white, 100 + fs.Width, 96);

                Field(g, cap, val, soft, white, "PASSENGER", t.Passenger, 32, 180);
                Field(g, cap, val, soft, white, "FLIGHT", t.FlightNo, 300, 180);
                Field(g, cap, val, soft, white, "DATE", t.Date, 430, 180);
                Field(g, cap, val, soft, white, "PASSPORT", t.Passport, 32, 240);
                Field(g, cap, val, soft, white, "PAYMENT", t.PayMethod, 300, 240);

                // perforation + stub
                using (var dash = new Pen(Color.FromArgb(110, 255, 255, 255), 2) { DashStyle = DashStyle.Dash })
                    g.DrawLine(dash, 640, 20, 640, H - 20);
                g.DrawString("SEAT", cap, soft, 670, 30);
                g.DrawString(t.Seat, big, accent, 664, 46);
                Field(g, cap, val, soft, white, "REFERENCE", t.Reference, 670, 120);
                Field(g, cap, val, soft, white, "PRICE", "$" + t.Price, 670, 180);

                // a simple "barcode" made from the reference
                int x = 670;
                int seed = 0;
                foreach (char ch in t.Reference ?? "") seed = seed * 31 + ch;
                var rnd = new Random(seed);
                while (x < 870)
                {
                    int w = rnd.Next(1, 4);
                    g.FillRectangle(white, x, 250, w, 44);
                    x += w + rnd.Next(1, 4);
                }
            }
            return bmp;
        }

        private static void Field(Graphics g, Font cap, Font val, Brush capBrush, Brush valBrush, string caption, string value, float x, float y)
        {
            g.DrawString(caption, cap, capBrush, x, y);
            g.DrawString(value ?? "-", val, valBrush, x, y + 16);
        }

        private static string Csv(string s)
        {
            s = s ?? "";
            return s.IndexOfAny(new[] { ',', '"' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        }

        private static string Safe(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) name = (name ?? "ticket").Replace(c, '_');
            return name;
        }
    }
}
