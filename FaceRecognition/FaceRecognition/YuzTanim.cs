using System.Runtime.InteropServices;
using OpenCvSharp;

namespace FaceRecognition
{
    // Yerel örnek kümesi ile basit yüz tanıma:
    // Her yüz LBP (Local Binary Pattern) ızgara histogramına çevrilir,
    // yeni yüz en benzer örneğin etiketiyle eşleştirilir (en yakın komşu).
    public class YuzTanima
    {
        public const int YuzBoyutu = 100;   // Yüzler 100x100 gri görüntüye çevrilir
        private const int Izgara = 5;       // 5x5 hücre
        private readonly string veriKlasoru;
        private readonly List<(string Etiket, float[] Ozellik)> ornekler = new();

        public YuzTanima(string veriKlasoru)
        {
            this.veriKlasoru = veriKlasoru;
            Directory.CreateDirectory(veriKlasoru);
        }

        public string VeriKlasoru => veriKlasoru;
        public int EtiketSayisi => ornekler.Select(o => o.Etiket).Distinct().Count();
        public bool Hazir => EtiketSayisi >= 2;   // Föy: en az iki etiket

        public Dictionary<string, int> EtiketOzeti() =>
            ornekler.GroupBy(o => o.Etiket).ToDictionary(g => g.Key, g => g.Count());

        // Kayıtlı örnekleri veri klasöründen yükler (her etiket ayrı klasör)
        public int Yukle()
        {
            ornekler.Clear();
            foreach (var klasor in Directory.GetDirectories(veriKlasoru))
            {
                string etiket = Path.GetFileName(klasor);
                foreach (var dosya in Directory.GetFiles(klasor, "*.png"))
                {
                    using var yuz = Cv2.ImDecode(File.ReadAllBytes(dosya), ImreadModes.Grayscale);
                    if (yuz.Empty()) continue;
                    using var hazir = Boyutla(yuz);
                    ornekler.Add((etiket, OzellikCikar(hazir)));
                }
            }
            return ornekler.Count;
        }

        // Yüzü görüntüden kesip 100x100 gri, ışığı dengelenmiş hâle getirir
        public static Mat YuzuHazirla(Mat goruntu, Rect bolge)
        {
            using var kesit = new Mat(goruntu, bolge);
            using var gri = new Mat();
            Cv2.CvtColor(kesit, gri, ColorConversionCodes.BGR2GRAY);
            return Boyutla(gri);
        }

        private static Mat Boyutla(Mat gri)
        {
            var sonuc = new Mat();
            Cv2.Resize(gri, sonuc, new OpenCvSharp.Size(YuzBoyutu, YuzBoyutu));
            Cv2.EqualizeHist(sonuc, sonuc);
            return sonuc;
        }

        // Yeni örnek ekler ve diske kaydeder
        public void OrnekEkle(Mat hazirYuz, string etiket)
        {
            etiket = etiket.Trim();
            if (etiket == "" || etiket.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException("Geçerli bir etiket (kişi adı) girin.");

            string klasor = Path.Combine(veriKlasoru, etiket);
            Directory.CreateDirectory(klasor);
            string dosya = Path.Combine(klasor, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
            Cv2.ImEncode(".png", hazirYuz, out byte[] veri);
            File.WriteAllBytes(dosya, veri);

            ornekler.Add((etiket, OzellikCikar(hazirYuz)));
        }

        // En benzer örneğin etiketini ve benzerlik yüzdesini döndürür
        public (string Etiket, double Guven) Tahmin(Mat hazirYuz)
        {
            if (!Hazir) return ("?", 0);

            float[] ozellik = OzellikCikar(hazirYuz);
            string enIyi = "?";
            double enKucuk = double.MaxValue;
            foreach (var (etiket, ornek) in ornekler)
            {
                double uzaklik = KiKareUzaklik(ozellik, ornek);
                if (uzaklik < enKucuk) { enKucuk = uzaklik; enIyi = etiket; }
            }

            // Uzaklık 0 (aynı) ile 2 (tamamen farklı) arası -> yüzdeye çevir
            double guven = Math.Max(0, 100 * (1 - enKucuk / 2));
            return (enIyi, guven);
        }

        // LBP: her pikseli 8 komşusuyla karşılaştırıp 0-255 arası bir kod üretir,
        // her ızgara hücresi için bu kodların histogramını çıkarır
        private static float[] OzellikCikar(Mat yuz)
        {
            var piksel = new byte[YuzBoyutu * YuzBoyutu];
            Marshal.Copy(yuz.Data, piksel, 0, piksel.Length);

            var hist = new float[Izgara * Izgara * 256];
            int hucre = YuzBoyutu / Izgara;
            int[] dy = { -1, -1, -1, 0, 1, 1, 1, 0 };
            int[] dx = { -1, 0, 1, 1, 1, 0, -1, -1 };

            for (int y = 1; y < YuzBoyutu - 1; y++)
            {
                for (int x = 1; x < YuzBoyutu - 1; x++)
                {
                    byte merkez = piksel[y * YuzBoyutu + x];
                    int kod = 0;
                    for (int k = 0; k < 8; k++)
                        if (piksel[(y + dy[k]) * YuzBoyutu + (x + dx[k])] >= merkez)
                            kod |= 1 << k;

                    int hucreNo = Math.Min(y / hucre, Izgara - 1) * Izgara + Math.Min(x / hucre, Izgara - 1);
                    hist[hucreNo * 256 + kod]++;
                }
            }

            // Her hücreyi normalize et (toplamı 1 olsun)
            for (int h = 0; h < Izgara * Izgara; h++)
            {
                float toplam = 0;
                for (int i = 0; i < 256; i++) toplam += hist[h * 256 + i];
                if (toplam > 0)
                    for (int i = 0; i < 256; i++) hist[h * 256 + i] /= toplam;
            }
            return hist;
        }

        // Ki-kare uzaklığı (hücre başına ortalama, 0..2 arası)
        private static double KiKareUzaklik(float[] a, float[] b)
        {
            double toplam = 0;
            for (int i = 0; i < a.Length; i++)
            {
                double s = a[i] + b[i];
                if (s > 0) toplam += (a[i] - b[i]) * (a[i] - b[i]) / s;
            }
            return toplam / (Izgara * Izgara);
        }
    }
}