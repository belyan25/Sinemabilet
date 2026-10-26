using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;

namespace SinemaBilet.Controllers
{
    public class FilmlerController : Controller
    {
        // /Filmler?tur=Dram&ara=baba&sirala=yil
        public IActionResult Index(string? tur, string? ara, string? sirala)
        {
            var filmler = SinemaVeri.Filmler.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(tur))
                filmler = filmler.Where(f => f.Tur == tur);

            if (!string.IsNullOrWhiteSpace(ara))
                filmler = filmler.Where(f =>
                    f.Ad.Contains(ara, StringComparison.CurrentCultureIgnoreCase) ||
                    f.OrijinalAd.Contains(ara, StringComparison.CurrentCultureIgnoreCase) ||
                    f.Yonetmen.Contains(ara, StringComparison.CurrentCultureIgnoreCase));

            filmler = sirala switch
            {
                "yeni" => filmler.OrderByDescending(f => f.Yil),
                "eski" => filmler.OrderBy(f => f.Yil),
                "populer" => filmler.OrderByDescending(f => f.OySayisi),
                "ad" => filmler.OrderBy(f => f.Ad),
                _ => filmler.OrderByDescending(f => f.Puan).ThenByDescending(f => f.OySayisi),
            };

            ViewBag.Turler = SinemaVeri.Turler();
            ViewBag.SeciliTur = tur;
            ViewBag.Ara = ara;
            ViewBag.Sirala = sirala ?? "puan";
            return View(filmler.ToList());
        }

        public IActionResult Detay(int id)
        {
            var film = SinemaVeri.FilmGetir(id);
            if (film == null) return NotFound();

            ViewBag.Seanslar = SinemaVeri.SeanslariGetir(id);
            ViewBag.Benzerler = SinemaVeri.Filmler
                .Where(f => f.Tur == film.Tur && f.Id != film.Id)
                .OrderByDescending(f => f.Puan)
                .Take(4)
                .ToList();
            return View(film);
        }
        public IActionResult iletisim()=> View();
    }
}
