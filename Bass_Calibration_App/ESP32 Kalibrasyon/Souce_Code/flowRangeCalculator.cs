using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;

namespace Bass_Calibration_App
{
    public partial class flowRangeCalculator : Form
    {
        private class GasData
        {
            public string Name { get; set; } = "";
            public double ThermalConductivity { get; set; }
            public double Density { get; set; }
            public double SpecificGravity { get; set; } // K-factor (thermal MFM correction factor)
            public double MolarMass { get; set; }
            public int Id { get; set; }
            public override string ToString() => Name;
        }

        // Air calibration ranges in Nm³/h at 0 °C, 1.013 bar a.
        // qMax rounded down to a multiple of 10 → v_max ≈ 94..100 Nm/s.
        // qMin derived from v_min ≈ 1.09 m/s (turndown ~1:91.7).
        private static readonly Dictionary<int, (double qMin, double qMax)> AirRanges = new()
        {
            { 15,  (0.7,      60.0) },
            { 20,  (1.2,     110.0) },
            { 25,  (1.9,     170.0) },
            { 32,  (3.2,     280.0) },
            { 40,  (4.9,     450.0) },
            { 50,  (7.7,     700.0) },
            { 65,  (13.0,   1190.0) },
            { 80,  (19.7,   1800.0) },
            { 100, (30.8,   2820.0) },
            { 125, (48.2,   4410.0) },
            { 150, (69.4,   6360.0) },
            { 200, (123.3, 11300.0) },
            { 250, (192.6, 17670.0) },
            { 300, (277.4, 25440.0) },
            { 350, (377.5, 34630.0) },
            { 400, (493.1, 45230.0) },
            { 450, (624.1, 57250.0) },
            { 500, (770.5, 70680.0) },
        };

        private List<GasData> _gases = new();

        public flowRangeCalculator()
        {
            InitializeComponent();
            LoadGases();
            FillCombos();
            UpdateResults();
        }

        private void flowRangeCalculator_Load(object sender, EventArgs e)
        {
        }

        private void LoadGases()
        {
            try
            {
                string? jsonStr = null;
                var asm = Assembly.GetExecutingAssembly();
                var resName = asm.GetManifestResourceNames()
                    .FirstOrDefault(n => n.EndsWith("gases.json", StringComparison.OrdinalIgnoreCase));
                if (resName != null)
                {
                    using var s = asm.GetManifestResourceStream(resName);
                    if (s != null)
                    {
                        using var rdr = new StreamReader(s);
                        jsonStr = rdr.ReadToEnd();
                    }
                }

                if (jsonStr == null)
                {
                    var p = Path.Combine(AppContext.BaseDirectory, "gases.json");
                    if (File.Exists(p)) jsonStr = File.ReadAllText(p);
                }

                if (jsonStr != null)
                {
                    _gases = JsonSerializer.Deserialize<List<GasData>>(jsonStr,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gaz verileri yüklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillCombos()
        {
            cmbGas.Items.Clear();
            foreach (var g in _gases.OrderBy(x => x.Id))
                cmbGas.Items.Add(g);
            if (cmbGas.Items.Count > 0) cmbGas.SelectedIndex = 0;

            cmbDN.Items.Clear();
            foreach (var dn in AirRanges.Keys.OrderBy(x => x))
                cmbDN.Items.Add("DN " + dn);
            cmbDN.SelectedIndex = 0;

            cmbUnit.Items.Clear();
            cmbUnit.Items.AddRange(new object[]
            {
                "Nm³/h", "Nm³/min", "Nm³/s",
                "Sm³/h", "Sm³/min", "Sm³/s",
                "Nl/h",  "Nl/min",  "Nl/s",
                "kg/h",  "kg/min",  "kg/s",
                "gal/h", "gal/min", "gal/s"
            });
            cmbUnit.SelectedIndex = 0;

            cmbGas.SelectedIndexChanged += (s, e) => UpdateResults();
            cmbDN.SelectedIndexChanged += (s, e) => UpdateResults();
            cmbUnit.SelectedIndexChanged += (s, e) => UpdateResults();
        }

        private void UpdateResults()
        {
            if (cmbGas.SelectedItem is not GasData g) return;
            if (cmbDN.SelectedIndex < 0 || cmbUnit.SelectedIndex < 0) return;

            int dn = AirRanges.Keys.OrderBy(x => x).ElementAt(cmbDN.SelectedIndex);
            var (qMinAir, qMaxAir) = AirRanges[dn];

            double k = g.SpecificGravity; // gas correction factor for  FTMF
            double qMinNm3h = qMinAir * k;
            double qMaxNm3h = qMaxAir * k;

            double areaM2 = Math.PI * Math.Pow(dn / 2000.0, 2);
            double vMax = (qMaxNm3h / 3600.0) / areaM2; // m/s at standard conditions

            string unit = cmbUnit.SelectedItem?.ToString() ?? "Nm³/h";
            double rho = g.Density; // kg / Nm³ at 0 °C, 1.013 bar
            // All factors convert FROM Nm³/h TO the selected unit
            double factor = unit switch
            {
                "Nm³/h" => 1.0,
                "Nm³/min" => 1.0 / 60.0,
                "Nm³/s" => 1.0 / 3600.0,

                "Sm³/h" => 1.0,              // treated same as Nm³ (matches ESP32)
                "Sm³/min" => 1.0 / 60.0,
                "Sm³/s" => 1.0 / 3600.0,

                "Nl/h" => 1000.0,
                "Nl/min" => 1000.0 / 60.0,
                "Nl/s" => 1000.0 / 3600.0,

                "kg/h" => rho,
                "kg/min" => rho / 60.0,
                "kg/s" => rho / 3600.0,

                "gal/h" => 264.172,
                "gal/min" => 264.172 / 60.0,
                "gal/s" => 264.172 / 3600.0,

                _ => 1.0
            };

            lblKFactor.Text = k.ToString("0.####");
            lblMin.Text = (qMinNm3h * factor).ToString("0.####") + "  " + unit;
            lblMax.Text = (qMaxNm3h * factor).ToString("0.####") + "  " + unit;
            lblVMax.Text = vMax.ToString("0.##") + "  Nm/s";
        }

        private void lblHeader_Click(object sender, EventArgs e)
        {

        }
    }
}
