using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    // Eğitilen modelle ilgili bilgiler (README ve durum rozeti için)
    public class ModelBilgisi
    {
        public double Dogruluk { get; set; }
        public DateTime EgitimTarihi { get; set; }
        public int GoruntuSayisi { get; set; }
        public int AtlananGorsel { get; set; }
        public double SureSaniye { get; set; }
        public Dictionary<string, int> Kategoriler { get; set; } = new();
    }

    // Bir görüntüyü modele verilecek sayılara dönüştürür:
    // görüntü 64x64'e küçültülür, her pikselin rengi 27 renk kutusundan birine atılır,
    // tüm görüntü ve orta bölge için ayrı ayrı renk dağılımı (histogram) çıkarılır.
    public static class OzellikCikarici
    {
        private const int Boyut = 64;
        private const int KutuSayisi = 27;
        public const int OzellikSayisi = KutuSayisi * 2;

        public static float[] Cikar(string yol)
        {
            using var akis = File.OpenRead(yol);
            using var kaynak = Image.FromStream(akis);
            using var kucuk = new Bitmap(Boyut, Boyut, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(kucuk))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.DrawImage(kaynak, 0, 0, Boyut, Boyut);
            }

            var tum = new float[KutuSayisi];
            var merkez = new float[KutuSayisi];
            int merkezSayisi = 0;

            var veri = kucuk.LockBits(new Rectangle(0, 0, Boyut, Boyut), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                var baytlar = new byte[veri.Stride * Boyut];
                Marshal.Copy(veri.Scan0, baytlar, 0, baytlar.Length);

                for (int y = 0; y < Boyut; y++)
                {
                    for (int x = 0; x < Boyut; x++)
                    {
                        int i = y * veri.Stride + x * 4;
                        int kutu = KutuBul(baytlar[i + 2], baytlar[i + 1], baytlar[i]);
                        tum[kutu]++;

                        bool ortada = x >= Boyut / 4 && x < Boyut * 3 / 4 && y >= Boyut / 4 && y < Boyut * 3 / 4;
                        if (ortada) { merkez[kutu]++; merkezSayisi++; }
                    }
                }
            }
            finally
            {
                kucuk.UnlockBits(veri);
            }

            // Sayıları orana çevir (0..1)
            for (int k = 0; k < KutuSayisi; k++)
            {
                tum[k] /= Boyut * Boyut;
                merkez[k] /= Math.Max(1, merkezSayisi);
            }
            return tum.Concat(merkez).ToArray();
        }

        // Pikseli renk kutusuna yerleştir: 0 koyu, 1 beyaz/açık, 2 gri, 3..26 = 12 renk tonu x (soluk/canlı)
        private static int KutuBul(byte r, byte g, byte b)
        {
            var renk = Color.FromArgb(r, g, b);
            float parlaklik = renk.GetBrightness();
            float doygunluk = renk.GetSaturation();

            if (parlaklik < 0.12f) return 0;
            if (parlaklik > 0.88f || (doygunluk < 0.18f && parlaklik >= 0.55f)) return 1;
            if (doygunluk < 0.18f) return 2;

            int ton = (int)(renk.GetHue() / 30f) % 12;
            int seviye = doygunluk < 0.55f ? 0 : 1;
            return 3 + ton * 2 + seviye;
        }
    }

    // ML.NET modelini eğiten, kaydeden, yükleyen ve tahmin yapan sınıf
    public class GoruntuSiniflandirici : IDisposable
    {
        public const string ModelDosyaAdi = "cicek-modeli.zip";
        public const string BilgiDosyaAdi = "model-bilgisi.json";
        private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

        private readonly MLContext ml = new MLContext(seed: 1);
        private PredictionEngine<GoruntuGirdisi, TahminCiktisi>? motor;
        private string[] etiketler = Array.Empty<string>();

        public bool ModelHazir => motor != null;
        public ModelBilgisi? Bilgi { get; private set; }
        public IReadOnlyList<string> Etiketler => etiketler;

        public static bool DesteklenenGorselMi(string yol) =>
            Uzantilar.Contains(Path.GetExtension(yol).ToLowerInvariant());

        // ---------- Model dosyasının yeri ----------
        public static string CalismaModelKlasoru => Path.Combine(AppContext.BaseDirectory, "Model");

        // Proje klasöründeki Model klasörü (GitHub'a giden kopya)
        public static string? ProjeModelKlasoru()
        {
            var dizin = new DirectoryInfo(AppContext.BaseDirectory);
            while (dizin != null)
            {
                if (dizin.GetFiles("*.csproj").Length > 0)
                    return Path.Combine(dizin.FullName, "Model");
                dizin = dizin.Parent;
            }
            return null;
        }

        public static string? ModelYolunuBul()
        {
            var adaylar = new List<string> { Path.Combine(CalismaModelKlasoru, ModelDosyaAdi) };
            var proje = ProjeModelKlasoru();
            if (proje != null) adaylar.Add(Path.Combine(proje, ModelDosyaAdi));

            return adaylar.Where(File.Exists)
                          .OrderByDescending(File.GetLastWriteTime)
                          .FirstOrDefault();
        }

        // ---------- Yükleme ----------
        public void ModeliYukle(string yol)
        {
            if (!File.Exists(yol))
                throw new FileNotFoundException("Model dosyası bulunamadı.", yol);

            ITransformer yuklenen;
            try
            {
                using var akis = File.OpenRead(yol);
                yuklenen = ml.Model.Load(akis, out _);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Model dosyası okunamadı veya bozuk.\n" + ex.Message, ex);
            }

            MotoruHazirla(yuklenen);
            Bilgi = BilgiyiOku(Path.GetDirectoryName(yol)!);
        }

        private void MotoruHazirla(ITransformer model)
        {
            motor?.Dispose();
            motor = ml.Model.CreatePredictionEngine<GoruntuGirdisi, TahminCiktisi>(model);

            // Score sütunundaki sıranın hangi sınıfa ait olduğunu oku
            try
            {
                VBuffer<ReadOnlyMemory<char>> adlar = default;
                motor.OutputSchema["Score"].GetSlotNames(ref adlar);
                etiketler = adlar.DenseValues().Select(a => a.ToString()).ToArray();
            }
            catch
            {
                etiketler = Array.Empty<string>();
            }
        }

        // ---------- Tahmin ----------
        public TahminSonucu Tahmin(string goruntuYolu)
        {
            if (motor == null)
                throw new InvalidOperationException("Model yüklü değil. Önce \"Modeli Eğit\" ile bir model oluşturun.");
            if (!File.Exists(goruntuYolu))
                throw new FileNotFoundException("Görüntü dosyası bulunamadı.", goruntuYolu);
            if (!DesteklenenGorselMi(goruntuYolu))
                throw new NotSupportedException("Desteklenmeyen dosya türü. Desteklenenler: jpg, jpeg, png, bmp");

            float[] ozellikler;
            try
            {
                ozellikler = OzellikCikarici.Cikar(goruntuYolu);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Görüntü okunamadı (dosya bozuk olabilir).\n" + ex.Message, ex);
            }

            var cikti = motor.Predict(new GoruntuGirdisi { Ozellikler = ozellikler });

            var skorlar = new List<SinifSkoru>();
            for (int i = 0; i < cikti.Skorlar.Length; i++)
            {
                string ad = i < etiketler.Length ? etiketler[i] : $"Sınıf {i + 1}";
                skorlar.Add(new SinifSkoru(ad, cikti.Skorlar[i]));
            }
            return new TahminSonucu(goruntuYolu, cikti.TahminEdilenEtiket, skorlar);
        }

        // ---------- Eğitim ----------
        public static Dictionary<string, List<string>> VeriKlasorunuOku(string klasor)
        {
            var sonuc = new Dictionary<string, List<string>>();
            foreach (var alt in Directory.GetDirectories(klasor))
            {
                var dosyalar = Directory.GetFiles(alt).Where(DesteklenenGorselMi).ToList();
                if (dosyalar.Count > 0)
                    sonuc[Path.GetFileName(alt)] = dosyalar;
            }
            return sonuc;
        }

        public ModelBilgisi Egit(string veriKlasoru)
        {
            var veri = VeriKlasorunuOku(veriKlasoru);
            if (veri.Count < 2)
                throw new InvalidOperationException(
                    "Eğitim için en az 2 kategori klasörü gerekli.\n" +
                    "Her kategori ayrı bir alt klasörde olmalı (ör. cicekler\\papatya, cicekler\\gul).");

            var sure = Stopwatch.StartNew();

            // 1) Her görüntüden özellikleri çıkar (okunamayanları atla)
            var kayitlar = new List<GoruntuGirdisi>();
            int atlanan = 0;
            foreach (var kategori in veri)
            {
                foreach (var dosya in kategori.Value)
                {
                    try
                    {
                        kayitlar.Add(new GoruntuGirdisi { Ozellikler = OzellikCikarici.Cikar(dosya), Etiket = kategori.Key });
                    }
                    catch
                    {
                        atlanan++;
                    }
                }
            }

            if (kayitlar.Select(k => k.Etiket).Distinct().Count() < 2)
                throw new InvalidOperationException("Okunabilen görüntülerle en az 2 kategori oluşmadı.");

            // 2) Verinin %80'i eğitim, %20'si test
            IDataView tumVeri = ml.Data.ShuffleRows(ml.Data.LoadFromEnumerable(kayitlar), seed: 1);
            var bolum = ml.Data.TrainTestSplit(tumVeri, testFraction: 0.2, seed: 1);

            // 3) Hat: etiket → anahtar, özellikleri ölçekle, çok sınıflı sınıflandırıcı
            var hat = ml.Transforms.Conversion.MapValueToKey("Label", nameof(GoruntuGirdisi.Etiket))
                .Append(ml.Transforms.NormalizeMinMax(nameof(GoruntuGirdisi.Ozellikler)))
                .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy("Label", nameof(GoruntuGirdisi.Ozellikler)))
                .Append(ml.Transforms.Conversion.MapKeyToValue("TahminEtiketi", "PredictedLabel"));

            ITransformer model = hat.Fit(bolum.TrainSet);

            // 4) Ayrılan %20 test verisiyle doğruluğu ölç
            var olcum = ml.MulticlassClassification.Evaluate(model.Transform(bolum.TestSet), "Label");
            sure.Stop();

            var bilgi = new ModelBilgisi
            {
                Dogruluk = olcum.MicroAccuracy,
                EgitimTarihi = DateTime.Now,
                GoruntuSayisi = kayitlar.Count,
                AtlananGorsel = atlanan,
                SureSaniye = Math.Round(sure.Elapsed.TotalSeconds, 1),
                Kategoriler = kayitlar.GroupBy(k => k.Etiket).ToDictionary(g => g.Key, g => g.Count())
            };

            // 5) Hem exe'nin yanına hem proje klasörüne kaydet
            var klasorler = new List<string> { CalismaModelKlasoru };
            var proje = ProjeModelKlasoru();
            if (proje != null) klasorler.Add(proje);

            foreach (var klasor in klasorler.Distinct())
            {
                Directory.CreateDirectory(klasor);
                ml.Model.Save(model, bolum.TrainSet.Schema, Path.Combine(klasor, ModelDosyaAdi));
                File.WriteAllText(Path.Combine(klasor, BilgiDosyaAdi),
                    JsonSerializer.Serialize(bilgi, new JsonSerializerOptions { WriteIndented = true }));
            }

            MotoruHazirla(model);
            Bilgi = bilgi;
            return bilgi;
        }

        private static ModelBilgisi? BilgiyiOku(string klasor)
        {
            try
            {
                string yol = Path.Combine(klasor, BilgiDosyaAdi);
                return File.Exists(yol)
                    ? JsonSerializer.Deserialize<ModelBilgisi>(File.ReadAllText(yol))
                    : null;
            }
            catch
            {
                return null;
            }
        }

        public void Dispose()
        {
            motor?.Dispose();
            motor = null;
        }
    }
}