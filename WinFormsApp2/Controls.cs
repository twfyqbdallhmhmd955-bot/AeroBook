using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp2
{
    // =====================================================
    //  Custom controls used by the pages.
    //  Kept in their own file so every Form / UserControl file starts
    //  with its own class (the Visual Studio Designer needs that).
    //  After you build the project they also appear in the Toolbox.
    // =====================================================
    public static class Gfx
    {
        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // Draws the full-page background: your photo (cover mode + tint), or a modern drawn night-sky gradient.
    // Everything is drawn ONCE into a cached bitmap, so repainting is fast (no lag).
    // Shared by SkyPanel (used in DatabaseForm) and SkyPage (base class of the pages).
    public class SkyRenderer : IDisposable
    {
        public Image Photo { get; set; }
        public float OverlayStrength { get; set; } = 1f;
        private Bitmap cache;
        private Size cacheSize;

        public void Reset()
        {
            if (cache != null) { cache.Dispose(); cache = null; }
        }

        public void Dispose()
        {
            Reset();
        }

        public void Paint(Graphics g, Rectangle rect)
        {
            if (rect.Width < 2 || rect.Height < 2) return;
            if (cache == null || cacheSize != rect.Size) BuildCache(rect.Size);
            g.DrawImageUnscaled(cache, 0, 0);
        }

        private int A(int alpha)
        {
            return Math.Max(0, Math.Min(255, (int)(alpha * OverlayStrength)));
        }

        private void DrawShade(Graphics g, Rectangle rect, int top, int mid, int bottom)
        {
            using (var br = new LinearGradientBrush(rect, Color.Black, Color.Black, 90f))
            {
                br.InterpolationColors = new ColorBlend
                {
                    Positions = new[] { 0f, 0.5f, 1f },
                    Colors = new[]
                    {
                        Color.FromArgb(A(top), 8, 24, 56),
                        Color.FromArgb(A(mid), 8, 24, 56),
                        Color.FromArgb(A(bottom), 8, 24, 56)
                    }
                };
                g.FillRectangle(br, rect);
            }
        }

        private static void Glow(Graphics g, float cx, float cy, float r, Color c, int alpha)
        {
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(cx - r, cy - r, r * 2, r * 2);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(alpha, c);
                    pgb.SurroundColors = new[] { Color.FromArgb(0, c) };
                    g.FillPath(pgb, path);
                }
            }
        }

        private void BuildCache(Size size)
        {
            if (cache != null) cache.Dispose();
            cache = new Bitmap(size.Width, size.Height);
            cacheSize = size;

            using (var g = Graphics.FromImage(cache))
            {
                if (Photo != null) DrawPhoto(g, size);
                else DrawModern(g, size);
            }
        }

        private void DrawPhoto(Graphics g, Size size)
        {
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float scale = Math.Max((float)size.Width / Photo.Width, (float)size.Height / Photo.Height);
            float w = Photo.Width * scale, h = Photo.Height * scale;
            g.DrawImage(Photo, (size.Width - w) / 2f, (size.Height - h) / 2f, w, h);

            // Dark blue tint: stronger at the top and bottom so white text stays readable
            DrawShade(g, new Rectangle(Point.Empty, size), 110, 35, 130);
        }

        private void DrawModern(Graphics g, Size size)
        {
            // 1) Soft part (gradient, glows, clouds) drawn small, then scaled up = natural blur
            int sw = Math.Max(2, size.Width / 4), sh = Math.Max(2, size.Height / 4);
            using (var small = new Bitmap(sw, sh))
            {
                using (var sg = Graphics.FromImage(small))
                {
                    sg.SmoothingMode = SmoothingMode.AntiAlias;
                    var r = new Rectangle(0, 0, sw, sh);
                    using (var br = new LinearGradientBrush(r, Color.Black, Color.Black, 90f))
                    {
                        br.InterpolationColors = new ColorBlend
                        {
                            Positions = new[] { 0f, 0.55f, 1f },
                            Colors = new[]
                            {
                                Color.FromArgb(6, 14, 36),
                                Color.FromArgb(16, 44, 98),
                                Color.FromArgb(10, 26, 62)
                            }
                        };
                        sg.FillRectangle(br, r);
                    }

                    Glow(sg, sw * 0.82f, sh * 0.22f, sw * 0.55f, Color.FromArgb(41, 171, 255), 80);
                    Glow(sg, sw * 0.12f, sh * 0.85f, sw * 0.50f, Color.FromArgb(110, 80, 220), 60);
                    Glow(sg, sw * 0.55f, sh * 1.00f, sw * 0.45f, Color.FromArgb(255, 150, 90), 45);

                    var rnd = new Random(7);
                    for (int i = 0; i < 16; i++)
                    {
                        float cw = sw * (0.18f + (float)rnd.NextDouble() * 0.25f);
                        float ch = sh * (0.05f + (float)rnd.NextDouble() * 0.08f);
                        float x = (float)rnd.NextDouble() * sw - cw * 0.3f;
                        float y = sh * (0.55f + (float)rnd.NextDouble() * 0.40f);
                        using (var b = new SolidBrush(Color.FromArgb(rnd.Next(10, 26), 200, 220, 255)))
                            sg.FillEllipse(b, x, y, cw, ch);
                    }
                }
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(small, 0, 0, size.Width, size.Height);
            }

            // 2) Crisp details on top: flight paths and stars
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float W = size.Width, H = size.Height;
            using (var pen = new Pen(Color.FromArgb(45, 255, 255, 255), 1.5f) { DashStyle = DashStyle.Dash })
                g.DrawBezier(pen, -20f, H * 0.90f, W * 0.30f, H * 0.35f, W * 0.65f, H * 0.95f, W + 20f, H * 0.30f);
            using (var pen = new Pen(Color.FromArgb(28, 255, 255, 255), 1f) { DashStyle = DashStyle.Dot })
                g.DrawBezier(pen, -20f, H * 0.70f, W * 0.25f, H * 0.20f, W * 0.70f, H * 0.75f, W + 20f, H * 0.12f);

            var stars = new Random(21);
            for (int i = 0; i < 70; i++)
            {
                float x = (float)stars.NextDouble() * W;
                float y = (float)stars.NextDouble() * H * 0.6f;
                float d = 1f + (float)stars.NextDouble() * 1.8f;
                using (var b = new SolidBrush(Color.FromArgb(stars.Next(50, 140), 255, 255, 255)))
                    g.FillEllipse(b, x, y, d, d);
            }

            // 3) Light shade top/bottom so white text stays readable
            DrawShade(g, new Rectangle(Point.Empty, size), 60, 0, 90);
        }
    }

    // Panel with the sky background (used as the root of DatabaseForm)
    public class SkyPanel : Panel
    {
        private readonly SkyRenderer sky = new SkyRenderer();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image Photo
        {
            get { return sky.Photo; }
            set { sky.Photo = value; sky.Reset(); Invalidate(); }
        }

        [DefaultValue(1f)]
        public float OverlayStrength
        {
            get { return sky.OverlayStrength; }
            set { sky.OverlayStrength = value; sky.Reset(); Invalidate(); }
        }

        public SkyPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) sky.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            sky.Paint(e.Graphics, ClientRectangle);
        }
    }

    // Base class of the app pages (LoginPage, BookingPage, ...).
    // It is a UserControl, so each page can be opened in the Designer.
    public class SkyPage : UserControl
    {
        private readonly SkyRenderer sky = new SkyRenderer();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image Photo
        {
            get { return sky.Photo; }
            set { sky.Photo = value; sky.Reset(); Invalidate(); }
        }

        [DefaultValue(1f), Category("Appearance"), Description("How dark the blue tint over the background is.")]
        public float OverlayStrength
        {
            get { return sky.OverlayStrength; }
            set { sky.OverlayStrength = value; sky.Reset(); Invalidate(); }
        }

        public SkyPage()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) sky.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // the whole background is drawn in OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            sky.Paint(e.Graphics, ClientRectangle);
            base.OnPaint(e);
        }
    }

    // Rounded translucent "glass" panel
    public class GlassPanel : Panel
    {
        public int Radius { get; set; } = 24;
        public Color Fill { get; set; } = Color.FromArgb(110, 30, 34, 50);
        public Color Border { get; set; } = Color.FromArgb(60, 255, 255, 255);

        public GlassPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (var path = Gfx.RoundRect(rect, Radius))
            using (var fill = new SolidBrush(Fill))
            using (var pen = new Pen(Border, 1.2f))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // Pill-shaped button with an optional round icon on the right
    public class PillButton : Control
    {
        public Color Fill { get; set; } = Color.White;
        public Color TextColor { get; set; } = Color.Black;
        public Color IconBack { get; set; } = Color.Black;
        public Color IconFore { get; set; } = Color.White;
        public string Glyph { get; set; } = "\u2708";
        public bool ShowIcon { get; set; } = true;
        private bool hover, down;

        public PillButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 10.5F);
            Size = new Size(170, 46);
        }

        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        private static Color Shift(Color c, int amt)
        {
            int lum = (c.R * 299 + c.G * 587 + c.B * 114) / 1000;
            int d = lum > 170 ? -amt : amt;
            return Color.FromArgb(c.A,
                Math.Max(0, Math.Min(255, c.R + d)),
                Math.Max(0, Math.Min(255, c.G + d)),
                Math.Max(0, Math.Min(255, c.B + d)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            Color c = down ? Shift(Fill, 30) : hover ? Shift(Fill, 16) : Fill;
            if (!Enabled) c = Color.FromArgb(Math.Min((int)c.A, 70), c);     // a disabled button looks faded
            using (var path = Gfx.RoundRect(r, r.Height / 2))
            using (var b = new SolidBrush(c))
                g.FillPath(b, path);

            float textRight = Width;
            if (ShowIcon)
            {
                float d = Height - 12;
                var ir = new RectangleF(Width - d - 6, (Height - d) / 2f, d, d);
                using (var b = new SolidBrush(IconBack)) g.FillEllipse(b, ir);
                using (var f = new Font("Segoe UI Symbol", 10.5F))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var b = new SolidBrush(IconFore))
                    g.DrawString(Glyph, f, b, ir, sf);
                textRight = ir.Left;
            }

            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var b = new SolidBrush(Enabled ? TextColor : Color.FromArgb(140, TextColor)))
                g.DrawString(Text, Font, b, new RectangleF(0, 0, textRight, Height), sf);
        }
    }

    // Seat color legend (Available / Booked / Selected)
    public class Legend : Control
    {
        public Legend()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            string[] texts = { "Available", "Booked", "Selected" };
            Color[] cols = { Color.FromArgb(76, 175, 80), Color.FromArgb(229, 57, 53), Color.FromArgb(62, 66, 88) };

            float total = 0;
            var widths = new float[3];
            for (int i = 0; i < 3; i++)
            {
                widths[i] = 24 + g.MeasureString(texts[i], Font).Width;
                total += widths[i];
            }
            total += 28 * 2;

            float x = (Width - total) / 2f;
            float y = (Height - 18) / 2f;
            for (int i = 0; i < 3; i++)
            {
                using (var path = Gfx.RoundRect(new RectangleF(x, y, 18, 18), 4))
                using (var b = new SolidBrush(cols[i]))
                {
                    g.FillPath(b, path);
                    if (i == 2)
                        using (var pen = new Pen(Color.FromArgb(33, 150, 243), 2.5f))
                            g.DrawPath(pen, path);
                }
                using (var tb = new SolidBrush(ForeColor))
                    g.DrawString(texts[i], Font, tb, x + 24, (Height - Font.Height) / 2f);
                x += widths[i] + 28;
            }
        }
    }

    // Base class of the Home page: flat "travel poster" design (solid blue, dashed arcs, clouds, plane, passport).
    // Drawn ONCE into a cached bitmap, so it never lags.
    public class HomeCanvas : UserControl
    {
        public const int PadX = 100;
        private static readonly Color Back = Color.FromArgb(38, 37, 156);
        private Bitmap cache;
        private Size cacheSize;

        public HomeCanvas()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Back;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && cache != null) { cache.Dispose(); cache = null; }
            base.Dispose(disposing);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // the whole background is drawn in OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var rect = ClientRectangle;
            if (rect.Width < 2 || rect.Height < 2) return;
            if (cache == null || cacheSize != rect.Size)
            {
                if (cache != null) cache.Dispose();
                cache = new Bitmap(rect.Width, rect.Height);
                cacheSize = rect.Size;
                using (var g = Graphics.FromImage(cache)) DrawAll(g, rect.Size);
            }
            e.Graphics.DrawImageUnscaled(cache, 0, 0);
            base.OnPaint(e);
        }

        private static PointF P(float x, float y) { return new PointF(x, y); }

        private static void Dot(Graphics g, float x, float y)
        {
            using (var b = new SolidBrush(Color.FromArgb(60, 255, 255, 255)))
                g.FillEllipse(b, x - 9, y - 9, 18, 18);
            g.FillEllipse(Brushes.White, x - 4, y - 4, 8, 8);
        }

        private static void DrawAll(Graphics g, Size s)
        {
            float W = s.Width, H = s.Height;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(Back);

            // Corner dashed arcs
            using (var pen = new Pen(Color.FromArgb(190, 255, 255, 255), 1.6f) { DashStyle = DashStyle.Dash })
            {
                g.DrawArc(pen, -150f, -170f, 300f, 300f, 0f, 90f);
                g.DrawArc(pen, W - 80f, H - 150f, 200f, 200f, 180f, 90f);
            }

            float px = Math.Min(H * 0.068f, W * 0.042f);
            float L = PadX;
            float y1 = H * 0.31f;

            // Dashed arc above the headline, with glowing end dots
            using (var pen = new Pen(Color.FromArgb(190, 255, 255, 255), 1.6f) { DashStyle = DashStyle.Dash })
                g.DrawBezier(pen, L + 20, y1 - 28, L + 130, y1 - 95, L + 330, y1 - 95, L + 400, y1 - 5);
            Dot(g, L + 20, y1 - 28);
            Dot(g, L + 400, y1 - 5);

            // Headline
            using (var f = new Font("Segoe UI", px, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.DrawString("Explore the", f, Brushes.White, L, y1);
                g.DrawString("World with us.", f, Brushes.White, L, y1 + px * 1.18f);
            }

            // Dotted line + paragraph
            float yDot = y1 + px * 2.55f;
            using (var pen = new Pen(Color.White, 3f) { DashCap = DashCap.Round, DashPattern = new float[] { 0.1f, 3.2f } })
                g.DrawLine(pen, L, yDot, L + 190, yDot);

            using (var f = new Font("Segoe UI", 15f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var br = new SolidBrush(Color.FromArgb(228, 230, 255)))
            {
                var r = new RectangleF(L, yDot + 26, Math.Min(W * 0.42f, 520f), 90f);
                g.DrawString("Discover great flight deals, trusted airlines and easy seat booking " +
                             "to destinations around the world. Plan your next trip in just a few clicks.",
                             f, br, r);
            }

            DrawIllustration(g, W, H);
        }

        private static void DrawIllustration(Graphics g, float W, float H)
        {
            float k = Math.Min(W / 1280f, H / 780f);

            // Clouds
            Cloud(g, W * 0.455f, H * 0.19f, 120f * k);
            Cloud(g, W * 0.845f, H * 0.24f, 130f * k);
            Cloud(g, W * 0.575f, H * 0.47f, 70f * k);

            // Plane
            var st = g.Save();
            g.TranslateTransform(W * 0.775f, H * 0.37f);
            g.RotateTransform(-32f);
            float sc = k * 0.74f;
            g.ScaleTransform(sc, sc);
            DrawPlane(g);
            g.Restore(st);

            // Tickets + passport
            var st2 = g.Save();
            g.TranslateTransform(W * 0.615f, H * 0.415f);
            g.RotateTransform(8f);
            g.ScaleTransform(k, k);
            DrawTickets(g);
            g.Restore(st2);
        }

        private static void Cloud(Graphics g, float x, float y, float w)
        {
            float h = w * 0.36f;
            using (var b = new SolidBrush(Color.White))
            {
                g.FillEllipse(b, x + w * 0.05f, y + h * 0.30f, w * 0.90f, h * 0.70f);
                g.FillEllipse(b, x + w * 0.20f, y + h * 0.00f, w * 0.36f, h * 0.80f);
                g.FillEllipse(b, x + w * 0.45f, y - h * 0.15f, w * 0.34f, h * 0.95f);
                g.FillEllipse(b, x + w * 0.00f, y + h * 0.40f, w * 0.30f, h * 0.60f);
                g.FillEllipse(b, x + w * 0.70f, y + h * 0.38f, w * 0.30f, h * 0.62f);
            }
        }

        private static void FillPoly(Graphics g, Color c, params PointF[] pts)
        {
            using (var b = new SolidBrush(c)) g.FillPolygon(b, pts);
        }

        private static void Engine(Graphics g, float cx, float cy)
        {
            using (var b = new SolidBrush(Color.FromArgb(226, 228, 248)))
                g.FillEllipse(b, cx - 42, cy - 17, 84, 34);
            using (var b = new SolidBrush(Color.FromArgb(30, 20, 104)))
                g.FillEllipse(b, cx + 24, cy - 15, 18, 30);
        }

        // Plane drawn pointing to the right (+x); the caller rotates and scales it
        private static void DrawPlane(Graphics g)
        {
            var wingFar = Color.FromArgb(118, 138, 214);
            var wingNear = Color.FromArgb(160, 178, 238);

            // far wing + far tail (shaded)
            FillPoly(g, wingFar, P(90, 22), P(-140, 285), P(-198, 285), P(-82, 22));
            FillPoly(g, wingFar, P(-205, 14), P(-292, 92), P(-324, 92), P(-266, 12));
            Engine(g, 10, 128);

            // fuselage
            using (var path = new GraphicsPath())
            {
                path.AddClosedCurve(new[]
                {
                    P(-275, 0), P(-250, -14), P(-100, -26), P(120, -28), P(255, -9),
                    P(264, 0), P(255, 9), P(120, 28), P(-100, 26), P(-250, 14)
                }, 0.35f);
                using (var b = new SolidBrush(Color.FromArgb(226, 228, 248))) g.FillPath(b, path);
            }
            // dark window shade along the fuselage
            using (var path = new GraphicsPath())
            {
                path.AddClosedCurve(new[] { P(-190, -7), P(0, -18), P(185, -8), P(0, 2) }, 0.5f);
                using (var b = new SolidBrush(Color.FromArgb(30, 20, 104))) g.FillPath(b, path);
            }

            // near wing + near tail
            FillPoly(g, wingNear, P(90, -22), P(-140, -285), P(-198, -285), P(-82, -22));
            FillPoly(g, wingNear, P(-205, -14), P(-292, -92), P(-324, -92), P(-266, -12));
            Engine(g, 10, -128);
        }

        private static void DrawTickets(Graphics g)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            using (var white = new SolidBrush(Color.FromArgb(245, 246, 255)))
            using (var line = new SolidBrush(Color.FromArgb(185, 190, 230)))
            {
                var s1 = g.Save();
                g.RotateTransform(-9f);
                using (var p = Gfx.RoundRect(new RectangleF(-96, -112, 82, 176), 6)) g.FillPath(white, p);
                g.FillRectangle(line, -86f, -96f, 50f, 6f);
                g.FillRectangle(line, -86f, -80f, 62f, 4f);
                g.FillRectangle(line, -86f, -68f, 40f, 4f);
                g.Restore(s1);

                var s2 = g.Save();
                g.RotateTransform(7f);
                using (var p = Gfx.RoundRect(new RectangleF(-34, -132, 88, 190), 6)) g.FillPath(white, p);
                g.FillRectangle(line, -22f, -114f, 56f, 6f);
                g.FillRectangle(line, -22f, -98f, 64f, 4f);
                g.FillRectangle(line, -22f, -86f, 44f, 4f);
                g.FillRectangle(line, -22f, -74f, 58f, 4f);
                g.Restore(s2);
            }

            // Passport
            using (var p = Gfx.RoundRect(new RectangleF(-52, -44, 108, 152), 8))
            using (var b = new SolidBrush(Color.FromArgb(30, 18, 98)))
            using (var pen = new Pen(Color.FromArgb(70, 255, 255, 255), 1.5f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
            using (var f = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center })
                g.DrawString("PASSPORT", f, Brushes.White, new RectangleF(-52, -30, 108, 16), sf);
            using (var pen = new Pen(Color.White, 2f))
            {
                g.DrawEllipse(pen, -26f, 0f, 56f, 56f);
                g.DrawEllipse(pen, -10f, 0f, 24f, 56f);
                g.DrawLine(pen, -26f, 28f, 30f, 28f);
                g.DrawLine(pen, 2f, 0f, 2f, 56f);
            }
            g.FillRectangle(Brushes.White, -26f, 76f, 56f, 6f);
            g.FillRectangle(Brushes.White, -26f, 88f, 56f, 6f);
        }
    }
}
