using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO.Compression;
using System.Text;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Kalibrasyon bilgi formu: her kalibrasyon eğrisi için bir A4 sayfa
    /// (başlık, bilgiler, grafik, ölçüm tablosu, katsayılar, imza alanları).
    /// Sayfalar 200 dpi çizilip kayıpsız (Flate) olarak PDF'e gömülür; ek kütüphane gerekmez.
    /// </summary>
    public static class CertificatePdf
    {
        public sealed class Info
        {
            public string Project = "", Serial = "", Mode = "", Gas = "", CertNo = "";
            public DateTime Date = DateTime.Now;
            public Image? Logo;
        }

        public sealed class Curve
        {
            public string Title = "";
            public double[] V = Array.Empty<double>();   // voltaj (V)
            public double[] U = Array.Empty<double>();   // referans hız (m/s)
            public double A, B, C, D, E, K1, K2, VSplit;
            public string? GraphPng;

            /// <summary>Gönderilen katsayılarla hız: VSplit altında K1·e^(K2·V), üstünde 4. derece polinom.</summary>
            public double Model(double v)
            {
                bool hasExp = Math.Abs(K1) > 1e-12 && Math.Abs(K2) > 1e-12;
                if (hasExp && v < VSplit) return K1 * Math.Exp(K2 * v);
                return (((A * v + B) * v + C) * v + D) * v + E;
            }
        }

        private const float Dpi = 200f;
        private static int Mm(float mm) => (int)Math.Round(mm / 25.4f * Dpi);

        private static readonly Color BassBlue = Color.FromArgb(29, 77, 109);
        private static readonly Color TextDark = Color.FromArgb(30, 45, 62);
        private static readonly Color Muted = Color.FromArgb(110, 125, 140);
        private static readonly Color Line = Color.FromArgb(214, 222, 230);
        private static readonly Color Zebra = Color.FromArgb(246, 248, 250);

        public static void Save(string path, Info info, IReadOnlyList<Curve> curves)
        {
            var pages = new List<Bitmap>();
            try
            {
                for (int i = 0; i < curves.Count; i++)
                    pages.Add(RenderPage(info, curves[i], i + 1, curves.Count));
                WritePdf(path, pages);
            }
            finally
            {
                foreach (var p in pages) p.Dispose();
            }
        }

        // ================== Sayfa çizimi ==================
        private static Bitmap RenderPage(Info info, Curve c, int pageNo, int pageCount)
        {
            int W = Mm(210), H = Mm(297);
            var bmp = new Bitmap(W, H, PixelFormat.Format24bppRgb);
            bmp.SetResolution(Dpi, Dpi);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.PageUnit = GraphicsUnit.Pixel;

            int L = Mm(16), R = W - Mm(16), y = Mm(14);
            var inv = CultureInfo.GetCultureInfo("tr-TR");

            using var fTitle = new Font("Segoe UI Semibold", 17f, FontStyle.Bold);
            using var fH = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
            using var fN = new Font("Segoe UI", 9f);
            using var fS = new Font("Segoe UI", 7.5f);
            using var fSB = new Font("Segoe UI Semibold", 8f, FontStyle.Bold);
            using var fCap = new Font("Segoe UI Semibold", 7f, FontStyle.Bold);
            using var blue = new SolidBrush(BassBlue);
            using var dark = new SolidBrush(TextDark);
            using var muted = new SolidBrush(Muted);

            // --- başlık ---
            if (info.Logo != null)
            {
                int lh = Mm(13);
                int lw = (int)(info.Logo.Width * (lh / (float)info.Logo.Height));
                g.DrawImage(info.Logo, new Rectangle(L, y, lw, lh));
            }
            var rightFmt = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString("KALİBRASYON BİLGİ FORMU", fTitle, blue, new RectangleF(L, y - Mm(1), R - L, Mm(9)), rightFmt);
            g.DrawString($"Belge No: {info.CertNo}", fN, muted, new RectangleF(L, y + Mm(8), R - L, Mm(5)), rightFmt);
            y += Mm(17);
            using (var bp = new Pen(BassBlue, Mm(0.7f))) g.DrawLine(bp, L, y, R, y);
            y += Mm(5);

            // --- bilgiler (2 sütun) ---
            var fields = new (string k, string v)[]
            {
                ("Proje", info.Project), ("Seri Numarası", info.Serial),
                ("Kalibrasyon Modu", info.Mode), ("Ölçüm", c.Title),
                ("Gaz", info.Gas), ("Tarih", info.Date.ToString("dd.MM.yyyy HH:mm", inv)),
            };
            int colW = (R - L) / 2;
            for (int i = 0; i < fields.Length; i++)
            {
                int cx = L + (i % 2) * colW, cy = y + (i / 2) * Mm(10);
                g.DrawString(fields[i].k.ToUpper(inv), fCap, muted, cx, cy);
                g.DrawString(string.IsNullOrWhiteSpace(fields[i].v) ? "—" : fields[i].v, fH, dark, cx, cy + Mm(3.2f));
            }
            y += Mm(31);

            // --- grafik ---
            int gh = Mm(68);
            var gr = new Rectangle(L, y, R - L, gh);
            using (var lp = new Pen(Line)) g.DrawRectangle(lp, gr);
            if (c.GraphPng != null && File.Exists(c.GraphPng))
            {
                using var fs = new FileStream(c.GraphPng, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                float s = Math.Min((gr.Width - Mm(2)) / (float)img.Width, (gr.Height - Mm(2)) / (float)img.Height);
                int iw = (int)(img.Width * s), ih = (int)(img.Height * s);
                g.DrawImage(img, new Rectangle(gr.X + (gr.Width - iw) / 2, gr.Y + (gr.Height - ih) / 2, iw, ih));
            }
            else
            {
                g.DrawString("Grafik bulunamadı", fN, muted, gr, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            }
            y += gh + Mm(5);

            // --- tablo ---
            string[] head = { "No", "Referans Hız (m/s)", "Voltaj (V)", "Eğri Hızı (m/s)", "Sapma (m/s)", "Sapma (%)" };
            float[] cw = { 0.08f, 0.20f, 0.17f, 0.19f, 0.18f, 0.18f };
            int rowH = Mm(4.3f), tw = R - L;
            var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            g.FillRectangle(blue, L, y, tw, rowH + Mm(1));
            float hx = L;
            using (var white = new SolidBrush(Color.White))
                for (int j = 0; j < head.Length; j++)
                {
                    g.DrawString(head[j], fSB, white, new RectangleF(hx, y, cw[j] * tw, rowH + Mm(1)), center);
                    hx += cw[j] * tw;
                }
            y += rowH + Mm(1);

            int n = Math.Min(c.V.Length, c.U.Length);
            double maxAbs = 0, maxPct = 0;
            for (int i = 0; i < n; i++)
            {
                double model = c.Model(c.V[i]);
                double dev = Math.Abs(model) - Math.Abs(c.U[i]);           // yönden bağımsız büyüklük farkı
                double? pct = Math.Abs(c.U[i]) >= 0.5 ? dev / Math.Abs(c.U[i]) * 100 : null;
                if (Math.Abs(c.U[i]) >= 2) { maxAbs = Math.Max(maxAbs, Math.Abs(dev)); if (pct.HasValue) maxPct = Math.Max(maxPct, Math.Abs(pct.Value)); }

                if (i % 2 == 1) using (var zb = new SolidBrush(Zebra)) g.FillRectangle(zb, L, y, tw, rowH);
                string[] cells =
                {
                    (i + 1).ToString(inv),
                    c.U[i].ToString("0.00", inv),
                    c.V[i].ToString("0.0000", inv),
                    model.ToString("0.00", inv),
                    dev.ToString("+0.00;-0.00;0.00", inv),
                    pct.HasValue ? pct.Value.ToString("+0.0;-0.0;0.0", inv) : "—",
                };
                float x = L;
                for (int j = 0; j < cells.Length; j++)
                {
                    g.DrawString(cells[j], fS, dark, new RectangleF(x, y, cw[j] * tw, rowH), center);
                    x += cw[j] * tw;
                }
                y += rowH;
            }
            using (var lp = new Pen(Line)) g.DrawLine(lp, L, y, R, y);
            y += Mm(3);

            // --- özet + katsayılar ---
            g.DrawString($"2 m/s ve üzeri noktalarda en büyük sapma: {maxAbs.ToString("0.00", inv)} m/s  ·  okumaya göre en fazla %{maxPct.ToString("0.0", inv)}",
                fSB, dark, L, y);
            y += Mm(5);
            string coef = string.Format(CultureInfo.InvariantCulture,
                "Katsayılar:  A = {0:G6}   B = {1:G6}   C = {2:G6}   D = {3:G6}   E = {4:G6}   ·   K1 = {5:G6}   K2 = {6:G6}   ·   Ayrım (VSplit) = {7:0.000} V",
                c.A, c.B, c.C, c.D, c.E, c.K1, c.K2, c.VSplit);
            g.DrawString(coef, fS, muted, new RectangleF(L, y, tw, Mm(8)));

            // --- imzalar ---
            int sy = H - Mm(40);
            int sw = (tw - Mm(10)) / 2;
            foreach (var (label, sx) in new[] { ("Kalibrasyonu Yapan", L), ("Onaylayan", L + sw + Mm(10)) })
            {
                g.DrawString(label.ToUpper(inv), fCap, muted, sx, sy);
                g.DrawString("Ad Soyad:", fS, muted, sx, sy + Mm(6));
                g.DrawString("İmza:", fS, muted, sx, sy + Mm(14));
                using var sp = new Pen(Line);
                g.DrawLine(sp, sx + Mm(16), sy + Mm(10), sx + sw, sy + Mm(10));
                g.DrawLine(sp, sx + Mm(16), sy + Mm(18), sx + sw, sy + Mm(18));
            }

            // --- alt bilgi ---
            using (var lp = new Pen(Line)) g.DrawLine(lp, L, H - Mm(14), R, H - Mm(14));
            g.DrawString("Bass Instruments  ·  Bu belge Bass Calibration yazılımı ile oluşturulmuştur.", fS, muted, L, H - Mm(12));
            g.DrawString($"Sayfa {pageNo} / {pageCount}", fS, muted, new RectangleF(L, H - Mm(12), tw, Mm(5)), rightFmt);

            return bmp;
        }

        // ================== Asgari PDF yazıcı ==================
        private static void WritePdf(string path, List<Bitmap> pages)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            var offsets = new List<long>();
            void Raw(string s) { var b = Encoding.ASCII.GetBytes(s); fs.Write(b, 0, b.Length); }
            void BeginObj(int id) { offsets.Add(fs.Position); Raw($"{id} 0 obj\n"); }

            Raw("%PDF-1.4\n");
            int n = pages.Count;
            // nesne numaraları: 1 katalog, 2 sayfalar, sonra her sayfa için (sayfa, içerik, görüntü)
            BeginObj(1); Raw("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
            var kids = string.Join(" ", Enumerable.Range(0, n).Select(i => $"{3 + i * 3} 0 R"));
            BeginObj(2); Raw($"<< /Type /Pages /Kids [{kids}] /Count {n} >>\nendobj\n");

            const string pw = "595.28", ph = "841.89";
            for (int i = 0; i < n; i++)
            {
                int pageId = 3 + i * 3, contentId = pageId + 1, imgId = pageId + 2;
                BeginObj(pageId);
                Raw($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {pw} {ph}] /Resources << /XObject << /Im{i} {imgId} 0 R >> >> /Contents {contentId} 0 R >>\nendobj\n");

                string content = $"q {pw} 0 0 {ph} 0 0 cm /Im{i} Do Q";
                BeginObj(contentId);
                Raw($"<< /Length {content.Length} >>\nstream\n{content}\nendstream\nendobj\n");

                byte[] data = Compress(pages[i]);
                BeginObj(imgId);
                Raw($"<< /Type /XObject /Subtype /Image /Width {pages[i].Width} /Height {pages[i].Height} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /FlateDecode /Length {data.Length} >>\nstream\n");
                fs.Write(data, 0, data.Length);
                Raw("\nendstream\nendobj\n");
            }

            long xref = fs.Position;
            int count = offsets.Count + 1;
            Raw($"xref\n0 {count}\n0000000000 65535 f \n");
            foreach (var o in offsets) Raw($"{o:D10} 00000 n \n");
            Raw($"trailer\n<< /Size {count} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        }

        /// <summary>24 bit bitmap → satır satır RGB → zlib (FlateDecode).</summary>
        private static byte[] Compress(Bitmap bmp)
        {
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var bd = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                int rowBytes = bmp.Width * 3;
                var row = new byte[rowBytes];
                using var ms = new MemoryStream();
                using (var z = new ZLibStream(ms, CompressionLevel.Optimal, leaveOpen: true))
                {
                    for (int y = 0; y < bmp.Height; y++)
                    {
                        System.Runtime.InteropServices.Marshal.Copy(bd.Scan0 + y * bd.Stride, row, 0, rowBytes);
                        for (int x = 0; x < rowBytes; x += 3) (row[x], row[x + 2]) = (row[x + 2], row[x]); // BGR → RGB
                        z.Write(row, 0, rowBytes);
                    }
                }
                return ms.ToArray();
            }
            finally { bmp.UnlockBits(bd); }
        }
    }
}
