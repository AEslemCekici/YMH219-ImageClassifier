using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    // Modele verilen girdi: görüntüden çıkarılan sayısal özellikler + (eğitimde) kategori etiketi
    public class GoruntuGirdisi
    {
        [VectorType(OzellikCikarici.OzellikSayisi)]
        public float[] Ozellikler { get; set; } = new float[OzellikCikarici.OzellikSayisi];

        public string Etiket { get; set; } = "";
    }

    // Modelin ürettiği çıktı: tahmin edilen etiket + her sınıfın olasılığı
    public class TahminCiktisi
    {
        [ColumnName("TahminEtiketi")]
        public string TahminEdilenEtiket { get; set; } = "";

        [ColumnName("Score")]
        public float[] Skorlar { get; set; } = Array.Empty<float>();
    }
}