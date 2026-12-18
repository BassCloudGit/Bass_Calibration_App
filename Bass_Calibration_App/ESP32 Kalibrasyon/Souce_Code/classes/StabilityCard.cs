using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;

namespace Bass_Calibration_App
{
    /// <summary>
    /// "Canlı Ölçüm" kartı: anahtar, anlık voltaj, son ~20 sn grafiği, kararlılık durumu,
    /// bekleyen nokta ve ayarlar (tolerans / süre). Yalnızca çizim ve etkileşim; ölçüm mantığı formda.
    /// </summary>
    public class StabilityCard : Control
    {
        public enum State { Off, NoConnection, Waiting, Settling, Stable }

        public static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        private static readonly Color Border = Color.FromArgb(222, 228, 234);
        private static readonly Color Muted = Color.FromArgb(124, 141, 181);
        private static readonly Color TextDark = Color.FromArgb(30, 45, 62);
        private static readonly Color Green = Color.FromArgb(46, 160, 90);
        private static readonly Color Amber = Color.FromArgb(214, 140, 30);

        /// <summary>± yarı bant genişliği (mV): kararlı = (max − min) ≤ 2 × tolerans</summary>
        public static readonly double[] ToleranceOptionsMv = { 0.5, 1, 2, 5, 10 };
        public static readonly double[] WindowOptionsSec = { 2, 3, 5, 10 };

        private bool _on;
        private int _tolIdx = 2;   // ±2 mV
        private int _winIdx = 1;   // 3 sn
        private Rectangle _toggleRect, _tolRect, _winRect;
        private int _hoverZone = -1;

        // gösterilen veriler (form günceller)
        public State Status { get; private set; } = State.Off;
        public double? Value { get; private set; }
        public double SpreadMv { get; private set; }
        public double StableFraction { get; private set; }     // 0..1: kararlılık süresinin ne kadarı doldu
        public (double t, double v)[] History { get; private set; } = Array.Empty<(double, double)>();
        public int CaptureIndex { get; private set; } = -1;
        public double CaptureSeconds { get; private set; }
        public string? LastCaptured { get; private set; }

        public event EventHandler? OnChanged;
        public event EventHandler? SettingsChanged;

        public bool On
        {
            get => _on;
            set { if (_on == value) return; _on = value; Invalidate(); OnChanged?.Invoke(this, EventArgs.Empty); }
        }

        public double ToleranceMv => ToleranceOptionsMv[_tolIdx];
        public double WindowSec => WindowOptionsSec[_winIdx];

        public StabilityCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = new Font("Segoe UI", 9F);
            Size = new Size(216, 330);
        }

        public void SetState(State st, double? value, double spreadMv, double stableFraction,
                             (double t, double v)[] history, int captureIndex, double captureSeconds)
        {
            Status = st; Value = value; SpreadMv = spreadMv; StableFraction = stableFraction;
            History = history; CaptureIndex = captureIndex; CaptureSeconds = captureSeconds;
            Invalidate();
        }

        public void SetLastCaptured(string? text) { LastCaptured = text; Invalidate(); }

        // ---------- etkileşim ----------
        private int Zone(Point p) =>
            _toggleRect.Contains(p) ? 0 : _on && _tolRect.Contains(p) ? 1 : _on && _winRect.Contains(p) ? 2 : -1;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int z = Zone(e.Location);
            if (z != _hoverZone) { _hoverZone = z; Invalidate(); }
            Cursor = z >= 0 ? Cursors.Hand : Cursors.Default;
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hoverZone = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            switch (Zone(e.Location))
            {
                case 0: On = !On; break;
                case 1: _tolIdx = (_tolIdx + 1) % ToleranceOptionsMv.Length; Invalidate(); SettingsChanged?.Invoke(this, EventArgs.Empty); break;
                case 2: _winIdx = (_winIdx + 1) % WindowOptionsSec.Length; Invalidate(); SettingsChanged?.Invoke(this, EventArgs.Empty); break;
            }
        }

        // ---------- çizim ----------
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float k = Width / 216f;
            int P(float v) => (int)Math.Round(v * k);

            var card = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Round(card, P(12)))
            {
                using (var b = new SolidBrush(Color.White)) g.FillPath(b, path);
                using (var p = new Pen(Border)) g.DrawPath(p, path);
            }

            int pad = P(14);
            int x = pad, w = Width - 2 * pad, y = P(14);

            using var capFont = new Font("Segoe UI Semibold", 8F * k, FontStyle.Bold);
            using var smallFont = new Font("Segoe UI", 8.5F * k);
            using var smallBold = new Font("Segoe UI Semibold", 8.5F * k, FontStyle.Bold);

            // başlık + anahtar
            TextRenderer.DrawText(g, "CANLI ÖLÇÜM", capFont, new Rectangle(x, y, w, P(22)), Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            _toggleRect = new Rectangle(Width - pad - P(40), y, P(40), P(22));
            DrawToggle(g, _toggleRect, _on, _hoverZone == 0);
            y += P(30);

            if (!_on)
            {
                string t = "Kapalı — hız girip Enter'a basınca tek okuma alınır (klasik yöntem).\n\n" +
                           "Açarsanız voltaj sürekli izlenir; Enter'dan sonra değer oturunca otomatik kaydedilir.";
                TextRenderer.DrawText(g, t, smallFont, new Rectangle(x, y, w, Height - y - pad), Color.FromArgb(110, 125, 140),
                    TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                return;
            }

            // anlık değer
            using (var big = new Font("Segoe UI Semibold", 20F * k, FontStyle.Bold))
            using (var unit = new Font("Segoe UI", 11F * k))
            {
                string val = Value.HasValue ? Value.Value.ToString("0.0000", CultureInfo.InvariantCulture) : "—";
                var vs = TextRenderer.MeasureText(g, val, big, Size.Empty, TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, val, big, new Point(x, y), Value.HasValue ? TextDark : Muted, TextFormatFlags.NoPadding);
                if (Value.HasValue)
                    TextRenderer.DrawText(g, "V", unit, new Point(x + vs.Width + P(4), y + vs.Height - TextRenderer.MeasureText("V", unit).Height - P(3)),
                        Muted, TextFormatFlags.NoPadding);
                y += vs.Height + P(6);
            }

            // durum
            (Color c, string text) = Status switch
            {
                State.NoConnection => (Color.FromArgb(150, 160, 172), "Bağlı değil"),
                State.Waiting => (Muted, "Ölçülüyor…"),
                State.Settling => (Amber, $"Oturuyor   ±{SpreadMv / 2:0.0} mV"),
                State.Stable => (Green, $"Kararlı   ±{SpreadMv / 2:0.0} mV"),
                _ => (Muted, ""),
            };
            var pill = new Rectangle(x, y, w, P(24));
            using (var pp = Round(pill, P(12)))
            using (var pb = new SolidBrush(Color.FromArgb(28, c)))
                g.FillPath(pb, pp);
            int dot = P(8);
            using (var db = new SolidBrush(c)) g.FillEllipse(db, pill.X + P(10), pill.Y + (pill.Height - dot) / 2, dot, dot);
            TextRenderer.DrawText(g, text, smallBold, new Rectangle(pill.X + P(24), pill.Y, pill.Width - P(28), pill.Height), c,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            y += pill.Height + P(10);

            // grafik
            var chart = new Rectangle(x, y, w, P(64));
            DrawSparkline(g, chart, k);
            y += chart.Height + P(10);

            // bekleyen nokta / son alınan
            if (CaptureIndex >= 0)
            {
                TextRenderer.DrawText(g, $"Nokta {CaptureIndex + 1} bekleniyor… {CaptureSeconds:0} sn", smallBold,
                    new Rectangle(x, y, w, P(18)), BassBlue, TextFormatFlags.Left | TextFormatFlags.NoPadding);
                y += P(20);
                var bar = new Rectangle(x, y, w, P(6));
                using (var bp = Round(bar, P(3))) using (var bb = new SolidBrush(Color.FromArgb(232, 237, 242))) g.FillPath(bb, bp);
                if (StableFraction > 0)
                {
                    var fill = new Rectangle(bar.X, bar.Y, Math.Max(bar.Height, (int)(bar.Width * Math.Min(1, StableFraction))), bar.Height);
                    using var fp = Round(fill, P(3)); using var fb = new SolidBrush(Status == State.Stable ? Green : Amber); g.FillPath(fb, fp);
                }
                y += P(12);
            }
            else
            {
                string t = LastCaptured ?? "Hız değerini girip Enter'a basın.";
                TextRenderer.DrawText(g, t, smallFont, new Rectangle(x, y, w, P(32)), Color.FromArgb(110, 125, 140),
                    TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                y += P(32);
            }

            // ayarlar
            int chipW = (w - P(8)) / 2, chipH = P(26);
            int cy = Height - pad - chipH - P(18);
            _tolRect = new Rectangle(x, cy, chipW, chipH);
            _winRect = new Rectangle(x + chipW + P(8), cy, chipW, chipH);
            DrawChip(g, _tolRect, "Tolerans", $"±{ToleranceMv:0.#} mV", _hoverZone == 1, k);
            DrawChip(g, _winRect, "Süre", $"{WindowSec:0} sn", _hoverZone == 2, k);
            using var hint = new Font("Segoe UI", 7.5F * k);
            TextRenderer.DrawText(g, "Enter ×2: hemen al  ·  Esc: iptal", hint,
                new Rectangle(x, Height - pad - P(14), w, P(14)), Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
        }

        private void DrawSparkline(Graphics g, Rectangle r, float k)
        {
            using (var bg = new SolidBrush(Color.FromArgb(246, 248, 250)))
            using (var bp = Round(r, (int)(6 * k)))
                g.FillPath(bg, bp);

            var h = History;
            if (h.Length < 2) return;
            double t1 = h[^1].t, t0 = t1 - 20;
            double vmin = h.Min(p => p.v), vmax = h.Max(p => p.v);
            double mid = (vmin + vmax) / 2;
            double half = Math.Max((vmax - vmin) / 2, ToleranceMv / 1000.0 * 1.5);   // tolerans bandı görünür kalsın
            double lo = mid - half * 1.15, hi = mid + half * 1.15;
            var inner = Rectangle.Inflate(r, -(int)(6 * k), -(int)(6 * k));
            float X(double t) => inner.X + (float)((t - t0) / 20.0 * inner.Width);
            float Y(double v) => inner.Bottom - (float)((v - lo) / (hi - lo) * inner.Height);

            // son pencere ortalaması etrafında tolerans bandı
            var recent = h.Where(p => p.t >= t1 - WindowSec).ToArray();
            if (recent.Length > 0)
            {
                double m = recent.Average(p => p.v), tol = ToleranceMv / 1000.0;
                var band = RectangleF.FromLTRB(X(t1 - WindowSec), Y(m + tol), inner.Right, Y(m - tol));
                using var bb = new SolidBrush(Color.FromArgb(Status == State.Stable ? 45 : 30, Status == State.Stable ? Green : Amber));
                g.FillRectangle(bb, band);
            }

            var pts = h.Where(p => p.t >= t0).Select(p => new PointF(X(p.t), Y(p.v))).ToArray();
            if (pts.Length >= 2)
            {
                using var pen = new Pen(BassBlue, 1.6f * k) { LineJoin = LineJoin.Round };
                g.DrawLines(pen, pts);
                using var dot = new SolidBrush(BassBlue);
                g.FillEllipse(dot, pts[^1].X - 2.5f * k, pts[^1].Y - 2.5f * k, 5 * k, 5 * k);
            }
        }

        private static void DrawToggle(Graphics g, Rectangle r, bool on, bool hover)
        {
            using (var p = Round(r, r.Height / 2))
            using (var b = new SolidBrush(on ? (hover ? Color.FromArgb(48, 111, 152) : BassBlue) : (hover ? Color.FromArgb(196, 206, 216) : Color.FromArgb(210, 218, 226))))
                g.FillPath(b, p);
            int d = r.Height - 6;
            var knob = new Rectangle(on ? r.Right - d - 3 : r.X + 3, r.Y + 3, d, d);
            using var kb = new SolidBrush(Color.White);
            g.FillEllipse(kb, knob);
        }

        private static void DrawChip(Graphics g, Rectangle r, string label, string value, bool hover, float k)
        {
            using (var p = Round(r, (int)(7 * k)))
            {
                using (var b = new SolidBrush(hover ? Color.FromArgb(232, 239, 245) : Color.FromArgb(243, 246, 250))) g.FillPath(b, p);
                using (var pen = new Pen(hover ? Color.FromArgb(150, 170, 190) : Border)) g.DrawPath(pen, p);
            }
            using var lf = new Font("Segoe UI", 7.5F * k);
            using var vf = new Font("Segoe UI Semibold", 8.5F * k, FontStyle.Bold);
            var ls = TextRenderer.MeasureText(g, label + " ", lf, Size.Empty, TextFormatFlags.NoPadding);
            var vs = TextRenderer.MeasureText(g, value, vf, Size.Empty, TextFormatFlags.NoPadding);
            int x = r.X + Math.Max(2, (r.Width - ls.Width - vs.Width) / 2);
            TextRenderer.DrawText(g, label + " ", lf, new Rectangle(x, r.Y, ls.Width, r.Height), Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, value, vf, new Rectangle(x + ls.Width, r.Y, vs.Width + 2, r.Height), BassBlue, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
