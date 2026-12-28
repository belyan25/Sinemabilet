using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    // Film Yönetimi: veritabanındaki Filmler tablosunda EKLE / GÜNCELLE / SİL işlemleri.
    //
    //   /Yonetim               → Filmler tablosunun tamamı
    //   /Yonetim/Ekle          → yeni film formu      → SaveChanges: INSERT INTO "Filmler" ...
    //   /Yonetim/Duzenle/5     → 5 numaralı filmi düzenle → SaveChanges: UPDATE "Filmler" SET ... WHERE "Id" = 5
    //   /Yonetim/Sil/5         → silme onayı          → SaveChanges: DELETE FROM "Filmler" WHERE "Id" = 5
    //
    // Film ekleme ve düzenleme EF Core üzerinden PostgreSQL'e yazılır.
    // EF Core'un ürettiği SQL, uygulama penceresinde (konsolda) görünür.
    [Authorize(Roles = "Yonetici")]
    public class YonetimController : Controller
    {
        // Formdan alınacak alanlar. Id ve AfisSinifi formdan alınmaz (overposting'e karşı).
        private const string FormAlanlari =
            "Ad,OrijinalAd,Yil,Tur,SureDakika,Puan,OySayisi,Yonetmen,Ozet,YasSiniri,Vizyonda,ImdbId,AfisYolu";

        private readonly SinemaDbContext _db;
        private readonly IWebHostEnvironment _ortam;
        private readonly IConfiguration _ayar;

        public YonetimController(SinemaDbContext db, IWebHostEnvironment ortam, IConfiguration ayar)
        {
            _db = db;
            _ortam = ortam;
            _ayar = ayar;
        }

        [AllowAnonymous, HttpGet]
        public IActionResult Giris(string? returnUrl)
        {
            ViewBag.Donus = returnUrl;
            return View();
        }

        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("kimlik")]
        public async Task<IActionResult> Giris(string? parola, string? returnUrl)
        {
            var beklenen = _ayar["Yonetim:Parola"];
            if (beklenen is not { Length: >= 12 } || parola is not { Length: >= 12 and <= 512 } ||
                !CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(beklenen)),
                    SHA256.HashData(Encoding.UTF8.GetBytes(parola))))
            {
                ViewBag.Donus = returnUrl;
                ModelState.AddModelError("", "Yönetim parolası geçersiz veya yapılandırılmamış.");
                return View();
            }

            var kimlik = new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "SinemaBilet Yönetimi"), new Claim(ClaimTypes.Role, "Yonetici")],
                CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(kimlik));
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // /Yonetim → tablo, veritabanındaki sırayla (Id)
        public IActionResult Index()
        {
            var filmler = _db.Filmler.AsNoTracking().OrderBy(f => f.Id).ToList();

            ViewBag.VeritabaniYolu = _db.Database.GetDbConnection().Database;
            ViewBag.VurguId = TempData["VurguId"] as int?;
            return View(filmler);
        }

        [HttpGet]
        public IActionResult Raporlar()
        {
            var salonlar = _db.Database.SqlQueryRaw<SalonDoluluk>(
                """SELECT salon AS "Salon", seans AS "Seans", dolu AS "Dolu", kapasite AS "Kapasite" FROM sinema.salon_dolulugu ORDER BY salon""").ToList();
            var satislar = _db.Database.SqlQueryRaw<GunlukSatis>(
                """SELECT tarih AS "Tarih", koltuk AS "Koltuk", hasilat AS "Hasilat" FROM sinema.gunluk_satis ORDER BY tarih DESC LIMIT 30""").ToList();
            var biletler = _db.Database.SqlQueryRaw<MaskeliBilet>(
                """SELECT tarih AS "Tarih", film AS "Film", adet AS "Adet", eposta AS "Eposta" FROM sinema.maskeli_biletler ORDER BY tarih DESC, film LIMIT 30""").ToList();
            return View(new SatisRaporu(salonlar, satislar, biletler));
        }

        // ---------- EKLE ----------

        [HttpGet]
        public IActionResult Ekle()
        {
            return View(new Film { Yil = DateTime.Today.Year, Tur = "", YasSiniri = "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle([Bind(FormAlanlari)] Film film)
        {
            SecimleriKontrolEt(film);
            if (!ModelState.IsValid) return View(film);

            AlanlariDuzenle(film);
            film.AfisSinifi = FilmTohumu.AfisSinifiVer(film.Tur, _db.Filmler.Count(f => f.Tur == film.Tur));

            _db.Filmler.Add(film);
            _db.SaveChanges(); // INSERT INTO "Filmler" (...) VALUES (...)  → film.Id veritabanının verdiği numara olur

            Bildir($"“{film.Ad}” eklendi. Filmler tablosuna Id = {film.Id} olan yeni satır yazıldı.", film.Id);
            return RedirectToAction(nameof(Index), null, null, $"film-{film.Id}");
        }

        // ---------- GÜNCELLE ----------

        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var film = _db.Filmler.AsNoTracking().FirstOrDefault(f => f.Id == id);
            if (film == null) return Bulunamadi(id);

            return View(film);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(int id, [Bind(FormAlanlari)] Film form)
        {
            var film = _db.Filmler.Find(id); // SELECT ... WHERE "Id" = @id
            if (film == null) return Bulunamadi(id);

            form.Id = id;
            SecimleriKontrolEt(form);
            if (!ModelState.IsValid) return View(form);

            AlanlariDuzenle(form);

            // Tür değiştiyse afiş rengi yeni türün paletinden verilir
            form.AfisSinifi = form.Tur == film.Tur
                ? film.AfisSinifi
                : FilmTohumu.AfisSinifiVer(form.Tur, _db.Filmler.Count(f => f.Tur == form.Tur));

            // Formdaki değerleri veritabanından okunan kayda aktar.
            // EF Core yalnızca değeri gerçekten değişen sütunları UPDATE eder.
            _db.Entry(film).CurrentValues.SetValues(form);
            var degisenSutunlar = _db.Entry(film).Properties
                .Where(p => p.IsModified)
                .Select(p => p.Metadata.Name)
                .ToList();

            if (degisenSutunlar.Count == 0)
            {
                Bildir($"“{film.Ad}” için değişiklik yapılmadı.", film.Id);
            }
            else
            {
                _db.SaveChanges(); // UPDATE "Filmler" SET ... WHERE "Id" = @id
                Bildir($"“{film.Ad}” güncellendi. Id = {film.Id} satırında değişen sütunlar: {string.Join(", ", degisenSutunlar)}.", film.Id);
            }
            return RedirectToAction(nameof(Index), null, null, $"film-{film.Id}");
        }

        // ---------- SİL ----------

        // GET: önce onay sayfası gösterilir; silme işi yalnızca POST ile yapılır
        [HttpGet]
        public IActionResult Sil(int id)
        {
            var film = _db.Filmler.AsNoTracking().FirstOrDefault(f => f.Id == id);
            if (film == null) return Bulunamadi(id);

            var simdi = SinemaVeri.Simdi;
            ViewBag.SeansSayisi = SinemaVeri.Seanslar(_db).Count(s => s.FilmId == id && s.Baslangic >= simdi);
            return View(film);
        }

        [HttpPost, ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public IActionResult SilOnaylandi(int id)
        {
            var film = _db.Filmler.Find(id);
            if (film == null) return Bulunamadi(id);

            _db.Database.ExecuteSqlInterpolated($"CALL sinema.film_arsivle({id})");

            Bildir($"“{film.Ad}” arşivlendi ve gösterimden kaldırıldı. Satılan biletler korundu.");
            return RedirectToAction(nameof(Index));
        }

        // ---------- Yardımcılar ----------

        // Tür ve yaş sınırı yalnızca listedeki değerlerden biri olabilir
        private void SecimleriKontrolEt(Film film)
        {
            if (!string.IsNullOrEmpty(film.Tur) && !FilmTohumu.Turler.Contains(film.Tur))
                ModelState.AddModelError(nameof(Film.Tur), "Listeden bir tür seçin.");
            if (!string.IsNullOrEmpty(film.YasSiniri) && !FilmTohumu.YasSinirlari.Contains(film.YasSiniri))
                ModelState.AddModelError(nameof(Film.YasSiniri), "Listeden bir yaş sınırı seçin.");
        }

        // Kaydetmeden önce: boşlukları kırp, boş alanlara varsayılan ver
        private void AlanlariDuzenle(Film film)
        {
            film.Ad = film.Ad.Trim();
            film.Yonetmen = film.Yonetmen.Trim();
            film.Ozet = film.Ozet.Trim();
            film.OrijinalAd = string.IsNullOrWhiteSpace(film.OrijinalAd) ? film.Ad : film.OrijinalAd.Trim();
            film.ImdbId = string.IsNullOrWhiteSpace(film.ImdbId) ? null : film.ImdbId.Trim();

            // Afiş adresi boşsa ve IMDb koduna ait afiş dosyası varsa (wwwroot/img/afis) o kullanılır
            film.AfisYolu = string.IsNullOrWhiteSpace(film.AfisYolu)
                ? FilmTohumu.YerelAfis(_ortam.WebRootPath, film.ImdbId)
                : film.AfisYolu.Trim();
        }

        // Sonraki sayfada (Index) bir kez gösterilecek mesaj; vurguId verilirse o satır renklenir
        private void Bildir(string mesaj, int? vurguId = null)
        {
            TempData["Bildirim"] = mesaj;
            if (vurguId != null) TempData["VurguId"] = vurguId;
        }

        private IActionResult Bulunamadi(int id)
        {
            TempData["Bildirim"] = $"Id = {id} olan film veritabanında bulunamadı (silinmiş olabilir).";
            TempData["BildirimTuru"] = "hata";
            return RedirectToAction(nameof(Index));
        }
    }
}
