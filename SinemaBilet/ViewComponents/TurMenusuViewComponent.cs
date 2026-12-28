using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.ViewComponents
{
    // Film türlerini, her türde kaç film olduğuyla birlikte listeler. Veriyi kendisi çeker:
    //   @await Component.InvokeAsync("TurMenusu")
    //   @await Component.InvokeAsync("TurMenusu", new { secili = "Dram" })
    // Görünümü: Views/Shared/Components/TurMenusu/Default.cshtml
    public class TurMenusuViewComponent : ViewComponent
    {
        private readonly SinemaDbContext _db;

        public TurMenusuViewComponent(SinemaDbContext db) => _db = db;

        public IViewComponentResult Invoke(string? secili = null)
        {
            // SQL: SELECT "Tur", COUNT(*) FROM "Filmler" GROUP BY "Tur"
            var turler = _db.Filmler
                .GroupBy(f => f.Tur)
                .Select(g => new TurOzeti
                {
                    Tur = g.Key,
                    FilmSayisi = g.Count(),
                    Secili = g.Key == secili
                })
                .ToList()
                .OrderByDescending(t => t.FilmSayisi)
                .ToList();

            return View(turler);
        }
    }
}
