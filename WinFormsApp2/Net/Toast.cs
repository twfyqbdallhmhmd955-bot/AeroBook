using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp2
{
    // Small pop-up in the bottom-right corner of the main window (closes by itself after a few seconds).
    // Used for server announcements, chat messages and "your seat was taken" warnings.
    public class Toast : Form
    {
        private readonly string title, text;
        private readonly Color accent;
        private readonly System.Windows.Forms.Timer life = new System.Windows.Forms.Timer();

        private Toast(string title, string text, Color accent)
        {
            this.title = title;
            this.text = text;
            this.accent = accent;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(24, 28, 44);
            Size = new Size(360, 96);
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Click += (s, e) => Close();

            life.Interval = 5000;
            life.Tick += (s, e) => Close();
            life.Start();
        }

        // do not steal the focus from the main window
        protected override bool ShowWithoutActivation { get { return true; } }

        public static void Show(Form owner, string title, string text, Color accent)
        {
            if (owner == null || owner.IsDisposed || !owner.Visible) return;
            var t = new Toast(title, text, accent);
            Rectangle area = owner.RectangleToScreen(owner.ClientRectangle);

            // stack above toasts that are already open
            int open = 0;
            foreach (Form f in Application.OpenForms) if (f is Toast) open++;
            t.Location = new Point(area.Right - t.Width - 20, area.Bottom - (t.Height + 12) * (open + 1) - 8);
            t.Show(owner);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            life.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bar = new SolidBrush(accent)) g.FillRectangle(bar, 0, 0, 6, Height);
            using (var border = new Pen(Color.FromArgb(70, 255, 255, 255))) g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            using (var f1 = new Font("Segoe UI Semibold", 10.5f))
            using (var f2 = new Font("Segoe UI", 9.5f))
            using (var white = new SolidBrush(Color.White))
            using (var soft = new SolidBrush(Color.FromArgb(200, 210, 230)))
            {
                g.DrawString(title, f1, white, new RectangleF(20, 12, Width - 32, 22));
                g.DrawString(text, f2, soft, new RectangleF(20, 36, Width - 32, Height - 44));
            }
        }
    }
}
