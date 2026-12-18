using System.IO.Ports;

namespace Bass_Calibration_App.classes
{
    /// <summary>
    /// Seri port ayarlarının Türkçe görünen adları ile enum değerleri arasında dönüşüm.
    /// </summary>
    public static class SerialLabels
    {
        private static readonly (string Text, Parity Value)[] ParityMap =
        {
            ("Yok", Parity.None),
            ("Tek", Parity.Odd),
            ("Çift", Parity.Even),
            ("İşaret", Parity.Mark),
            ("Boşluk", Parity.Space),
        };

        private static readonly (string Text, StopBits Value)[] StopBitsMap =
        {
            ("Yok", StopBits.None),
            ("1", StopBits.One),
            ("2", StopBits.Two),
            ("1,5", StopBits.OnePointFive),
        };

        public static object[] ParityNames => ParityMap.Select(p => (object)p.Text).ToArray();
        public static object[] StopBitsNames => StopBitsMap.Select(p => (object)p.Text).ToArray();

        public static string ParityText(Parity p) => ParityMap.First(x => x.Value == p).Text;
        public static string StopBitsText(StopBits s) => StopBitsMap.First(x => x.Value == s).Text;

        public static Parity ParseParity(string? text) =>
            (ParityMap.Where(x => x.Text == text?.Trim()).Select(x => (Parity?)x.Value).FirstOrDefault() ?? Parity.None);

        public static StopBits ParseStopBits(string? text) =>
            (StopBitsMap.Where(x => x.Text == text?.Trim()).Select(x => (StopBits?)x.Value).FirstOrDefault() ?? StopBits.One);
    }
}
