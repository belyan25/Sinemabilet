namespace SinemaBilet.Models
{
    public class Seans
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public int SalonId { get; set; }
        public DateTime Baslangic { get; set; }
        public decimal Fiyat { get; set; }
        public int BosKoltuk { get; set; }

        // Görünümlerde kolay erişim için doldurulur
        public Film? Film { get; set; }
        public Salon? Salon { get; set; }
    }
}
