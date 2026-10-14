using System.IO;
using System.Text.Json;

namespace Bass_Calibration_App.classes
{
    public static class CalibFile
    {
        public static void Save(string path, CalibrationProject p)
        {
            var json = JsonSerializer.Serialize(p, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public static CalibrationProject Load(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<CalibrationProject>(json)
                   ?? throw new InvalidDataException("Dosya okunamadı/bozuk.");
        }
    }
}
