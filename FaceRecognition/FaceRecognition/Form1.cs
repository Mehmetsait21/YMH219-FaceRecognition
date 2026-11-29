using OpenCvSharp;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzAlgilayici? algilayici;
        private readonly YuzTanima tanima;
        private VideoCapture? kamera;
        private Mat? sonGoruntu;                        // Ekrandaki son görüntü
        private Rect[] sonYuzler = Array.Empty<Rect>(); // Son görüntüde bulunan yüzler

        public Form1()
        {
            InitializeComponent();

            // Örnekler Belgeler\YMH219-YuzVerisi klasöründe saklanýr (GitHub'a yüklenmez)
            string veri = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "YMH219-YuzVerisi");
            tanima = new YuzTanima(veri);

            ModeliYukle();
            OrnekleriYukle();

            btnGorselSec.Click += BtnGorselSec_Click;
            btnKamera.Click += BtnKamera_Click;
            btnOrnekEkle.Click += BtnOrnekEkle_Click;
            btnVeriKlasoru.Click += (s, e) =>
                System.Diagnostics.Process.Start("explorer.exe", tanima.VeriKlasoru);
            kameraTimer.Tick += KameraTimer_Tick;
            nudEsik.ValueChanged += (s, e) =>
            {
                if (sonGoruntu != null && kamera == null) Isle(sonGoruntu);
            };
            FormClosing += (s, e) =>
            {
                KamerayiDurdur();
                algilayici?.Dispose();
                sonGoruntu?.Dispose();
            };

            DurumYaz("Hazýr. Bir görüntü seçin veya kamerayý baþlatýn.");
        }

        // Haar Cascade model dosyasýný yükler; yoksa kullanýcýyý bilgilendirir
        private void ModeliYukle()
        {
            string yol = Path.Combine(AppContext.BaseDirectory, "Modeller",
                                      "haarcascade_frontalface_default.xml");
            try
            {
                algilayici = new YuzAlgilayici(yol);
            }
            catch (Exception ex)
            {
                algilayici = null;
                MessageBox.Show(ex.Message + "\n\nYüz algýlama yapýlamayacak.",
                    "Model dosyasý hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OrnekleriYukle()
        {
            try
            {
                tanima.Yukle();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is OpenCVException)
            {
                MessageBox.Show("Kayýtlý örnekler okunamadý: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            EtiketListesiniYenile();
        }

        private void EtiketListesiniYenile()
        {
            lstEtiketler.Items.Clear();
            foreach (var (etiket, sayi) in tanima.EtiketOzeti())
                lstEtiketler.Items.Add($"{etiket}  ({sayi} örnek)");

            lblOrnekler.Text = tanima.Hazir
                ? $"Kayýtlý örnekler: {tanima.EtiketSayisi} kiþi (tanýma hazýr)"
                : $"Kayýtlý örnekler: en az 2 kiþi gerekli ({tanima.EtiketSayisi}/2)";
        }

        private void BtnGorselSec_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Resim dosyalarý|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Görüntü seçin"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            KamerayiDurdur();
            try
            {
                // Türkçe karakterli yollar için dosya byte olarak okunup çözülür
                var goruntu = Cv2.ImDecode(File.ReadAllBytes(dialog.FileName), ImreadModes.Color);
                if (goruntu.Empty())
                    throw new InvalidOperationException("Dosya resim olarak okunamadý.");

                Isle(goruntu);
                DurumYaz("Görüntü: " + Path.GetFileName(dialog.FileName));
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidOperationException || ex is OpenCVException)
            {
                MessageBox.Show("Görüntü açýlamadý: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Görüntüde yüzleri bulur, tanýr, dikdörtgen ve etiketle iþaretleyip gösterir
        private void Isle(Mat goruntu)
        {
            if (!ReferenceEquals(sonGoruntu, goruntu))
            {
                sonGoruntu?.Dispose();
                sonGoruntu = goruntu;
            }
            sonYuzler = algilayici?.YuzleriBul(goruntu) ?? Array.Empty<Rect>();

            var bitmap = BitmapeCevir(goruntu);
            lstSonuclar.Items.Clear();

            using (var g = Graphics.FromImage(bitmap))
            using (var kalem = new Pen(Color.Lime, Math.Max(2, bitmap.Width / 300)))
            using (var yazi = new Font("Segoe UI", Math.Max(10, bitmap.Width / 50), FontStyle.Bold))
            {
                for (int i = 0; i < sonYuzler.Length; i++)
                {
                    var r = sonYuzler[i];
                    string etiket = "Yüz " + (i + 1);

                    if (tanima.Hazir)
                    {
                        using var yuz = YuzTanima.YuzuHazirla(goruntu, r);
                        var (tahmin, guven) = tanima.Tahmin(yuz);
                        etiket = guven >= (double)nudEsik.Value
                            ? $"{tahmin} (%{guven:0})"
                            : $"Bilinmeyen (%{guven:0})";
                    }

                    g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);
                    var boyut = g.MeasureString(etiket, yazi);
                    float y = Math.Max(0, r.Y - boyut.Height);
                    g.FillRectangle(Brushes.Black, r.X, y, boyut.Width, boyut.Height);
                    g.DrawString(etiket, yazi, Brushes.Lime, r.X, y);
                    lstSonuclar.Items.Add($"Yüz {i + 1}: {etiket}");
                }
            }

            var eski = picGoruntu.Image;
            picGoruntu.Image = bitmap;
            eski?.Dispose();

            if (algilayici == null) lstSonuclar.Items.Add("Model yüklenemediði için algýlama yapýlamýyor.");
            else if (sonYuzler.Length == 0) lstSonuclar.Items.Add("Yüz bulunamadý.");
            else if (!tanima.Hazir) lstSonuclar.Items.Add("Tanýma için en az 2 kiþiden örnek ekleyin.");
        }

        private void BtnKamera_Click(object? sender, EventArgs e)
        {
            if (kamera != null)
            {
                KamerayiDurdur();
                DurumYaz("Kamera durduruldu.");
                return;
            }

            try
            {
                kamera = new VideoCapture(0);
                if (!kamera.IsOpened())
                    throw new InvalidOperationException("Kamera bulunamadý veya baþka bir uygulama tarafýndan kullanýlýyor.");

                kameraTimer.Start();
                btnKamera.Text = "Kamera Durdur";
                DurumYaz("Kamera çalýþýyor...");
            }
            catch (Exception ex)
            {
                KamerayiDurdur();
                MessageBox.Show(ex.Message + "\n\nBunun yerine 'Görüntü Seç' ile bir resim kullanabilirsiniz.",
                    "Kamera hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KameraTimer_Tick(object? sender, EventArgs e)
        {
            if (kamera == null) return;

            var kare = new Mat();
            if (!kamera.Read(kare) || kare.Empty())
            {
                kare.Dispose();
                KamerayiDurdur();
                MessageBox.Show("Kameradan görüntü alýnamadý.", "Kamera hatasý",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Isle(kare);
        }

        private void KamerayiDurdur()
        {
            kameraTimer.Stop();
            kamera?.Release();
            kamera?.Dispose();
            kamera = null;
            btnKamera.Text = "Kamera Baþlat";
        }

        private void BtnOrnekEkle_Click(object? sender, EventArgs e)
        {
            if (sonGoruntu == null || sonYuzler.Length == 0)
            {
                MessageBox.Show("Önce içinde yüz bulunan bir görüntü seçin veya kamerayý baþlatýn.",
                    "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEtiket.Text))
            {
                MessageBox.Show("Kiþi adýný (etiket) yazýn.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEtiket.Focus();
                return;
            }

            // Birden fazla yüz varsa en büyüðünü örnek olarak al
            var enBuyuk = sonYuzler.OrderByDescending(r => r.Width * r.Height).First();
            try
            {
                using var yuz = YuzTanima.YuzuHazirla(sonGoruntu, enBuyuk);
                tanima.OrnekEkle(yuz, txtEtiket.Text);
                EtiketListesiniYenile();
                DurumYaz($"'{txtEtiket.Text.Trim()}' için örnek eklendi.");
                if (kamera == null) Isle(sonGoruntu);   // Sonucu hemen güncelle
            }
            catch (Exception ex) when (ex is ArgumentException || ex is IOException ||
                                       ex is UnauthorizedAccessException || ex is OpenCVException)
            {
                MessageBox.Show("Örnek eklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mat -> Bitmap: görüntü BMP olarak kodlanýp GDI+ ile okunur (ek paket gerektirmez)
        private static Bitmap BitmapeCevir(Mat goruntu)
        {
            Cv2.ImEncode(".bmp", goruntu, out byte[] veri);
            using var akis = new MemoryStream(veri);
            using var gecici = new Bitmap(akis);
            return new Bitmap(gecici);   // Akýþtan baðýmsýz bir kopya döndür
        }

        private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;
    }
}