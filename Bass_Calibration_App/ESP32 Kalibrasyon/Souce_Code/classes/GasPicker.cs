using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Modern gaz seçici: "GAZ" başlıklı kart görünümlü buton + aranabilir açılır panel.
    /// Panelde "Sık Kullanılanlar" ve alfabetik "Tüm Gazlar" bölümleri, Türkçe adlar ve formüller vardır.
    /// Veriyi değiştirmez: SelectedItem, Items listesindeki asıl nesnedir (ör. ftmfCalibrasyon.Gas).
    /// </summary>
    public class GasPicker : Control
    {
        // ---- Görünen adlar (kayıtlardaki İngilizce ad -> Türkçe ad, formül) ----
        private static readonly Dictionary<string, (string Tr, string Formula)> Names = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Air"] = ("Hava", ""),
            ["Oxygen"] = ("Oksijen", "O₂"),
            ["Natural Gas"] = ("Doğalgaz", ""),
            ["Nitrogen"] = ("Azot", "N₂"),
            ["Argon"] = ("Argon", "Ar"),
            ["CarbonDioxide"] = ("Karbondioksit", "CO₂"),
            ["Methane"] = ("Metan", "CH₄"),
            ["BioGas"] = ("Biyogaz", ""),
            ["N2 70% / CO2 30%"] = ("Azot %70 / CO₂ %30", "N₂/CO₂"),
            ["Xenon"] = ("Ksenon", "Xe"),
            ["BoronTribromide"] = ("Bor tribromür", "BBr₃"),
            ["BoronTrichloride"] = ("Bor triklorür", "BCl₃"),
            ["BoronTrifluoride"] = ("Bor triflorür", "BF₃"),
            ["Borane"] = ("Boran", "BH₃"),
            ["CarbonTetrachloride"] = ("Karbon tetraklorür", "CCl₄"),
            ["CarbonTetrafluoride"] = ("Karbon tetraflorür", "CF₄"),
            ["Ethylene"] = ("Etilen", "C₂H₄"),
            ["Ethane"] = ("Etan", "C₂H₆"),
            ["Allylene"] = ("Propin (allilen)", "C₃H₄"),
            ["Propylene"] = ("Propilen", "C₃H₆"),
            ["Propane"] = ("Propan", "C₃H₈"),
            ["Butyne"] = ("Bütin", "C₄H₆"),
            ["Butene"] = ("Büten", "C₄H₈"),
            ["Butane"] = ("Bütan", "C₄H₁₀"),
            ["Pentane"] = ("Pentan", "C₅H₁₂"),
            ["Carbinol"] = ("Metanol (karbinol)", "CH₃OH"),
            ["Ethanol"] = ("Etanol", "C₂H₅OH"),
            ["Trichloroethane"] = ("Trikloroetan", "C₂H₃Cl₃"),
            ["CarbonMonoxide"] = ("Karbon monoksit", "CO"),
            ["Cyanide"] = ("Siyanür", ""),
            ["Chlorine"] = ("Klor", "Cl₂"),
            ["Deuterium"] = ("Döteryum", "D₂"),
            ["Fluoride"] = ("Flor", "F₂"),
            ["GermaniumTetrachloride"] = ("Germanyum tetraklorür", "GeCl₄"),
            ["Germane"] = ("German", "GeH₄"),
            ["Hydrogen"] = ("Hidrojen", "H₂"),
            ["HydrogenBromide"] = ("Hidrojen bromür", "HBr"),
            ["HydrogenChloride"] = ("Hidrojen klorür", "HCl"),
            ["HydrogenFluoride"] = ("Hidrojen florür", "HF"),
            ["HydrogenIodide"] = ("Hidrojen iyodür", "HI"),
            ["HydrogenSulfide"] = ("Hidrojen sülfür", "H₂S"),
            ["Helium"] = ("Helyum", "He"),
            ["Krypton"] = ("Kripton", "Kr"),
            ["Neon"] = ("Neon", "Ne"),
            ["Ammonia"] = ("Amonyak", "NH₃"),
            ["NitricOxide"] = ("Azot monoksit", "NO"),
            ["NitrogenDioxide"] = ("Azot dioksit", "NO₂"),
            ["NitrousOxide"] = ("Diazot monoksit", "N₂O"),
            ["PhosphorusTrichloride"] = ("Fosfor triklorür", "PCl₃"),
            ["Phosphorane"] = ("Fosforan", ""),
            ["PhosphorusPentafluori."] = ("Fosfor pentaflorür", "PF₅"),
            ["PhosphorusOxychloride"] = ("Fosfor oksiklorür", "POCl₃"),
            ["SiliconTetrachloride"] = ("Silisyum tetraklorür", "SiCl₄"),
            ["SiliconFluoride"] = ("Silisyum florür", "SiF₄"),
            ["Silane"] = ("Silan", "SiH₄"),
            ["Dichlorosilane"] = ("Diklorosilan", "SiH₂Cl₂"),
            ["Trichlorosilane"] = ("Triklorosilan", "SiHCl₃"),
            ["SulfurHexafluoride"] = ("Kükürt heksaflorür", "SF₆"),
            ["SulfurDioxide"] = ("Kükürt dioksit", "SO₂"),
            ["TitaniumTetrachloride"] = ("Titanyum tetraklorür", "TiCl₄"),
            ["TungstenHexafluoride"] = ("Tungsten heksaflorür", "WF₆"),
            ["Mercury"] = ("Cıva", "Hg"),
        };

        /// <summary>Arşivdeki kullanım sıklığına göre üstte gösterilen gazlar (sırasıyla).</summary>
        private static readonly string[] Favorites =
            { "Air", "Oxygen", "Natural Gas", "Nitrogen", "Argon", "CarbonDioxide", "Methane", "BioGas", "N2 70% / CO2 30%" };

        public static string TurkishName(object? item)
        {
            string raw = item?.ToString() ?? "";
            return Names.TryGetValue(raw, out var n) ? n.Tr : raw;
        }

        public static string Formula(object? item)
        {
            string raw = item?.ToString() ?? "";
            return Names.TryGetValue(raw, out var n) ? n.Formula : "";
        }

        public static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        private static readonly Color Border = Color.FromArgb(206, 214, 224);
        private static readonly Color Muted = Color.FromArgb(124, 141, 181);
        private static readonly Color TextDark = Color.FromArgb(30, 45, 62);

        private List<object> _items = new();
        private object? _selected;
        private bool _hover;
        private ToolStripDropDown? _drop;

        public event EventHandler? SelectedItemChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IEnumerable<object> Items
        {
            get => _items;
            set
            {
                // aynı ad iki kez varsa (ör. Xenon) bir kez göster
                _items = (value ?? Enumerable.Empty<object>())
                    .GroupBy(i => i?.ToString() ?? "").Select(g => g.First()).ToList();
                Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? SelectedItem
        {
            get => _selected;
            set
            {
                // listede aynı adlı nesne varsa onu kullan
                var match = value == null ? null : _items.FirstOrDefault(i => ReferenceEquals(i, value))
                            ?? _items.FirstOrDefault(i => i?.ToString() == value.ToString());
                var v = match ?? value;
                if (Equals(v, _selected)) return;
                _selected = v;
                Invalidate();
                SelectedItemChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Görünüm")] public string Caption { get; set; } = "GAZ";

        public GasPicker()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            TabStop = true;
            Size = new Size(230, 48);
            AccessibleRole = AccessibleRole.ComboBox;
        }

        public override string Text
        {
            get => TurkishName(_selected);
            set { }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus();
            if (_drop is { Visible: true }) { _drop.Close(); return; }
            ShowPopup();
        }

        protected override bool IsInputKey(Keys k) =>
            k is Keys.Enter or Keys.Space or Keys.Down or Keys.Up || base.IsInputKey(k);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode is Keys.Enter or Keys.Space or Keys.F4 || (e.Alt && e.KeyCode == Keys.Down))
            {
                ShowPopup(); e.Handled = true;
            }
            else if (e.KeyCode is Keys.Down or Keys.Up && _items.Count > 0)
            {
                // kapalıyken ok tuşlarıyla doğrudan değiştir (görünen sıraya göre)
                var order = OrderedItems();
                int i = Math.Max(0, order.IndexOf(_selected!));
                i = Math.Clamp(i + (e.KeyCode == Keys.Down ? 1 : -1), 0, order.Count - 1);
                SelectedItem = order[i];
                e.Handled = true;
            }
        }

        private List<object> OrderedItems()
        {
            var fav = Favorites.Select(f => _items.FirstOrDefault(i => i?.ToString() == f)).Where(i => i != null).Cast<object>().ToList();
            var rest = _items.Except(fav).OrderBy(TurkishName, StringComparer.Create(new CultureInfo("tr-TR"), true)).ToList();
            return fav.Concat(rest).ToList();
        }

        // ================= Çizim =================
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var under = Parent?.BackColor ?? Color.White;
            if (under.A < 255) under = Color.White;   // şeffaf kart üzerinde (ör. WGAA girdileri) siyah köşe oluşmasın
            g.Clear(under);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            float k = Height / 48f;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            bool open = _drop is { Visible: true };
            bool kbdFocus = Focused && ShowFocusCues;   // yalnız klavyeyle gelinmişse vurgula
            bool active = _hover || kbdFocus || open;

            using (var path = Round(r, (int)(10 * k)))
            {
                using (var b = new SolidBrush(active ? Color.FromArgb(248, 250, 252) : Color.White)) g.FillPath(b, path);
                using (var p = new Pen(open || kbdFocus ? BassBlue : _hover ? Color.FromArgb(150, 170, 190) : Border, open || kbdFocus ? 1.6f : 1f))
                    g.DrawPath(p, path);
            }

            // sol: yuvarlak simge (gaz molekülü: üç daire)
            int icon = (int)(30 * k);
            var ic = new Rectangle((int)(9 * k), (Height - icon) / 2, icon, icon);
            using (var b = new SolidBrush(Color.FromArgb(232, 239, 245))) g.FillEllipse(b, ic);
            DrawMolecule(g, ic);

            int tx = ic.Right + (int)(9 * k);
            int chevronW = (int)(26 * k);
            int tw = Width - tx - chevronW;

            using var capFont = new Font("Segoe UI Semibold", Font.Size * 0.66f, FontStyle.Bold);
            int capH = TextRenderer.MeasureText("GAZ", capFont).Height;
            int nameH = TextRenderer.MeasureText("Ag", Font).Height;
            int top = (Height - capH - nameH + (int)(2 * k)) / 2;

            TextRenderer.DrawText(g, Caption, capFont, new Rectangle(tx, top, tw, capH), Muted,
                TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            string name = _selected == null ? "Gaz seçin" : TurkishName(_selected);
            TextRenderer.DrawText(g, name, Font, new Rectangle(tx, top + capH - (int)(2 * k), tw, nameH),
                _selected == null ? Muted : TextDark, TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            // sağ: aşağı ok
            using var glyph = new Font("Segoe MDL2 Assets", Font.Size * 0.85f);
            TextRenderer.DrawText(g, open ? "" : "", glyph,
                new Rectangle(Width - chevronW - (int)(6 * k), 0, chevronW, Height), BassBlue,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static void DrawMolecule(Graphics g, Rectangle ic)
        {
            float u = ic.Width / 30f;
            float cx = ic.X + ic.Width / 2f, cy = ic.Y + ic.Height / 2f;
            var a = new PointF(cx - 6 * u, cy + 3.5f * u);
            var b = new PointF(cx + 6 * u, cy + 3.5f * u);
            var c = new PointF(cx, cy - 5.5f * u);
            using var pen = new Pen(BassBlue, 1.6f * u);
            g.DrawLine(pen, a, c); g.DrawLine(pen, b, c);
            using var br = new SolidBrush(BassBlue);
            foreach (var (p, rad) in new[] { (a, 3.2f), (b, 3.2f), (c, 4.2f) })
                g.FillEllipse(br, p.X - rad * u, p.Y - rad * u, 2 * rad * u, 2 * rad * u);
        }

        internal static GraphicsPath Round(Rectangle r, int radius)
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

        // ================= Açılır panel =================
        private void ShowPopup()
        {
            if (_items.Count == 0) return;
            float k = Height / 48f;

            var panel = new GasPopup(this, k);
            var host = new ToolStripControlHost(panel) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = panel.Size };
            _drop = new ToolStripDropDown { Padding = Padding.Empty, AutoClose = true, DropShadowEnabled = true, BackColor = Color.White };
            _drop.Items.Add(host);
            _drop.Closed += (s, e) => { Invalidate(); };
            panel.Picked += item => { SelectedItem = item; _drop.Close(); Focus(); };
            panel.Cancelled += () => { _drop.Close(); Focus(); };

            // sağa dayalı aç; ekrandan taşmasın
            var screen = Screen.FromControl(this).WorkingArea;
            var pt = PointToScreen(new Point(Width - panel.Width, Height + (int)(4 * k)));
            if (pt.X < screen.Left) pt.X = screen.Left;
            if (pt.Y + panel.Height > screen.Bottom) pt.Y = PointToScreen(Point.Empty).Y - panel.Height - (int)(4 * k);
            _drop.Show(pt);
            panel.FocusSearch();
            Invalidate();
        }

        private static string Fold(string s)
        {
            // arama: Türkçe karakter ve büyük/küçük harf duyarsız ("dogalgaz" -> Doğalgaz)
            var sb = new System.Text.StringBuilder(s.Length);
            foreach (char ch in s.ToLower(new CultureInfo("tr-TR")))
                sb.Append(ch switch { 'ç' => 'c', 'ğ' => 'g', 'ı' => 'i', 'ö' => 'o', 'ş' => 's', 'ü' => 'u',
                    '₀' => '0', '₁' => '1', '₂' => '2', '₃' => '3', '₄' => '4', '₅' => '5', '₆' => '6', _ => ch });
            return sb.ToString();
        }

        /// <summary>Arama kutusu + bölümlü liste.</summary>
        private sealed class GasPopup : UserControl
        {
            private readonly GasPicker _owner;
            private readonly float _k;
            private readonly TextBox _search;
            private readonly Panel _searchBox;
            private readonly ListBox _list;
            private int _hoverIndex = -1;

            public event Action<object>? Picked;
            public event Action? Cancelled;

            private sealed record Header(string Text);

            public GasPopup(GasPicker owner, float k)
            {
                _owner = owner; _k = k;
                BackColor = Color.White;
                int w = Math.Max(owner.Width, (int)(320 * k));
                Size = new Size(w, (int)(430 * k));
                int pad = (int)(10 * k);

                _searchBox = new Panel { BackColor = Color.FromArgb(243, 246, 250), Bounds = new Rectangle(pad, pad, w - 2 * pad, (int)(36 * k)) };
                _searchBox.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.Clear(Color.White);
                    using var path = Round(new Rectangle(0, 0, _searchBox.Width - 1, _searchBox.Height - 1), (int)(8 * k));
                    using var b = new SolidBrush(Color.FromArgb(243, 246, 250)); e.Graphics.FillPath(b, path);
                    using var p = new Pen(_search!.Focused ? BassBlue : Border); e.Graphics.DrawPath(p, path);
                    using var gf = new Font("Segoe MDL2 Assets", 10f * k);
                    TextRenderer.DrawText(e.Graphics, "", gf, new Rectangle((int)(8 * k), 0, (int)(20 * k), _searchBox.Height), Muted,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
                };
                var sf = new Font("Segoe UI", 10.5f * k);
                _search = new TextBox
                {
                    BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(243, 246, 250), Font = sf,
                    PlaceholderText = "Gaz ara… (ad veya formül)", ForeColor = TextDark,
                };
                _search.SetBounds((int)(32 * k), (_searchBox.Height - _search.PreferredHeight) / 2, _searchBox.Width - (int)(42 * k), _search.PreferredHeight);
                _search.TextChanged += (s, e) => Rebuild();
                _search.KeyDown += Search_KeyDown;
                _search.GotFocus += (s, e) => _searchBox.Invalidate();
                _search.LostFocus += (s, e) => _searchBox.Invalidate();
                _searchBox.Controls.Add(_search);

                _list = new ListBox
                {
                    BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawVariable, IntegralHeight = false,
                    Font = new Font("Segoe UI", 10.5f * k), BackColor = Color.White,
                    Bounds = new Rectangle(1, _searchBox.Bottom + pad / 2, w - 2, Height - _searchBox.Bottom - pad),
                };
                _list.MeasureItem += (s, e) => e.ItemHeight = _list.Items[e.Index] is Header ? (int)(30 * k) : (int)(36 * k);
                _list.DrawItem += DrawItem;
                _list.MouseMove += (s, e) =>
                {
                    int i = _list.IndexFromPoint(e.Location);
                    if (i != _hoverIndex) { _hoverIndex = i; _list.Invalidate(); }
                    _list.Cursor = i >= 0 && _list.Items[i] is not Header ? Cursors.Hand : Cursors.Default;
                };
                _list.MouseLeave += (s, e) => { _hoverIndex = -1; _list.Invalidate(); };
                _list.MouseClick += (s, e) =>
                {
                    int i = _list.IndexFromPoint(e.Location);
                    if (i >= 0 && _list.Items[i] is not Header) Picked?.Invoke(_list.Items[i]);
                };
                _list.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter && _list.SelectedItem is { } it and not Header) { Picked?.Invoke(it); e.Handled = true; }
                    else if (e.KeyCode == Keys.Escape) Cancelled?.Invoke();
                };
                _list.SelectedIndexChanged += (s, e) => SkipHeader(+1);

                Controls.Add(_searchBox);
                Controls.Add(_list);
                Padding = new Padding(1);
                Rebuild();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                using var p = new Pen(Color.FromArgb(214, 222, 230));
                e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            }

            public void FocusSearch() => BeginInvoke(new Action(() => _search.Focus()));

            private void Search_KeyDown(object? sender, KeyEventArgs e)
            {
                switch (e.KeyCode)
                {
                    case Keys.Down: Move(+1); e.Handled = e.SuppressKeyPress = true; break;
                    case Keys.Up: Move(-1); e.Handled = e.SuppressKeyPress = true; break;
                    case Keys.Enter:
                        if (_list.SelectedItem is { } it and not Header) Picked?.Invoke(it);
                        e.Handled = e.SuppressKeyPress = true; break;
                    case Keys.Escape: Cancelled?.Invoke(); e.Handled = e.SuppressKeyPress = true; break;
                }
            }

            private void Move(int dir)
            {
                int i = _list.SelectedIndex;
                do { i += dir; } while (i >= 0 && i < _list.Items.Count && _list.Items[i] is Header);
                if (i >= 0 && i < _list.Items.Count) _list.SelectedIndex = i;
            }

            private bool _skipping;
            private void SkipHeader(int dir)
            {
                if (_skipping || _list.SelectedIndex < 0 || _list.Items[_list.SelectedIndex] is not Header) return;
                _skipping = true;
                int i = _list.SelectedIndex + dir;
                if (i < _list.Items.Count) _list.SelectedIndex = i;
                _skipping = false;
            }

            private void Rebuild()
            {
                string q = Fold(_search.Text.Trim());
                bool Match(object it) => q.Length == 0
                    || Fold(TurkishName(it)).Contains(q)
                    || Fold(it.ToString() ?? "").Contains(q)
                    || Fold(Formula(it)).Contains(q);

                var ordered = _owner.OrderedItems();
                int favCount = Favorites.Count(f => _owner._items.Any(i => i?.ToString() == f));
                var fav = ordered.Take(favCount).Where(Match).ToList();
                var rest = ordered.Skip(favCount).Where(Match).ToList();

                _list.BeginUpdate();
                _list.Items.Clear();
                if (q.Length == 0)
                {
                    if (fav.Count > 0) { _list.Items.Add(new Header("SIK KULLANILANLAR")); fav.ForEach(i => _list.Items.Add(i)); }
                    if (rest.Count > 0) { _list.Items.Add(new Header("TÜM GAZLAR")); rest.ForEach(i => _list.Items.Add(i)); }
                }
                else
                {
                    var all = fav.Concat(rest).ToList();
                    _list.Items.Add(new Header(all.Count == 0 ? "SONUÇ YOK" : $"{all.Count} SONUÇ"));
                    all.ForEach(i => _list.Items.Add(i));
                }
                _list.EndUpdate();

                // seçili gazı göster; aramada ilk sonucu işaretle
                int sel = q.Length == 0 && _owner._selected != null ? _list.Items.IndexOf(_owner._selected) : -1;
                if (sel < 0) sel = _list.Items.Count > 1 ? 1 : -1;
                if (sel >= 0) _list.SelectedIndex = sel;
            }

            private void DrawItem(object? sender, DrawItemEventArgs e)
            {
                if (e.Index < 0) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var bg = new SolidBrush(Color.White)) g.FillRectangle(bg, e.Bounds);
                int pad = (int)(12 * _k);
                var item = _list.Items[e.Index];

                if (item is Header h)
                {
                    using var hf = new Font("Segoe UI Semibold", 8f * _k, FontStyle.Bold);
                    TextRenderer.DrawText(g, h.Text, hf, new Rectangle(e.Bounds.X + pad, e.Bounds.Y, e.Bounds.Width - 2 * pad, e.Bounds.Height - (int)(4 * _k)),
                        Muted, TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.NoPadding);
                    return;
                }

                bool isCurrent = ReferenceEquals(item, _owner._selected);
                bool kbd = (e.State & DrawItemState.Selected) != 0;
                bool hover = e.Index == _hoverIndex;

                var row = Rectangle.Inflate(e.Bounds, -(int)(6 * _k), -(int)(2 * _k));
                if (hover || kbd || isCurrent)
                {
                    Color fill = isCurrent ? Color.FromArgb(225, 236, 245) : Color.FromArgb(240, 244, 248);
                    using var path = Round(row, (int)(7 * _k));
                    using var b = new SolidBrush(fill); g.FillPath(b, path);
                }

                int checkW = (int)(22 * _k);
                var nameRect = new Rectangle(row.X + (int)(8 * _k), row.Y, row.Width - checkW - (int)(90 * _k), row.Height);
                using var nf = new Font("Segoe UI", 10.5f * _k, isCurrent ? FontStyle.Bold : FontStyle.Regular);
                TextRenderer.DrawText(g, TurkishName(item), nf, nameRect, isCurrent ? BassBlue : TextDark,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

                string formula = Formula(item);
                if (formula.Length > 0)
                {
                    using var ff = new Font("Segoe UI", 9f * _k);
                    TextRenderer.DrawText(g, formula, ff,
                        new Rectangle(row.Right - checkW - (int)(90 * _k), row.Y, (int)(86 * _k), row.Height), Muted,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                if (isCurrent)
                {
                    using var gf = new Font("Segoe MDL2 Assets", 9.5f * _k);
                    TextRenderer.DrawText(g, "", gf, new Rectangle(row.Right - checkW - (int)(4 * _k), row.Y, checkW, row.Height), BassBlue,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }
    }
}
