using Bass_Calibration_App.classes;
using Bass_Senses_Monitora;
using MathNet.Numerics;
using ScottPlot.WinForms;
using System;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading; 
using System.Windows.Forms;

namespace Bass_Calibration_App
{
    public partial class WGAAKCalibrasyon : Form
    {
        private connectionSettings _connForm;
        private SerialSettings _serial => _connForm?._serial;

        private int _bekleyenSatir = -1;
        private double[] _coeffs = null;

        // Dizi referansları
        private TextBox[] txtDP;
        private TextBox[] txtK;
        private Button[] btnOku;

        // ScottPlot
        private FormsPlot _formsPlot;

        public WGAAKCalibrasyon()
        {
            InitializeComponent();
            _connForm = new connectionSettings(SetConnectionState);
            CommonInit();
        }

        private void CommonInit()
        {
            // eski panelConnect çubuğunu gizle (bağlantı artık imageButtonConnection ile)
            //panelConnect.Visible = false;

            txtDP = new[] { txtDP1, txtDP2, txtDP3, txtDP4, txtDP5 };
            txtK  = new[] { txtK1,  txtK2,  txtK3,  txtK4,  txtK5  };
            btnOku = new[] { btnOku1, btnOku2, btnOku3, btnOku4, btnOku5 };

            _connForm._serial.LineReceived += Serial_LineReceived;

            InitChart();
            YukleMevcutDegerler();
        }

        // =============================================
        // Bağlantı resmine tıkla → connectionSettings aç (FTMF ile aynı)
        // =============================================
        private void imageButtonConnection_Click(object sender, EventArgs e)
        {
            if (_connForm == null || _connForm.IsDisposed)
                _connForm = new connectionSettings(SetConnectionState);

            _connForm.Show();
            _connForm.BringToFront();
        }

        // =============================================
        // Bağlantı durumu değişince resmi güncelle (FTMF ile aynı)
        // =============================================
        public void SetConnectionState(bool connected)
        {
            if (imageButtonConnection.InvokeRequired)
            {
                BeginInvoke(new Action(() => SetConnectionState(connected)));
                return;
            }

            if (connected)
            {
                imageButtonConnection.Image = Properties.Resources.Connected;
                SetDurum("Bağlantı kuruldu.");
            }
            else
            {
                imageButtonConnection.Image = Properties.Resources.Disconnected;
                SetDurum("Bağlantı kesildi.");
            }
        }

        // =============================================
        // Chart
        // =============================================
        private void InitChart()
        {
            _formsPlot = new FormsPlot();
            _formsPlot.Dock = DockStyle.Fill;
            panelChart.Controls.Add(_formsPlot);

            _formsPlot.Plot.Axes.Bottom.Label.Text = "ΔP (mbar)";
            _formsPlot.Plot.Axes.Left.Label.Text = "K";
            _formsPlot.Plot.Title("K Faktörü – ΔP Eğrisi");
            _formsPlot.Refresh();
        }

        private void UpdateChart(double[] dpArr, double[] kArr, double[] coeffs, int degree)
        {
            _formsPlot.Plot.Clear();

            var pts = _formsPlot.Plot.Add.Scatter(dpArr, kArr);
            pts.Color = ScottPlot.Colors.Red;
            pts.MarkerSize = 8;
            pts.LineWidth = 0;
            pts.LegendText = "Kalibrasyon Noktaları";

            double xMin = dpArr.Min() * 0.8;
            double xMax = dpArr.Max() * 1.1;
            int nPts = 50;
            double[] xs = new double[nPts];
            double[] ys = new double[nPts];
            for (int i = 0; i < nPts; i++)
            {
                xs[i] = xMin + i * (xMax - xMin) / (nPts - 1);
                ys[i] = EvalPoly(coeffs, xs[i]);
            }

            var curve = _formsPlot.Plot.Add.Scatter(xs, ys);
            curve.Color = ScottPlot.Colors.RoyalBlue;
            curve.LineWidth = 2;
            curve.MarkerSize = 0;
            curve.LegendText = $"Polinom (derece {degree})";

            _formsPlot.Plot.ShowLegend();

            double yMin = Math.Min(kArr.Min(), ys.Min());
            double yMax = Math.Max(kArr.Max(), ys.Max());
            double yPad = (yMax - yMin) * 0.15 + 0.02;
            _formsPlot.Plot.Axes.SetLimitsY(yMin - yPad, yMax + yPad);

            _formsPlot.Refresh();
        }

        // =============================================
        // Fit butonu
        // =============================================
        private void btnFit_Click(object sender, EventArgs e)
        {
            if (!ToplaNoktalari(out double[] dpArr, out double[] kArr)) return;

            int degree = int.Parse(cmbDegree.Text);
            _coeffs = Fit.Polynomial(dpArr, kArr, degree);

            double[] predicted = dpArr.Select(x => EvalPoly(_coeffs, x)).ToArray();
            double r2 = GoodnessOfFit.RSquared(predicted, kArr);

            lblPolyEq.Text = BuildPolyLabel(_coeffs);
            lblR2.Text = $"R² = {r2:F6}";

            UpdateChart(dpArr, kArr, _coeffs, degree);
            SetDurum("Polinom uydurma tamamlandı.");
        }

        // =============================================
        // ΔP Oku butonları
        // =============================================
        private void BtnOku_Click(object sender, EventArgs e)
        {
            if (_serial == null || !_serial.IsOpen)
            {
                MessageBox.Show("Seri port bağlı değil.");
                return;
            }
            var btn = (Button)sender;
            if      (btn == btnOku1) _bekleyenSatir = 0;
            else if (btn == btnOku2) _bekleyenSatir = 1;
            else if (btn == btnOku3) _bekleyenSatir = 2;
            else if (btn == btnOku4) _bekleyenSatir = 3;
            else if (btn == btnOku5) _bekleyenSatir = 4;
            else return;

            SetDurum($"Nokta {_bekleyenSatir + 1} için ΔP okunuyor...");
            _serial.WriteLine("wgaa_dp_query");
        }

        // =============================================
        // Seri veri geldi
        // =============================================
        private void Serial_LineReceived(object sender, string line)
        {
            if (_bekleyenSatir < 0) return;

            string s = (line ?? "").Trim().Replace(',', '.');
            if (!float.TryParse(s, System.Globalization.NumberStyles.Any,
                                CultureInfo.InvariantCulture, out float dp))
                return;

            int satir = _bekleyenSatir;
            _bekleyenSatir = -1;

            BeginInvoke(new Action(() =>
            {
                txtDP[satir].Text = dp.ToString("F2", CultureInfo.InvariantCulture);
                SetDurum($"Nokta {satir + 1}: ΔP = {dp:F2} mbar okundu.");
            }));
        }

        // =============================================
        // Cihazdan Oku
        // =============================================
        private void btnCihazOku_Click(object sender, EventArgs e)
        {
            if (_serial == null || !_serial.IsOpen)
            {
                MessageBox.Show("Seri port bağlı değil.");
                return;
            }
            _serial.WriteLine("wgaa_k_read");
            SetDurum("Cihazdan K tablosu okunuyor...");
        }

        // =============================================
        // Cihaza Gönder
        // =============================================
        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (_serial == null || !_serial.IsOpen)
            {
                MessageBox.Show("Seri port bağlı değil.");
                return;
            }
            if (_coeffs == null)
            {
                MessageBox.Show("Önce 'Polinom Uydur' butonuna basın.");
                return;
            }

            int degree = int.Parse(cmbDegree.Text);
            var obj = new { mode = 2, degree = degree, coeffs = _coeffs };
            string json = JsonSerializer.Serialize(obj);

            _serial.WriteLine("wgaa_k_save");
            Thread.Sleep(60);
            _serial.WriteLine(json);

            SetDurum("Gönderildi ✓");
            MessageBox.Show($"Polinom katsayıları cihaza gönderildi.\n{BuildPolyLabel(_coeffs)}");
        }

        // =============================================
        // Yardımcı
        // =============================================
        private bool ToplaNoktalari(out double[] dpArr, out double[] kArr)
        {
            var dpList = new System.Collections.Generic.List<double>();
            var kList  = new System.Collections.Generic.List<double>();

            for (int i = 0; i < 5; i++)
            {
                string dpTxt = txtDP[i].Text.Trim().Replace(',', '.');
                string kTxt  = txtK[i].Text.Trim().Replace(',', '.');

                if (string.IsNullOrEmpty(dpTxt) && string.IsNullOrEmpty(kTxt)) continue;

                if (!double.TryParse(dpTxt, System.Globalization.NumberStyles.Any,
                                     CultureInfo.InvariantCulture, out double dp) ||    
                    !double.TryParse(kTxt,  System.Globalization.NumberStyles.Any,
                                     CultureInfo.InvariantCulture, out double k))
                {
                    MessageBox.Show($"Nokta {i + 1}: Geçersiz değer.");
                    dpArr = null; kArr = null;
                    return false;
                }
                dpList.Add(dp);
                kList.Add(k);
            }

            if (dpList.Count < 3)
            {
                MessageBox.Show("En az 3 nokta girilmeli.");
                dpArr = null; kArr = null;
                return false;
            }

            dpArr = dpList.ToArray();
            kArr  = kList.ToArray();
            return true;
        }

        private double EvalPoly(double[] c, double x)
        {
            double result = 0, xPow = 1;
            foreach (var ci in c) { result += ci * xPow; xPow *= x; }
            return result;
        }

        private string BuildPolyLabel(double[] c)
        {
            string s = $"K = {c[0]:F5}";
            if (c.Length > 1) s += $"\n  + {c[1]:F6}·DP";
            if (c.Length > 2) s += $"\n  + {c[2]:F8}·DP²";
            if (c.Length > 3) s += $"\n  + {c[3]:F10}·DP³";
            if (c.Length > 4) s += $"\n  + {c[4]:F12}·DP⁴";
            return s;
        }

        private void YukleMevcutDegerler()
        {
            double[] dpDefault = { 1.0, 2.5, 7.2, 14.0, 28.4 };
            double[] kDefault  = { 0.670, 0.649, 0.667, 0.699, 0.743 };
            for (int i = 0; i < 5; i++)
            {
                txtDP[i].Text = dpDefault[i].ToString("F1", CultureInfo.InvariantCulture);
                txtK[i].Text  = kDefault[i].ToString("F3", CultureInfo.InvariantCulture);
            }
        }

        private void SetDurum(string mesaj)
        {
            if (lblDurum.InvokeRequired)
                BeginInvoke(new Action(() => lblDurum.Text = mesaj));
            else
                lblDurum.Text = mesaj;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_connForm?._serial != null)
                _connForm._serial.LineReceived -= Serial_LineReceived;
            base.OnFormClosed(e);
        }

        private void WGAAKCalibrasyon_Load(object sender, EventArgs e) { }
        private void panelConnect_Paint(object sender, PaintEventArgs e) { }
    }
}
