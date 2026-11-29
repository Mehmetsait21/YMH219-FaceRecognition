# OpenCV ile Yüz Algılama ve Tanıma (YMH219-FaceRecognition)

OpenCvSharp kütüphanesi kullanılarak geliştirilmiş bir Windows Forms uygulaması.
Kameradan veya dosyadan alınan görüntüde yüzler algılanır, dikdörtgenle işaretlenir
ve kullanıcının oluşturduğu küçük yerel örnek kümesi üzerinde temel bir
tanıma/etiketleme yapılır.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

> **Kapsam ve gizlilik:** Uygulama yalnızca ders kapsamında, yerel ve gönüllü
> örneklerle kullanılmak üzere hazırlanmıştır. Eklenen yüz örnekleri yalnızca
> kullanıcının bilgisayarında (`Belgeler\YMH219-YuzVerisi`) saklanır; depoya
> yüklenmez ve hiçbir yere gönderilmez.

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 9, Windows Forms
- `OpenCvSharp4` — OpenCV için .NET sarmalayıcı
- `OpenCvSharp4.runtime.win` — Windows x64 yerel kütüphaneleri
- `OpenCvSharp4.runtime.win-arm64` — Windows ARM64 yerel kütüphaneleri
- Haar Cascade modeli: `haarcascade_frontalface_default.xml` (OpenCV)

> **Geliştirme notu:** `OpenCvSharp4.Extensions` paketinin güncel sürümü .NET 9
> Windows Forms ile kütüphane sürümü çakışmasına (TypeInitializationException)
> yol açtığı için kaldırıldı; Mat → Bitmap dönüşümü `Cv2.ImEncode` ile yapıldı.

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-FaceRecognition.git`
3. `FaceRecognition` klasöründeki çözümü açın; NuGet paketleri otomatik geri yüklenir.
4. F5 ile çalıştırın.

## Kullanım
1. **Görüntü Seç** ile bir fotoğraf açın veya **Kamera Başlat** ile kamerayı açın.
2. Algılanan yüz yeşil dikdörtgenle işaretlenir.
3. **Kişi adı** kutusuna etiketi yazıp **Görüntüdeki Yüzü Örnek Olarak Ekle**'ye basın
   (her kişi için 3-5 örnek önerilir).
4. En az iki kişiden örnek eklendiğinde tanıma başlar; yüzün üzerinde tahmin edilen
   etiket ve benzerlik yüzdesi gösterilir.
5. Benzerlik **Bilinmeyen eşiği**'nin altındaysa yüz "Bilinmeyen" olarak etiketlenir.

## Nasıl Çalışır?
- **Algılama:** Görüntü gri tonlamaya çevrilip histogramı dengelenir, Haar Cascade
  sınıflandırıcısı (`DetectMultiScale`) ile yüz bölgeleri bulunur.
- **Tanıma:** Her yüz 100×100 gri görüntüye çevrilir ve LBP (Local Binary Pattern)
  kodları hesaplanır. Görüntü 5×5 hücreye bölünüp her hücrenin LBP histogramı
  çıkarılır. Yeni yüz, kayıtlı örnekler arasında ki-kare uzaklığına göre en yakın
  örneğin etiketiyle eşleştirilir ve uzaklık benzerlik yüzdesine çevrilir.

## Özellikler
- Dosyadan görüntü seçme (JPG/PNG/BMP, Türkçe karakterli dosya yolları desteklenir)
- Kamera Başlat / Durdur (canlı görüntüde algılama ve tanıma)
- Birden fazla yüzü aynı karede işaretleme
- Basit eğitim ekranı: etiketle örnek ekleme, kayıtlı kişi ve örnek sayılarını listeleme
- Tahmin edilen etiket ve benzerlik (güven) yüzdesi
- Ayarlanabilir "Bilinmeyen" eşiği
- Hata yönetimi: model dosyası bulunamadığında, kamera açılamadığında veya
  görüntü okunamadığında kullanıcıya anlaşılır mesaj gösterilir

## Ekran Görüntüleri

### Yüz Algılama ve Tanıma Sonucu
![Tanıma](screenshots/1.png)

### Örnek Ekleme
![Örnek ekleme](screenshots/2.png)

### Kamera Bulunamadığında Hata Bildirimi
![Kamera hatası](screenshots/3.png)

## Proje Yapısı
- `YuzAlgilayici.cs` — Haar Cascade modelini yükler, görüntüdeki yüzleri bulur
- `YuzTanima.cs` — Örnek kümesini yönetir; LBP özellik çıkarımı, örnek kaydetme ve tahmin
- `Form1.cs` — Görüntü seçme, kamera, örnek ekleme ve sonuçların gösterimi
- `Modeller/haarcascade_frontalface_default.xml` — Yüz algılama modeli

## Bilinen Sınırlamalar / Geliştirme Notları
- Tanıma basit bir en yakın komşu yöntemidir; ışık, açı ve ifade değişimlerinde
  doğruluk düşebilir. Örnek sayısı arttıkça sonuç iyileşir.
- Haar Cascade önden çekilmiş yüzlerde en iyi sonucu verir.
- Proje sanal makinede (UTM, Windows ARM) geliştirildiği için kamera erişimi test
  ortamında yoktu; kamera özelliği gerçek bir Windows bilgisayarda kullanılabilir.

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074
