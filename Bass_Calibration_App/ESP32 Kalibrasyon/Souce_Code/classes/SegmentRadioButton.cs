using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Segment (sekme) görünümlü radyo butonu. Yan yana dizilen butonlar
    /// tek parça, köşeleri yuvarlatılmış modern bir seçici gibi görünür.
    /// Davranış standart RadioButton ile aynıdır (Checked / CheckedChanged).
    /// </summary>
    public class SegmentRadioButton : RadioButton
    {
        public enum SegmentPosition { Single, Left, Middle, Right, Top, Bottom }

        private bool _hover;

        [Category("Görünüm")] public SegmentPosition Position { get; set; } = SegmentPosition.Single;
        [Category("Görünüm")] public int CornerRadius { get; set; } = 8;
        [Category("Görünüm")] public Color AccentColor { get; set; } = Color.FromArgb(29, 77, 109);   // Bass mavisi
        [Category("Görünüm")] public Color NormalBackColor { get; set; } = Color.FromArgb(243, 246, 250);
        [Category("Görünüm")] public Color HoverBackColor { get; set; } = Color.FromArgb(229, 235, 240);
        [Category("Görünüm")] public Color BorderColor { get; set; } = Color.FromArgb(213, 220, 230);
        [Category("Görünüm")] public Color NormalTextColor { get; set; } = Color.FromArgb(68, 88, 112);
        [Category("Görünüm")] public Color SelectedTextColor { get; set; } = Color.White;

        public SegmentRadioButton()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            Size = new Size(100, 30);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = BuildPath(rect, CornerRadius, Position);

            Color fill = Checked ? AccentColor : (_hover ? HoverBackColor : NormalBackColor);
            Color text = Checked ? SelectedTextColor : NormalTextColor;
            Color border = Checked ? AccentColor : BorderColor;
            if (!Enabled)
            {
                fill = ControlPaint.Light(fill);
                text = Color.FromArgb(160, 170, 180);
            }

            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            using (var p = new Pen(border, 1f)) g.DrawPath(p, path);

            TextRenderer.DrawText(g, Text, Font, rect, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                var f = Rectangle.Inflate(rect, -3, -3);
                ControlPaint.DrawFocusRectangle(g, f, text, fill);
            }
        }

        private static GraphicsPath BuildPath(Rectangle r, int radius, SegmentPosition pos)
        {
            // Yatay dizilim: Left/Middle/Right — Dikey dizilim: Top/Middle/Bottom
            bool tl = pos is SegmentPosition.Single or SegmentPosition.Left or SegmentPosition.Top;
            bool tr = pos is SegmentPosition.Single or SegmentPosition.Right or SegmentPosition.Top;
            bool br = pos is SegmentPosition.Single or SegmentPosition.Right or SegmentPosition.Bottom;
            bool bl = pos is SegmentPosition.Single or SegmentPosition.Left or SegmentPosition.Bottom;
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));

            var path = new GraphicsPath();
            // sol üst
            if (tl) path.AddArc(r.X, r.Y, d, d, 180, 90);
            else path.AddLine(r.X, r.Y, r.X, r.Y);
            // sağ üst
            if (tr) path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            else path.AddLine(r.Right, r.Y, r.Right, r.Y);
            // sağ alt
            if (br) path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            else path.AddLine(r.Right, r.Bottom, r.Right, r.Bottom);
            // sol alt
            if (bl) path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            else path.AddLine(r.X, r.Bottom, r.X, r.Bottom);
            path.CloseFigure();
            return path;
        }
    }
}
