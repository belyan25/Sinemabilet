using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class HomeController : Controller
    {
        private readonly SinemaDbContext _db;

        // Veritabanı bağlantısı ASP.NET Core tarafından verilir (Program.cs → AddDbContext)
        public HomeController(SinemaDbContext db) => _db = db;

        public IActionResult Index()
        {
            var oneCikanlar = _db.Filmler.AsNoTracking()
                .Where(f => f.Vizyonda)
                .OrderByDescending(f => f.Puan)
                .Take(8)
                .ToList();

            ViewBag.VizyondakiFilmSayisi = _db.Filmler.Count(f => f.Vizyonda);
            var bugun = SinemaVeri.Simdi.Date;
            var yarin = bugun.AddDays(1);
            ViewBag.BugunkuSeansSayisi = SinemaVeri.Seanslar(_db).Count(s => s.Baslangic >= bugun && s.Baslangic < yarin);
            return View(oneCikanlar);
        }

        public IActionResult Hakkimizda()
        {
            ViewBag.FilmSayisi = _db.Filmler.Count(f => f.Vizyonda);
            var salonlar = _db.Salonlar.Where(s => s.Id <= 4);
            ViewBag.SalonSayisi = salonlar.Count();
            ViewBag.ToplamKoltuk = salonlar.Sum(s => s.Kapasite);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
