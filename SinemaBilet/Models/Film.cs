namespace SinemaBilet.Models
{
    public class Film
    {
        public int Id { get; set; }
        public string ImdbId { get; set; } = "";
        public string Ad { get; set; } = "";
        public string OrijinalAd { get; set; } = "";
        public int Yil { get; set; }
        public string Tur { get; set; } = "";
        public int SureDakika { get; set; }
        public double Puan { get; set; }
        public int OySayisi { get; set; }
        public string Yonetmen { get; set; } = "";
        public string Ozet { get; set; } = "";
        public string YasSiniri { get; set; } = "Genel";
        // Afiş renklerini veren CSS sınıfı (site.css → "Afiş renk paletleri")
        public string AfisSinifi { get; set; } = "afis-dram-1";
        public bool Vizyonda { get; set; } = true;

        // wwwroot/img/afis altındaki afiş dosyası (yoksa renkli kutu gösterilir)
        public string? AfisYolu { get; set; }

        public string ImdbUrl => $"https://www.imdb.com/title/{ImdbId}/";
        public string SureMetni => SureDakika >= 60 ? $"{SureDakika / 60} sa {SureDakika % 60} dk" : $"{SureDakika} dk";
        public string OyMetni => OySayisi >= 1_000_000 ? $"{OySayisi / 1_000_000.0:0.#} Mn" : $"{OySayisi / 1000:N0} B";
    }
}
