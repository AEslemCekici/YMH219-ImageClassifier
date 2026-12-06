using System.Text;

namespace YMH219_ImageClassifier
{
    // Tahmin sonuçlarını Excel'de açılabilen CSV dosyasına kaydeder
    public static class SonucKaydedici
    {
        public static void Kaydet(string yol, IEnumerable<TahminSonucu> sonuclar, IReadOnlyList<string> etiketler)
        {
            var sb = new StringBuilder();
            sb.Append("Zaman;Dosya;Tahmin;Güven (%)");
            foreach (var e in etiketler)
                sb.Append(';').Append(EtiketAdlari.Getir(e)).Append(" (%)");
            sb.AppendLine();

            foreach (var s in sonuclar)
            {
                sb.Append(s.Zaman.ToString("dd.MM.yyyy HH:mm:ss")).Append(';')
                  .Append(s.DosyaAdi.Replace(';', ',')).Append(';')
                  .Append(s.GorunenAd).Append(';')
                  .Append((s.Guven * 100).ToString("0.0"));

                foreach (var e in etiketler)
                {
                    var skor = s.TumSkorlar.FirstOrDefault(x => x.Etiket == e);
                    sb.Append(';').Append(skor == null ? "" : (skor.Olasilik * 100).ToString("0.0"));
                }
                sb.AppendLine();
            }

            File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(true));
        }
    }
}