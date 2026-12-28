using System.ComponentModel.DataAnnotations;

namespace SinemaBilet.Models
{
    // Veritabanındaki "Filmler" tablosunun bir satırı (Data/SinemaDbContext.cs).
    // Doğrulama kuralları ([Required], [Range]...) Film Yönetimi formunda (Ekle / Düzenle) kullanılır.
    public class Film
    {
        public int Id { get; set; }

        [RegularExpression(@"^tt\d{7,8}$", ErrorMessage = "IMDb kodu \"tt\" ve 7-8 rakamdan oluşur (ör. tt0111161).")]
        [Display(Name = "IMDb kodu")]
        public string? ImdbId { get; set; }

        [Required(ErrorMessage = "Film adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Film adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Film adı")]
        public string Ad { get; set; } = "";

        // Boş bırakılırsa kaydederken Türkçe ad yazılır
        [StringLength(150, ErrorMessage = "Orijinal ad en fazla 150 karakter olabilir.")]
        [Display(Name = "Orijinal adı")]
        public string? OrijinalAd { get; set; }

        [Required(ErrorMessage = "Yıl zorunludur.")]
        [Range(1888, 2100, ErrorMessage = "Yıl 1888 ile 2100 arasında olmalıdır.")]
        [Display(Name = "Yıl")]
        public int Yil { get; set; }

        [Required(ErrorMessage = "Tür seçin.")]
        [Display(Name = "Tür")]
        public string Tur { get; set; } = "";

        [Required(ErrorMessage = "Süre zorunludur.")]
        [Range(1, 600, ErrorMessage = "Süre 1 ile 600 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (dakika)")]
        public int SureDakika { get; set; }

        [Required(ErrorMessage = "IMDb puanı zorunludur.")]
        [Range(0.0, 10.0, ErrorMessage = "IMDb puanı 0 ile 10 arasında olmalıdır.")]
        [Display(Name = "IMDb puanı")]
        public double Puan { get; set; }

        [Required(ErrorMessage = "Oy sayısı zorunludur.")]
        [Range(0, int.MaxValue, ErrorMessage = "Oy sayısı negatif olamaz.")]
        [Display(Name = "Oy sayısı")]
        public int OySayisi { get; set; }

        [Required(ErrorMessage = "Yönetmen zorunludur.")]
        [StringLength(150, ErrorMessage = "Yönetmen en fazla 150 karakter olabilir.")]
        [Display(Name = "Yönetmen")]
        public string Yonetmen { get; set; } = "";

        [Required(ErrorMessage = "Özet zorunludur.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Özet 10-500 karakter olmalıdır.")]
        [Display(Name = "Özet")]
        public string Ozet { get; set; } = "";

        [Required(ErrorMessage = "Yaş sınırı seçin.")]
        [Display(Name = "Yaş sınırı")]
        public string YasSiniri { get; set; } = "Genel";

        // Afiş renklerini veren CSS sınıfı (site.css → "Afiş renk paletleri").
        // Formda sorulmaz; türe göre otomatik verilir (Data/FilmTohumu.cs → AfisSinifiVer).
        public string AfisSinifi { get; set; } = "afis-dram-1";

        [Display(Name = "Vizyonda")]
        public bool Vizyonda { get; set; } = true;
        public bool Arsivde { get; set; }

        // Afiş resmi: wwwroot/img/afis altındaki dosya ("/img/afis/tt0111161.jpg") ya da internet adresi.
        // Boşsa renkli kutu gösterilir.
        [StringLength(500, ErrorMessage = "Afiş adresi en fazla 500 karakter olabilir.")]
        [RegularExpression(@"^(https?://|/)\S+$", ErrorMessage = "Afiş adresi http://, https:// ya da / ile başlamalıdır.")]
        [Display(Name = "Afiş adresi")]
        public string? AfisYolu { get; set; }

        // Aşağıdakiler hesaplanan özelliklerdir; veritabanında sütunları yoktur.
        public string? ImdbUrl => string.IsNullOrEmpty(ImdbId) ? null : $"https://www.imdb.com/title/{ImdbId}/";
        public string SureMetni => SureDakika >= 60 ? $"{SureDakika / 60} sa {SureDakika % 60} dk" : $"{SureDakika} dk";
        public string OyMetni => OySayisi >= 1_000_000 ? $"{OySayisi / 1_000_000.0:0.#} Mn" : $"{OySayisi / 1000:N0} B";
    }
}
