using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Giriş sayfası cihaz kartı: ürün görseli, başlık, alt başlık ve altta eylem çubuğu.
    /// Kartın tamamı bir butondur (fare, Enter/Boşluk tuşu, erişilebilirlik Button'dan gelir).
    /// Available=false ise kart soluk görünür, "Yakında" rozeti çıkar ve tıklanamaz.
    /// Ölçüler yazı tipine göre hesaplanır; FormScaler ile birlikte büyür.
    /// </summary>
    public class DeviceCard : Button
    {
        private bool _hover, _pressed;
        private bool _available = true;

        [Category("Görünüm")] public Image? Picture { get; set; }
        [Category("Görünüm")] public string Subtitle { get; set; } = "";
        [Category("Görünüm")] public string ActionText { get; set; } = "Kalibrasyona Başla";
        [Category("Görünüm")] public string UnavailableText { get; set; } = "Yakında";
        [Category("Görünüm")] public int CornerRadius { get; set; } = 14;

        [Category("Davranış")]
        public bool Available
        {
            get => _available;
            set { _available = value; Cursor = value ? Cursors.Hand : Cursors.Default; TabStop = value; Invalidate(); }
        }

        public static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        public static readonly Color BassBlueHover = Color.FromArgb(48, 111, 152);

        public DeviceCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            TabStop = true;
            Size = new Size(300, 480);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (_available) { _pressed = true; Focus(); Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnClick(EventArgs e)
        {
            if (!_available) return;   // pasif kartta tıklama olayı tetiklenmez
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            float k = Width / 300f;                         // tasarım genişliğine göre ölçek
            int shadow = Math.Max(3, (int)(6 * k));
            bool active = _available && (_hover || Focused);
            int lift = active && !_pressed ? Math.Max(1, (int)(3 * k)) : 0;

            var card = new Rectangle(shadow, shadow - lift, Width - 2 * shadow - 1, Height - 2 * shadow - 1);
            int radius = Math.Max(4, (int)(CornerRadius * k));

            // gölge (üzerine gelince biraz daha belirgin)
            for (int i = 3; i >= 1; i--)
            {
                var sr = card; sr.Inflate(i, i); sr.Offset(0, i + lift);
                using var sp = RoundRect(sr, radius + i);
                using var sb = new SolidBrush(Color.FromArgb(active ? 14 : 8, 20, 40, 60));
                g.FillPath(sb, sp);
            }

            using (var path = RoundRect(card, radius))
            {
                using (var b = new SolidBrush(Color.White)) g.FillPath(b, path);
                Color border = active ? BassBlue : Color.FromArgb(222, 228, 234);
                using (var p = new Pen(border, active ? Math.Max(1.5f, 2f * k) : 1f)) g.DrawPath(p, path);
            }

            int pad = (int)(18 * k);

            // ürün görseli
            var imgArea = new Rectangle(card.X + pad, card.Y + pad, card.Width - 2 * pad, (int)(card.Height * 0.62f));
            if (Picture != null)
            {
                var fit = Fit(Picture.Size, imgArea);
                if (_available)
                    g.DrawImage(Picture, fit);
                else
                    using (var ia = new System.Drawing.Imaging.ImageAttributes())
                    {
                        var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.45f }; // soluk
                        ia.SetColorMatrix(cm);
                        g.DrawImage(Picture, fit, 0, 0, Picture.Width, Picture.Height, GraphicsUnit.Pixel, ia);
                    }
            }

            // başlık + alt başlık
            int y = imgArea.Bottom + (int)(10 * k);
            var titleColor = _available ? Color.FromArgb(30, 45, 62) : Color.FromArgb(140, 150, 162);
            int titleH = TextRenderer.MeasureText(Text, Font).Height;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(card.X + pad, y, card.Width - 2 * pad, titleH),
                titleColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            y += titleH + (int)(4 * k);

            using (var subFont = new Font("Segoe UI", Font.Size * 0.68f))
            {
                int subH = TextRenderer.MeasureText(Subtitle, subFont).Height;
                TextRenderer.DrawText(g, Subtitle, subFont, new Rectangle(card.X + pad, y, card.Width - 2 * pad, subH),
                    Color.FromArgb(110, 125, 140), TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            // eylem çubuğu
            int barH = (int)(44 * k);
            var bar = new Rectangle(card.X + pad, card.Bottom - pad - barH, card.Width - 2 * pad, barH);
            Color barFill = !_available ? Color.FromArgb(236, 239, 242)
                          : _pressed ? Color.FromArgb(22, 60, 86)
                          : active ? BassBlueHover : BassBlue;
            using (var bp = RoundRect(bar, Math.Max(3, (int)(10 * k))))
            using (var bb = new SolidBrush(barFill))
                g.FillPath(bb, bp);

            using var actionFont = new Font("Segoe UI Semibold", Font.Size * 0.78f, FontStyle.Bold);
            string action = _available ? ActionText + "   →" : UnavailableText;
            TextRenderer.DrawText(g, action, actionFont, bar,
                _available ? Color.White : Color.FromArgb(130, 140, 152),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            // "Yakında" rozeti (sağ üst)
            if (!_available)
            {
                using var badgeFont = new Font("Segoe UI Semibold", Font.Size * 0.6f, FontStyle.Bold);
                var ts = TextRenderer.MeasureText(UnavailableText, badgeFont);
                var badge = new Rectangle(card.Right - pad - ts.Width - (int)(16 * k), card.Y + pad,
                                          ts.Width + (int)(16 * k), ts.Height + (int)(6 * k));
                using (var bp = RoundRect(badge, badge.Height / 2))
                using (var bb = new SolidBrush(Color.FromArgb(255, 243, 224)))
                    g.FillPath(bb, bp);
                TextRenderer.DrawText(g, UnavailableText, badgeFont, badge, Color.FromArgb(180, 100, 20),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private static Rectangle Fit(Size img, Rectangle area)
        {
            float s = Math.Min((float)area.Width / img.Width, (float)area.Height / img.Height);
            int w = (int)(img.Width * s), h = (int)(img.Height * s);
            return new Rectangle(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h);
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
