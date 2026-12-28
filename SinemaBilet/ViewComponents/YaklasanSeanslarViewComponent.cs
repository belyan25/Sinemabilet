using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;

namespace SinemaBilet.ViewComponents
{
    // Bilet alınabilecek en yakın seanslar. Controller'dan veri beklemez, veriyi kendisi çeker;
    // bu yüzden istenen her sayfaya tek satırla eklenebilir:
    //   @await Component.InvokeAsync("YaklasanSeanslar", new { adet = 4, tur = "Dram" })
    // Görünümü: Views/Shared/Components/YaklasanSeanslar/Default.cshtml
    public class YaklasanSeanslarViewComponent : ViewComponent
    {
        private readonly SinemaDbContext _db;

        public YaklasanSeanslarViewComponent(SinemaDbContext db) => _db = db;

        public IViewComponentResult Invoke(int adet = 4, string? tur = null)
        {
            var simdi = SinemaVeri.Simdi;
            var seanslar = SinemaVeri.SeanslariGetir(_db)
                .Where(s => s.Baslangic >= simdi && s.BosKoltuk > 0)
                .Where(s => string.IsNullOrEmpty(tur) || (s.Film != null && s.Film.Tur == tur))
                .Take(adet)
                .ToList();

            ViewBag.Tur = tur;
            return View(seanslar);
        }
    }
}
