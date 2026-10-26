using System.ComponentModel.DataAnnotations;

namespace SinemaBilet.Models
{
    public class BiletSiparis
    {
        public int SeansId { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Ad soyad 3-60 karakter olmalıdır.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [Display(Name = "E-posta")]
        public string Eposta { get; set; } = "";

        [Range(1, 10, ErrorMessage = "1 ile 10 arasında bilet alabilirsiniz.")]
        [Display(Name = "Bilet Adedi")]
        public int Adet { get; set; } = 1;

        [Display(Name = "Bilet Türü")]
        public string BiletTuru { get; set; } = "Tam";
    }
}
