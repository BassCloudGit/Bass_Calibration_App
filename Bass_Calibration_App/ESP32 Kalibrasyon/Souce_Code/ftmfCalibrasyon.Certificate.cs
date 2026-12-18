using System.Diagnostics;

namespace Bass_Calibration_App
{
    /// <summary>Kayıt sonrası kalibrasyon bilgi formu (PDF) üretimi.</summary>
    public partial class ftmfCalibrasyon
    {
        /// <summary>
        /// Kayıt klasörüne &lt;Proje&gt;_SN&lt;Seri&gt;_Kalibrasyon.pdf yazar.
        /// pngBase: kaydedilen grafik dosyalarının uzantısız yolu (tek yön: .png, çift yön: _POS/_NEG, ortalamalı: _S1.._S3).
        /// </summary>
        private string CreateCertificate(string folder, string baseName, string pngBase)
        {
            var curves = new List<CertificatePdf.Curve>();
            string mode;

            if (IsSingleMode())
            {
                mode = "Tek Yönlü";
                TryCollectPointsFromTextboxes(out _, out _);
                curves.Add(MakeCurve("Tek yön", xList, yList,
                    coeffA, coeffB, coeffC, coeffD, coeffE, coeffK1, coeffK2, _singleVSplit, pngBase + ".png"));
            }
            else if (IsThreeSensorMode())
            {
                mode = "Ortalamalı (3 sensör)";
                for (int i = 0; i < _sensors.Length; i++)
                {
                    var s = _sensors[i];
                    curves.Add(MakeCurve($"Sensör {i + 1}", s.X, s.Y, s.A, s.B, s.C, s.D, s.E, s.K1, s.K2, s.VSplit, pngBase + $"_S{i + 1}.png"));
                }
            }
            else
            {
                mode = "Çift Yönlü";
                curves.Add(MakeCurve("Pozitif yön", xListPos, yListPos,
                    coeffApos, coeffBpos, coeffCpos, coeffDpos, coeffEpos, coeffK1pos, coeffK2pos, _posVSplit, pngBase + "_POS.png"));
                curves.Add(MakeCurve("Negatif yön", xListNeg, yListNeg,
                    coeffAneg, coeffBneg, coeffCneg, coeffDneg, coeffEneg, coeffK1neg, coeffK2neg, _negVSplit, pngBase + "_NEG.png"));
            }

            var gas = gasTypeCombo.SelectedItem;
            string gasText = gas == null ? "" :
                GasPicker.TurkishName(gas) == gas.ToString() ? gas.ToString()! : $"{GasPicker.TurkishName(gas)} ({gas})";

            var now = DateTime.Now;
            var info = new CertificatePdf.Info
            {
                Project = projectName ?? "",
                Serial = serialNumber ?? "",
                Mode = mode,
                Gas = gasText,
                Date = now,
                CertNo = $"{baseName}-{now:yyyyMMdd-HHmm}",
                Logo = pictureBox1.Image,
            };

            string path = Path.Combine(folder, baseName + "_Kalibrasyon.pdf");
            CertificatePdf.Save(path, info, curves);
            return path;
        }

        private static CertificatePdf.Curve MakeCurve(string title, IList<double> v, IList<double> u,
            double a, double b, double c, double d, double e, double k1, double k2, double vSplit, string png)
        {
            // voltaja göre sırala (tablo ve grafik aynı düzende olsun)
            var pts = v.Zip(u, (x, y) => (x, y)).OrderBy(p => p.x).ToArray();
            return new CertificatePdf.Curve
            {
                Title = title,
                V = pts.Select(p => p.x).ToArray(),
                U = pts.Select(p => p.y).ToArray(),
                A = a, B = b, C = c, D = d, E = e, K1 = k1, K2 = k2, VSplit = vSplit,
                GraphPng = png,
            };
        }

        private static void OpenFile(string path)
        {
            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show("Dosya açılamadı:\n" + ex.Message); }
        }
    }
}
