using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;

namespace SinemaBilet.Controllers
{
    public class FilmlerController : Controller
    {
        private readonly SinemaDbContext _db;

        public FilmlerController(SinemaDbContext db) => _db = db;

        // /Filmler?tur=Dram&ara=baba&sirala=yil
        public IActionResult Index(string? tur, string? ara, string? sirala)
        {
            var sorgu = _db.Filmler.AsNoTracking();

            // Tür filtresi veritabanında çalışır (SQL: WHERE "Tur" = @tur)
            if (!string.IsNullOrWhiteSpace(tur))
                sorgu = sorgu.Where(f => f.Tur == tur);

            // Arama ve sıralama bellekte yapılır: Türkçe harflerin (ı/İ, ş, ç, ö, ü) doğru
            // karşılaştırılması için uygulamanın Türkçe kültür ayarı kullanılır.
            var filmler = sorgu.ToList().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(ara))
                filmler = filmler.Where(f =>
                    f.Ad.Contains(ara, StringComparison.CurrentCultureIgnoreCase) ||
                    (f.OrijinalAd ?? "").Contains(ara, StringComparison.CurrentCultureIgnoreCase) ||
                    f.Yonetmen.Contains(ara, StringComparison.CurrentCultureIgnoreCase));

            filmler = sirala switch
            {
                "yeni" => filmler.OrderByDescending(f => f.Yil),
                "eski" => filmler.OrderBy(f => f.Yil),
                "populer" => filmler.OrderByDescending(f => f.OySayisi),
                "ad" => filmler.OrderBy(f => f.Ad),
                _ => filmler.OrderByDescending(f => f.Puan).ThenByDescending(f => f.OySayisi),
            };

            ViewBag.Turler = _db.Filmler.Select(f => f.Tur).Distinct().ToList().OrderBy(t => t);
            ViewBag.ToplamFilm = _db.Filmler.Count();
            ViewBag.SeciliTur = tur;
            ViewBag.Ara = ara;
            ViewBag.Sirala = sirala ?? "puan";
            return View(filmler.ToList());
        }

        public IActionResult Detay(int id)
        {
            var film = _db.Filmler.AsNoTracking().FirstOrDefault(f => f.Id == id);
            if (film == null) return NotFound();

            var bugun = SinemaVeri.Simdi.Date;
            ViewBag.Seanslar = SinemaVeri.SeanslariGetir(_db, id).Where(s => s.Baslangic >= bugun).ToList();
            ViewBag.Benzerler = _db.Filmler.AsNoTracking()
                .Where(f => f.Tur == film.Tur && f.Id != film.Id)
                .OrderByDescending(f => f.Puan)
                .Take(4)
                .ToList();
            return View(film);
        }
        public IActionResult iletisim()=> View();
    }
}
