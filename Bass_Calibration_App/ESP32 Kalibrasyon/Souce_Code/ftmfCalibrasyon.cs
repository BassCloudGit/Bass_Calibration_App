using Bass_Calibration_App.classes;
using Bass_Senses_Monitora;
using ClosedXML.Excel;
using MathNet.Numerics.LinearRegression;
using ScottPlot;
using ScottPlot.ArrowShapes;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;

namespace Bass_Calibration_App
{
    public partial class ftmfCalibrasyon : Form
    {
        private TextBox[] velocityBoxes;
        private TextBox[] voltageBoxes;

        // --- Active (current) coefficients (used by plot title/debug etc.)
        public double coeffA, coeffB, coeffC, coeffD, coeffE, coeffK1, coeffK2;

        // --- Bidirectional: Positive coefficients
        public double coeffApos, coeffBpos, coeffCpos, coeffDpos, coeffEpos, coeffK1pos, coeffK2pos;

        // --- Bidirectional: Negative coefficients
        public double coeffAneg, coeffBneg, coeffCneg, coeffDneg, coeffEneg, coeffK1neg, coeffK2neg;

        // --- Flags to ensure both sides are calibrated before sending/saving
        private bool _posCalDone = false;
        private bool _negCalDone = false;

        private const double DefaultSingleSplit = 4.0;
        private const double DefaultBiSplit = 5.5;
        private const double SingleBlendHalfWidth = 0.10;
        private const double BiBlendHalfWidth = 0.05;

        private double _singleVSplit = DefaultSingleSplit;
        private double _posVSplit = DefaultBiSplit;
        private double _negVSplit = DefaultBiSplit;

        // --- Store points per direction (so switching combobox loads correct data)
        private readonly List<double> xListPos = new();
        private readonly List<double> yListPos = new();
        private readonly List<double> xListNeg = new();
        private readonly List<double> yListNeg = new();

        // ==========================================================
        // 3 SENSÖR MODU - her sensör için ayrı kalibrasyon deposu
        // (çift yön mantığının 3'lü hali: POS/NEG yerine S1/S2/S3)
        // ==========================================================
        private sealed class SensorCal
        {
            public double A, B, C, D, E, K1, K2;
            public double VSplit = DefaultBiSplit;
            public readonly List<double> X = new();
            public readonly List<double> Y = new();
            public bool Done;
        }

        private readonly SensorCal[] _sensors =
        {
            new SensorCal(),
            new SensorCal(),
            new SensorCal(),
        };

        // --- Temporary (current visible) points used by calibration and saving (single mode)
        private readonly List<double> xList = new();
        private readonly List<double> yList = new();

        private Size originalFormSize;
        public string projectName;

        private connectionSettings _connForm;
        private SerialSettings _serial;

        // ScottPlot control
        private FormsPlot _formsPlot;

        public ftmfCalibrasyon()
        {
            InitializeComponent();

            this.Load += ftmfCalibrasyonForm_Load;
            this.FormClosed += ftmfCalibrasyonForm_FormClosed;

            singleDirection.CheckedChanged += singleDirection_CheckedChanged;
            bidirectional.CheckedChanged += bidirectional_CheckedChanged;
            threeSensor.CheckedChanged += threeSensor_CheckedChanged;
        }

        // ==== Models ====
        public class Gas
        {
            public string Name { get; set; }
            public double ThermalConductivity { get; set; }
            public double Density { get; set; }
            public double SpecificGravity { get; set; }
            public double MolarMass { get; set; }
            public int Id { get; set; }
            public override string ToString() => Name;
        }

        public class CalibrationCoefficients
        {
            public double A { get; set; }
            public double B { get; set; }
            public double C { get; set; }
            public double D { get; set; }
            public double E { get; set; }
            public double VSplit { get; set; }
            public double calibrationSplit { get; set; }
            public double XMax { get; set; }
            public double YAtMax { get; set; }
            public double k1 { get; set; }
            public double k2 { get; set; }
        }

        public class CalibrationPackage
        {
            public CalibrationCoefficients Calibration { get; set; }
            public Gas SelectedGas { get; set; }
        }

        public class CalibrationPackageBi
        {
            public CalibrationCoefficients CalibrationPos { get; set; }
            public CalibrationCoefficients CalibrationNeg { get; set; }
            public Gas SelectedGas { get; set; }
        }

        // 3 sensörün katsayıları tek pakette
        public class CalibrationPackageTri
        {
            public CalibrationCoefficients Sensor1 { get; set; }
            public CalibrationCoefficients Sensor2 { get; set; }
            public CalibrationCoefficients Sensor3 { get; set; }
            public Gas SelectedGas { get; set; }
        }

        // 3 sensör proje kaydı (save/load)
        // Her sensör, tek yön projesiyle (CalibrationProjectSingle) birebir aynı yapıda.
        public class SensorProject
        {
            public double VSplit { get; set; }
            public List<double> Voltages { get; set; } = new();
            public List<double> Velocities { get; set; } = new();
            public double A { get; set; }
            public double B { get; set; }
            public double C { get; set; }
            public double D { get; set; }
            public double E { get; set; }
            public double K1 { get; set; }
            public double K2 { get; set; }
        }

        public class CalibrationProjectThree
        {
            public List<SensorProject> Sensors { get; set; } = new();
            public int? SelectedGasId { get; set; }
            public string SelectedGasName { get; set; }
        }

        // --- Project save/load JSON models ---
        public class CalibrationProjectSingle
        {
            public double VSplit { get; set; }
            public List<double> Voltages { get; set; } = new();
            public List<double> Velocities { get; set; } = new();
            public double A { get; set; }
            public double B { get; set; }
            public double C { get; set; }
            public double D { get; set; }
            public double E { get; set; }
            public double K1 { get; set; }
            public double K2 { get; set; }
            public int? SelectedGasId { get; set; }
            public string SelectedGasName { get; set; }
        }

        public class CalibrationProjectBi
        {
            public double VSplit { get; set; }
            public double? VSplitPos { get; set; }
            public double? VSplitNeg { get; set; }
            public List<double> VoltagesPos { get; set; } = new();
            public List<double> VelocitiesPos { get; set; } = new();
            public List<double> VoltagesNeg { get; set; } = new();
            public List<double> VelocitiesNeg { get; set; } = new();

            public double Apos { get; set; }
            public double Bpos { get; set; }
            public double Cpos { get; set; }
            public double Dpos { get; set; }
            public double Epos { get; set; }
            public double K1pos { get; set; }
            public double K2pos { get; set; }

            public double Aneg { get; set; }
            public double Bneg { get; set; }
            public double Cneg { get; set; }
            public double Dneg { get; set; }
            public double Eneg { get; set; }
            public double K1neg { get; set; }
            public double K2neg { get; set; }

            public int? SelectedGasId { get; set; }
            public string SelectedGasName { get; set; }
        }

        private List<Gas> gases;

        // ==========================
        // Load / UI init
        // ==========================
        private void ftmfCalibrasyonForm_Load(object sender, EventArgs e)
        {
            gases = LoadGasList("gases.json");
            gases = LoadGasList("gases.json");
            gasTypeCombo.DataSource = gases;
            gasTypeCombo.DisplayMember = "Name";

            _connForm = new connectionSettings(this);
            _serial = _connForm._serial;

            _serial.ConnectionChanged += (s, c) => BeginInvoke(new Action(() => SetConnectionState(c)));
            _serial.LineReceived += Serial_LineReceived;

            velocityBoxes = new TextBox[] {
                velocityvalueBox1, velocityvalueBox2, velocityvalueBox3, velocityvalueBox4, velocityvalueBox5,
                velocityvalueBox6, velocityvalueBox7, velocityvalueBox8, velocityvalueBox9, velocityvalueBox10,
                velocityvalueBox11, velocityvalueBox12, velocityvalueBox13, velocityvalueBox14, velocityvalueBox15,
                velocityvalueBox16, velocityvalueBox17, velocityvalueBox18, velocityvalueBox19, velocityvalueBox20
            };

            voltageBoxes = new TextBox[] {
                voltvalueBox1, voltvalueBox2, voltvalueBox3, voltvalueBox4, voltvalueBox5,
                voltvalueBox6, voltvalueBox7, voltvalueBox8, voltvalueBox9, voltvalueBox10,
                voltvalueBox11, voltvalueBox12, voltvalueBox13, voltvalueBox14, voltvalueBox15,
                voltvalueBox16, voltvalueBox17, voltvalueBox18, voltvalueBox19, voltvalueBox20
            };

            for (int i = 0; i < velocityBoxes.Length; i++)
            {
                velocityBoxes[i].Tag = i;
                velocityBoxes[i].KeyDown += VelBox_KeyDown;
            }

            originalFormSize = this.ClientSize;

            directionCombo.Visible = false;

            // === Direction combobox init ===
            directionCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            directionCombo.Items.Clear();
            directionCombo.Items.Add("Positive");
            directionCombo.Items.Add("Negative");
            directionCombo.SelectedIndex = 0;
            directionCombo.SelectedIndexChanged += directionCombo_SelectedIndexChanged;


            UpdateDirectionComboUI();
        }

        private List<Gas> LoadGasList(string filePath)
        {
            try
            {
                string json;

                if (File.Exists(filePath))
                {
                    json = File.ReadAllText(filePath);
                }
                else
                {
                    var assembly = Assembly.GetExecutingAssembly();
                    var resourceName = assembly
                        .GetManifestResourceNames()
                        .FirstOrDefault(name => name.EndsWith(".gases.json", StringComparison.OrdinalIgnoreCase));

                    if (resourceName is null)
                        return new List<Gas>();

                    using var stream = assembly.GetManifestResourceStream(resourceName);
                    if (stream is null)
                        return new List<Gas>();

                    using var reader = new StreamReader(stream);
                    json = reader.ReadToEnd();
                }

                return JsonSerializer.Deserialize<List<Gas>>(json) ?? new List<Gas>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gaz listesi yüklenemedi: " + ex.Message);
                return new List<Gas>();
            }
        }

        // Kayıtlı projedeki gazı önce adıyla bul; gaz ID'leri değişmiş olabilir.
        private Gas FindSavedGas(int? id, string name)
        {
            if (gases == null) return null;
            if (!string.IsNullOrEmpty(name))
            {
                var byName = gases.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (byName != null) return byName;
            }
            return id.HasValue ? gases.FirstOrDefault(x => x.Id == id.Value) : null;
        }

        // ==========================
        // Connection
        // ==========================
        private void imageButtonConnection_Click(object sender, EventArgs e)
        {
            if (_connForm == null || _connForm.IsDisposed)
                _connForm = new connectionSettings(this);

            _connForm.Show();
            _connForm.BringToFront();
        }

        public void SetConnectionState(bool connected)
        {
            if (connected)
            {
                imageButtonConnection.Image = Properties.Resources.Connected;
                imageButtonConnection.Text = "Connected";
            }
            else
            {
                imageButtonConnection.Image = Properties.Resources.Disconnected;
                imageButtonConnection.Text = "Disconnected";
            }
        }

        // ==========================
        // Serial reading
        // ==========================
        int aktifIndex = -1;

        private void VelBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            var aktifBox = (TextBox)sender;
            aktifIndex = (int)aktifBox.Tag;

            if (_serial != null && _serial.IsOpen)
            {
                // 3 sensör modunda seçili sensöre göre query1/query2/query3 gönder,
                // ESP buna göre AN1/AN2/AN3 kanalını okur. Tekli modda düz "query".
                if (IsThreeSensorMode())
                    SendCommandToEsp32($"query{GetSelectedSensorIndex() + 1}");
                else
                    SendCommandToEsp32("query");
            }
            else
                MessageBox.Show("Seri port açık değil.");

            e.SuppressKeyPress = true;
        }

        private void Serial_LineReceived(object sender, string line)
        {
            string s = (line ?? "").Trim().Replace(',', '.');

            if (!float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out float voltageValue))
            {
                Debug.WriteLine($"Geçersiz float veri alındı: {s}");
                return;
            }

            BeginInvoke(new Action(() =>
            {
                if (aktifIndex >= 0 && aktifIndex < voltageBoxes.Length)
                    voltageBoxes[aktifIndex].Text = voltageValue.ToString("F4", CultureInfo.InvariantCulture);
            }));
        }

        private void SendCommandToEsp32(string command)
        {
            try
            {
                if (_serial != null && _serial.IsOpen)
                    _serial.WriteLine(command);
                else
                    MessageBox.Show("Seri port açık değil.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // ==========================
        // UI Mode
        // ==========================
        private void UpdateDirectionComboUI()
        {
            bool isSingle = singleDirection.Checked;
            directionCombo.Visible = !isSingle;   // çift yön VE 3 sensör modunda görünür
            directionCombo.Enabled = !isSingle;
            RebuildDirectionCombo();
        }

        // directionCombo içeriğini moda göre doldurur:
        //   - Çift yön  -> Positive / Negative
        //   - 3 Sensör  -> Sensör 1 / Sensör 2 / Sensör 3
        private void RebuildDirectionCombo()
        {
            if (directionCombo == null) return;

            // programatik doldurma sırasında seçim olayını tetikleme
            directionCombo.SelectedIndexChanged -= directionCombo_SelectedIndexChanged;
            directionCombo.Items.Clear();

            if (IsThreeSensorMode())
            {
                directionCombo.Items.Add("Sensör 1");
                directionCombo.Items.Add("Sensör 2");
                directionCombo.Items.Add("Sensör 3");
            }
            else
            {
                directionCombo.Items.Add("Positive");
                directionCombo.Items.Add("Negative");
            }

            if (directionCombo.Items.Count > 0)
                directionCombo.SelectedIndex = 0;

            directionCombo.SelectedIndexChanged += directionCombo_SelectedIndexChanged;
        }

        private void singleDirection_CheckedChanged(object sender, EventArgs e)
        {
            if (singleDirection.Checked)
            {
                _posCalDone = false;
                _negCalDone = false;
            }
            UpdateDirectionComboUI();
        }

        private void bidirectional_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDirectionComboUI();
        }

        private void threeSensor_CheckedChanged(object sender, EventArgs e)
        {
            if (!threeSensor.Checked) return;   // sadece bu mod seçildiğinde uygula
            UpdateDirectionComboUI();
            OnSensorComboChanged();             // görünümü Sensör 1'e senkronla
        }

        // ==========================
        // Direction selection logic
        // ==========================
        private enum BiDirSide { Positive, Negative }

        private bool IsSingleMode() => singleDirection.Checked;

        private bool IsThreeSensorMode() => threeSensor.Checked;

        // directionCombo'daki seçili sensör (0,1,2)
        private int GetSelectedSensorIndex()
        {
            int i = directionCombo?.SelectedIndex ?? 0;
            return (i < 0 || i > 2) ? 0 : i;
        }

        private BiDirSide GetSelectedBiDirSide()
        {
            var txt = (directionCombo?.SelectedItem?.ToString() ?? directionCombo?.Text ?? "Positive").Trim();
            if (txt.Equals("Negative", StringComparison.OrdinalIgnoreCase) ||
                txt.Equals("Negatif", StringComparison.OrdinalIgnoreCase) ||
                txt.Equals("-", StringComparison.OrdinalIgnoreCase))
                return BiDirSide.Negative;
            return BiDirSide.Positive;
        }

        private void directionCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsThreeSensorMode())
            {
                OnSensorComboChanged();
                return;
            }

            if (IsSingleMode()) return;

            var side = GetSelectedBiDirSide();

            if (side == BiDirSide.Positive && !_posCalDone)
            {
                ClearForm();
                grapPanel.Controls.Clear();
                return;
            }
            if (side == BiDirSide.Negative && !_negCalDone)
            {
                ClearForm();
                grapPanel.Controls.Clear();
                return;
            }

            FillFormFromStoredSide(side);
            LoadActiveCoefficientsFromSide(side);
            PlotFromCurrentTextboxesOnly();
        }

        private void FillFormFromStoredSide(BiDirSide side)
        {
            ClearForm();

            List<double> xs = (side == BiDirSide.Positive) ? xListPos : xListNeg;
            List<double> ys = (side == BiDirSide.Positive) ? yListPos : yListNeg;

            int n = Math.Min(voltageBoxes.Length, Math.Min(xs.Count, ys.Count));
            for (int i = 0; i < n; i++)
            {
                voltageBoxes[i].Text = xs[i].ToString("0.####", CultureInfo.InvariantCulture);
                velocityBoxes[i].Text = ys[i].ToString("0.####", CultureInfo.InvariantCulture);
            }
        }

        private void LoadActiveCoefficientsFromSide(BiDirSide side)
        {
            if (side == BiDirSide.Positive)
            {
                coeffA = coeffApos; coeffB = coeffBpos; coeffC = coeffCpos; coeffD = coeffDpos; coeffE = coeffEpos;
                coeffK1 = coeffK1pos; coeffK2 = coeffK2pos;
            }
            else
            {
                coeffA = coeffAneg; coeffB = coeffBneg; coeffC = coeffCneg; coeffD = coeffDneg; coeffE = coeffEneg;
                coeffK1 = coeffK1neg; coeffK2 = coeffK2neg;
            }
        }

        private double GetCurrentVSplit()
        {
            if (IsSingleMode())
                return _singleVSplit;

            if (IsThreeSensorMode())
                return _sensors[GetSelectedSensorIndex()].VSplit;

            return GetSelectedBiDirSide() == BiDirSide.Positive ? _posVSplit : _negVSplit;
        }

        private void SetCurrentVSplit(double vSplit)
        {
            if (IsSingleMode())
            {
                _singleVSplit = vSplit;
                return;
            }

            if (IsThreeSensorMode())
            {
                _sensors[GetSelectedSensorIndex()].VSplit = vSplit;
                return;
            }

            if (GetSelectedBiDirSide() == BiDirSide.Positive)
                _posVSplit = vSplit;
            else
                _negVSplit = vSplit;
        }

        private double GetBlendHalfWidth()
            => IsSingleMode() ? SingleBlendHalfWidth : BiBlendHalfWidth;

        private void StoreCurrentCoefficientsToSelectedSide()
        {
            var side = GetSelectedBiDirSide();

            if (side == BiDirSide.Positive)
            {
                coeffApos = coeffA; coeffBpos = coeffB; coeffCpos = coeffC; coeffDpos = coeffD; coeffEpos = coeffE;
                coeffK1pos = coeffK1; coeffK2pos = coeffK2;
                _posCalDone = true;
            }
            else
            {
                coeffAneg = coeffA; coeffBneg = coeffB; coeffCneg = coeffC; coeffDneg = coeffD; coeffEneg = coeffE;
                coeffK1neg = coeffK1; coeffK2neg = coeffK2;
                _negCalDone = true;
            }
        }

        private void StoreCurrentPointsToSelectedSide(double[] X, double[] Y)
        {
            var side = GetSelectedBiDirSide();

            if (side == BiDirSide.Positive)
            {
                xListPos.Clear(); yListPos.Clear();
                xListPos.AddRange(X);
                yListPos.AddRange(Y);
                _posCalDone = true;
            }
            else
            {
                xListNeg.Clear(); yListNeg.Clear();
                xListNeg.AddRange(X);
                yListNeg.AddRange(Y);
                _negCalDone = true;
            }
        }

        // ==========================
        // 3 Sensör - yön/sensör seçim mantığı
        // ==========================
        private void OnSensorComboChanged()
        {
            int idx = GetSelectedSensorIndex();
            var s = _sensors[idx];

            // Henüz kalibre edilmemiş sensör seçilince formu temizle
            if (!s.Done)
            {
                ClearForm();
                grapPanel.Controls.Clear();
                return;
            }

            FillFormFromSensor(idx);
            LoadActiveCoefficientsFromSensor(idx);
            PlotFromCurrentTextboxesOnly();
        }

        private void FillFormFromSensor(int idx)
        {
            ClearForm();

            var s = _sensors[idx];
            int n = Math.Min(voltageBoxes.Length, Math.Min(s.X.Count, s.Y.Count));
            for (int i = 0; i < n; i++)
            {
                voltageBoxes[i].Text = s.X[i].ToString("0.####", CultureInfo.InvariantCulture);
                velocityBoxes[i].Text = s.Y[i].ToString("0.####", CultureInfo.InvariantCulture);
            }
        }

        private void LoadActiveCoefficientsFromSensor(int idx)
        {
            var s = _sensors[idx];
            coeffA = s.A; coeffB = s.B; coeffC = s.C; coeffD = s.D; coeffE = s.E;
            coeffK1 = s.K1; coeffK2 = s.K2;
        }

        private void StoreCurrentCalibrationToSensor(int idx, double[] X, double[] Y)
        {
            var s = _sensors[idx];
            s.A = coeffA; s.B = coeffB; s.C = coeffC; s.D = coeffD; s.E = coeffE;
            s.K1 = coeffK1; s.K2 = coeffK2;

            s.X.Clear(); s.X.AddRange(X);
            s.Y.Clear(); s.Y.AddRange(Y);
            s.Done = true;
        }

        // ==========================
        // Calibration helpers
        // ==========================
        private bool TryCollectPointsFromTextboxes(out double[] X, out double[] Y)
        {
            xList.Clear(); yList.Clear();

            for (int i = 0; i < voltageBoxes.Length; i++)
            {
                var sx = voltageBoxes[i].Text?.Trim().Replace(',', '.');
                var sy = velocityBoxes[i].Text?.Trim().Replace(',', '.');

                if (double.TryParse(sx, NumberStyles.Any, CultureInfo.InvariantCulture, out double vx) &&
                    double.TryParse(sy, NumberStyles.Any, CultureInfo.InvariantCulture, out double vy))
                {
                    xList.Add(vx);
                    yList.Add(vy);
                }
            }

            if (xList.Count < 5)
            {
                X = Array.Empty<double>();
                Y = Array.Empty<double>();
                return false;
            }

            var sorted = xList.Select((x, i) => new { X = x, Y = yList[i] }).OrderBy(p => p.X).ToArray();
            X = sorted.Select(p => p.X).ToArray();
            Y = sorted.Select(p => p.Y).ToArray();
            return true;
        }

        private (double A, double B, double C, double D, double E) FitPoly4(double[] X, double[] Y)
        {
            var c = MathNet.Numerics.Fit.Polynomial(X, Y, 4, DirectRegressionMethod.QR);
            // c: [E, D, C, B, A]
            return (c[4], c[3], c[2], c[1], c[0]);
        }

        private bool TryFitExp(double[] X, double[] Y, double vSplit, out double k1, out double k2)
        {
            var idx = Enumerable.Range(0, X.Length).Where(i => X[i] < vSplit && Y[i] > 0).ToArray();
            if (idx.Length < 2)
            {
                k1 = 0; k2 = 0;
                return false;
            }

            double[] Xexp = idx.Select(i => X[i]).ToArray();
            double[] Yexp = idx.Select(i => Math.Max(Y[i], 1e-6)).ToArray();
            double[] lnY = Yexp.Select(v => Math.Log(v)).ToArray();
            (double c0, double m0) = MathNet.Numerics.Fit.Line(Xexp, lnY);
            k1 = Math.Exp(c0);
            k2 = m0;
            return true;
        }

        private bool TryFindBestSplit(double[] X, double[] Y, double fallbackSplit, out double bestSplit)
        {
            bestSplit = fallbackSplit;

            if (X.Length < 9 || Y.Length < 9)
                return false;

            double bestScore = double.PositiveInfinity;
            bool found = false;

            for (int i = 4; i <= X.Length - 5; i++)
            {
                double candidate = X[i];

                if (!TryFitExp(X, Y, candidate, out double k1, out double k2))
                    continue;

                var idxLow = Enumerable.Range(0, X.Length).Where(j => X[j] < candidate && Y[j] > 0).ToArray();
                var idxHigh = Enumerable.Range(0, X.Length).Where(j => X[j] >= candidate).ToArray();

                if (idxLow.Length < 4 || idxHigh.Length < 5)
                    continue;

                double[] xHigh = idxHigh.Select(j => X[j]).ToArray();
                double[] yHigh = idxHigh.Select(j => Y[j]).ToArray();
                var poly = FitPoly4(xHigh, yHigh);

                double lowRmse = Math.Sqrt(idxLow
                    .Select(j => Math.Pow(k1 * Math.Exp(k2 * X[j]) - Y[j], 2))
                    .Average());

                double highRmse = Math.Sqrt(idxHigh
                    .Select(j => Math.Pow(Poly(poly.A, poly.B, poly.C, poly.D, poly.E, X[j]) - Y[j], 2))
                    .Average());

                double rmse = Math.Sqrt((lowRmse * lowRmse + highRmse * highRmse) / 2.0);
                double yExpAtSplit = k1 * Math.Exp(k2 * candidate);
                double yPolyAtSplit = Poly(poly.A, poly.B, poly.C, poly.D, poly.E, candidate);
                double continuityGap = Math.Abs(yExpAtSplit - yPolyAtSplit);

                double expSlope = k2 * yExpAtSplit;
                double polySlope = dPoly(poly.A, poly.B, poly.C, poly.D, candidate);
                double slopeGap = Math.Abs(expSlope - polySlope);

                double score = rmse + 0.15 * continuityGap + 0.03 * slopeGap;
                if (score < bestScore)
                {
                    bestScore = score;
                    bestSplit = candidate;
                    found = true;
                }
            }

            return found;
        }

        // ==========================
        // CALIBRATE button
        // ==========================
        private void imageCalibrationButton_Click(object sender, EventArgs e)
        {
            if (!TryCollectPointsFromTextboxes(out double[] X, out double[] Y))
            {
                MessageBox.Show("En az 5 nokta gerekir.");
                return;
            }

            double fallbackSplit = IsSingleMode() ? DefaultSingleSplit : DefaultBiSplit;
            double vSplit = TryFindBestSplit(X, Y, fallbackSplit, out double bestSplit)
                ? bestSplit
                : fallbackSplit;
            SetCurrentVSplit(vSplit);

            var idxPol = Enumerable.Range(0, X.Length).Where(i => X[i] >= vSplit).ToArray();
            double[] Xfit = (idxPol.Length >= 5) ? idxPol.Select(i => X[i]).ToArray() : X;
            double[] Yfit = (idxPol.Length >= 5) ? idxPol.Select(i => Y[i]).ToArray() : Y;

            var poly = FitPoly4(Xfit, Yfit);
            coeffA = poly.A; coeffB = poly.B; coeffC = poly.C; coeffD = poly.D; coeffE = poly.E;

            bool hasExp = TryFitExp(X, Y, vSplit, out double k1, out double k2);

            coeffK1 = hasExp ? k1 : 0;
            coeffK2 = hasExp ? k2 : 0;

            PlotWithCurrentCoefficients(X, Y, X.Min(), X.Max(), vSplit, hasExp);

            if (IsThreeSensorMode())
            {
                int sidx = GetSelectedSensorIndex();
                StoreCurrentCalibrationToSensor(sidx, X, Y);

                MessageBox.Show(
                    $"Sensör {sidx + 1} verileri ve katsayıları kaydedildi.\n" +
                    $"Otomatik split: {vSplit:0.00} V\n" +
                    $"S1 hazır: {_sensors[0].Done} | S2 hazır: {_sensors[1].Done} | S3 hazır: {_sensors[2].Done}",
                    "3 Sensör Kalibrasyon");
            }
            else if (!IsSingleMode())
            {
                StoreCurrentCoefficientsToSelectedSide();
                StoreCurrentPointsToSelectedSide(X, Y);

                string sideMsg = GetSelectedBiDirSide() == BiDirSide.Positive ? "Pozitif" : "Negatif";
                MessageBox.Show($"{sideMsg} yön verileri ve katsayıları kaydedildi.\nOtomatik split: {vSplit:0.00} V\nPOS hazır: {_posCalDone}\nNEG hazır: {_negCalDone}",
                                "Çift Yön Kalibrasyon");
            }
            else
            {
                MessageBox.Show($"Otomatik split: {vSplit:0.00} V", "Kalibrasyon");
            }
        }

        // ==========================
        // Plot helpers
        // ==========================
        private static double Poly(double A, double B, double C, double D, double E, double x)
            => ((((A * x) + B) * x + C) * x + D) * x + E;

        private static double dPoly(double A, double B, double C, double D, double x)
            => 4 * A * x * x * x + 3 * B * x * x + 2 * C * x + D;

        private static double SmoothStep01(double t)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            return t * t * (3 - 2 * t);
        }

        private static bool TryBuildPchipKnots(double[] X, double[] Y, double vSplit, out double[] xk, out double[] yk, out double[] mk)
        {
            xk = Array.Empty<double>();
            yk = Array.Empty<double>();
            mk = Array.Empty<double>();

            var low = X.Select((x, i) => new { X = x, Y = Y[i] })
                .Where(p => p.X < vSplit)
                .OrderBy(p => p.X)
                .ToArray();
            if (low.Length < 3)
                return false;

            // Merge duplicate X by averaging Y.
            var groups = low.GroupBy(p => p.X).ToArray();
            if (groups.Length < 3)
                return false;

            xk = groups.Select(g => g.Key).ToArray();
            yk = groups.Select(g => g.Average(v => v.Y)).ToArray();
            mk = PchipSlopes(xk, yk);
            return true;
        }

        private static double[] PchipSlopes(double[] x, double[] y)
        {
            int n = x.Length;
            var m = new double[n];
            var h = new double[n - 1];
            var d = new double[n - 1];

            for (int i = 0; i < n - 1; i++)
            {
                h[i] = x[i + 1] - x[i];
                d[i] = (y[i + 1] - y[i]) / h[i];
            }

            for (int i = 1; i <= n - 2; i++)
            {
                if (d[i - 1] * d[i] <= 0)
                {
                    m[i] = 0;
                    continue;
                }

                double w1 = 2 * h[i] + h[i - 1];
                double w2 = h[i] + 2 * h[i - 1];
                m[i] = (w1 + w2) / (w1 / d[i - 1] + w2 / d[i]);
            }

            // Endpoints (shape-preserving one-sided estimates)
            m[0] = ((2 * h[0] + h[1]) * d[0] - h[0] * d[1]) / (h[0] + h[1]);
            if (Math.Sign(m[0]) != Math.Sign(d[0])) m[0] = 0;
            else if (Math.Sign(d[0]) != Math.Sign(d[1]) && Math.Abs(m[0]) > Math.Abs(3 * d[0])) m[0] = 3 * d[0];

            m[n - 1] = ((2 * h[n - 2] + h[n - 3]) * d[n - 2] - h[n - 2] * d[n - 3]) / (h[n - 2] + h[n - 3]);
            if (Math.Sign(m[n - 1]) != Math.Sign(d[n - 2])) m[n - 1] = 0;
            else if (Math.Sign(d[n - 2]) != Math.Sign(d[n - 3]) && Math.Abs(m[n - 1]) > Math.Abs(3 * d[n - 2])) m[n - 1] = 3 * d[n - 2];

            return m;
        }

        private static double EvalPchip(double x, double[] xk, double[] yk, double[] mk)
        {
            int n = xk.Length;
            if (x <= xk[0]) return yk[0] + mk[0] * (x - xk[0]);
            if (x >= xk[n - 1]) return yk[n - 1] + mk[n - 1] * (x - xk[n - 1]);

            int i = 0;
            while (i < n - 2 && x > xk[i + 1]) i++;

            double h = xk[i + 1] - xk[i];
            double t = (x - xk[i]) / h;
            double t2 = t * t;
            double t3 = t2 * t;

            double h00 = 2 * t3 - 3 * t2 + 1;
            double h10 = t3 - 2 * t2 + t;
            double h01 = -2 * t3 + 3 * t2;
            double h11 = t3 - t2;

            return h00 * yk[i] + h10 * h * mk[i] + h01 * yk[i + 1] + h11 * h * mk[i + 1];
        }

        private void PlotFromCurrentTextboxesOnly()
        {
            if (!TryCollectPointsFromTextboxes(out double[] X, out double[] Y))
                return;

            double vSplit = GetCurrentVSplit();
            double xminFit = X.Min();
            double xmaxFit = X.Max();

            bool hasExp = (Math.Abs(coeffK1) > 1e-12 && Math.Abs(coeffK2) > 1e-12);
            PlotWithCurrentCoefficients(X, Y, xminFit, xmaxFit, vSplit, hasExp);
        }

        private void PlotWithCurrentCoefficients(double[] X, double[] Y, double xminPoly, double xmaxPoly, double vSplit, bool hasExp)
        {
            double blendHalfWidth = GetBlendHalfWidth();

            grapPanel.Controls.Clear();
            var fp = new FormsPlot { Dock = DockStyle.Fill };
            grapPanel.Controls.Add(fp);
            _formsPlot = fp;

            fp.Plot.Axes.Bottom.Label.Text = "Voltaj (V)";
            fp.Plot.Axes.Left.Label.Text = "Hız (m/s)";

            var pts = fp.Plot.Add.Scatter(X, Y);
            pts.MarkerSize = 6;
            pts.LineWidth = 0;
            pts.LegendText = "Ölçüm Noktaları";

            bool hasSplineLow = TryBuildPchipKnots(X, Y, vSplit, out double[] xkLow, out double[] ykLow, out double[] mkLow);

            if (hasSplineLow)
            {
                double drawMin = xkLow.First();
                double drawMax = Math.Min(vSplit - blendHalfWidth, vSplit);
                if (drawMax <= drawMin)
                    drawMax = vSplit;

                double[] xLowCurve = Enumerable.Range(0, 400)
                    .Select(k => drawMin + k * (drawMax - drawMin) / 399.0)
                    .ToArray();
                double[] yLowCurve = xLowCurve.Select(v => EvalPchip(v, xkLow, ykLow, mkLow)).ToArray();

                var lowLine = fp.Plot.Add.Scatter(xLowCurve, yLowCurve);
                lowLine.MarkerSize = 0;
                lowLine.LineWidth = 2;
                lowLine.Color = ScottPlot.Colors.Green;
                lowLine.LegendText = $"Spline (x<{vSplit:0.0}V)";
            }
            else if (hasExp)
            {
                double drawMin = X.Where(v => v < vSplit).DefaultIfEmpty(X.Min()).Min();
                double drawMax = Math.Min(vSplit - blendHalfWidth, vSplit);
                if (drawMax <= drawMin)
                    drawMax = vSplit;

                double[] xExpCurve = Enumerable.Range(0, 400)
                    .Select(k => drawMin + k * (drawMax - drawMin) / 399.0)
                    .ToArray();
                double[] yExpCurve = xExpCurve.Select(v => coeffK1 * Math.Exp(coeffK2 * v)).ToArray();

                var expLine = fp.Plot.Add.Scatter(xExpCurve, yExpCurve);
                expLine.MarkerSize = 0;
                expLine.LineWidth = 2;
                expLine.Color = ScottPlot.Colors.Green;
                expLine.LegendText = $"Üstel (x<{vSplit:0.0}V)";
            }

            // Poly curve (ONLY x >= vSplit)
            double polyStart = Math.Max(vSplit + blendHalfWidth, xminPoly);
            double polyEnd = xmaxPoly;

            double[] xP = Enumerable.Range(0, 400)
                .Select(k => polyStart + k * (polyEnd - polyStart) / 399.0)
                .ToArray();

            double[] yP = xP.Select(v => Poly(coeffA, coeffB, coeffC, coeffD, coeffE, v)).ToArray();
            var poly = fp.Plot.Add.Scatter(xP, yP);
            poly.MarkerSize = 0;
            poly.LineWidth = 2;
            poly.Color = ScottPlot.Colors.Orange;
            poly.LegendText = $"Polinom (x≥{vSplit:0.00}V)";

            bool hasLowModel = hasSplineLow || hasExp;
            double blendStart = Math.Max(vSplit - blendHalfWidth, X.Min());
            double blendEnd = Math.Min(vSplit + blendHalfWidth, xmaxPoly);
            if (hasLowModel && blendEnd > blendStart)
            {
                double[] xB = Enumerable.Range(0, 200)
                    .Select(k => blendStart + k * (blendEnd - blendStart) / 199.0)
                    .ToArray();

                double[] yB = xB.Select(v =>
                {
                    double yLow = hasSplineLow
                        ? EvalPchip(v, xkLow, ykLow, mkLow)
                        : coeffK1 * Math.Exp(coeffK2 * v);
                    double yPoly = Poly(coeffA, coeffB, coeffC, coeffD, coeffE, v);
                    double t = SmoothStep01((v - blendStart) / (blendEnd - blendStart));
                    return (1 - t) * yLow + t * yPoly;
                }).ToArray();

                var blend = fp.Plot.Add.Scatter(xB, yB);
                blend.MarkerSize = 0;
                blend.LineWidth = 3;
                blend.Color = ScottPlot.Colors.Blue;
                blend.LegendText = "Geçiş (Blend)";
            }

            double xLast = X.Max();
            double yLast = Poly(coeffA, coeffB, coeffC, coeffD, coeffE, xLast);
            double slope = dPoly(coeffA, coeffB, coeffC, coeffD, xLast);

            double xEnd = Math.Max(10.0, xLast + 1.0);
            double[] xExt = Enumerable.Range(0, 200)
                .Select(k => xLast + k * (xEnd - xLast) / 199.0)
                .ToArray();
            double[] yExt = xExt.Select(v => yLast + slope * (v - xLast)).ToArray();

            var ext = fp.Plot.Add.Scatter(xExt, yExt);
            ext.MarkerSize = 0;
            ext.LineWidth = 2;
            ext.LinePattern = ScottPlot.LinePattern.Dashed;
            ext.Color = ScottPlot.Colors.Red;
            ext.LegendText = "Lineer Ekstrapolasyon";

            string modeText;
            if (IsSingleMode())
                modeText = "DIR - SINGLE";
            else if (IsThreeSensorMode())
                modeText = $"SENSÖR {GetSelectedSensorIndex() + 1}";
            else
                modeText = $"DIR - {(GetSelectedBiDirSide() == BiDirSide.Positive ? "POS" : "NEG")}";

            fp.Plot.Title(
                $"{modeText} | Split={vSplit:0.00}V | Poly: y = {coeffA:F2}x⁴ + {coeffB:F2}x³ + {coeffC:F2}x² + {coeffD:F2}x + {coeffE:F2}" +
                (hasExp ? $"  |  Exp: a={coeffK1:F6}, b={coeffK2:F2}" : "")
            );

            fp.Plot.ShowLegend();
            fp.Refresh();
        }

        // ==========================
        // SEND button
        // ==========================
        private CalibrationCoefficients BuildCalibrationCoefficientsFromActive()
        {
            return new CalibrationCoefficients
            {
                A = Math.Round(coeffA, 4),
                B = Math.Round(coeffB, 4),
                C = Math.Round(coeffC, 4),
                D = Math.Round(coeffD, 4),
                E = Math.Round(coeffE, 4),
                calibrationSplit = Math.Round(_singleVSplit, 4),
                XMax = xList.DefaultIfEmpty().Max(),
                YAtMax = yList.DefaultIfEmpty().Max(),
                k1 = Math.Round(coeffK1 * 1000000, 4),
                k2 = Math.Round(coeffK2 * 1000000, 4)
            };
        }

        private CalibrationCoefficients BuildCalibrationCoefficientsPos()
        {
            return new CalibrationCoefficients
            {
                A = Math.Round(coeffApos, 4),
                B = Math.Round(coeffBpos, 4),
                C = Math.Round(coeffCpos, 4),
                D = Math.Round(coeffDpos, 4),
                E = Math.Round(coeffEpos, 4),
                VSplit = Math.Round(_posVSplit, 4),
                XMax = xListPos.DefaultIfEmpty().Max(),
                YAtMax = yListPos.DefaultIfEmpty().Max(),
                k1 = Math.Round(coeffK1pos * 1000000, 4),
                k2 = Math.Round(coeffK2pos * 1000000, 4)
            };
        }

        private CalibrationCoefficients BuildCalibrationCoefficientsNeg()
        {
            return new CalibrationCoefficients
            {
                A = Math.Round(coeffAneg, 4),
                B = Math.Round(coeffBneg, 4),
                C = Math.Round(coeffCneg, 4),
                D = Math.Round(coeffDneg, 4),
                E = Math.Round(coeffEneg, 4),
                VSplit = Math.Round(_negVSplit, 4),
                XMax = xListNeg.DefaultIfEmpty().Max(),
                YAtMax = yListNeg.DefaultIfEmpty().Max(),
                k1 = Math.Round(coeffK1neg * 1000000, 4),
                k2 = Math.Round(coeffK2neg * 1000000, 4)
            };
        }

        private CalibrationCoefficients BuildCalibrationCoefficientsForSensor(int idx)
        {
            var s = _sensors[idx];
            return new CalibrationCoefficients
            {
                A = Math.Round(s.A, 4),
                B = Math.Round(s.B, 4),
                C = Math.Round(s.C, 4),
                D = Math.Round(s.D, 4),
                E = Math.Round(s.E, 4),
                VSplit = Math.Round(s.VSplit, 4),
                XMax = s.X.DefaultIfEmpty().Max(),
                YAtMax = s.Y.DefaultIfEmpty().Max(),
                k1 = Math.Round(s.K1 * 1000000, 4),
                k2 = Math.Round(s.K2 * 1000000, 4)
            };
        }

        private void ShowJsonPreview(string title, string json)
        {
            using var previewForm = new Form();
            using var jsonBox = new TextBox();
            using var closeButton = new Button();

            previewForm.Text = title;
            previewForm.StartPosition = FormStartPosition.CenterParent;
            previewForm.Size = new Size(860, 560);
            previewForm.MinimumSize = new Size(700, 420);

            jsonBox.Multiline = true;
            jsonBox.ReadOnly = true;
            jsonBox.ScrollBars = ScrollBars.Both;
            jsonBox.WordWrap = false;
            jsonBox.Font = new Font("Consolas", 10F);
            jsonBox.Dock = DockStyle.Fill;
            jsonBox.Text = json;

            closeButton.Text = "Tamam";
            closeButton.Height = 40;
            closeButton.Dock = DockStyle.Bottom;
            closeButton.DialogResult = DialogResult.OK;

            previewForm.Controls.Add(jsonBox);
            previewForm.Controls.Add(closeButton);
            previewForm.AcceptButton = closeButton;

            previewForm.ShowDialog(this);
        }

        private void imageSendButton_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedGas = gasTypeCombo.SelectedItem as Gas;
                if (selectedGas == null)
                {
                    MessageBox.Show("Gaz tipi seçin.");
                    return;
                }

                if (IsSingleMode())
                {
                    TryCollectPointsFromTextboxes(out _, out _);

                    var calibrationData = BuildCalibrationCoefficientsFromActive();

                    var fullPackage = new CalibrationPackage
                    {
                        Calibration = calibrationData,
                        SelectedGas = selectedGas
                    };

                    string jsonString = JsonSerializer.Serialize(fullPackage, new JsonSerializerOptions { WriteIndented = false });
                    string previewJson = JsonSerializer.Serialize(fullPackage, new JsonSerializerOptions { WriteIndented = true });

                    ShowJsonPreview("Gönderilecek JSON (Single)", previewJson);

                    if (_serial != null && _serial.IsOpen)
                    {
                        SendCommandToEsp32("calibrasyondone");
                        Thread.Sleep(60);
                        SendCommandToEsp32(jsonString);
                        MessageBox.Show("Veriler gönderildi.");
                    }
                    else
                    {
                        MessageBox.Show("Seri bağlantı yok.");
                    }

                    return;
                }

                if (IsThreeSensorMode())
                {
                    if (!_sensors[0].Done || !_sensors[1].Done || !_sensors[2].Done)
                    {
                        MessageBox.Show("3 sensör için önce üç sensörün de kalibrasyonu yapılmalı.");
                        return;
                    }

                    var triPackage = new CalibrationPackageTri
                    {
                        Sensor1 = BuildCalibrationCoefficientsForSensor(0),
                        Sensor2 = BuildCalibrationCoefficientsForSensor(1),
                        Sensor3 = BuildCalibrationCoefficientsForSensor(2),
                        SelectedGas = selectedGas
                    };

                    string triJson = JsonSerializer.Serialize(triPackage, new JsonSerializerOptions { WriteIndented = false });
                    string triPreviewJson = JsonSerializer.Serialize(triPackage, new JsonSerializerOptions { WriteIndented = true });

                    ShowJsonPreview("Gönderilecek JSON (3 Sensör)", triPreviewJson);

                    if (_serial != null && _serial.IsOpen)
                    {
                        SendCommandToEsp32("calibrasyondone");
                        Thread.Sleep(60);
                        SendCommandToEsp32(triJson);
                        MessageBox.Show("3 sensör verileri gönderildi.");
                    }
                    else
                    {
                        MessageBox.Show("Seri bağlantı yok.");
                    }

                    return;
                }

                if (!_posCalDone || !_negCalDone)
                {
                    MessageBox.Show("Çift yön için önce pozitif ve negatif kalibrasyonların ikisi de yapılmalı.");
                    return;
                }

                var calibrationPos = BuildCalibrationCoefficientsPos();
                var calibrationNeg = BuildCalibrationCoefficientsNeg();

                var biPackage = new CalibrationPackageBi
                {
                    CalibrationPos = calibrationPos,
                    CalibrationNeg = calibrationNeg,
                    SelectedGas = selectedGas
                };

                string biJson = JsonSerializer.Serialize(biPackage, new JsonSerializerOptions { WriteIndented = false });
                string biPreviewJson = JsonSerializer.Serialize(biPackage, new JsonSerializerOptions { WriteIndented = true });

                ShowJsonPreview("Gönderilecek JSON (BiDir)", biPreviewJson);

                if (_serial != null && _serial.IsOpen)
                {
                    SendCommandToEsp32("calibrasyondone");
                    Thread.Sleep(60);
                    SendCommandToEsp32(biJson);
                    MessageBox.Show("Çift yön veriler gönderildi.");
                }
                else
                {
                    MessageBox.Show("Seri bağlantı yok.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gönderim hatası: " + ex.Message);
            }
        }
        // ==========================
        // SAVE (Excel + Graph + Project JSON)
        // ==========================
        public void SaveParameterAsExcel_BiDir(string filePath)
        {
            using var wb = new XLWorkbook();

            var wsPos = wb.Worksheets.Add("Kalibrasyon_POS");
            WriteSheetPoints(wsPos, xListPos, yListPos, "Positive");
            WriteSheetCoeffs(wsPos, row: 2, coeffApos, coeffBpos, coeffCpos, coeffDpos, coeffEpos, coeffK1pos, coeffK2pos);

            var wsNeg = wb.Worksheets.Add("Kalibrasyon_NEG");
            WriteSheetPoints(wsNeg, xListNeg, yListNeg, "Negative");
            WriteSheetCoeffs(wsNeg, row: 2, coeffAneg, coeffBneg, coeffCneg, coeffDneg, coeffEneg, coeffK1neg, coeffK2neg);

            wb.SaveAs(filePath);
        }

        private void WriteSheetPoints(IXLWorksheet ws, List<double> xs, List<double> ys, string typeText)
        {
            ws.Cell(1, 1).Value = "Index";
            ws.Cell(1, 2).Value = "Voltage (V)";
            ws.Cell(1, 3).Value = "Velocity (m/s)";

            int n = Math.Min(xs.Count, ys.Count);
            for (int i = 0; i < n; i++)
            {
                ws.Cell(i + 2, 1).Value = i + 1;
                ws.Cell(i + 2, 2).Value = xs[i];
                ws.Cell(i + 2, 3).Value = ys[i];
            }

            ws.Cell(1, 5).Value = "A";
            ws.Cell(1, 6).Value = "B";
            ws.Cell(1, 7).Value = "C";
            ws.Cell(1, 8).Value = "D";
            ws.Cell(1, 9).Value = "E";
            ws.Cell(1, 10).Value = "K1";
            ws.Cell(1, 11).Value = "K2";
            ws.Cell(1, 12).Value = "Type";
            ws.Cell(2, 12).Value = typeText;
        }

        private void WriteSheetCoeffs(IXLWorksheet ws, int row,
            double A, double B, double C, double D, double E, double K1, double K2)
        {
            ws.Cell(row, 5).Value = Math.Round(A, 4);
            ws.Cell(row, 6).Value = Math.Round(B, 4);
            ws.Cell(row, 7).Value = Math.Round(C, 4);
            ws.Cell(row, 8).Value = Math.Round(D, 4);
            ws.Cell(row, 9).Value = Math.Round(E, 4);
            ws.Cell(row, 10).Value = Math.Round(K1, 6);
            ws.Cell(row, 11).Value = Math.Round(K2, 6);
        }

        public void SaveParameterAsExcel_Single(string filePath)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Kalibrasyon Verileri");

            ws.Cell(1, 1).Value = "Index";
            ws.Cell(1, 2).Value = "Voltage (V)";
            ws.Cell(1, 3).Value = "Velocity (m/s)";

            for (int i = 0; i < voltageBoxes.Length; i++)
            {
                ws.Cell(i + 2, 1).Value = i + 1;
                ws.Cell(i + 2, 2).Value = voltageBoxes[i].Text.Trim();
                ws.Cell(i + 2, 3).Value = velocityBoxes[i].Text.Trim();
            }

            ws.Cell(1, 5).Value = "A";
            ws.Cell(1, 6).Value = "B";
            ws.Cell(1, 7).Value = "C";
            ws.Cell(1, 8).Value = "D";
            ws.Cell(1, 9).Value = "E";
            ws.Cell(1, 10).Value = "K1";
            ws.Cell(1, 11).Value = "K2";
            ws.Cell(1, 12).Value = "Type";

            ws.Cell(2, 5).Value = Math.Round(coeffA, 4);
            ws.Cell(2, 6).Value = Math.Round(coeffB, 4);
            ws.Cell(2, 7).Value = Math.Round(coeffC, 4);
            ws.Cell(2, 8).Value = Math.Round(coeffD, 4);
            ws.Cell(2, 9).Value = Math.Round(coeffE, 4);
            ws.Cell(2, 10).Value = Math.Round(coeffK1, 6);
            ws.Cell(2, 11).Value = Math.Round(coeffK2, 6);
            ws.Cell(2, 12).Value = gasTypeCombo.SelectedItem?.ToString() ?? "Seçilmedi";

            wb.SaveAs(filePath);
        }

        // --- FIX: Graph save MUST use ScottPlot renderer (no DrawToBitmap) ---
        public void SaveGraphAsImage(string filePath)
        {
            var fp = _formsPlot ?? grapPanel?.Controls.OfType<FormsPlot>().FirstOrDefault();
            if (fp == null)
                throw new InvalidOperationException("Grafik oluşturulmamış.");

            int w = Math.Max(1000, fp.Width);
            int h = Math.Max(450, fp.Height);

            fp.Plot.SavePng(filePath, w, h);
        }

        // --- FIX: Save both graphs WITHOUT touching UI (no FillForm/Plot timing problems) ---
        private void SaveBothGraphs_BiDir(string basePngPathWithoutExt)
        {
            if (_posCalDone)
                SaveOneGraph_BiDir_NoUI(basePngPathWithoutExt + "_POS.png", BiDirSide.Positive);

            if (_negCalDone)
                SaveOneGraph_BiDir_NoUI(basePngPathWithoutExt + "_NEG.png", BiDirSide.Negative);
        }

        private void SaveOneGraph_BiDir_NoUI(string pngPath, BiDirSide side)
        {
            double vSplit = side == BiDirSide.Positive ? _posVSplit : _negVSplit;
            double blendHalfWidth = BiBlendHalfWidth;

            List<double> xs = side == BiDirSide.Positive ? xListPos : xListNeg;
            List<double> ys = side == BiDirSide.Positive ? yListPos : yListNeg;

            if (xs.Count < 5 || ys.Count < 5) return;

            // coeffs
            double A = side == BiDirSide.Positive ? coeffApos : coeffAneg;
            double B = side == BiDirSide.Positive ? coeffBpos : coeffBneg;
            double C = side == BiDirSide.Positive ? coeffCpos : coeffCneg;
            double D = side == BiDirSide.Positive ? coeffDpos : coeffDneg;
            double E = side == BiDirSide.Positive ? coeffEpos : coeffEneg;

            double K1 = side == BiDirSide.Positive ? coeffK1pos : coeffK1neg;
            double K2 = side == BiDirSide.Positive ? coeffK2pos : coeffK2neg;
            bool hasExp = (Math.Abs(K1) > 1e-12 && Math.Abs(K2) > 1e-12);

            // sort
            var sorted = xs.Select((x, i) => new { X = x, Y = ys[i] }).OrderBy(p => p.X).ToArray();
            double[] X = sorted.Select(p => p.X).ToArray();
            double[] Y = sorted.Select(p => p.Y).ToArray();

            var plt = new ScottPlot.Plot();
            plt.Axes.Bottom.Label.Text = "Voltaj (V)";
            plt.Axes.Left.Label.Text = "Hız (m/s)";

            var pts = plt.Add.Scatter(X, Y);
            pts.MarkerSize = 6;
            pts.LineWidth = 0;
            pts.LegendText = "Ölçüm Noktaları";

            bool hasSplineLow = TryBuildPchipKnots(X, Y, vSplit, out double[] xkLow, out double[] ykLow, out double[] mkLow);

            if (hasSplineLow)
            {
                double drawMin = xkLow.First();
                double drawMax = Math.Min(vSplit - blendHalfWidth, vSplit);
                if (drawMax <= drawMin)
                    drawMax = vSplit;

                double[] xLowCurve = Enumerable.Range(0, 400)
                    .Select(k => drawMin + k * (drawMax - drawMin) / 399.0)
                    .ToArray();
                double[] yLowCurve = xLowCurve.Select(v => EvalPchip(v, xkLow, ykLow, mkLow)).ToArray();

                var lowLine = plt.Add.Scatter(xLowCurve, yLowCurve);
                lowLine.MarkerSize = 0;
                lowLine.LineWidth = 2;
                lowLine.Color = ScottPlot.Colors.Green;
                lowLine.LegendText = $"Spline (x<{vSplit:0.0}V)";
            }
            else if (hasExp)
            {
                double drawMin = X.Where(v => v < vSplit).DefaultIfEmpty(X.Min()).Min();
                double drawMax = Math.Min(vSplit - blendHalfWidth, vSplit);
                if (drawMax <= drawMin)
                    drawMax = vSplit;

                double[] xExpCurve = Enumerable.Range(0, 400)
                    .Select(k => drawMin + k * (drawMax - drawMin) / 399.0)
                    .ToArray();
                double[] yExpCurve = xExpCurve.Select(v => K1 * Math.Exp(K2 * v)).ToArray();

                var expLine = plt.Add.Scatter(xExpCurve, yExpCurve);
                expLine.MarkerSize = 0;
                expLine.LineWidth = 2;
                expLine.Color = ScottPlot.Colors.Green;
                expLine.LegendText = $"Üstel (x<{vSplit:0.0}V)";
            }

            // poly over measured range
            double xmin = X.Min();
            double xmax = X.Max();
            // poly ONLY for x >= vSplit
            double polyStart = Math.Max(vSplit + blendHalfWidth, X.Min());
            double polyEnd = X.Max();

            double[] xP = Enumerable.Range(0, 400)
                .Select(k => polyStart + k * (polyEnd - polyStart) / 399.0)
                .ToArray();

            double[] yP = xP.Select(v => Poly(A, B, C, D, E, v)).ToArray();

            var poly = plt.Add.Scatter(xP, yP);
            poly.MarkerSize = 0;
            poly.LineWidth = 2;
            poly.Color = ScottPlot.Colors.Orange;
            poly.LegendText = $"Polinom (x≥{vSplit:0.00}V)";

            bool hasLowModel = hasSplineLow || hasExp;
            double blendStart = Math.Max(vSplit - blendHalfWidth, X.Min());
            double blendEnd = Math.Min(vSplit + blendHalfWidth, X.Max());
            if (hasLowModel && blendEnd > blendStart)
            {
                double[] xB = Enumerable.Range(0, 200)
                    .Select(k => blendStart + k * (blendEnd - blendStart) / 199.0)
                    .ToArray();

                double[] yB = xB.Select(v =>
                {
                    double yLow = hasSplineLow
                        ? EvalPchip(v, xkLow, ykLow, mkLow)
                        : K1 * Math.Exp(K2 * v);
                    double yPoly = Poly(A, B, C, D, E, v);
                    double t = SmoothStep01((v - blendStart) / (blendEnd - blendStart));
                    return (1 - t) * yLow + t * yPoly;
                }).ToArray();

                var blend = plt.Add.Scatter(xB, yB);
                blend.MarkerSize = 0;
                blend.LineWidth = 3;
                blend.Color = ScottPlot.Colors.Blue;
                blend.LegendText = "Geçiş (Blend)";
            }

            // linear extrap
            double xLast = X.Max();
            double yLast = Poly(A, B, C, D, E, xLast);
            double slope = dPoly(A, B, C, D, xLast);

            double xEnd = Math.Max(10.0, xLast + 1.0);
            double[] xExt = Enumerable.Range(0, 200)
                .Select(k => xLast + k * (xEnd - xLast) / 199.0)
                .ToArray();
            double[] yExt = xExt.Select(v => yLast + slope * (v - xLast)).ToArray();

            var ext = plt.Add.Scatter(xExt, yExt);
            ext.MarkerSize = 0;
            ext.LineWidth = 2;
            ext.LinePattern = ScottPlot.LinePattern.Dashed;
            ext.Color = ScottPlot.Colors.Red;
            ext.LegendText = "Lineer Ekstrapolasyon";

            string modeText = side == BiDirSide.Positive ? "DIR - POS" : "DIR - NEG";
            plt.Title($"{modeText} | Split={vSplit:0.00}V");

            plt.ShowLegend();
            plt.SavePng(pngPath, 1000, 450);
        }

        // ==========================
        // 3 Sensör - Excel + Grafik kaydı
        // ==========================
        public void SaveParameterAsExcel_ThreeSensor(string filePath)
        {
            using var wb = new XLWorkbook();

            for (int i = 0; i < 3; i++)
            {
                var s = _sensors[i];
                var ws = wb.Worksheets.Add($"Sensor_{i + 1}");
                WriteSheetPoints(ws, s.X, s.Y, $"Sensor {i + 1}");
                WriteSheetCoeffs(ws, row: 2, s.A, s.B, s.C, s.D, s.E, s.K1, s.K2);
            }

            wb.SaveAs(filePath);
        }

        private void SaveThreeSensorGraphs(string basePngPathWithoutExt)
        {
            for (int i = 0; i < 3; i++)
                if (_sensors[i].Done)
                    SaveOneSensorGraph_NoUI(basePngPathWithoutExt + $"_S{i + 1}.png", i);
        }

        private void SaveOneSensorGraph_NoUI(string pngPath, int idx)
        {
            var s = _sensors[idx];
            if (s.X.Count < 5 || s.Y.Count < 5) return;

            double vSplit = s.VSplit;
            double blendHalfWidth = BiBlendHalfWidth;

            double A = s.A, B = s.B, C = s.C, D = s.D, E = s.E;
            double K1 = s.K1, K2 = s.K2;
            bool hasExp = (Math.Abs(K1) > 1e-12 && Math.Abs(K2) > 1e-12);

            // sırala
            var sorted = s.X.Select((x, i) => new { X = x, Y = s.Y[i] }).OrderBy(p => p.X).ToArray();
            double[] X = sorted.Select(p => p.X).ToArray();
            double[] Y = sorted.Select(p => p.Y).ToArray();

            var plt = new ScottPlot.Plot();
            plt.Axes.Bottom.Label.Text = "Voltaj (V)";
            plt.Axes.Left.Label.Text = "Hız (m/s)";

            var pts = plt.Add.Scatter(X, Y);
            pts.MarkerSize = 6;
            pts.LineWidth = 0;
            pts.LegendText = "Ölçüm Noktaları";

            bool hasSplineLow = TryBuildPchipKnots(X, Y, vSplit, out double[] xkLow, out double[] ykLow, out double[] mkLow);

            if (hasSplineLow)
            {
                double drawMin = xkLow.First();
                double drawMax = Math.Min(vSplit - blendHalfWidth, vSplit);
                if (drawMax <= drawMin) drawMax = vSplit;

                double[] xLowCurve = Enumerable.Range(0, 400)
                    .Select(k => drawMin + k * (drawMax - drawMin) / 399.0).ToArray();
                double[] yLowCurve = xLowCurve.Select(v => EvalPchip(v, xkLow, ykLow, mkLow)).ToArray();

                var lowLine = plt.Add.Scatter(xLowCurve, yLowCurve);
                lowLine.MarkerSize = 0;
                lowLine.LineWidth = 2;
                lowLine.Color = ScottPlot.Colors.Green;
                lowLine.LegendText = $"Spline (x<{vSplit:0.0}V)";
            }
            else if (hasExp)
            {
                double drawMin = X.Where(v => v < vSplit).DefaultIfEmpty(X.Min()).Min();
                double drawMax = Math.Min(vSplit - blendHalfWidth, vSplit);
                if (drawMax <= drawMin) drawMax = vSplit;

                double[] xExpCurve = Enumerable.Range(0, 400)
                    .Select(k => drawMin + k * (drawMax - drawMin) / 399.0).ToArray();
                double[] yExpCurve = xExpCurve.Select(v => K1 * Math.Exp(K2 * v)).ToArray();

                var expLine = plt.Add.Scatter(xExpCurve, yExpCurve);
                expLine.MarkerSize = 0;
                expLine.LineWidth = 2;
                expLine.Color = ScottPlot.Colors.Green;
                expLine.LegendText = $"Üstel (x<{vSplit:0.0}V)";
            }

            double polyStart = Math.Max(vSplit + blendHalfWidth, X.Min());
            double polyEnd = X.Max();
            double[] xP = Enumerable.Range(0, 400)
                .Select(k => polyStart + k * (polyEnd - polyStart) / 399.0).ToArray();
            double[] yP = xP.Select(v => Poly(A, B, C, D, E, v)).ToArray();

            var poly = plt.Add.Scatter(xP, yP);
            poly.MarkerSize = 0;
            poly.LineWidth = 2;
            poly.Color = ScottPlot.Colors.Orange;
            poly.LegendText = $"Polinom (x≥{vSplit:0.00}V)";

            bool hasLowModel = hasSplineLow || hasExp;
            double blendStart = Math.Max(vSplit - blendHalfWidth, X.Min());
            double blendEnd = Math.Min(vSplit + blendHalfWidth, X.Max());
            if (hasLowModel && blendEnd > blendStart)
            {
                double[] xB = Enumerable.Range(0, 200)
                    .Select(k => blendStart + k * (blendEnd - blendStart) / 199.0).ToArray();
                double[] yB = xB.Select(v =>
                {
                    double yLow = hasSplineLow ? EvalPchip(v, xkLow, ykLow, mkLow) : K1 * Math.Exp(K2 * v);
                    double yPoly = Poly(A, B, C, D, E, v);
                    double t = SmoothStep01((v - blendStart) / (blendEnd - blendStart));
                    return (1 - t) * yLow + t * yPoly;
                }).ToArray();

                var blend = plt.Add.Scatter(xB, yB);
                blend.MarkerSize = 0;
                blend.LineWidth = 3;
                blend.Color = ScottPlot.Colors.Blue;
                blend.LegendText = "Geçiş (Blend)";
            }

            double xLast = X.Max();
            double yLast = Poly(A, B, C, D, E, xLast);
            double slope = dPoly(A, B, C, D, xLast);

            double xEnd = Math.Max(10.0, xLast + 1.0);
            double[] xExt = Enumerable.Range(0, 200)
                .Select(k => xLast + k * (xEnd - xLast) / 199.0).ToArray();
            double[] yExt = xExt.Select(v => yLast + slope * (v - xLast)).ToArray();

            var ext = plt.Add.Scatter(xExt, yExt);
            ext.MarkerSize = 0;
            ext.LineWidth = 2;
            ext.LinePattern = ScottPlot.LinePattern.Dashed;
            ext.Color = ScottPlot.Colors.Red;
            ext.LegendText = "Lineer Ekstrapolasyon";

            plt.Title($"SENSÖR {idx + 1} | Split={vSplit:0.00}V");
            plt.ShowLegend();
            plt.SavePng(pngPath, 1000, 450);
        }

        // ==========================
        // Project JSON save/load
        // ==========================
        private void SaveProjectJson_Single(string path)
        {
            TryCollectPointsFromTextboxes(out var X, out var Y);

            var p = new CalibrationProjectSingle
            {
                VSplit = _singleVSplit,
                Voltages = X.ToList(),
                Velocities = Y.ToList(),
                A = coeffA,
                B = coeffB,
                C = coeffC,
                D = coeffD,
                E = coeffE,
                K1 = coeffK1,
                K2 = coeffK2,
            };

            if (gasTypeCombo.SelectedItem is Gas g)
            {
                p.SelectedGasId = g.Id;
                p.SelectedGasName = g.Name;
            }

            File.WriteAllText(path, JsonSerializer.Serialize(p, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void SaveProjectJson_Bi(string path)
        {
            var p = new CalibrationProjectBi
            {
                VSplit = (_posVSplit + _negVSplit) / 2.0,
                VSplitPos = _posVSplit,
                VSplitNeg = _negVSplit,

                VoltagesPos = xListPos.ToList(),
                VelocitiesPos = yListPos.ToList(),
                VoltagesNeg = xListNeg.ToList(),
                VelocitiesNeg = yListNeg.ToList(),

                Apos = coeffApos,
                Bpos = coeffBpos,
                Cpos = coeffCpos,
                Dpos = coeffDpos,
                Epos = coeffEpos,
                K1pos = coeffK1pos,
                K2pos = coeffK2pos,

                Aneg = coeffAneg,
                Bneg = coeffBneg,
                Cneg = coeffCneg,
                Dneg = coeffDneg,
                Eneg = coeffEneg,
                K1neg = coeffK1neg,
                K2neg = coeffK2neg,
            };

            if (gasTypeCombo.SelectedItem is Gas g)
            {
                p.SelectedGasId = g.Id;
                p.SelectedGasName = g.Name;
            }

            File.WriteAllText(path, JsonSerializer.Serialize(p, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void SaveProjectJson_Three(string path)
        {
            var p = new CalibrationProjectThree();

            for (int i = 0; i < 3; i++)
            {
                var s = _sensors[i];
                p.Sensors.Add(new SensorProject
                {
                    VSplit = s.VSplit,
                    Voltages = s.X.ToList(),
                    Velocities = s.Y.ToList(),
                    A = s.A, B = s.B, C = s.C, D = s.D, E = s.E,
                    K1 = s.K1, K2 = s.K2
                });
            }

            if (gasTypeCombo.SelectedItem is Gas g)
            {
                p.SelectedGasId = g.Id;
                p.SelectedGasName = g.Name;
            }

            File.WriteAllText(path, JsonSerializer.Serialize(p, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void LoadProjectJson(string path)
        {
            string json = File.ReadAllText(path);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Heuristic: Bi project has VoltagesPos/VoltagesNeg
            bool isBi = root.TryGetProperty("VoltagesPos", out _) || root.TryGetProperty("VoltagesNeg", out _);

            // Heuristic: 3 Sensör projesinde "Sensors" dizisi bulunur
            bool isThree = !isBi
                && root.TryGetProperty("Sensors", out var sEl)
                && sEl.ValueKind == JsonValueKind.Array;

            if (isBi)
            {
                var p = JsonSerializer.Deserialize<CalibrationProjectBi>(json);
                if (p == null) throw new Exception("JSON parse hatası.");

                ImportBiProject(p);
            }
            else if (isThree)
            {
                var p = JsonSerializer.Deserialize<CalibrationProjectThree>(json);
                if (p == null) throw new Exception("JSON parse hatası.");

                ImportThreeProject(p);
            }
            else
            {
                var p = JsonSerializer.Deserialize<CalibrationProjectSingle>(json);
                if (p == null) throw new Exception("JSON parse hatası.");

                ImportSingleProject(p);
            }
        }

        private void ImportThreeProject(CalibrationProjectThree p)
        {
            menuFileNew_Click(this, EventArgs.Empty);

            threeSensor.Checked = true;

            int sensorCount = Math.Min(3, p.Sensors?.Count ?? 0);
            for (int i = 0; i < sensorCount; i++)
            {
                var sp = p.Sensors[i];
                var s = _sensors[i];

                s.X.Clear(); s.X.AddRange(sp.Voltages ?? new List<double>());
                s.Y.Clear(); s.Y.AddRange(sp.Velocities ?? new List<double>());

                s.VSplit = sp.VSplit > 0 ? sp.VSplit : DefaultBiSplit;
                s.A = sp.A; s.B = sp.B; s.C = sp.C; s.D = sp.D; s.E = sp.E;
                s.K1 = sp.K1; s.K2 = sp.K2;

                s.Done = s.X.Count >= 5 && s.Y.Count >= 5;
            }

            var gg = FindSavedGas(p.SelectedGasId, p.SelectedGasName);
            if (gg != null) gasTypeCombo.SelectedItem = gg;

            UpdateDirectionComboUI();
            directionCombo.SelectedIndex = 0;
            OnSensorComboChanged();
        }

        private void ImportSingleProject(CalibrationProjectSingle p)
        {
            menuFileNew_Click(this, EventArgs.Empty);

            singleDirection.Checked = true;

            int n = Math.Min(voltageBoxes.Length, Math.Min(p.Voltages.Count, p.Velocities.Count));
            for (int i = 0; i < n; i++)
            {
                voltageBoxes[i].Text = p.Voltages[i].ToString("0.####", CultureInfo.InvariantCulture);
                velocityBoxes[i].Text = p.Velocities[i].ToString("0.####", CultureInfo.InvariantCulture);
            }

            coeffA = p.A; coeffB = p.B; coeffC = p.C; coeffD = p.D; coeffE = p.E;
            coeffK1 = p.K1; coeffK2 = p.K2;
            _singleVSplit = p.VSplit > 0 ? p.VSplit : DefaultSingleSplit;

            var gg = FindSavedGas(p.SelectedGasId, p.SelectedGasName);
            if (gg != null) gasTypeCombo.SelectedItem = gg;

            PlotFromCurrentTextboxesOnly();
        }

        private void ImportBiProject(CalibrationProjectBi p)
        {
            menuFileNew_Click(this, EventArgs.Empty);

            bidirectional.Checked = true;

            // points
            xListPos.Clear(); yListPos.Clear();
            xListNeg.Clear(); yListNeg.Clear();

            xListPos.AddRange(p.VoltagesPos ?? new List<double>());
            yListPos.AddRange(p.VelocitiesPos ?? new List<double>());
            xListNeg.AddRange(p.VoltagesNeg ?? new List<double>());
            yListNeg.AddRange(p.VelocitiesNeg ?? new List<double>());

            // coeffs
            coeffApos = p.Apos; coeffBpos = p.Bpos; coeffCpos = p.Cpos; coeffDpos = p.Dpos; coeffEpos = p.Epos;
            coeffK1pos = p.K1pos; coeffK2pos = p.K2pos;

            coeffAneg = p.Aneg; coeffBneg = p.Bneg; coeffCneg = p.Cneg; coeffDneg = p.Dneg; coeffEneg = p.Eneg;
            coeffK1neg = p.K1neg; coeffK2neg = p.K2neg;
            _posVSplit = p.VSplitPos ?? (p.VSplit > 0 ? p.VSplit : DefaultBiSplit);
            _negVSplit = p.VSplitNeg ?? (p.VSplit > 0 ? p.VSplit : DefaultBiSplit);

            _posCalDone = xListPos.Count >= 5 && yListPos.Count >= 5;
            _negCalDone = xListNeg.Count >= 5 && yListNeg.Count >= 5;

            var gg = FindSavedGas(p.SelectedGasId, p.SelectedGasName);
            if (gg != null) gasTypeCombo.SelectedItem = gg;

            // show POS by default if exists else NEG
            if (_posCalDone)
                directionCombo.SelectedIndex = 0;
            else
                directionCombo.SelectedIndex = 1;

            var side = GetSelectedBiDirSide();
            FillFormFromStoredSide(side);
            LoadActiveCoefficientsFromSide(side);
            PlotFromCurrentTextboxesOnly();
        }

        // ==========================
        // Menu actions
        // ==========================
        private void menuFileNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            grapPanel.Controls.Clear();

            _posCalDone = false;
            _negCalDone = false;

            xListPos.Clear(); yListPos.Clear();
            xListNeg.Clear(); yListNeg.Clear();

            coeffA = coeffB = coeffC = coeffD = coeffE = 0;
            coeffK1 = coeffK2 = 0;
            coeffApos = coeffBpos = coeffCpos = coeffDpos = coeffEpos = 0;
            coeffK1pos = coeffK2pos = 0;
            coeffAneg = coeffBneg = coeffCneg = coeffDneg = coeffEneg = 0;
            coeffK1neg = coeffK2neg = 0;
            _singleVSplit = DefaultSingleSplit;
            _posVSplit = DefaultBiSplit;
            _negVSplit = DefaultBiSplit;

            // 3 sensör verilerini de sıfırla
            foreach (var s in _sensors)
            {
                s.A = s.B = s.C = s.D = s.E = s.K1 = s.K2 = 0;
                s.VSplit = DefaultBiSplit;
                s.X.Clear();
                s.Y.Clear();
                s.Done = false;
            }

            _formsPlot = null;
        }

        private void menuFileSave_Click(object sender, EventArgs e)
        {
            projectName = _connForm.projectName;
            if (string.IsNullOrWhiteSpace(projectName))
            {
                MessageBox.Show("Proje adı girin.");
                return;
            }

            using var dlg = new FolderBrowserDialog() { Description = "Proje klasörü konumu" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            string folder = Path.Combine(dlg.SelectedPath, projectName);
            Directory.CreateDirectory(folder);

            string excelPath = Path.Combine(folder, projectName + ".xlsx");
            string pngBase = Path.Combine(folder, projectName); // base path without ext
            string jsonPath = Path.Combine(folder, projectName + ".calib.json");

            if (IsSingleMode())
            {
                SaveParameterAsExcel_Single(excelPath);

                // make sure plot exists
                PlotFromCurrentTextboxesOnly();
                SaveGraphAsImage(pngBase + ".png");

                SaveProjectJson_Single(jsonPath);
            }
            else if (IsThreeSensorMode())
            {
                if (!_sensors[0].Done || !_sensors[1].Done || !_sensors[2].Done)
                {
                    MessageBox.Show("3 sensör kaydı için üç sensör de kalibre edilmiş olmalı.");
                    return;
                }

                SaveParameterAsExcel_ThreeSensor(excelPath);
                SaveThreeSensorGraphs(pngBase);
                SaveProjectJson_Three(jsonPath);
            }
            else
            {
                if (!_posCalDone || !_negCalDone)
                {
                    MessageBox.Show("Çift yön kaydı için POS ve NEG ikisi de kalibre edilmiş olmalı.");
                    return;
                }

                SaveParameterAsExcel_BiDir(excelPath);

                // save both without UI timing issues
                SaveBothGraphs_BiDir(pngBase);

                SaveProjectJson_Bi(jsonPath);
            }

            MessageBox.Show("Kaydedildi.");
        }

        private void menuFileOpen_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Calibration Project (*.calib.json)|*.calib.json|JSON (*.json)|*.json"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                LoadProjectJson(ofd.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Açma hatası: " + ex.Message);
            }
        }

        private void menuFileConnect_Click(object sender, EventArgs e)
        {
            if (_connForm == null || _connForm.IsDisposed)
                _connForm = new connectionSettings(this);

            _connForm.Show();
            _connForm.BringToFront();
        }

        private flowRangeCalculator _flowCalcForm;
        private void menuFileFlowCalc_Click(object sender, EventArgs e)
        {
            if (_flowCalcForm == null || _flowCalcForm.IsDisposed)
                _flowCalcForm = new flowRangeCalculator();

            _flowCalcForm.Show();
            _flowCalcForm.BringToFront();
        }

        // ==========================
        // Utilities
        // ==========================
        private void ClearForm()
        {
            for (int i = 0; i < voltageBoxes.Length; i++)
            {
                voltageBoxes[i].Text = "";
                velocityBoxes[i].Text = "";
            }
        }

        private void ftmfCalibrasyonForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // ==========================
        // Hover images (keep yours)
        // ==========================y
        private void imageCalibrationButton_MouseEnter(object sender, EventArgs e) => imageCalibrationButton.Image = Properties.Resources.calibrate_push;
        private void imageCalibrationButton_MouseLeave(object sender, EventArgs e) => imageCalibrationButton.Image = Properties.Resources.Calibrate;

        private void imageSendButton_MouseEnter(object sender, EventArgs e) => imageSendButton.Image = Properties.Resources.send_parameter_push;
        private void imageSendButton_MouseLeave(object sender, EventArgs e) => imageSendButton.Image = Properties.Resources.send_parameter;

        private void imageSaveFileButton_MouseEnter(object sender, EventArgs e) => imageSaveFileButton.Image = Properties.Resources.save_file_push;
        private void imageSaveFileButton_MouseLeave(object sender, EventArgs e) => imageSaveFileButton.Image = Properties.Resources.save_file;

        private void imageSaveFileButton_Click(object sender, EventArgs e)
        {
            menuFileSave_Click(sender, e);
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void fileToolStripMenuItem_Click(object sender, EventArgs e) { }
    }
}
