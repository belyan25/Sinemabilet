using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;

namespace SinemaBilet.Controllers
{
    public class SeanslarController : Controller
    {
        // /Seanslar?gun=1  (0 = bugün, 1 = yarın, 2 = öbür gün)
        public IActionResult Index(int gun = 0)
        {
            gun = Math.Clamp(gun, 0, SinemaVeri.ProgramGunSayisi - 1);
            var tarih = DateTime.Today.AddDays(gun);
            var seanslar = SinemaVeri.SeanslariGetir()
                .Where(s => s.Baslangic.Date == tarih)
                .ToList();

            ViewBag.Gun = gun;
            ViewBag.Tarih = tarih;
            ViewBag.GunSayisi = SinemaVeri.ProgramGunSayisi;
            return View(seanslar);
        }

        public IActionResult Salonlar()
        {
            ViewBag.SeansSayilari = SinemaVeri.Seanslar
                .GroupBy(s => s.SalonId)
                .ToDictionary(g => g.Key, g => g.Count());
            return View(SinemaVeri.Salonlar);
        }
    }
}
