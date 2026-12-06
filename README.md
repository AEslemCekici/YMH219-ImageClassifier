# 🌼 Çiçek Sınıflandırıcı — ML.NET Image Classifier

![C#](https://img.shields.io/badge/C%23-12-512BD4?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![ML.NET](https://img.shields.io/badge/ML.NET-Microsoft.ML-4F46E5)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?logo=windows&logoColor=white)
![Doğruluk](https://img.shields.io/badge/do%C4%9Fruluk-%2577.7-16A34A)

Seçilen bir çiçek fotoğrafının **papatya**, **gül** veya **ayçiçeği** olduğunu tahmin eden Windows Forms uygulaması. Model **ML.NET** ile uygulamanın içinden eğitilir, kaydedilir ve tahmin için kullanılır. Her tahminde tüm sınıfların olasılıkları gösterilir.

> YMH 219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi 7

---

## 📸 Ekran Görüntüleri

| Tek görsel tahmini | Klasördeki tüm görselleri tahmin etme |
|:---:|:---:|
| ![Tek tahmin](screenshots/tek-tahmin.png) | ![Toplu tahmin](screenshots/toplu-tahmin.png) |
| Seçilen görsel, tahmin, güven skoru ve tüm sınıfların olasılık çubukları | Klasördeki görsellerin tahmini, son tahminler listesi |

---

## ✨ Özellikler

- 🧠 **Uygulama içinden model eğitimi:** "Modeli Eğit" ile veri klasörü seçilir, model eğitilir ve `Model/cicek-modeli.zip` olarak kaydedilir
- 🖼️ **Görsel seçme veya sürükle-bırak:** Görsel PictureBox'ta gösterilir
- 🎯 **Tahmin + güven skoru:** Tahmin edilen kategori ve olasılığı (Yüksek / Orta / Düşük renkli gösterim)
- 📊 **Tüm sınıfların olasılıkları:** Her kategori için yüzde ve çubuk grafik
- 🗂️ **Toplu tahmin:** Bir klasördeki tüm görseller tek seferde tahmin edilir, özet gösterilir
- 💾 **Sonuçları kaydetme:** Tüm tahminler Excel'de açılabilen `.csv` dosyasına kaydedilir
- 🕘 **Son tahminler listesi:** Listeden bir satıra tıklanınca o görsel ve skorları tekrar gösterilir
- 🟢 **Durum rozeti:** Model durumu (yok / yükleniyor / eğitiliyor / hazır + doğruluk)
- ⚠️ **Hata yönetimi:** Bulunamayan dosya, desteklenmeyen uzantı, bozuk görsel, model yok / bozuk model, yetersiz veri klasörü

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | Uygulama dili ve çatısı |
| Windows Forms | Masaüstü arayüz |
| **Microsoft.ML** (NuGet) | Model eğitimi, değerlendirme, kaydetme ve tahmin |
| System.Drawing | Görüntü okuma ve renk özelliklerinin çıkarılması |
| System.Text.Json | Model bilgilerinin kaydı |

---

## 🧪 Veri Seti ve Eğitim Ortamı

| Bilgi | Değer |
|---|---|
| Veri seti | [TensorFlow Flowers](https://www.tensorflow.org/datasets/catalog/tf_flowers) (görseller CC BY 2.0 lisanslı) |
| Kullanılan kategoriler | 3 — Papatya (633), Gül (641), Ayçiçeği (699) |
| Toplam görüntü | 1973 |
| Eğitim / test | %80 / %20 (rastgele bölme) |
| Eğitim ortamı | Yerel, **CPU** (GPU kullanılmadı) |
| Test doğruluğu | **%77,7** |

**Yöntem:** Her görüntü 64x64'e küçültülür ve her pikselin rengi 27 renk kutusundan birine yerleştirilir (koyu, beyaz, gri + 12 renk tonu × soluk/canlı). Tüm görüntü ve orta bölge için ayrı renk dağılımı çıkarılır (54 özellik). ML.NET hattı: `MapValueToKey → NormalizeMinMax → LbfgsMaximumEntropy → MapKeyToValue`.

Veri seti boyutu nedeniyle depoya eklenmedi. Eğitilmiş model `Model/` klasöründe bulunduğu için uygulama doğrudan tahmin yapabilir.

---

## 🚀 Kurulum ve Çalıştırma

1. Depoyu klonlayın:

        git clone https://github.com/AEslemCekici/YMH219-ImageClassifier.git

2. `YMH219-ImageClassifier.sln` dosyasını **Visual Studio 2022** ile açın (.NET 8 SDK gerekli).
3. NuGet paketleri otomatik yüklenir (Microsoft.ML).
4. **F5** ile çalıştırın. Hazır model açılışta otomatik yüklenir.

**Modeli yeniden eğitmek için (isteğe bağlı):**

1. [flower_photos.tgz](https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz) dosyasını indirip ayıklayın.
2. Şu düzende bir klasör oluşturun (her alt klasör bir kategori):

        C:\Veri\cicekler\papatya\   (daisy fotoğrafları)
        C:\Veri\cicekler\gul\       (roses fotoğrafları)
        C:\Veri\cicekler\aycicegi\  (sunflowers fotoğrafları)

3. Uygulamada **Modeli Eğit** → klasörü seçin → **Evet**.

---

## 📖 Nasıl Kullanılır?

1. **Görsel Seç**'e tıklayın ya da görseli pencereye sürükleyin. Tahmin ve olasılıklar sağda görünür.
2. **Klasörü Tahmin Et** ile bir klasördeki tüm görselleri tahmin edin.
3. **Son tahminler** listesinde bir satıra tıklayarak eski bir sonucu tekrar görün.
4. **Sonuçları Kaydet** ile tüm tahminleri `.csv` olarak kaydedin.

---

## 📁 Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Form1.cs` | Arayüz, görünüm ayarları, kullanıcı etkileşimi ve hata mesajları |
| `GoruntuSiniflandirici.cs` | `GoruntuSiniflandirici` (eğitim, kaydetme, yükleme, tahmin), `OzellikCikarici` (görüntü → 54 sayısal özellik), `ModelBilgisi` |
| `ModelVerileri.cs` | `GoruntuGirdisi` (model girdisi), `TahminCiktisi` (model çıktısı) |
| `TahminSonucu.cs` | `TahminSonucu`, `SinifSkoru`, `EtiketAdlari` (klasör adı → Türkçe ad) |
| `SonucKaydedici.cs` | Sonuçları CSV dosyasına yazar |
| `Model/` | Eğitilmiş model (`cicek-modeli.zip`) ve bilgileri (`model-bilgisi.json`) |

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- Model yalnızca **renk dağılımına** bakar. Benzer renkli çiçekleri (ör. sarı gül ile ayçiçeği) karıştırabilir. Doğruluk %77,7.
- Önce **ML.NET Model Builder** denendi, ancak Visual Studio uzantısı eğitim sırasında hata verdi (`Microsoft.CodeAnalysis.CSharp` yüklenemedi).
- Ardından hazır sinir ağı (ResNet18, ONNX) ile özellik çıkarma denendi, ancak eğitim sırasında uygulama çöktü. Bu yüzden özellik çıkarma kodla yazıldı.
- Geliştirme fikri: kararlı bir ortamda derin öğrenme tabanlı özellik çıkarma (ResNet / Model Builder) ile doğruluk %90'ın üzerine çıkarılabilir.
- Yalnızca eğitildiği 3 kategoriyi tanır. Başka bir çiçek verilirse en yakın kategoriyi tahmin eder.

---

## 👩‍💻 Geliştirici

**Ayşe Eslem Çekici** — 250541026