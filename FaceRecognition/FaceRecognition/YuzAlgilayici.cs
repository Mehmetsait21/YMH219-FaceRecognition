using OpenCvSharp;

namespace FaceRecognition
{
    // Haar Cascade modeli ile görüntüdeki yüzleri bulur
    public class YuzAlgilayici : IDisposable
    {
        private readonly CascadeClassifier siniflandirici;

        // Model dosyası yoksa veya bozuksa hata fırlatır (formda yakalanır)
        public YuzAlgilayici(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı:\n" + modelYolu);

            siniflandirici = new CascadeClassifier(modelYolu);
            if (siniflandirici.Empty())
                throw new InvalidOperationException("Model dosyası okunamadı veya bozuk:\n" + modelYolu);
        }

        // Görüntüdeki yüzlerin konumlarını döndürür
        public Rect[] YuzleriBul(Mat goruntu)
        {
            using var gri = new Mat();
            Cv2.CvtColor(goruntu, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);
            return siniflandirici.DetectMultiScale(gri, 1.1, 5,
                HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
        }

        public void Dispose() => siniflandirici.Dispose();
    }
}