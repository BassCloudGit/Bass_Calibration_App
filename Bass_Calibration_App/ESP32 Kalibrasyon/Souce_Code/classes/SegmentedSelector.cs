using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Yan yana segmentlerden oluşan seçici (ör. Pozitif | Negatif, Sensör 1 | 2 | 3).
    /// Solda küçük bir başlık ("YÖN", "SENSÖR"), seçili segment Bass mavisi.
    /// IsDone verilirse kalibrasyonu tamamlanan segmentlerde yeşil ✓ rozeti çizilir.
    /// GasPicker ile aynı görsel dili kullanır.
    /// </summary>
    public class SegmentedSelector : Control
    {
        public readonly record struct Segment(string Text, char Glyph = '\0');

        private Segment[] _segments = Array.Empty<Segment>();
        private int _selected = -1;
        private int _hover = -1;

        public static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        private static readonly Color Border = Color.FromArgb(206, 214, 224);
        private static readonly Color Muted = Color.FromArgb(124, 141, 181);
        private static readonly Color TextDark = Color.FromArgb(30, 45, 62);
        private static readonly Color DoneGreen = Color.FromArgb(46, 160, 90);

        public event EventHandler? SelectedIndexChanged;

        /// <summary>Segment i kalibre edildi mi? (çizim sırasında sorulur)</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<int, bool>? IsDone { get; set; }

        [Category("Görünüm")] public string Caption { get; set; } = "YÖN";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Segment[] Segments
        {
            get => _segments;
            set
            {
                _segments = value ?? Array.Empty<Segment>();
                if (_selected >= _segments.Length) _selected = _segments.Length - 1;
                Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => _selected;
            set
            {
                int v = Math.Clamp(value, -1, _segments.Length - 1);
                if (v == _selected) return;
                _selected = v;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public SegmentedSelector()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            Size = new Size(330, 44);
            TabStop = true;
            AccessibleRole = AccessibleRole.PageTabList;
        }

        private float K => Height / 44f;

        // ---- yerleşim ----
        private Rectangle Track => new Rectangle(0, 0, Width - 1, Height - 1);

        private int CaptionWidth()
        {
            using var f = CaptionFont();
            return TextRenderer.MeasureText(Caption, f).Width + (int)(22 * K);
        }

        private Font CaptionFont() => new Font("Segoe UI Semibold", Font.Size * 0.72f, FontStyle.Bold);

        private Rectangle SegmentRect(int i)
        {
            int inset = (int)(4 * K);
            int x0 = CaptionWidth();
            int w = (Width - x0 - inset) / Math.Max(1, _segments.Length);
            return new Rectangle(x0 + i * w, inset, (i == _segments.Length - 1 ? Width - inset - (x0 + i * w) : w) - 1, Height - 2 * inset - 1);
        }

        private int HitTest(Point p)
        {
            for (int i = 0; i < _segments.Length; i++)
                if (SegmentRect(i).Contains(p)) return i;
            return -1;
        }

        // ---- etkileşim ----
        protected override void OnMouseMove(MouseEventArgs e)
        {
            int h = HitTest(e.Location);
            if (h != _hover) { _hover = h; Invalidate(); }
            Cursor = h >= 0 && h != _selected ? Cursors.Hand : Cursors.Default;
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int h = HitTest(e.Location);
            if (h >= 0) { Focus(); SelectedIndex = h; }
        }

        protected override bool IsInputKey(Keys k) => k is Keys.Left or Keys.Right || base.IsInputKey(k);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (_segments.Length == 0) return;
            if (e.KeyCode == Keys.Right) { SelectedIndex = Math.Min(_segments.Length - 1, _selected + 1); e.Handled = true; }
            else if (e.KeyCode == Keys.Left) { SelectedIndex = Math.Max(0, _selected - 1); e.Handled = true; }
        }

        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        // ---- çizim ----
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float k = K;

            bool kbdFocus = Focused && ShowFocusCues;
            using (var path = Round(Track, (int)(10 * k)))
            {
                using (var b = new SolidBrush(Color.White)) g.FillPath(b, path);
                using (var p = new Pen(kbdFocus ? BassBlue : Border, kbdFocus ? 1.6f : 1f)) g.DrawPath(p, path);
            }

            // başlık
            using (var cf = CaptionFont())
                TextRenderer.DrawText(g, Caption, cf, new Rectangle((int)(12 * k), 0, CaptionWidth(), Height), Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            using var glyphFont = new Font("Segoe MDL2 Assets", Font.Size * 0.85f);
            for (int i = 0; i < _segments.Length; i++)
            {
                var r = SegmentRect(i);
                bool sel = i == _selected, hov = i == _hover && !sel;
                bool done = IsDone?.Invoke(i) == true;

                if (sel || hov)
                {
                    using var sp = Round(r, (int)(7 * k));
                    using var sb = new SolidBrush(sel ? BassBlue : Color.FromArgb(238, 243, 247));
                    g.FillPath(sb, sp);
                }
                else if (i > 0 && i - 1 != _selected)
                {
                    // seçili olmayan iki segment arasında ince ayraç
                    using var dp = new Pen(Color.FromArgb(226, 231, 236));
                    g.DrawLine(dp, r.X, r.Y + r.Height * 0.25f, r.X, r.Bottom - r.Height * 0.25f);
                }

                var seg = _segments[i];
                Color fg = sel ? Color.White : TextDark;
                var ts = TextRenderer.MeasureText(g, seg.Text, Font, Size.Empty, TextFormatFlags.NoPadding);
                int gw = seg.Glyph != '\0' ? (int)(Font.Size * 1.4f) + (int)(6 * k) : 0;   // pt -> px ≈ 1,33
                int dw = done ? (int)(16 * k) : 0;
                int total = gw + ts.Width + dw;
                int x = r.X + Math.Max(0, (r.Width - total) / 2);

                if (seg.Glyph != '\0')
                {
                    TextRenderer.DrawText(g, seg.Glyph.ToString(), glyphFont, new Rectangle(x, r.Y, gw, r.Height),
                        sel ? Color.White : Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    x += gw;
                }
                TextRenderer.DrawText(g, seg.Text, Font, new Rectangle(x, r.Y, ts.Width + 2, r.Height), fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                x += ts.Width;

                if (done)
                {
                    // tamamlandı rozeti: küçük yeşil daire içinde ✓
                    int d = (int)(13 * k);
                    var c = new Rectangle(x + (int)(4 * k), r.Y + (r.Height - d) / 2, d, d);
                    using (var bb = new SolidBrush(sel ? Color.White : DoneGreen)) g.FillEllipse(bb, c);
                    using var cf2 = new Font("Segoe MDL2 Assets", d * 0.48f, GraphicsUnit.Pixel);
                    TextRenderer.DrawText(g, "", cf2, c, sel ? DoneGreen : Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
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
