using System;
using System.Collections.Generic;

namespace Bass_Calibration_App.classes
{
    public class CalibrationProject
    {
        public string Version { get; set; } = "1.0";
        public DateTime SavedAt { get; set; } = DateTime.Now;

        public List<double> Voltages { get; set; } = new();
        public List<double> Velocities { get; set; } = new();

        public double VSplit { get; set; } = 0.0;          // single/bi durumuna göre
        public string FitMode { get; set; } = "Poly+Exp";   // istersen

        // Katsayıları da kaydetmek istersen:
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double D { get; set; }
        public double E { get; set; }
        public double K1 { get; set; }
        public double K2 { get; set; }

        // Seçili gazı kaydetmek istersen (ID ile):
        public int? SelectedGasId { get; set; }
        public string SelectedGasName { get; set; }
    }
}
