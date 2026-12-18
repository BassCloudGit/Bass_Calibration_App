using System.Drawing.Drawing2D;

namespace Bass_Calibration_App
{
    /// <summary>
    /// İçindeki çocukların yerleşimini kendisi yapan kontroller (FormScaler bunların içine girmez).
    /// </summary>
    public interface ISelfLayout { }

    /// <summary>
    /// Standart bir TextBox'ı yuvarlak köşeli, modern bir giriş kutusuna dönüştürür.
    /// TextBox nesnesi aynen korunur (Text, KeyDown vb. çalışmaya devam eder);
    /// sadece kenarlığı kaldırılıp bu çerçevenin içine ortalanır.
    /// </summary>
    public class RoundedInputHost : Panel, ISelfLayout
    {
        public TextBox Inner { get; }

        public int CornerRadius { get; set; } = 8;
        public Color FillColor { get; set; } = Color.White;
        public Color ReadOnlyFillColor { get; set; } = Color.FromArgb(234, 239, 244);
        public Color BorderColor { get; set; } = Color.FromArgb(206, 214, 224);
        public Color FocusBorderColor { get; set; } = Color.FromArgb(29, 77, 109); // Bass mavisi
        public Color HoverBorderColor { get; set; } = Color.FromArgb(150, 170, 190);

        private bool _hover;

        private RoundedInputHost(TextBox inner)
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            Inner = inner;
            Inner.BorderStyle = BorderStyle.None;
            Inner.TextAlign = HorizontalAlignment.Center;
            Inner.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Inner.Dock = DockStyle.None;
            Controls.Add(Inner);

            Inner.GotFocus += (s, e) => Invalidate();
            Inner.LostFocus += (s, e) => Invalidate();
            Inner.ReadOnlyChanged += (s, e) => { ApplyColors(); Invalidate(); };
            Inner.MouseEnter += (s, e) => SetHover(true);
            Inner.MouseLeave += (s, e) => SetHover(ClientRectangle.Contains(PointToClient(Cursor.Position)));

            Cursor = Cursors.IBeam;
            ApplyColors();
        }

        /// <summary>
        /// TextBox'ı bulunduğu yerde bir RoundedInputHost ile sarar; konum, sıra ve sekme sırası korunur.
        /// </summary>
        public static RoundedInputHost Wrap(TextBox tb, Font font)
        {
            var parent = tb.Parent ?? throw new InvalidOperationException("TextBox bir kaba eklenmemiş.");
            int index = parent.Controls.GetChildIndex(tb);
            var bounds = tb.Bounds;      // tb taşınmadan önceki konum
            int tabIndex = tb.TabIndex;

            var host = new RoundedInputHost(tb)
            {
                Bounds = bounds,
                TabIndex = tabIndex,
                TabStop = false,
                Font = font,
                Name = tb.Name + "_host",
            };
            // tb, host'un içine taşındı (Controls.Add ebeveyni değiştirir)
            parent.Controls.Add(host);
            parent.Controls.SetChildIndex(host, index);
            host.SyncInner();
            return host;
        }

        private void SetHover(bool h)
        {
            if (_hover == h) return;
            _hover = h;
            Invalidate();
        }

        private void ApplyColors()
        {
            Inner.BackColor = Inner.ReadOnly ? ReadOnlyFillColor : FillColor;
            Inner.ForeColor = Inner.ReadOnly ? Color.FromArgb(70, 85, 105) : Color.FromArgb(30, 40, 55);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            SyncInner();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            SyncInner();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); SetHover(true); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); SetHover(false); }
        protected override void OnClick(EventArgs e) { base.OnClick(e); Inner.Focus(); }

        /// <summary>İç TextBox'ın yazı tipini ve konumunu çerçeveye göre ayarlar (dikeyde ortalı).</summary>
        private void SyncInner()
        {
            if (Inner == null) return;
            if (!Equals(Inner.Font, Font)) Inner.Font = Font;

            int padX = Math.Max(4, CornerRadius / 2 + 2);
            int w = Math.Max(10, Width - 2 * padX);
            int h = Inner.PreferredHeight;
            Inner.SetBounds(padX, Math.Max(1, (Height - h) / 2), w, h);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool focused = Inner.Focused;
            float bw = focused ? 2f : 1f;
            var r = new RectangleF(bw / 2f, bw / 2f, Width - bw - 1, Height - bw - 1);

            using var path = RoundRect(r, CornerRadius);
            using (var b = new SolidBrush(Inner.ReadOnly ? ReadOnlyFillColor : FillColor))
                g.FillPath(b, path);

            Color border = focused ? FocusBorderColor : (_hover && !Inner.ReadOnly ? HoverBorderColor : BorderColor);
            using (var p = new Pen(border, bw))
                g.DrawPath(p, path);
        }

        private static GraphicsPath RoundRect(RectangleF r, int radius)
        {
            float d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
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

namespace Bass_Calibration_App
{
    /// <summary>
    /// Renk örnekli açıklama satırı: [beyaz kutu] Hız (m/s)   [gri kutu] Voltaj (V).
    /// Boyutlar yazı tipine göre hesaplanır; FormScaler yazı tipini büyüttükçe birlikte büyür.
    /// </summary>
    public class SwatchLegend : Control
    {
        public (string Text, Color Fill)[] Items { get; set; } = Array.Empty<(string, Color)>();
        public Color SwatchBorder { get; set; } = Color.FromArgb(206, 214, 224);

        public SwatchLegend()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        private int Swatch => Math.Max(8, (int)(Font.Height * 0.8f));
        private int SwatchW => (int)(Swatch * 1.7f);   // giriş kutusu gibi yatay, yuvarlak
        private int Gap => Math.Max(4, Font.Height / 3);
        private int ItemGap => Font.Height * 2;

        public Size MeasureContent()
        {
            int w = 0;
            for (int i = 0; i < Items.Length; i++)
            {
                if (i > 0) w += ItemGap;
                w += SwatchW + Gap + TextRenderer.MeasureText(Items[i].Text, Font).Width;
            }
            return new Size(w, Math.Max(Font.Height, Swatch) + 4);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? BackColor);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int x = Math.Max(0, (Width - MeasureContent().Width) / 2);
            int sw = Swatch;
            for (int i = 0; i < Items.Length; i++)
            {
                if (i > 0) x += ItemGap;
                var box = new Rectangle(x, (Height - sw) / 2, SwatchW, sw);
                using (var path = Pill(box, sw / 3))
                {
                    using (var b = new SolidBrush(Items[i].Fill)) g.FillPath(b, path);
                    using (var p = new Pen(SwatchBorder)) g.DrawPath(p, path);
                }
                x += SwatchW + Gap;

                var size = TextRenderer.MeasureText(Items[i].Text, Font);
                TextRenderer.DrawText(g, Items[i].Text, Font,
                    new Rectangle(x, 0, size.Width, Height), ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
                x += size.Width;
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath Pill(Rectangle r, int radius)
        {
            int d = Math.Max(2, radius * 2);
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
