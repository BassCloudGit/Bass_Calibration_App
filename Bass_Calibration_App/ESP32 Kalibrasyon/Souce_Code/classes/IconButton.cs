using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Simgeli, yuvarlak köşeli düz buton. Simge (Segoe MDL2 Assets) ve yazı vektörel çizildiği için
    /// her boyutta keskin görünür; FormScaler yazı tipini büyüttükçe simge de orantılı büyür.
    /// </summary>
    public class IconButton : Control
    {
        private bool _hover, _pressed;

        public char Glyph { get; set; } = '\uE73E';
        public int CornerRadius { get; set; } = 10;
        public Color FillColor { get; set; } = Color.FromArgb(29, 77, 109);      // Bass mavisi
        public Color HoverColor { get; set; } = Color.FromArgb(48, 111, 152);
        public Color PressedColor { get; set; } = Color.FromArgb(22, 60, 86);
        public Color TextColor { get; set; } = Color.White;

        public IconButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var under = Parent?.BackColor ?? SystemColors.Control;
            if (under.A < 255) under = Color.White;   // şeffaf kart üzerinde siyah köşe oluşmasın
            g.Clear(under);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float k = Font.Size / 12f;                     // ölçek katsayısı
            int shadow = Math.Max(2, (int)(3 * k));
            var body = new Rectangle(0, 0, Width - 1, Height - 1 - shadow);
            if (_pressed) body.Offset(0, shadow / 2);
            int radius = Math.Max(3, (int)(CornerRadius * k));

            // yumuşak gölge
            if (!_pressed)
            {
                var sh = body; sh.Offset(0, shadow);
                using var sp = RoundRect(sh, radius);
                using var sb = new SolidBrush(Color.FromArgb(40, 20, 40, 60));
                g.FillPath(sb, sp);
            }

            Color fill = !Enabled ? Color.FromArgb(150, 165, 178)
                       : _pressed ? PressedColor
                       : _hover ? HoverColor : FillColor;
            using (var path = RoundRect(body, radius))
            using (var b = new SolidBrush(fill))
                g.FillPath(b, path);

            // simge + yazı, birlikte yatayda ortalı
            float iconPx = Font.Height * 1.25f;
            using var iconFont = new Font("Segoe MDL2 Assets", iconPx, GraphicsUnit.Pixel);
            bool hasText = !string.IsNullOrEmpty(Text);
            var textSize = hasText ? TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding) : Size.Empty;
            int iconW = (int)Math.Ceiling(iconPx);
            int gap = hasText ? (int)(10 * k) : 0;   // yalnız simgeli butonda boşluk yok
            int total = iconW + gap + textSize.Width;
            int x = body.X + Math.Max(hasText ? 4 : 0, (body.Width - total) / 2);
            int cy = body.Y + body.Height / 2;

            using (var ib = new SolidBrush(TextColor))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString(Glyph.ToString(), iconFont, ib, new RectangleF(x, cy - iconPx / 2f + iconPx * 0.08f, iconW, iconPx), sf);

            if (hasText)
                TextRenderer.DrawText(g, Text, Font,
                new Rectangle(x + iconW + gap, body.Y, body.Right - (x + iconW + gap), body.Height),
                TextColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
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
