using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Guna.UI2.WinForms;

namespace Bass_Calibration_App
{
    /// <summary>
    /// WGAA fark basınç (ΔP) hesabı: işletme şartları + maksimum debi + boru → ΔP@Qmax ve önerilen sensör aralığı.
    /// Hesap WgaaDp sınıfındadır (cihaz koduyla ve WGAA_DP_Hesap_Sablonu_v2.xlsx ile aynı).
    /// Tasarımcı kullanılmaz; tüm yerleşim kodda (FormScaler ile pencereyle birlikte ölçeklenir).
    /// </summary>
    public class WgaaDpForm : Form
    {
        private static readonly Color Page = Color.FromArgb(244, 246, 249);
        private static readonly Color Ink = Color.FromArgb(30, 45, 62);
        private static readonly Color Muted = Color.FromArgb(110, 125, 140);
        private static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        private readonly Panel _content = new() { Dock = DockStyle.Fill, BackColor = Page };
        private readonly GasPicker _gas = new();
        private readonly Guna2TextBox _rho, _pressure, _temp, _qmax, _inner, _k, _safety;
        private readonly Guna2ComboBox _dn = new();
        private readonly Guna2ComboBox _unit = new();
        private readonly Guna2ComboBox _sensorSet = new();
        private Label _qmaxLabel = null!;
        private readonly ResultView _result = new();
        private FormScaler? _scaler;
        private bool _loading = true;

        public WgaaDpForm()
        {
            Text = "Bass Calibration — WGAA ΔP Hesabı";
            Icon = TryIcon();
            BackColor = Page;
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1180, 776);
            MinimumSize = new Size(1100, 780);
            AutoScaleMode = AutoScaleMode.None;

            // ---- üst çubuk ----
            var header = new Panel { Dock = DockStyle.Top, Size = new Size(1180, 76), BackColor = Color.White };   // genişlik baştan verilmeli: sağa bağlı başlık doğru yerde kalsın
            var back = new IconButton
            {
                Text = "Cihaz Seçimi", Glyph = '', Location = new Point(30, 17), Size = new Size(168, 44),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                FillColor = Color.FromArgb(234, 239, 244), HoverColor = Color.FromArgb(220, 228, 236),
                PressedColor = Color.FromArgb(205, 215, 226), TextColor = BassBlue,
            };
            back.Click += (s, e) => Close();   // kapanınca cihaz seçim ekranı geri gelir (deviceSelection)
            var logo = new PictureBox { Image = Properties.Resources.bass_logo, SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(222, 16), Size = new Size(256, 44) };
            var title = new Label
            {
                Text = "WGAA · Fark Basınç (ΔP) Hesabı", AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold), ForeColor = BassBlue,
                Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(600, 16), Size = new Size(550, 44),
            };
            var line = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(222, 228, 235) };
            header.Controls.AddRange(new Control[] { back, logo, title, line });

            // ---- sol kart: girdiler ----
            var card = new CardPanel { Location = new Point(30, 24), Size = new Size(430, 652) };
            AddCaption(card, "GİRDİLER", 26, 20);

            _gas.Location = new Point(24, 50);
            _gas.Size = new Size(382, 52);
            card.Controls.Add(_gas);

            _rho = AddField(card, "Normal yoğunluk ρₙ (kg/Nm³)", 24, 118, 382, "gazdan otomatik");
            _pressure = AddField(card, "İşletme basıncı (bar g)", 24, 190, 183, "örn. 6,5");
            _temp = AddField(card, "İşletme sıcaklığı (°C)", 223, 190, 183, "25");
            _qmax = AddField(card, "Maksimum debi / hız", 24, 262, 230, "örn. 28000");
            _qmaxLabel = (Label)card.Controls[card.Controls.Count - 2];
            _unit.Location = new Point(264, 284);
            _unit.Size = new Size(142, 40);
            StyleCombo(_unit);
            _unit.Font = new Font("Segoe UI", 9.5F);
            foreach (var u in WgaaDp.Units) _unit.Items.Add(u);
            _unit.SelectedIndex = 0;
            card.Controls.Add(_unit);

            AddLabel(card, "Boru (DN)", 24, 334);
            _dn.Location = new Point(24, 356);
            _dn.Size = new Size(183, 40);
            StyleCombo(_dn);
            foreach (var p in WgaaDp.Pipes) _dn.Items.Add($"DN {p.DN}  ({p.Inch})");
            card.Controls.Add(_dn);
            _inner = AddField(card, "Boru iç çapı (mm)", 223, 334, 183, "mm");

            _k = AddField(card, "K faktörü", 24, 406, 183, "0,80");
            _safety = AddField(card, "Emniyet katsayısı", 223, 406, 183, "2,0");

            AddLabel(card, "ΔP sensörü (WT PC10D) – cihaz yazılımı", 24, 478);
            _sensorSet.Location = new Point(24, 500);
            _sensorSet.Size = new Size(382, 40);
            StyleCombo(_sensorSet);
            foreach (var ss in WgaaDp.SensorSets) _sensorSet.Items.Add(ss);
            _sensorSet.SelectedIndex = 0;
            card.Controls.Add(_sensorSet);

            var hint = new Label
            {
                AutoSize = false, Location = new Point(24, 546), Size = new Size(382, 34), BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.25F), ForeColor = Muted,
                Text = "K = cihazdaki correction_factor (ΔP ~ 1/K²). Basınç aralık olarak verildiyse en düşük değeri girin.",
            };
            card.Controls.Add(hint);

            var copy = new IconButton
            {
                Text = "Sonucu Kopyala", Glyph = '', Location = new Point(24, 582), Size = new Size(183, 46),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            };
            copy.Click += (s, e) => CopyResult();
            var reset = new IconButton
            {
                Text = "Temizle", Glyph = '', Location = new Point(223, 582), Size = new Size(183, 46),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                FillColor = Color.FromArgb(234, 239, 244), HoverColor = Color.FromArgb(220, 228, 236),
                PressedColor = Color.FromArgb(205, 215, 226), TextColor = BassBlue,
            };
            reset.Click += (s, e) => ResetInputs();
            card.Controls.Add(copy);
            card.Controls.Add(reset);

            // ---- sağ: sonuçlar ----
            _result.Location = new Point(490, 24);
            _result.Size = new Size(660, 652);

            _content.Controls.Add(card);
            _content.Controls.Add(_result);
            Controls.Add(_content);
            Controls.Add(header);

            // ---- veri ----
            var gases = LoadGases();
            _gas.Items = gases.Cast<object>();
            _gas.SelectedItem = gases.FirstOrDefault(g => g.Name == "Air") ?? gases.FirstOrDefault();
            _gas.SelectedItemChanged += (s, e) => { FillDensityFromGas(); Recalc(); };

            _dn.SelectedIndexChanged += (s, e) =>
            {
                if (_dn.SelectedIndex >= 0)
                    _inner.Text = WgaaDp.Pipes[_dn.SelectedIndex].InnerMm.ToString("0.0", Tr);
                Recalc();
            };
            _unit.SelectedIndexChanged += (s, e) => { UpdateUnitUi(); Recalc(); };
            _sensorSet.SelectedIndexChanged += (s, e) => Recalc();
            foreach (var tb in new[] { _rho, _pressure, _temp, _qmax, _inner, _k, _safety })
                tb.TextChanged += (s, e) => Recalc();

            ResetInputs();
            _loading = false;
            Recalc();

            Load += (s, e) =>
            {
                _scaler = new FormScaler(this, _content);
                _scaler.Limit(logo, 1.4f);
                _scaler.Apply();
            };
        }

        // ================= yerleşim yardımcıları =================

        internal static void AddCaption(Control parent, string text, int x, int y) =>
            parent.Controls.Add(new Label
            {
                Text = text, AutoSize = true, Location = new Point(x - 2, y), BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(120, 135, 152),
            });

        internal static void AddLabel(Control parent, string text, int x, int y) =>
            parent.Controls.Add(new Label
            {
                Text = text, AutoSize = false, Location = new Point(x, y), Size = new Size(260, 20), BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), ForeColor = Muted,
            });

        internal static Guna2TextBox AddField(Control parent, string label, int x, int y, int w, string placeholder)
        {
            AddLabel(parent, label, x, y);
            var tb = new Guna2TextBox
            {
                Location = new Point(x, y + 22), Size = new Size(w, 40), BorderRadius = 8,
                BorderColor = Color.FromArgb(206, 214, 224), BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10.5F), ForeColor = Color.FromArgb(38, 50, 66),
                PlaceholderText = placeholder, PlaceholderForeColor = Color.FromArgb(160, 172, 186),
                Cursor = Cursors.IBeam,
            };
            tb.FocusedState.BorderColor = BassBlue;
            tb.HoverState.BorderColor = Color.FromArgb(150, 170, 190);
            parent.Controls.Add(tb);
            return tb;
        }

        internal static void StyleCombo(Guna2ComboBox c)
        {
            c.BackColor = Color.Transparent;
            c.BorderColor = Color.FromArgb(206, 214, 224);
            c.BorderRadius = 8;
            c.DrawMode = DrawMode.OwnerDrawFixed;
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.FocusedColor = BassBlue;
            c.FocusedState.BorderColor = BassBlue;
            c.HoverState.BorderColor = Color.FromArgb(150, 170, 190);
            c.Font = new Font("Segoe UI", 10F);
            c.ForeColor = Color.FromArgb(38, 50, 66);
            c.ItemHeight = 34;
        }

        internal static Icon? TryIcon()
        {
            try { return Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { return null; }
        }

        // ================= veri =================

        internal static List<ftmfCalibrasyon.Gas> LoadGases()
        {
            try
            {
                string? json = null;
                string file = Path.Combine(AppContext.BaseDirectory, "gases.json");
                if (File.Exists(file)) json = File.ReadAllText(file);
                else
                {
                    var asm = Assembly.GetExecutingAssembly();
                    var name = asm.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith("gases.json", StringComparison.OrdinalIgnoreCase));
                    if (name != null)
                    {
                        using var s = asm.GetManifestResourceStream(name)!;
                        using var r = new StreamReader(s);
                        json = r.ReadToEnd();
                    }
                }
                if (json == null) return new();
                return JsonSerializer.Deserialize<List<ftmfCalibrasyon.Gas>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new();
            }
            catch { return new(); }
        }

        private void FillDensityFromGas()
        {
            if (_gas.SelectedItem is ftmfCalibrasyon.Gas g && g.Density > 0)
                _rho.Text = g.Density.ToString("0.0###", Tr);
        }

        private void ResetInputs()
        {
            _loading = true;
            FillDensityFromGas();
            _pressure.Text = "";
            _temp.Text = "25";
            _qmax.Text = "";
            _dn.SelectedIndex = -1;
            _inner.Text = "";
            _unit.SelectedIndex = 0;
            UpdateUnitUi();
            _k.Text = "0,80";
            _safety.Text = "2,0";
            _loading = false;
            Recalc();
        }

        private WgaaDp.Unit SelectedUnit => _unit.SelectedItem as WgaaDp.Unit ?? WgaaDp.Units[0];

        private void UpdateUnitUi()
        {
            var u = SelectedUnit;
            _qmaxLabel.Text = u.IsVelocity ? "Maksimum akış hızı" : u.Basis == WgaaDp.Basis.Mass ? "Maksimum kütlesel debi" : "Maksimum debi";
            _qmax.PlaceholderText = u.IsVelocity ? "örn. 15" : u.Basis == WgaaDp.Basis.Mass ? "örn. 36000" : "örn. 28000";
            _inner.PlaceholderText = u.IsVelocity ? "isteğe bağlı" : "mm";
        }

        private static bool TryNum(Guna2TextBox tb, out double v)
        {
            string s = (tb.Text ?? "").Trim().Replace(" ", "");
            // "28.000" gibi binlik ayırıcı yerine ondalık sayılabilir; ',' ve '.' ikisi de ondalık kabul edilir
            s = s.Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && double.IsFinite(v);
        }

        private WgaaDp.Input? ReadInput(out string? missing)
        {
            missing = null;
            var i = new WgaaDp.Input();
            if (!TryNum(_rho, out i.RhoNormal) || i.RhoNormal <= 0) { missing = "Normal yoğunluk"; return null; }
            if (!TryNum(_pressure, out i.PressureBarG) || i.PressureBarG <= -WgaaDp.PNormalBar) { missing = "İşletme basıncı"; return null; }
            if (!TryNum(_temp, out i.TempC) || i.TempC <= -273) { missing = "İşletme sıcaklığı"; return null; }
            i.MaxUnit = SelectedUnit;
            if (!TryNum(_qmax, out i.MaxValue) || i.MaxValue <= 0) { missing = i.MaxUnit.IsVelocity ? "Maksimum hız" : "Maksimum debi"; return null; }
            if (TryNum(_inner, out var d) && d > 0) i.InnerMm = d;
            else if (!i.MaxUnit.IsVelocity) { missing = "Boru iç çapı"; return null; }   // hızdan ΔP için çap gerekmez
            if (!TryNum(_k, out i.K) || i.K <= 0) { missing = "K faktörü"; return null; }
            if (!TryNum(_safety, out i.Safety) || i.Safety <= 0) { missing = "Emniyet katsayısı"; return null; }
            i.Sensors = _sensorSet.SelectedItem as WgaaDp.SensorSet ?? WgaaDp.SensorSets[0];
            return i;
        }

        private void Recalc()
        {
            if (_loading) return;
            string gasName = (_gas.SelectedItem as ftmfCalibrasyon.Gas)?.Name ?? "";
            var input = ReadInput(out var missing);
            if (input == null)
            {
                _result.SetEmpty($"Hesap için {missing?.ToLower(Tr)} girin.");
                return;
            }
            var r = WgaaDp.Compute(input);
            _result.SetData(input, r, WgaaDp.Warnings(input, r, gasName), GasPicker.TurkishName(_gas.SelectedItem));
        }

        private void CopyResult()
        {
            var input = ReadInput(out var missing);
            if (input == null)
            {
                MessageBox.Show($"Önce {missing?.ToLower(Tr)} değerini girin.", "WGAA ΔP Hesabı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var r = WgaaDp.Compute(input);
            string gas = GasPicker.TurkishName(_gas.SelectedItem);
            var sb = new StringBuilder();
            sb.AppendLine("WGAA ΔP Hesabı");
            sb.AppendLine($"Gaz: {gas}  (ρₙ = {input.RhoNormal.ToString("0.0###", Tr)} kg/Nm³)");
            sb.AppendLine($"İşletme: {input.PressureBarG.ToString("0.###", Tr)} bar g, {input.TempC.ToString("0.#", Tr)} °C");
            string dia = double.IsFinite(input.InnerMm) ? $"{input.InnerMm.ToString("0.0", Tr)} mm" : "—";
            sb.AppendLine($"Maksimum: {input.MaxValue.ToString("#,0.###", Tr)} {input.MaxUnit.Text}  ·  İç çap: {dia}  ·  K = {input.K.ToString("0.000", Tr)}");
            if (r.HasFlow)
                sb.AppendLine($"Normal debi: {r.QNormNm3h.ToString("N0", Tr)} Nm³/h  ·  Gerçek debi: {r.QActM3h.ToString("N0", Tr)} m³/h  ·  Kütle debi: {r.MassKgH.ToString("N0", Tr)} kg/h");
            sb.AppendLine($"Hız: {r.Velocity.ToString("0.00", Tr)} m/s  ·  ρ işletme: {r.RhoOp.ToString("0.000", Tr)} kg/m³");
            sb.AppendLine($"Maksimumda ΔP: {r.DpMbar.ToString("0.0", Tr)} mbar");
            sb.AppendLine($"Önerilen sensör: WT PC10D {(r.Range is double rg ? $"{(rg / 10).ToString("0.#", Tr)} kPa ({rg.ToString("N0", Tr)} mbar)" : "— ARALIK DIŞI")}  (emniyet × {input.Safety.ToString("0.0", Tr)}, {input.Sensors.Name})");
            foreach (var w in WgaaDp.Warnings(input, r, (_gas.SelectedItem as ftmfCalibrasyon.Gas)?.Name ?? "")) sb.AppendLine("Uyarı: " + w);
            Clipboard.SetText(sb.ToString());
            _result.Flash("Panoya kopyalandı ✓");
        }

        // ================= yuvarlak köşeli beyaz kart =================

        internal sealed class CardPanel : Panel
        {
            public CardPanel()
            {
                SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                         ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                BackColor = Color.Transparent;
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                base.OnPaintBackground(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float k = Math.Max(0.5f, Width / 430f);
                using var path = ResultView.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 14 * k);
                using var fill = new SolidBrush(Color.White);
                using var pen = new Pen(Color.FromArgb(222, 228, 235));
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        // ================= sonuç görünümü (tamamı çizim) =================

        private sealed class ResultView : Control
        {
            private WgaaDp.Input? _in;
            private WgaaDp.Result? _r;
            private List<string> _warn = new();
            private string _gas = "";
            private string _empty = "";
            private string? _flash;
            private readonly System.Windows.Forms.Timer _flashTimer = new() { Interval = 1800 };

            public ResultView()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                BackColor = Page;
                _flashTimer.Tick += (s, e) => { _flashTimer.Stop(); _flash = null; Invalidate(); };
            }

            public void SetEmpty(string message) { _in = null; _r = null; _warn.Clear(); _empty = message; Invalidate(); }

            public void SetData(WgaaDp.Input i, WgaaDp.Result r, List<string> warnings, string gas)
            {
                _in = i; _r = r; _warn = warnings; _gas = gas; Invalidate();
            }

            public void Flash(string text) { _flash = text; _flashTimer.Stop(); _flashTimer.Start(); Invalidate(); }

            public static GraphicsPath Round(RectangleF r, float rad)
            {
                var p = new GraphicsPath();
                float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
                p.AddArc(r.X, r.Y, d, d, 180, 90);
                p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                p.CloseFigure();
                return p;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.Clear(Page);
                float k = Math.Min(Width / 660f, Height / 652f);
                float W = Width;

                Font F(float size, bool bold = false) => new(bold ? "Segoe UI Semibold" : "Segoe UI", size * k, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
                void Card(RectangleF r)
                {
                    using var p = Round(r, 14 * k);
                    using var b = new SolidBrush(Color.White);
                    using var pen = new Pen(Color.FromArgb(222, 228, 235));
                    g.FillPath(b, p); g.DrawPath(pen, p);
                }
                void Text(string s, Font f, Color c, RectangleF r, StringAlignment h = StringAlignment.Near, StringAlignment v = StringAlignment.Near)
                {
                    using var br = new SolidBrush(c);
                    using var sf = new StringFormat { Alignment = h, LineAlignment = v, Trimming = StringTrimming.EllipsisCharacter };
                    g.DrawString(s, f, br, r, sf);
                }
                string N(double v, string fmt) => v.ToString(fmt, Tr);

                // ---------- 1) ana sonuç ----------
                var hero = new RectangleF(0, 0, W - 1, 168 * k);
                Card(hero);
                using (var cap = F(9, true)) Text("MAKSİMUMDA ΔP", cap, Color.FromArgb(120, 135, 152), new RectangleF(26 * k, 20 * k, 300 * k, 20 * k));

                if (_r == null || _in == null)
                {
                    using var f = F(12);
                    Text(_empty, f, Muted, new RectangleF(26 * k, 50 * k, W - 52 * k, 90 * k), StringAlignment.Near, StringAlignment.Center);
                    DrawNotes(g, k, F, Text, Card, 186 * k);
                    return;
                }

                // büyük değer
                string dpText = N(_r.DpMbar, _r.DpMbar < 100 ? "0.0" : "N0");
                using (var big = F(38, true))
                using (var unit = F(14))
                {
                    var sz = g.MeasureString(dpText, big);
                    Text(dpText, big, Ink, new RectangleF(20 * k, 44 * k, sz.Width + 4, 70 * k), StringAlignment.Near, StringAlignment.Center);
                    Text("mbar", unit, Muted, new RectangleF(20 * k + sz.Width - 6 * k, 66 * k, 80 * k, 40 * k), StringAlignment.Near, StringAlignment.Center);
                }
                using (var sub = F(9.5f))
                    Text($"{N(_in.MaxValue, "#,0.###")} {_in.MaxUnit.Text}  ·  {_gas}  ·  {N(_in.PressureBarG, "0.##")} bar g  ·  {N(_in.TempC, "0.#")} °C  ·  K = {N(_in.K, "0.000")}",
                         sub, Muted, new RectangleF(26 * k, 116 * k, W - 300 * k, 44 * k));

                // önerilen aralık kutusu
                var box = new RectangleF(W - 252 * k, 22 * k, 228 * k, 124 * k);
                bool outOfRange = _r.Range == null;
                Color boxFill = outOfRange ? Color.FromArgb(253, 236, 234) : Color.FromArgb(232, 241, 248);
                Color boxInk = outOfRange ? Color.FromArgb(192, 57, 43) : BassBlue;
                using (var p = Round(box, 12 * k)) using (var b = new SolidBrush(boxFill)) g.FillPath(b, p);
                using (var cap = F(8.5f, true)) Text("ÖNERİLEN SENSÖR · PC10D", cap, boxInk, new RectangleF(box.X + 16 * k, box.Y + 14 * k, box.Width - 20 * k, 18 * k));
                using (var val = F(24, true))
                {
                    string main = outOfRange ? "Aralık dışı" : $"{N(_r.Range!.Value / 10, "0.#")} kPa";
                    Text(main, val, boxInk, new RectangleF(box.X + 14 * k, box.Y + 34 * k, box.Width - 20 * k, 48 * k), StringAlignment.Near, StringAlignment.Center);
                    if (!outOfRange)
                    {
                        var ms = g.MeasureString(main, val);
                        using var mf = F(11);
                        Text($"= {N(_r.Range!.Value, "N0")} mbar", mf, boxInk, new RectangleF(box.X + 10 * k + ms.Width, box.Y + 34 * k, box.Width, 50 * k), StringAlignment.Near, StringAlignment.Center);
                    }
                }
                using (var s = F(8.5f))
                    Text($"ΔP × {N(_in.Safety, "0.0")} = {N(_r.RequiredMbar, _r.RequiredMbar < 100 ? "0.0" : "N0")} mbar'ı karşılayan en küçük PC10D aralığı",
                         s, Muted, new RectangleF(box.X + 16 * k, box.Y + 82 * k, box.Width - 24 * k, 40 * k));

                // ---------- 2) ara değerler ----------
                float y2 = 182 * k;
                var tiles = new (string cap, string val, string unit)[]
                {
                    ("Mutlak basınç", N(_r.PAbsBar, "0.000"), "bar a"),
                    ("İşletme yoğunluğu", N(_r.RhoOp, "0.000"), "kg/m³"),
                    ("Gerçek debi", _r.HasFlow ? N(_r.QActM3h, "N0") : "—", _r.HasFlow ? "m³/h" : "çap girilmedi"),
                    ("Akış hızı", N(_r.Velocity, "0.00"), "m/s"),
                };
                float gap = 12 * k, tw = (W - 1 - gap * 3) / 4f, th = 86 * k;
                for (int i = 0; i < tiles.Length; i++)
                {
                    var r = new RectangleF(i * (tw + gap), y2, tw, th);
                    Card(r);
                    using var c = F(8.5f, true); using var v = F(15, true); using var u = F(9);
                    Text(tiles[i].cap.ToUpper(Tr), c, Color.FromArgb(120, 135, 152), new RectangleF(r.X + 14 * k, r.Y + 12 * k, r.Width - 20 * k, 18 * k));
                    var vs = g.MeasureString(tiles[i].val, v);
                    Text(tiles[i].val, v, Ink, new RectangleF(r.X + 10 * k, r.Y + 34 * k, vs.Width + 2, 40 * k), StringAlignment.Near, StringAlignment.Center);
                    Text(tiles[i].unit, u, Muted, new RectangleF(r.X + 8 * k + vs.Width, r.Y + 40 * k, r.Width - vs.Width, 32 * k), StringAlignment.Near, StringAlignment.Center);
                }

                // ---------- 3) uyarılar ----------
                float y3 = y2 + th + 14 * k;
                int lines = Math.Max(1, _warn.Count);
                var wr = new RectangleF(0, y3, W - 1, (22 * lines + 20) * k);
                bool ok = _warn.Count == 0;
                using (var p = Round(wr, 10 * k))
                using (var b = new SolidBrush(ok ? Color.FromArgb(233, 246, 238) : Color.FromArgb(254, 245, 228)))
                    g.FillPath(b, p);
                using (var wf = F(9.5f, true))
                {
                    var ink = ok ? Color.FromArgb(33, 128, 72) : Color.FromArgb(176, 106, 0);
                    if (ok) Text("✓  Uyarı yok", wf, ink, new RectangleF(16 * k, y3 + 10 * k, W - 32 * k, 22 * k));
                    for (int i = 0; i < _warn.Count; i++)
                        Text("⚠  " + _warn[i], wf, ink, new RectangleF(16 * k, y3 + (10 + 22 * i) * k, W - 32 * k, 22 * k));
                }

                // ---------- 4) debiye göre ΔP tablosu ----------
                float y4 = wr.Bottom + 14 * k;
                var tr = new RectangleF(0, y4, W - 1, Height - y4 - 2);
                Card(tr);
                using (var cap = F(9, true)) Text("DEBİYE GÖRE ΔP", cap, Color.FromArgb(120, 135, 152), new RectangleF(26 * k, y4 + 16 * k, 300 * k, 20 * k));

                string[] head = { "Oran", "Normal debi\n(Nm³/h)", "Gerçek debi\n(m³/h)", "Kütle debi\n(kg/h)", "Hız\n(m/s)", "ΔP\n(mbar)", "Aralık\nkullanımı" };
                float[] colW = { 0.09f, 0.16f, 0.16f, 0.16f, 0.12f, 0.14f, 0.17f };
                float tx = 20 * k, tWidth = W - 40 * k, rowH = Math.Max(22 * k, Math.Min(30 * k, (tr.Bottom - (y4 + 94 * k) - 40 * k) / 5f));
                float hy = y4 + 44 * k, hh = 40 * k;
                using (var hb = new SolidBrush(BassBlue)) using (var p = Round(new RectangleF(tx, hy, tWidth, hh), 6 * k)) g.FillPath(hb, p);
                using (var hf = F(8.5f, true))
                {
                    float cx = tx;
                    for (int c = 0; c < head.Length; c++)
                    {
                        Text(head[c], hf, Color.White, new RectangleF(cx, hy, tWidth * colW[c], hh), StringAlignment.Center, StringAlignment.Center);
                        cx += tWidth * colW[c];
                    }
                }
                double[] pct = { 0.10, 0.25, 0.50, 0.75, 1.00 };
                using (var rf = F(9.5f))
                using (var rfb = F(9.5f, true))
                using (var alt = new SolidBrush(Color.FromArgb(246, 248, 251)))
                {
                    for (int i = 0; i < pct.Length; i++)
                    {
                        float ry = hy + hh + i * rowH;
                        if (i % 2 == 1) g.FillRectangle(alt, tx, ry, tWidth, rowH);
                        double p = pct[i];
                        double dp = _r.DpMbar * p * p;
                        string[] cells =
                        {
                            "%" + N(p * 100, "0"),
                            _r.HasFlow ? N(_r.QNormNm3h * p, "N0") : "—",
                            _r.HasFlow ? N(_r.QActM3h * p, "N0") : "—",
                            _r.HasFlow ? N(_r.MassKgH * p, "N0") : "—",
                            N(_r.Velocity * p, "0.00"),
                            N(dp, dp < 10 ? "0.00" : "0.0"),
                            _r.Range is double rg ? "%" + N(dp / rg * 100, "0.0") : "—",
                        };
                        float cx = tx;
                        for (int c = 0; c < cells.Length; c++)
                        {
                            Text(cells[c], c == 5 ? rfb : rf, c == 5 ? Ink : Color.FromArgb(60, 72, 88), new RectangleF(cx, ry, tWidth * colW[c], rowH), StringAlignment.Center, StringAlignment.Center);
                            cx += tWidth * colW[c];
                        }
                    }
                }
                float fy = hy + hh + 5 * rowH + 10 * k;
                using (var nf = F(8.5f))
                    Text("ΔP = ρ_işletme · (v / K)² / 2  ·  ρ_işletme = ρₙ · (P_abs / 1,01325) · (273,15 / T)  ·  v = Q_gerçek / A  (cihaz yazılımıyla aynı bağıntı)",
                         nf, Color.FromArgb(140, 152, 166), new RectangleF(tx, fy, tWidth, tr.Bottom - fy - 6 * k), StringAlignment.Near, StringAlignment.Near);

                if (_flash != null)
                {
                    using var ff = F(9.5f, true);
                    var fs = g.MeasureString(_flash, ff);
                    var fr = new RectangleF(W - fs.Width - 40 * k, tr.Y + 12 * k, fs.Width + 24 * k, 28 * k);
                    using var p = Round(fr, 8 * k);
                    using var b = new SolidBrush(Color.FromArgb(33, 128, 72));
                    g.FillPath(b, p);
                    Text(_flash, ff, Color.White, fr, StringAlignment.Center, StringAlignment.Center);
                }
            }

            private void DrawNotes(Graphics g, float k, Func<float, bool, Font> F, Action<string, Font, Color, RectangleF, StringAlignment, StringAlignment> Text,
                                   Action<RectangleF> Card, float y)
            {
                var r = new RectangleF(0, y, Width - 1, Height - y - 2);
                Card(r);
                using var cap = F(9, true);
                Text("NASIL HESAPLANIR", cap, Color.FromArgb(120, 135, 152), new RectangleF(26 * k, y + 18 * k, 400 * k, 20 * k), StringAlignment.Near, StringAlignment.Near);
                using var f = F(10, false);
                Text("1)  Mutlak basınç:  P_abs = P (bar g) + 1,01325\n\n" +
                     "2)  İşletme yoğunluğu:  ρ = ρₙ · (P_abs / 1,01325) · (273,15 / (T + 273,15))\n\n" +
                     "3)  Gerçek debi:  Q = Qₙ · (1,01325 / P_abs) · ((T + 273,15) / 273,15)\n" +
                     "     kg girildiyse Qₙ = ṁ / ρₙ;  m³ (gerçek) girildiyse doğrudan Q;  hız girildiyse 4. adım atlanır\n\n" +
                     "4)  Hız:  v = Q / (π/4 · D²)\n\n" +
                     "5)  Fark basınç:  ΔP = ρ · (v / K)² / 2   [Pa → mbar: /100]\n\n" +
                     "6)  Önerilen sensör: ΔP × emniyet katsayısını karşılayan en küçük WT PC10D aralığı\n" +
                     "     Standart: 10 / 50 / 100 / 350 / 500 / 1000 mbar  ·  Yüksek basınç: + 200 mbar\n" +
                     "     Düşük ΔP: 5 / 10 / 25 / 50 / 400 / 1000 mbar",
                     f, Color.FromArgb(60, 72, 88), new RectangleF(26 * k, y + 52 * k, Width - 52 * k, r.Height - 60 * k), StringAlignment.Near, StringAlignment.Near);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) _flashTimer.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}
