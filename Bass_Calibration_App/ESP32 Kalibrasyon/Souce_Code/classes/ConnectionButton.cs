using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Modern bağlantı durumu butonu (kart görünümlü).
    ///  - Bağlı değilken : Bass mavisi kart, "Bağlan" başlığı, kırmızı nokta + "Bağlı değil".
    ///  - Bağlıyken      : açık yeşil kart, yeşil kenarlık, "Bağlı" başlığı, yeşil nokta + "Ayarlar için tıklayın".
    /// Tüm ölçüler yazı tipine/boyuta göre hesaplanır; FormScaler ile birlikte büyür.
    /// </summary>
    public class ConnectionButton : Control
    {
        private bool _connected;
        private bool _hover;
        private bool _pressed;

        public int CornerRadius { get; set; } = 12;

        public Color BassBlue { get; set; } = Color.FromArgb(29, 77, 109);
        public Color BassBlueHover { get; set; } = Color.FromArgb(40, 96, 133);
        public Color OkFill { get; set; } = Color.FromArgb(232, 246, 237);
        public Color OkFillHover { get; set; } = Color.FromArgb(220, 240, 227);
        public Color OkBorder { get; set; } = Color.FromArgb(46, 160, 90);
        public Color OkText { get; set; } = Color.FromArgb(22, 101, 52);
        public Color OffDot { get; set; } = Color.FromArgb(239, 83, 80);

        public bool Connected
        {
            get => _connected;
            set { if (_connected == value) return; _connected = value; Invalidate(); }
        }

        public ConnectionButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            Size = new Size(216, 72);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // basılıyken hafif içeri göçme hissi
            int inset = _pressed ? 2 : 0;
            var rect = new Rectangle(inset, inset, Width - 1 - 2 * inset, Height - 1 - 2 * inset);
            float k = Height / 72f;                       // ölçek katsayısı
            int radius = Math.Max(4, (int)(CornerRadius * k));

            Color fill, border, title, sub;
            string titleText, subText;
            if (_connected)
            {
                fill = _hover ? OkFillHover : OkFill;
                border = OkBorder;
                title = OkText;
                sub = Color.FromArgb(70, 120, 85);
                titleText = "Bağlı";
                subText = "Ayarlar için tıklayın";
            }
            else
            {
                fill = _hover ? BassBlueHover : BassBlue;
                border = fill;
                title = Color.White;
                sub = Color.FromArgb(200, 215, 228);
                titleText = "Bağlan";
                subText = "Bağlı değil";
            }

            using (var path = RoundRect(rect, radius))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                using (var p = new Pen(border, Math.Max(1f, 1.5f * k))) g.DrawPath(p, path);
            }

            // Sol: ikon dairesi
            int pad = (int)(14 * k);
            int iconD = (int)(rect.Height * 0.62f);
            var iconRect = new Rectangle(rect.X + pad, rect.Y + (rect.Height - iconD) / 2, iconD, iconD);
            Color iconBg = _connected ? Color.FromArgb(46, 160, 90) : Color.FromArgb(45, 255, 255, 255);
            using (var b = new SolidBrush(iconBg)) g.FillEllipse(b, iconRect);
            DrawLinkIcon(g, iconRect, Color.White);

            // Sağ: başlık + durum satırı
            int textX = iconRect.Right + (int)(12 * k);
            int textW = rect.Right - textX - pad / 2;
            using var subFont = new Font("Segoe UI", Font.Size * 0.68f, FontStyle.Regular);

            int titleH = TextRenderer.MeasureText(titleText, Font).Height;
            int subH = TextRenderer.MeasureText(subText, subFont).Height;
            int gap = (int)(2 * k);
            int top = rect.Y + (rect.Height - (titleH + subH + gap)) / 2;

            TextRenderer.DrawText(g, titleText, Font, new Rectangle(textX, top, textW, titleH), title,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            int subY = top + titleH + gap;
            int dot = Math.Max(6, (int)(8 * k));
            var dotRect = new Rectangle(textX, subY + (subH - dot) / 2, dot, dot);
            using (var b = new SolidBrush(_connected ? OkBorder : OffDot)) g.FillEllipse(b, dotRect);

            TextRenderer.DrawText(g, subText, subFont,
                new Rectangle(dotRect.Right + (int)(6 * k), subY, textW - dot - (int)(6 * k), subH), sub,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }

        /// <summary>İki halkalı zincir (bağlantı) simgesini vektör olarak çizer.</summary>
        private static void DrawLinkIcon(Graphics g, Rectangle r, Color color)
        {
            float s = r.Width;
            float w = s * 0.30f, h = s * 0.18f;           // tek halkanın boyutu
            float cx = r.X + s / 2f, cy = r.Y + s / 2f;
            using var pen = new Pen(color, Math.Max(1.5f, s * 0.07f)) { LineJoin = LineJoin.Round };

            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(-45);
            using (var p1 = RoundRect(new RectangleF(-w + w * 0.18f, -h / 2f, w, h), h / 2f)) g.DrawPath(pen, p1);
            using (var p2 = RoundRect(new RectangleF(-w * 0.18f, -h / 2f, w, h), h / 2f)) g.DrawPath(pen, p2);
            g.Restore(state);
        }

        private static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = Math.Max(1f, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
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
