namespace SinemaBilet.Models
{
    // Satılan bilet. App_Data/biletler.json dosyasında saklanır.
    public class Bilet
    {
        public string Kod { get; set; } = "";
        public DateTime SatisZamani { get; set; }

        public int SeansId { get; set; }
        public string FilmAdi { get; set; } = "";
        public string SalonAdi { get; set; } = "";
        public DateTime SeansBaslangic { get; set; }

        public string AdSoyad { get; set; } = "";
        public string Eposta { get; set; } = "";
        public int Adet { get; set; }
        public string BiletTuru { get; set; } = "Tam";
        public decimal BirimFiyat { get; set; }
        public decimal Toplam { get; set; }
    }
}
