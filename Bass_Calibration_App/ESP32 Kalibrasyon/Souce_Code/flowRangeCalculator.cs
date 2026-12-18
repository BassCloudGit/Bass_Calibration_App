using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using Guna.UI2.WinForms;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Akış aralığı hesaplayıcı (termal kütlesel debimetreler):
    /// gaz aralığı = kuru hava kalibrasyon aralığı × gazın K faktörü (gases.json → SpecificGravity).
    /// Tasarımcı kullanılmaz; yerleşim kodda, FormScaler ile pencereyle birlikte ölçeklenir.
    /// Ortak bileşenler (kart, alan, combo, gaz listesi) WgaaDpForm'dan gelir.
    /// </summary>
    public class flowRangeCalculator : Form
    {
        private static readonly Color Page = Color.FromArgb(244, 246, 249);
        private static readonly Color Ink = Color.FromArgb(30, 45, 62);
        private static readonly Color Muted = Color.FromArgb(110, 125, 140);
        private static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        // Hava kalibrasyon aralıkları, Nm³/h (0 °C, 1,013 bar a).
        // qMax 10'un katına yuvarlanmış → v_max ≈ 94..100 Nm/s; qMin, v_min ≈ 1,09 m/s'den (ölçüm oranı ~1:91,7).
        private static readonly (int DN, double QMin, double QMax)[] AirRanges =
        {
            (15,  0.7,      60.0),
            (20,  1.2,     110.0),
            (25,  1.9,     170.0),
            (32,  3.2,     280.0),
            (40,  4.9,     450.0),
            (50,  7.7,     700.0),
            (65,  13.0,   1190.0),
            (80,  19.7,   1800.0),
            (100, 30.8,   2820.0),
            (125, 48.2,   4410.0),
            (150, 69.4,   6360.0),
            (200, 123.3, 11300.0),
            (250, 192.6, 17670.0),
            (300, 277.4, 25440.0),
            (350, 377.5, 34630.0),
            (400, 493.1, 45230.0),
            (450, 624.1, 57250.0),
            (500, 770.5, 70680.0),
        };

        /// <summary>Birim: Nm³/h'den seçilen birime çarpan (ρ = gazın normal yoğunluğu, kg/Nm³).</summary>
        private sealed record Unit(string Text, Func<double, double> Factor)
        {
            public override string ToString() => Text;
        }

        private static readonly Unit[] Units =
        {
            new("Nm³/h",  _ => 1.0),
            new("Nm³/dk", _ => 1.0 / 60.0),
            new("Nm³/s",  _ => 1.0 / 3600.0),
            new("Sm³/h",  _ => 1.0),            // Nm³ ile aynı kabul edilir (ESP32 ile uyumlu)
            new("Sm³/dk", _ => 1.0 / 60.0),
            new("Sm³/s",  _ => 1.0 / 3600.0),
            new("Nl/h",   _ => 1000.0),
            new("Nl/dk",  _ => 1000.0 / 60.0),
            new("Nl/s",   _ => 1000.0 / 3600.0),
            new("kg/h",   rho => rho),
            new("kg/dk",  rho => rho / 60.0),
            new("kg/s",   rho => rho / 3600.0),
            new("gal/h",  _ => 264.172),
            new("gal/dk", _ => 264.172 / 60.0),
            new("gal/s",  _ => 264.172 / 3600.0),
        };

        private readonly Panel _content = new() { Dock = DockStyle.Fill, BackColor = Page };
        private readonly GasPicker _gas = new();
        private readonly Guna2ComboBox _dn = new();
        private readonly Guna2ComboBox _unit = new();
        private readonly RangeView _view = new();
        private FormScaler? _scaler;

        public flowRangeCalculator()
        {
            Text = "Bass Calibration — Akış Aralığı Hesaplayıcı";
            Icon = WgaaDpForm.TryIcon();
            BackColor = Page;
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 720);
            MinimumSize = new Size(940, 640);
            AutoScaleMode = AutoScaleMode.None;

            // ---- üst çubuk ----
            var header = new Panel { Dock = DockStyle.Top, Size = new Size(1100, 76), BackColor = Color.White };
            var logo = new PictureBox { Image = Properties.Resources.bass_logo, SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(30, 16), Size = new Size(256, 44) };
            var title = new Label
            {
                Text = "Akış Aralığı Hesaplayıcı", AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold), ForeColor = BassBlue,
                Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(520, 16), Size = new Size(550, 44),
            };
            var line = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(222, 228, 235) };
            header.Controls.AddRange(new Control[] { logo, title, line });

            // ---- sol kart: girdiler ----
            var card = new WgaaDpForm.CardPanel { Location = new Point(30, 24), Size = new Size(360, 596) };
            WgaaDpForm.AddCaption(card, "GİRDİLER", 26, 20);

            _gas.Location = new Point(24, 50);
            _gas.Size = new Size(312, 52);
            card.Controls.Add(_gas);

            WgaaDpForm.AddLabel(card, "Hat çapı (DN)", 24, 120);
            _dn.Location = new Point(24, 142);
            _dn.Size = new Size(312, 40);
            WgaaDpForm.StyleCombo(_dn);
            foreach (var r in AirRanges)
            {
                var inch = WgaaDp.Pipes.FirstOrDefault(p => p.DN == r.DN).Inch;
                _dn.Items.Add(string.IsNullOrEmpty(inch) ? $"DN {r.DN}" : $"DN {r.DN}  ({inch})");
            }
            card.Controls.Add(_dn);

            WgaaDpForm.AddLabel(card, "Birim", 24, 198);
            _unit.Location = new Point(24, 220);
            _unit.Size = new Size(312, 40);
            WgaaDpForm.StyleCombo(_unit);
            foreach (var u in Units) _unit.Items.Add(u);
            card.Controls.Add(_unit);

            card.Controls.Add(new Label
            {
                AutoSize = false, Location = new Point(24, 284), Size = new Size(312, 150), BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F), ForeColor = Muted,
                Text = "Aralık, kuru hava kalibrasyon aralığının seçilen gazın K faktörüyle çarpılmasıyla bulunur.\n\n" +
                       "Referans şartlar: 0 °C, 1,01325 bar a.\n" +
                       "Hava için ölçüm oranı yaklaşık 1:92, maksimum hız ~100 Nm/s.\n\n" +
                       "Sağdaki tablodan bir çapa tıklayarak da seçim yapabilirsiniz.",
            });

            var copy = new IconButton
            {
                Text = "Sonucu Kopyala", Glyph = '', Location = new Point(24, 526), Size = new Size(312, 46),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            };
            copy.Click += (s, e) => CopyResult();
            card.Controls.Add(copy);

            // ---- sağ: sonuçlar ----
            _view.Location = new Point(420, 24);
            _view.Size = new Size(650, 596);
            _view.RowClicked += i => _dn.SelectedIndex = i;

            _content.Controls.Add(card);
            _content.Controls.Add(_view);
            Controls.Add(_content);
            Controls.Add(header);

            // ---- veri ----
            var gases = WgaaDpForm.LoadGases();
            if (gases.Count == 0)
                MessageBox.Show("Gaz verileri yüklenemedi (gases.json).", "Akış Aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _gas.Items = gases.Cast<object>();
            _gas.SelectedItem = gases.FirstOrDefault(g => g.Name == "Air") ?? gases.FirstOrDefault();
            _dn.SelectedIndex = 0;
            _unit.SelectedIndex = 0;

            _gas.SelectedItemChanged += (s, e) => UpdateResults();
            _dn.SelectedIndexChanged += (s, e) => UpdateResults();
            _unit.SelectedIndexChanged += (s, e) => UpdateResults();
            UpdateResults();

            Load += (s, e) =>
            {
                _scaler = new FormScaler(this, _content);
                _scaler.Limit(logo, 1.4f);
                _scaler.Apply();
            };
        }

        // ================= hesap (önceki sürümle aynı) =================

        private sealed record Row(int DN, double Min, double Max);

        private sealed record Calc(string Gas, double K, Unit Unit, int Selected, double VMax, Row Air, Row[] Rows);

        private Calc? Compute()
        {
            if (_gas.SelectedItem is not ftmfCalibrasyon.Gas g) return null;
            if (_dn.SelectedIndex < 0 || _unit.SelectedItem is not Unit unit) return null;

            double k = g.SpecificGravity;            // FTMF gaz düzeltme katsayısı
            double f = unit.Factor(g.Density);       // Nm³/h → seçilen birim

            var rows = AirRanges.Select(r => new Row(r.DN, r.QMin * k * f, r.QMax * k * f)).ToArray();
            var sel = AirRanges[_dn.SelectedIndex];
            double area = Math.PI * Math.Pow(sel.DN / 2000.0, 2);
            double vMax = (sel.QMax * k / 3600.0) / area;   // m/s, standart şartlarda

            return new Calc(GasPicker.TurkishName(g), k, unit, _dn.SelectedIndex, vMax, new Row(sel.DN, sel.QMin, sel.QMax), rows);
        }

        private void UpdateResults() => _view.SetData(Compute());

        internal static string Fmt(double v)
        {
            double a = Math.Abs(v);
            string f = a >= 1000 ? "#,##0" : a >= 100 ? "#,##0.#" : a >= 10 ? "0.##" : a >= 1 ? "0.###" : "0.####";
            return v.ToString(f, Tr);
        }

        private void CopyResult()
        {
            var c = Compute();
            if (c == null) return;
            var r = c.Rows[c.Selected];
            var sb = new StringBuilder();
            sb.AppendLine($"Akış aralığı — {c.Gas}, DN {r.DN}");
            sb.AppendLine($"Min: {Fmt(r.Min)} {c.Unit.Text}");
            sb.AppendLine($"Maks: {Fmt(r.Max)} {c.Unit.Text}");
            sb.AppendLine($"Gaz K faktörü: {c.K.ToString("0.####", Tr)}");
            sb.AppendLine($"Maks. hız (std. şartlar): {c.VMax.ToString("0.##", Tr)} Nm/s");
            sb.AppendLine("Referans: 0 °C, 1,01325 bar a");
            Clipboard.SetText(sb.ToString());
            _view.Flash("Panoya kopyalandı ✓");
        }

        // ================= sonuç görünümü (tamamı çizim) =================

        private sealed class RangeView : Control
        {
            private Calc? _c;
            private string? _flash;
            private readonly System.Windows.Forms.Timer _flashTimer = new() { Interval = 1800 };
            private readonly List<(RectangleF Rect, int Index)> _hits = new();
            private int _hover = -1;

            public event Action<int>? RowClicked;

            public RangeView()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                BackColor = Page;
                _flashTimer.Tick += (s, e) => { _flashTimer.Stop(); _flash = null; Invalidate(); };
            }

            public void SetData(Calc? c) { _c = c; Invalidate(); }

            public void Flash(string text) { _flash = text; _flashTimer.Stop(); _flashTimer.Start(); Invalidate(); }

            private int HitTest(Point p)
            {
                foreach (var (rect, i) in _hits) if (rect.Contains(p)) return i;
                return -1;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                int h = HitTest(e.Location);
                if (h != _hover) { _hover = h; Cursor = h >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
                base.OnMouseMove(e);
            }

            protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                int h = HitTest(e.Location);
                if (h >= 0) RowClicked?.Invoke(h);
                base.OnMouseClick(e);
            }

            private static GraphicsPath Round(RectangleF r, float rad)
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

            private static void Card(Graphics g, RectangleF r, float rad, Color fill, Color? border = null)
            {
                using var path = Round(r, rad);
                using var b = new SolidBrush(fill);
                g.FillPath(b, path);
                if (border is Color bc) { using var p = new Pen(bc); g.DrawPath(p, path); }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.Clear(Page);
                _hits.Clear();

                float k = Math.Min(Width / 650f, Height / 596f);
                float W = Width;
                Font F(float size, bool bold = false) => new(bold ? "Segoe UI Semibold" : "Segoe UI", size * k, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
                var border = Color.FromArgb(222, 228, 235);
                var caption = Color.FromArgb(120, 135, 152);

                if (_c == null)
                {
                    Card(g, new RectangleF(0.5f, 0.5f, W - 1.5f, Height - 1.5f), 14 * k, Color.White, border);
                    using var f = F(11);
                    using var mb = new SolidBrush(Muted);
                    g.DrawString("Gaz, çap ve birim seçin.", f, mb, 28 * k, 30 * k);
                    return;
                }

                var c = _c;
                var sel = c.Rows[c.Selected];

                // ---- hero: aralık ----
                var hero = new RectangleF(0.5f, 0.5f, W - 1.5f, 168 * k);
                Card(g, hero, 14 * k, BassBlue);
                using (var fc = F(9, true))
                using (var wb = new SolidBrush(Color.FromArgb(185, 210, 228)))
                    g.DrawString($"ÖLÇÜM ARALIĞI · DN {sel.DN} · {c.Gas.ToUpper(Tr)}", fc, wb, 28 * k, 22 * k);

                string minS = Fmt(sel.Min), maxS = Fmt(sel.Max);
                float x = 26 * k, y = 46 * k;
                using (var big = F(34, true))
                using (var mid = F(20))
                using (var unitF = F(14))
                using (var white = new SolidBrush(Color.White))
                using (var soft = new SolidBrush(Color.FromArgb(185, 210, 228)))
                {
                    var fmt = StringFormat.GenericTypographic;
                    fmt.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                    void Put(string s, Font f, Brush b, float dy)
                    {
                        g.DrawString(s, f, b, x, y + dy, fmt);
                        x += g.MeasureString(s, f, PointF.Empty, fmt).Width;
                    }
                    Put(minS, big, white, 0);
                    Put("  –  ", mid, soft, 14 * k);
                    Put(maxS, big, white, 0);
                    Put("  " + c.Unit.Text, unitF, soft, 22 * k);
                }

                // aralık çubuğu: min/maks oranını logaritmik gösterir
                float barY = 122 * k, barX = 28 * k, barW = W - 56 * k, barH = 8 * k;
                using (var track = new SolidBrush(Color.FromArgb(60, 255, 255, 255)))
                using (var tp = Round(new RectangleF(barX, barY, barW, barH), barH / 2)) g.FillPath(track, tp);
                double lo = Math.Log10(c.Rows[0].Min), hi = Math.Log10(c.Rows[^1].Max);
                float sx = barX + (float)((Math.Log10(sel.Min) - lo) / (hi - lo)) * barW;
                float ex = barX + (float)((Math.Log10(sel.Max) - lo) / (hi - lo)) * barW;
                using (var fillB = new SolidBrush(Color.White))
                using (var fp = Round(new RectangleF(sx, barY, Math.Max(ex - sx, barH), barH), barH / 2)) g.FillPath(fillB, fp);
                using (var fs = F(8))
                using (var soft = new SolidBrush(Color.FromArgb(185, 210, 228)))
                {
                    g.DrawString($"DN {c.Rows[0].DN}", fs, soft, barX - 2 * k, barY + 12 * k);
                    var rf = new StringFormat { Alignment = StringAlignment.Far };
                    g.DrawString($"DN {c.Rows[^1].DN}", fs, soft, barX + barW + 2 * k, barY + 12 * k, rf);
                }

                // ---- 4 kutucuk ----
                float ty = 184 * k, th = 84 * k, gap = 12 * k, tw = (W - 3 * gap - 1) / 4f;
                var tiles = new (string Cap, string Val, string Sub)[]
                {
                    ("GAZ K FAKTÖRÜ", c.K.ToString("0.####", Tr), "hava = 1"),
                    ("MAKS. HIZ", c.VMax.ToString("0.#", Tr), "Nm/s (std. şartlar)"),
                    ("ÖLÇÜM ORANI", "1:" + (sel.Max / sel.Min).ToString("0", Tr), "min / maks"),
                    ("HAVA ARALIĞI", $"{Fmt(c.Air.Min)} – {Fmt(c.Air.Max)}", "Nm³/h"),
                };
                for (int i = 0; i < tiles.Length; i++)
                {
                    var r = new RectangleF(0.5f + i * (tw + gap), ty, tw, th);
                    Card(g, r, 12 * k, Color.White, border);
                    using var fc = F(8, true);
                    using var fv = F(i == 3 ? 12.5f : 16, true);
                    using var fsb = F(8);
                    using var cb = new SolidBrush(caption);
                    using var ib = new SolidBrush(Ink);
                    using var mb = new SolidBrush(Muted);
                    var clip = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                    g.DrawString(tiles[i].Cap, fc, cb, new RectangleF(r.X + 14 * k, r.Y + 12 * k, r.Width - 20 * k, 18 * k), clip);
                    g.DrawString(tiles[i].Val, fv, ib, new RectangleF(r.X + 13 * k, r.Y + (i == 3 ? 33 : 29) * k, r.Width - 18 * k, 32 * k), clip);
                    g.DrawString(tiles[i].Sub, fsb, mb, new RectangleF(r.X + 14 * k, r.Y + 60 * k, r.Width - 20 * k, 18 * k), clip);
                }

                // ---- tüm çaplar tablosu (2 sütun bloğu) ----
                var tbl = new RectangleF(0.5f, 284 * k, W - 1.5f, Height - 284 * k - 1);
                Card(g, tbl, 14 * k, Color.White, border);
                using (var fc = F(9, true))
                using (var cb = new SolidBrush(caption))
                    g.DrawString($"TÜM ÇAPLAR · {c.Gas.ToUpper(Tr)} · {c.Unit.Text}", fc, cb, tbl.X + 26 * k, tbl.Y + 18 * k);

                int perCol = (c.Rows.Length + 1) / 2;
                float bx0 = tbl.X + 18 * k, bw = (tbl.Width - 36 * k - 20 * k) / 2f;
                float hy = tbl.Y + 48 * k, rh = Math.Min(24 * k, (tbl.Bottom - 14 * k - hy - 24 * k) / perCol);
                using var fh = F(8, true);
                using var fr = F(9.5f);
                using var frb = F(9.5f, true);
                using var hb = new SolidBrush(caption);
                using var rb = new SolidBrush(Ink);
                using var selFill = new SolidBrush(Color.FromArgb(225, 236, 245));
                using var selText = new SolidBrush(BassBlue);
                using var hovFill = new SolidBrush(Color.FromArgb(243, 246, 250));
                using var linePen = new Pen(Color.FromArgb(236, 240, 244));
                var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
                var left = new StringFormat { LineAlignment = StringAlignment.Center };

                for (int b = 0; b < 2; b++)
                {
                    float bx = bx0 + b * (bw + 20 * k);
                    float c1 = bx + 12 * k, c2 = bx + bw * 0.62f, c3 = bx + bw - 12 * k;
                    var hr = new RectangleF(bx, hy, bw, 22 * k);
                    g.DrawString("ÇAP", fh, hb, new RectangleF(c1, hr.Y, bw, hr.Height), left);
                    g.DrawString("MİN", fh, hb, new RectangleF(bx, hr.Y, c2 - bx, hr.Height), right);
                    g.DrawString("MAKS", fh, hb, new RectangleF(bx, hr.Y, c3 - bx, hr.Height), right);
                    g.DrawLine(linePen, bx, hr.Bottom, bx + bw, hr.Bottom);

                    for (int j = 0; j < perCol; j++)
                    {
                        int i = b * perCol + j;
                        if (i >= c.Rows.Length) break;
                        var row = c.Rows[i];
                        var rr = new RectangleF(bx, hr.Bottom + 2 * k + j * rh, bw, rh);
                        _hits.Add((rr, i));
                        bool isSel = i == c.Selected;
                        if (isSel || i == _hover)
                            using (var p = Round(new RectangleF(rr.X, rr.Y + 1, rr.Width, rr.Height - 2), 6 * k))
                                g.FillPath(isSel ? selFill : hovFill, p);
                        var font = isSel ? frb : fr;
                        g.DrawString($"DN {row.DN}", font, isSel ? selText : rb, new RectangleF(c1, rr.Y, bw, rr.Height), left);
                        g.DrawString(Fmt(row.Min), font, rb, new RectangleF(bx, rr.Y, c2 - bx, rr.Height), right);
                        g.DrawString(Fmt(row.Max), font, rb, new RectangleF(bx, rr.Y, c3 - bx, rr.Height), right);
                    }
                }

                if (_flash != null)
                {
                    using var ff = F(9, true);
                    var sz = g.MeasureString(_flash, ff);
                    var fr2 = new RectangleF(W - sz.Width - 40 * k, 16 * k, sz.Width + 24 * k, sz.Height + 10 * k);
                    Card(g, fr2, 8 * k, Color.FromArgb(34, 139, 94));
                    using var wb = new SolidBrush(Color.White);
                    g.DrawString(_flash, ff, wb, fr2.X + 12 * k, fr2.Y + 5 * k);
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) _flashTimer.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}
