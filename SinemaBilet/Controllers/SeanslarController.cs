using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;

namespace SinemaBilet.Controllers
{
    public class SeanslarController : Controller
    {
        private readonly SinemaDbContext _db;

        public SeanslarController(SinemaDbContext db) => _db = db;

        // /Seanslar?gun=1  (0 = bugün, 1 = yarın, 2 = öbür gün)
        public IActionResult Index(int gun = 0)
        {
            gun = Math.Clamp(gun, 0, SinemaVeri.ProgramGunSayisi - 1);
            var tarih = SinemaVeri.Simdi.Date.AddDays(gun);
            var bitis = tarih.AddDays(1);
            var seanslar = SinemaVeri.SeanslariGetir(_db)
                .Where(s => s.Baslangic >= tarih && s.Baslangic < bitis)
                .ToList();

            ViewBag.Gun = gun;
            ViewBag.Tarih = tarih;
            ViewBag.GunSayisi = SinemaVeri.ProgramGunSayisi;
            return View(seanslar);
        }

        public IActionResult Salonlar()
        {
            var bugun = SinemaVeri.Simdi.Date;
            var bitis = bugun.AddDays(SinemaVeri.ProgramGunSayisi);
            ViewBag.SeansSayilari = SinemaVeri.Seanslar(_db)
                .Where(s => s.Baslangic >= bugun && s.Baslangic < bitis)
                .GroupBy(s => s.SalonId)
                .Select(g => new { SalonId = g.Key, Adet = g.Count() })
                .ToDictionary(g => g.SalonId, g => g.Adet);
            return View(_db.Salonlar.AsNoTracking().Where(s => s.Id <= 4).OrderBy(s => s.Id).ToList());
        }
    }
}
