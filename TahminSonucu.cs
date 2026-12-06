namespace YMH219_ImageClassifier
{
    // Bir sınıfın olasılığı (ör. Gül → %93)
    public class SinifSkoru
    {
        public string Etiket { get; }
        public float Olasilik { get; }
        public string GorunenAd => EtiketAdlari.Getir(Etiket);

        public SinifSkoru(string etiket, float olasilik)
        {
            Etiket = etiket;
            Olasilik = olasilik;
        }
    }

    // Bir görüntü için yapılan tahminin tüm bilgileri
    public class TahminSonucu
    {
        public string DosyaYolu { get; }
        public string DosyaAdi => Path.GetFileName(DosyaYolu);
        public string Etiket { get; }
        public string GorunenAd => EtiketAdlari.Getir(Etiket);
        public float Guven { get; }
        public IReadOnlyList<SinifSkoru> TumSkorlar { get; }
        public DateTime Zaman { get; } = DateTime.Now;

        public TahminSonucu(string dosyaYolu, string etiket, List<SinifSkoru> skorlar)
        {
            DosyaYolu = dosyaYolu;
            Etiket = etiket;
            TumSkorlar = skorlar.OrderByDescending(s => s.Olasilik).ToList();
            Guven = TumSkorlar.FirstOrDefault(s => s.Etiket == etiket)?.Olasilik
                    ?? TumSkorlar.FirstOrDefault()?.Olasilik ?? 0f;
        }
    }

    // Klasör adlarını ekranda Türkçe göstermek için (gul → Gül)
    public static class EtiketAdlari
    {
        private static readonly Dictionary<string, string> adlar = new(StringComparer.OrdinalIgnoreCase)
        {
            ["papatya"] = "Papatya",
            ["gul"] = "Gül",
            ["aycicegi"] = "Ayçiçeği",
            ["lale"] = "Lale",
            ["karahindiba"] = "Karahindiba",
            ["daisy"] = "Papatya",
            ["roses"] = "Gül",
            ["sunflowers"] = "Ayçiçeği",
            ["tulips"] = "Lale",
            ["dandelion"] = "Karahindiba"
        };

        public static string Getir(string etiket)
        {
            if (string.IsNullOrWhiteSpace(etiket)) return "—";
            if (adlar.TryGetValue(etiket, out var ad)) return ad;
            return char.ToUpper(etiket[0]) + etiket.Substring(1);
        }
    }
}