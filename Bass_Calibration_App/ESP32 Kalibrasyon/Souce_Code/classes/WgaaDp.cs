using System.Drawing.Drawing2D;

namespace Bass_Calibration_App
{
    /// <summary>
    /// WGAA (pitot tipi) fark basınç hesabı.
    /// Cihaz kodu (Bass_WGAA_Measurment.cpp → calculate_velocity) ile aynı bağıntı:
    ///   v = K · √(2·ΔP / ρ_işletme)   →   ΔP = ρ_işletme · (v / K)² / 2   [Pa]
    ///   ρ_işletme = ρ_normal · (P_abs / 1.01325) · (273.15 / T_K)
    ///   Q_gerçek  = Q_normal · (1.01325 / P_abs) · (T_K / 273.15)
    ///   v = Q_gerçek / A_boru
    /// WGAA_DP_Hesap_Sablonu_v2.xlsx (HESAP / PARAMETRELER sayfaları) ile aynı akış.
    /// </summary>
    public static class WgaaDp
    {
        public const double PNormalBar = 1.01325;   // cihaz: P_NORMAL_MBAR = 1013.25
        public const double TNormalK = 273.15;

        /// <summary>
        /// WT PC10D (I2C) fark basınç sensörünün, cihaz yazılımında tanımlı tam skala aralıkları (mbar).
        /// Kaynak: Bass_WGAA_Parameter.cpp → DP_SENSOR_FS_MBAR (her yazılım sürümünde farklı).
        /// </summary>
        public sealed record SensorSet(string Name, double[] RangesMbar)
        {
            public override string ToString() => Name;
        }

        public static readonly SensorSet[] SensorSets =
        {
            new("Standart (HW1.2 SW1.1)", new double[] { 10, 50, 100, 350, 500, 1000 }),
            new("Yüksek basınç (HW1.2 SW1.1 HP)", new double[] { 10, 50, 100, 200, 350, 500, 1000 }),
            new("Düşük ΔP (HW1.2 SW1.1 Low DP)", new double[] { 5, 10, 25, 50, 400, 1000 }),
        };

        /// <summary>Boru tablosu (Sch40 iç çap kabulü) — Excel PARAMETRELER sayfası.</summary>
        public static readonly (int DN, string Inch, double InnerMm)[] Pipes =
        {
            (15, "1/2\"", 15.8), (20, "3/4\"", 20.9), (25, "1\"", 26.6), (32, "1 1/4\"", 35.1),
            (40, "1 1/2\"", 40.9), (50, "2\"", 52.5), (65, "2 1/2\"", 62.7), (80, "3\"", 77.9),
            (100, "4\"", 102.3), (125, "5\"", 128.2), (150, "6\"", 154.1), (200, "8\"", 202.7),
            (250, "10\"", 254.5), (300, "12\"", 303.2), (350, "14\"", 333.4), (400, "16\"", 381.0),
            (450, "18\"", 428.7), (500, "20\"", 477.8), (600, "24\"", 574.6),
        };

        /// <summary>Ex koruma hatırlatması verilecek yanıcı gazlar.</summary>
        public static readonly HashSet<string> Flammable = new(StringComparer.OrdinalIgnoreCase)
        {
            "Natural Gas", "Methane", "BioGas", "Hydrogen", "Propane", "Butane", "Ethane", "Ethylene",
            "Propylene", "Butene", "Butyne", "Pentane", "Allylene", "CarbonMonoxide", "Deuterium", "Silane",
        };

        public const double HighStaticPressureBarG = 20;   // Excel PARAMETRELER!C10

        public enum Basis { Normal, Actual, Mass, Velocity }

        /// <summary>Maksimum değer birimi: debi (normal / gerçek / kütle; h–dk–s) veya hız.</summary>
        public sealed record Unit(string Text, Basis Basis, double PerHour)
        {
            public override string ToString() => Text;
            public bool IsVelocity => Basis == Basis.Velocity;
        }

        public static readonly Unit[] Units =
        {
            new("Nm³/h", Basis.Normal, 1), new("Nm³/dk", Basis.Normal, 60), new("Nm³/s", Basis.Normal, 3600),
            new("m³/h (gerçek)", Basis.Actual, 1), new("m³/dk (gerçek)", Basis.Actual, 60), new("m³/s (gerçek)", Basis.Actual, 3600),
            new("kg/h", Basis.Mass, 1), new("kg/dk", Basis.Mass, 60), new("kg/s", Basis.Mass, 3600),
            new("m/s (hız)", Basis.Velocity, 1),
        };

        public sealed class Input
        {
            public double RhoNormal;     // kg/Nm³
            public double PressureBarG;  // bar g
            public double TempC;         // °C
            public double K;             // correction_factor
            public double MaxValue;      // MaxUnit cinsinden maksimum debi / hız
            public Unit MaxUnit = Units[0];
            public double InnerMm = double.NaN;   // mm (hız girildiyse boş olabilir)
            public double Safety;        // sensör aralığı emniyet katsayısı
            public SensorSet Sensors = SensorSets[0];
        }

        public sealed class Result
        {
            public double PAbsBar, RhoOp, AreaM2, Velocity, DpMbar;
            public double QActM3h, QNormNm3h, MassKgH;   // boru çapı yoksa (hız girişi) NaN
            public double? Range;        // önerilen kademe (null = aralık dışı)
            public double RequiredMbar;  // ΔP × emniyet
            public bool HasFlow => double.IsFinite(QActM3h);
        }

        public static Result Compute(Input i)
        {
            double pAbs = i.PressureBarG + PNormalBar;
            double tK = i.TempC + TNormalK;
            double rho = i.RhoNormal * (pAbs / PNormalBar) * (TNormalK / tK);
            double area = i.InnerMm > 0 ? Math.PI / 4 * Math.Pow(i.InnerMm / 1000.0, 2) : double.NaN;
            double normToAct = (PNormalBar / pAbs) * (tK / TNormalK);   // Nm³ → işletme m³

            double v, qAct;
            switch (i.MaxUnit.Basis)
            {
                case Basis.Velocity:
                    v = i.MaxValue;
                    qAct = v * area * 3600.0;                       // çap yoksa NaN
                    break;
                case Basis.Actual:
                    qAct = i.MaxValue * i.MaxUnit.PerHour;
                    v = qAct / 3600.0 / area;
                    break;
                case Basis.Mass:
                    qAct = i.MaxValue * i.MaxUnit.PerHour / i.RhoNormal * normToAct;   // kg/h → Nm³/h → m³/h
                    v = qAct / 3600.0 / area;
                    break;
                default:
                    qAct = i.MaxValue * i.MaxUnit.PerHour * normToAct;
                    v = qAct / 3600.0 / area;
                    break;
            }

            double qNorm = qAct / normToAct;
            double dpPa = rho * Math.Pow(v / i.K, 2) / 2;
            double dp = dpPa / 100.0;
            double need = dp * i.Safety;
            double? range = i.Sensors.RangesMbar.Cast<double?>().FirstOrDefault(r => r >= need);
            return new Result
            {
                PAbsBar = pAbs, RhoOp = rho, AreaM2 = area, Velocity = v,
                QActM3h = qAct, QNormNm3h = qNorm, MassKgH = qNorm * i.RhoNormal,
                DpMbar = dp, Range = range, RequiredMbar = need,
            };
        }

        public static List<string> Warnings(Input i, Result r, string gasName)
        {
            var w = new List<string>();
            if (r.Range == null)
                w.Add($"ΔP × emniyet ({r.RequiredMbar:N0} mbar) en büyük PC10D aralığını ({i.Sensors.RangesMbar[^1]:N0} mbar) aşıyor.");
            else if (r.DpMbar > r.Range)
                w.Add("Maksimum ΔP seçilen sensör aralığını aşıyor.");
            if (i.PressureBarG >= HighStaticPressureBarG)
                w.Add("Yüksek statik basınç: sensörün statik basınç dayanımını kontrol edin (min. 100 bar).");
            if (Flammable.Contains(gasName))
                w.Add("Yanıcı gaz: Ex koruma (Ex db) gerekli.");
            return w;
        }
    }

    /// <summary>Giriş sayfasındaki WGAA kartı için çizim (borudaki pitot sondası + ΔP transmitteri).</summary>
    internal static class WgaaIllustration
    {
        /// <summary>
        /// Kart görseli: gömülü ürün fotoğrafı (Resources\wgaa_product.png, bass.com.tr ürün sayfasından).
        /// Bulunamazsa çizilmiş illüstrasyona düşer.
        /// </summary>
        public static Image Photo()
        {
            try
            {
                var asm = typeof(WgaaIllustration).Assembly;
                var name = asm.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith("wgaa_product.png", StringComparison.OrdinalIgnoreCase));
                if (name != null)
                {
                    using var s = asm.GetManifestResourceStream(name)!;
                    using var img = Image.FromStream(s);
                    return new Bitmap(img);   // akış kapansa da görüntü geçerli kalsın
                }
            }
            catch { }
            return Create();
        }

        public static Bitmap Create(int w = 640, int h = 560)
        {
            var bmp = new Bitmap(w, h);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var blue = Color.FromArgb(29, 77, 109);
            var steel1 = Color.FromArgb(222, 229, 237);
            var steel2 = Color.FromArgb(168, 182, 198);

            // boru
            var pipe = new RectangleF(30, 300, w - 60, 170);
            using (var lg = new LinearGradientBrush(pipe, steel2, steel1, LinearGradientMode.Vertical) { WrapMode = WrapMode.TileFlipX })
            {
                var blend = new ColorBlend { Colors = new[] { steel2, Color.White, steel1, steel2 }, Positions = new[] { 0f, 0.25f, 0.6f, 1f } };
                lg.InterpolationColors = blend;
                g.FillRectangle(lg, pipe);
            }
            using (var pen = new Pen(Color.FromArgb(130, 146, 164), 3)) { g.DrawLine(pen, pipe.Left, pipe.Top, pipe.Right, pipe.Top); g.DrawLine(pen, pipe.Left, pipe.Bottom, pipe.Right, pipe.Bottom); }
            // flanşlar
            using (var fb = new SolidBrush(Color.FromArgb(150, 165, 182)))
            {
                g.FillRectangle(fb, pipe.Left - 6, pipe.Top - 18, 22, pipe.Height + 36);
                g.FillRectangle(fb, pipe.Right - 16, pipe.Top - 18, 22, pipe.Height + 36);
            }

            // akış okları
            using (var ap = new Pen(Color.FromArgb(120, 41, 128, 185), 7) { CustomEndCap = new AdjustableArrowCap(3.2f, 3.2f) })
            {
                foreach (var y in new[] { 340f, 385f, 430f })
                {
                    g.DrawLine(ap, 80, y, 220, y);
                    g.DrawLine(ap, w - 230, y, w - 90, y);
                }
            }

            // sonda (averaging pitot) – boruyu dikey keser
            float cx = w / 2f;
            var probe = new RectangleF(cx - 16, 190, 32, 270);
            using (var pb = new LinearGradientBrush(probe, Color.FromArgb(120, 134, 150), Color.FromArgb(215, 222, 230), LinearGradientMode.Horizontal))
                FillRound(g, pb, probe, 8);
            using (var hole = new SolidBrush(blue))
                for (int k = 0; k < 4; k++) g.FillEllipse(hole, cx - 6, 322 + k * 36, 12, 12);

            // boyun + transmitter kafası
            using (var nb = new SolidBrush(Color.FromArgb(150, 165, 182))) g.FillRectangle(nb, cx - 22, 160, 44, 40);
            var head = new RectangleF(cx - 120, 40, 240, 130);
            using (var hb = new LinearGradientBrush(head, Color.FromArgb(48, 111, 152), blue, LinearGradientMode.Vertical))
                FillRound(g, hb, head, 22);
            // ekran
            var lcd = new RectangleF(head.X + 26, head.Y + 26, head.Width - 52, 78);
            using (var lb = new SolidBrush(Color.FromArgb(232, 244, 250))) FillRound(g, lb, lcd, 10);
            using (var f = new Font("Segoe UI Semibold", 34f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var tb = new SolidBrush(blue))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("ΔP", f, tb, lcd, sf);
            return bmp;
        }

        private static void FillRound(Graphics g, Brush b, RectangleF r, float rad)
        {
            using var p = new GraphicsPath();
            float d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            g.FillPath(b, p);
        }
    }
}
