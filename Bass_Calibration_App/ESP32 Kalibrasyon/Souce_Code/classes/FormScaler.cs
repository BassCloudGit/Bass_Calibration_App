namespace Bass_Calibration_App
{
    /// <summary>
    /// Formdaki tüm kontrolleri (buton, metin kutusu, etiket, resim, yazı tipi) pencere
    /// boyutuyla orantılı olarak ölçekler.
    ///
    /// - Ölçek = min(genişlik oranı, yükseklik oranı): oranlar bozulmaz, yazılar sünmez.
    /// - Dock'lu paneller (üst çubuk, sol panel, değer paneli) aynı oranda büyür;
    ///   Dock=Fill olan alan (grafik) kalan yeri doldurur.
    /// - Sağa bağlı (Anchor=Right) kontroller sağ kenarda, alta bağlı olanlar altta kalır.
    /// - "Ortalanacak" olarak verilen panellerin içeriği yatayda ortalanır.
    /// - Sonradan eklenen kontroller (örn. grafik) ölçeklenmez; kendi Dock ayarlarıyla yerleşir.
    /// </summary>
    public sealed class FormScaler
    {
        private sealed class Info
        {
            public Rectangle Bounds;
            public Size ParentSize;
            public AnchorStyles Anchor;
            public Font Font = null!;
            public int ItemHeight;
            public float MaxScale = float.MaxValue;
        }

        private readonly Form _form;
        private readonly Size _design;
        private readonly Dictionary<Control, Info> _map = new();
        private readonly HashSet<Control> _centered;
        private Size _lastClient;

        public float Scale { get; private set; } = 1f;

        public FormScaler(Form form, params Control[] centeredContainers)
        {
            _form = form;
            _design = form.ClientSize;
            _centered = new HashSet<Control>(centeredContainers);

            Capture(form);

            // Resimli butonlar/logo büyüyüp küçülebilsin
            foreach (var pb in _map.Keys.OfType<PictureBox>())
                if (pb.SizeMode != PictureBoxSizeMode.StretchImage)
                    pb.SizeMode = PictureBoxSizeMode.Zoom;

            _lastClient = _design;
            form.Resize += (s, e) => Apply();
        }

        private void Capture(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is ToolStrip) continue; // menü çubuğu kendi yüksekliğini ayarlar

                var info = new Info
                {
                    Bounds = c.Bounds,
                    ParentSize = parent.ClientSize,
                    Anchor = c.Anchor,
                    Font = c.Font,
                    ItemHeight = c is Guna.UI2.WinForms.Guna2ComboBox g ? g.ItemHeight : 0,
                };
                _map[c] = info;

                // Konumu biz hesaplayacağız; WinForms'un anchor mantığı karışmasın
                if (c.Dock == DockStyle.None)
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                if (c is not ISelfLayout) // kendi içini kendisi yerleştiren kontrollere girme
                    Capture(c);
            }
        }

        /// <summary>
        /// Bir kontrolün en fazla ne kadar büyüyebileceğini sınırlar (örn. logo).
        /// Kontrol, ayrılan alanın içinde sol kenarda ve dikeyde ortalı kalır.
        /// </summary>
        public FormScaler Limit(Control c, float maxScale)
        {
            if (_map.TryGetValue(c, out var info)) info.MaxScale = maxScale;
            _lastClient = Size.Empty; // bir sonraki Apply yeniden hesaplasın
            return this;
        }

        public void Apply()
        {
            if (_form.WindowState == FormWindowState.Minimized) return;
            var cs = _form.ClientSize;
            if (cs.Width <= 0 || cs.Height <= 0 || cs == _lastClient) return;
            _lastClient = cs;

            float s = Math.Min((float)cs.Width / _design.Width, (float)cs.Height / _design.Height);
            Scale = Math.Max(0.5f, s);

            ApplyTo(_form);
        }

        private void ApplyTo(Control parent)
        {
            var children = parent.Controls.Cast<Control>().Where(_map.ContainsKey).ToList();
            if (children.Count == 0) return;

            float s = Scale;

            // 1) Dock'lu çocuklar ve yazı tipleri; ardından dock yerleşimini uygula
            parent.SuspendLayout();
            foreach (var c in children)
            {
                var info = _map[c];
                ScaleFont(c, info, s);

                if (c is Guna.UI2.WinForms.Guna2ComboBox gc && info.ItemHeight > 0)
                    gc.ItemHeight = Math.Max(10, (int)Math.Round(info.ItemHeight * s));

                switch (c.Dock)
                {
                    case DockStyle.Top:
                    case DockStyle.Bottom:
                        c.Height = R(info.Bounds.Height * s);
                        break;
                    case DockStyle.Left:
                    case DockStyle.Right:
                        c.Width = R(info.Bounds.Width * s);
                        break;
                }
            }
            parent.ResumeLayout(true);

            // 2) Serbest (Dock=None) çocukların konum/boyutları – ebeveyn boyutu artık kesin
            var p = parent.ClientSize;
            parent.SuspendLayout();
            foreach (var c in children)
            {
                if (c.Dock != DockStyle.None) continue;
                var info = _map[c];

                int w = R(info.Bounds.Width * s);
                int h = R(info.Bounds.Height * s);

                bool right = info.Anchor.HasFlag(AnchorStyles.Right) && !info.Anchor.HasFlag(AnchorStyles.Left);
                bool bottom = info.Anchor.HasFlag(AnchorStyles.Bottom) && !info.Anchor.HasFlag(AnchorStyles.Top);

                int x;
                if (_centered.Contains(parent))
                    x = R(info.Bounds.X * s + Math.Max(0f, (p.Width - info.ParentSize.Width * s) / 2f));
                else if (right)
                    x = R(p.Width - (info.ParentSize.Width - info.Bounds.Right) * s - w);
                else
                    x = R(info.Bounds.X * s);

                int y = bottom
                    ? R(p.Height - (info.ParentSize.Height - info.Bounds.Bottom) * s - h)
                    : R(info.Bounds.Y * s);

                if (info.MaxScale < s)
                {
                    int cw = R(info.Bounds.Width * info.MaxScale);
                    int ch = R(info.Bounds.Height * info.MaxScale);
                    if (right) x += w - cw;
                    y += (h - ch) / 2;
                    w = cw; h = ch;
                }

                c.SetBounds(x, y, w, h);
            }
            parent.ResumeLayout(true);

            // 3) Alt kontrollere in
            foreach (var c in children)
                ApplyTo(c);
        }

        private static void ScaleFont(Control c, Info info, float s)
        {
            float size = Math.Max(4f, info.Font.Size * s);
            if (Math.Abs(c.Font.Size - size) < 0.05f) return;
            c.Font = new Font(info.Font.FontFamily, size, info.Font.Style, info.Font.Unit);
        }

        private static int R(float v) => (int)Math.Round(v);
    }
}
