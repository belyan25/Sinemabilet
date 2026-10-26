using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var oneCikanlar = SinemaVeri.Filmler
                .Where(f => f.Vizyonda)
                .OrderByDescending(f => f.Puan)
                .Take(8)
                .ToList();

            ViewBag.VizyondakiFilmSayisi = SinemaVeri.Filmler.Count(f => f.Vizyonda);
            ViewBag.BugunkuSeansSayisi = SinemaVeri.Seanslar.Count(s => s.Baslangic.Date == DateTime.Today);
            return View(oneCikanlar);
        }

        public IActionResult Hakkimizda()
        {
            ViewBag.FilmSayisi = SinemaVeri.Filmler.Count(f => f.Vizyonda);
            ViewBag.SalonSayisi = SinemaVeri.Salonlar.Count;
            ViewBag.ToplamKoltuk = SinemaVeri.Salonlar.Sum(s => s.Kapasite);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
