namespace SinemaBilet.Models
{
    // TurMenusu ViewComponent'inin _TurEtiketi partial'ına verdiği tek satırlık bilgi
    public class TurOzeti
    {
        public string Tur { get; set; } = "";
        public int FilmSayisi { get; set; }
        public bool Secili { get; set; }
    }
}
