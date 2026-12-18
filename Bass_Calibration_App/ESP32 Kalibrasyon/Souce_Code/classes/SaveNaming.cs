namespace Bass_Calibration_App
{
    /// <summary>
    /// Kayıt düzeni (firma/proje adı + seri numarası); aynı firmanın her cihazı kendi SN klasöründe:
    ///
    ///   &lt;seçilen klasör&gt;\&lt;ProjeAdı&gt;\&lt;SeriNo&gt;\&lt;ProjeAdı&gt;_SN&lt;SeriNo&gt;.xlsx
    ///                                         \&lt;ProjeAdı&gt;_SN&lt;SeriNo&gt;.calib.json
    ///                                         \&lt;ProjeAdı&gt;_SN&lt;SeriNo&gt;.png (+ _POS/_NEG, _S1.._S3)
    ///                                         \&lt;ProjeAdı&gt;_SN&lt;SeriNo&gt;_Kalibrasyon.pdf
    ///
    /// Aynı projedeki her cihaz kendi seri numarası klasöründe durur; dosya adları
    /// tek başına kopyalansa bile hangi proje/cihaza ait oldukları anlaşılır.
    /// </summary>
    public static class SaveNaming
    {
        /// <summary>Dosya/klasör adında kullanılamayan karakterleri '-' yapar, boşlukları kırpar.</summary>
        public static string Safe(string? text)
        {
            var s = (text ?? "").Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
                s = s.Replace(c, '-');
            return s.Trim(' ', '.');
        }

        /// <summary>Seri numarasının "SN" ön eki olmadan hâli (kullanıcı "SN123" yazdıysa "123").</summary>
        public static string SerialCore(string? serial)
        {
            var s = Safe(serial);
            if (s.StartsWith("SN", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(2).TrimStart('-', '_', ' ');
            return s;
        }

        /// <summary>Dosya adı tabanı: ProjeAdı_SN123</summary>
        public static string BaseName(string project, string serial) =>
            $"{Safe(project)}_SN{SerialCore(serial)}";

        /// <summary>Kayıt klasörü: kök\ProjeAdı\SN123</summary>
        public static string Folder(string root, string project, string serial) =>
            Path.Combine(root, Safe(project), "SN" + SerialCore(serial));

        public static bool IsValid(string? project, string? serial) =>
            Safe(project).Length > 0 && SerialCore(serial).Length > 0;

        /// <summary>
        /// Kullanıcının seçtiği klasörden asıl kök klasörü bulur; iç içe "FİRMA\FİRMA\..." oluşmasın:
        ///  - firma klasörünün kendisi seçildiyse       → üst klasörü kök kabul et
        ///  - firma içindeki bir SN klasörü seçildiyse  → iki üst klasörü kök kabul et
        /// </summary>
        public static string ResolveRoot(string selected, string project)
        {
            var dir = new DirectoryInfo(selected.TrimEnd('\\', '/'));
            string proj = Safe(project);
            bool Same(DirectoryInfo? d) => d != null && string.Equals(d.Name, proj, StringComparison.CurrentCultureIgnoreCase);

            if (Same(dir) && dir.Parent != null) return dir.Parent.FullName;
            if (dir.Name.StartsWith("SN", StringComparison.OrdinalIgnoreCase) && Same(dir.Parent) && dir.Parent!.Parent != null)
                return dir.Parent.Parent.FullName;
            return dir.FullName;
        }

        // ---- son kullanılan kök klasör (uygulama kapansa da hatırlanır) ----
        private static string SettingsFile => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BassCalibration", "son_kayit_klasoru.txt");

        public static string? LastRoot
        {
            get
            {
                try
                {
                    var p = File.Exists(SettingsFile) ? File.ReadAllText(SettingsFile).Trim() : null;
                    return !string.IsNullOrEmpty(p) && Directory.Exists(p) ? p : null;
                }
                catch { return null; }
            }
            set
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
                    File.WriteAllText(SettingsFile, value ?? "");
                }
                catch { /* ayar yazılamazsa sorun değil */ }
            }
        }
    }
}
