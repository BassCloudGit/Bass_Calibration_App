using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Menü çubuğu ve açılır menüler için düz, modern görünüm (Bass renkleri).
    /// Kullanım: ModernMenu.Apply(menuStrip1, ("Bağlan", ModernMenu.Glyph.Link), ...)
    /// </summary>
    public static class ModernMenu
    {
        public static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        public static readonly Color Text = Color.FromArgb(38, 50, 66);
        public static readonly Color HoverFill = Color.FromArgb(232, 239, 245);
        public static readonly Color PressedFill = Color.FromArgb(214, 226, 236);
        public static readonly Color Border = Color.FromArgb(222, 228, 234);

        /// <summary>Segoe MDL2 Assets simge kodları.</summary>
        public static class Glyph
        {
            public const char NewFile = '\uE8A5';
            public const char OpenFile = '\uE8E5';
            public const char Save = '\uE74E';
            public const char Reset = '\uE72C';
            public const char Link = '\uE71B';
            public const char Calculator = '\uE8EF';
            public const char Back = '\uE72B';
        }

        /// <summary>Menüye modern görünümü uygular ve verilen öğelere simge ekler.</summary>
        public static void Apply(MenuStrip menu, params (ToolStripMenuItem Item, char Glyph)[] icons)
        {
            menu.RenderMode = ToolStripRenderMode.Professional;
            menu.Renderer = new Renderer();
            menu.BackColor = Color.White;
            menu.Font = new Font("Segoe UI", 9.75F);
            menu.Padding = new Padding(6, 1, 0, 1);
            menu.ImageScalingSize = new Size(16, 16);

            foreach (ToolStripMenuItem top in menu.Items.OfType<ToolStripMenuItem>())
            {
                top.ForeColor = Text;
                top.Padding = new Padding(8, 1, 8, 1);
                top.Margin = new Padding(0, 0, 2, 0);

                if (top.DropDown is ToolStripDropDownMenu dd)
                {
                    dd.ShowImageMargin = true;
                    dd.BackColor = Color.White;
                    dd.Font = new Font("Segoe UI", 10F);
                    dd.Padding = new Padding(4, 6, 4, 6);
                    dd.DropShadowEnabled = true;
                }

                foreach (var sub in top.DropDownItems.OfType<ToolStripMenuItem>())
                {
                    sub.ForeColor = Text;
                    sub.Padding = new Padding(4, 6, 16, 6);
                }
            }

            foreach (var (item, glyph) in icons)
                item.Image = GlyphBitmap(glyph, 16, BassBlue);
        }

        /// <summary>Segoe MDL2 Assets simgesini renkli, şeffaf bir bitmap olarak çizer.</summary>
        public static Bitmap GlyphBitmap(char glyph, int size, Color color)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using var font = new Font("Segoe MDL2 Assets", size * 0.72f, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(color);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(glyph.ToString(), font, brush, new RectangleF(0, 0, size, size), sf);
            return bmp;
        }

        private sealed class Colors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Color.White;
            public override Color MenuStripGradientEnd => Color.White;
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
            public override Color MenuBorder => Border;
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => HoverFill;
            public override Color MenuItemSelectedGradientBegin => HoverFill;
            public override Color MenuItemSelectedGradientEnd => HoverFill;
            public override Color MenuItemPressedGradientBegin => PressedFill;
            public override Color MenuItemPressedGradientEnd => PressedFill;
            public override Color SeparatorDark => Border;
            public override Color SeparatorLight => Color.White;
        }

        private sealed class Renderer : ToolStripProfessionalRenderer
        {
            public Renderer() : base(new Colors()) { RoundedEdges = false; }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                e.Graphics.Clear(Color.White);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is ToolStripDropDown)
                {
                    using var p = new Pen(Border);
                    var r = e.AffectedBounds;
                    e.Graphics.DrawRectangle(p, r.X, r.Y, r.Width - 1, r.Height - 1);
                }
                // menü çubuğunda kenarlık yok
            }

            protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
            {
                // gri simge şeridi yerine düz beyaz
                using var b = new SolidBrush(Color.White);
                e.Graphics.FillRectangle(b, e.AffectedBounds);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var item = e.Item;
                bool active = item.Selected || item.Pressed || (item is ToolStripMenuItem mi && mi.DropDown.Visible);
                if (!active || !item.Enabled) return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(Point.Empty, item.Size);
                r = item.IsOnDropDown
                    ? Rectangle.Inflate(r, -2, -1)
                    : new Rectangle(r.X, r.Y + 1, r.Width, r.Height - 2);

                Color fill = item.Pressed && item.IsOnDropDown ? PressedFill : HoverFill;
                using var path = RoundRect(r, 5);
                using var b = new SolidBrush(fill);
                g.FillPath(b, path);
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                bool active = e.Item.Selected || e.Item.Pressed ||
                              (e.Item is ToolStripMenuItem mi && mi.DropDown.Visible);
                e.TextColor = !e.Item.Enabled ? Color.FromArgb(160, 168, 178)
                            : active ? BassBlue : Text;
                base.OnRenderItemText(e);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = Text;
                base.OnRenderArrow(e);
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                var r = e.Item.ContentRectangle;
                int y = r.Top + r.Height / 2;
                using var p = new Pen(Border);
                e.Graphics.DrawLine(p, r.Left + 8, y, r.Right - 8, y);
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
}
