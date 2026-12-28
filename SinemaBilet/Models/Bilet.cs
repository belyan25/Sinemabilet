namespace SinemaBilet.Models
{
    // Satılan bilet. Veritabanındaki "Biletler" tablosunun bir satırı.
    // Film adı, salon ve seans saati bilet kesildiği anki haliyle saklanır;
    // film sonradan güncellense ya da silinse de bilet kaydı değişmez.
    public class Bilet
    {
        public int Id { get; set; }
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
