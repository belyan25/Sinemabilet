namespace SinemaBilet.Models
{
    public class Salon
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public int Kapasite { get; set; }
        public string GoruntuSistemi { get; set; } = "";
        public string SesSistemi { get; set; } = "";
        public string Ikon { get; set; } = "🎬";
        public string Aciklama { get; set; } = "";
    }
}
