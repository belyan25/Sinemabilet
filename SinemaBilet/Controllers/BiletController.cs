using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers;

public sealed class BiletController(SinemaDbContext db, IDataProtectionProvider koruma, IWebHostEnvironment ortam) : Controller
{
    private const string BiletCerezi = "sb_biletler";
    private readonly ITimeLimitedDataProtector _koruma = koruma.CreateProtector("SinemaBilet.Biletlerim.v1").ToTimeLimitedDataProtector();
    private sealed record BiletAnahtari(string Eposta, string Kod);

    [HttpGet]
    public IActionResult Biletlerim()
    {
        var biletler = KayitliBiletler()
            .Select(anahtar => BiletGetir(anahtar.Eposta, anahtar.Kod))
            .OfType<Bilet>()
            .OrderByDescending(bilet => bilet.SatisZamani)
            .ToList();
        return View(biletler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("kimlik")]
    public IActionResult Biletlerim(string? eposta, string? kod)
    {
        var bilet = eposta is { Length: > 0 and <= 254 } && kod is { Length: > 0 and <= 80 }
            ? BiletGetir(eposta.Trim(), kod.Trim().ToUpperInvariant()) : null;
        if (bilet is null)
        {
            TempData["BiletAramaMesaji"] = "Bu e-posta ve bilet koduyla eşleşen kayıt bulunamadı.";
        }
        else
        {
            BiletiHatirla(bilet);
        }
        return RedirectToAction(nameof(Biletlerim));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult BiletleriUnut()
    {
        Response.Cookies.Delete(BiletCerezi, new CookieOptions { Path = Url.Action(nameof(Biletlerim))! });
        return RedirectToAction(nameof(Biletlerim));
    }

    [HttpGet]
    public IActionResult Al(int id)
    {
        var seans = SinemaVeri.SeansGetir(db, id);
        if (seans is null) return RedirectToAction("Index", "Seanslar");
        if (seans.Baslangic <= SinemaVeri.Simdi || seans.BosKoltuk == 0)
            return RedirectToAction("Detay", "Filmler", new { id = seans.FilmId });

        ViewBag.Seans = seans;
        return View(new BiletSiparis { SeansId = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Al(BiletSiparis siparis)
    {
        var seans = SinemaVeri.SeansGetir(db, siparis.SeansId);
        if (seans is null) return RedirectToAction("Index", "Seanslar");

        ViewBag.Seans = seans;
        if (!ModelState.IsValid) return View(siparis);

        var kod = $"SB-{Guid.NewGuid():N}".ToUpperInvariant();
        var eposta = siparis.Eposta.Trim().ToLowerInvariant();
        var adSoyad = siparis.AdSoyad.Trim();
        if (adSoyad.Length < 3)
        {
            ModelState.AddModelError(nameof(siparis.AdSoyad), "Ad soyad en az 3 karakter olmalıdır.");
            return View(siparis);
        }
        try
        {
            db.Database.ExecuteSqlInterpolated($"""
                CALL sinema.bilet_sat({siparis.SeansId}, {eposta}, {adSoyad}, {siparis.Adet}, {siparis.BiletTuru}, {kod})
                """);
        }
        catch (PostgresException hata) when (hata.SqlState == "SB001")
        {
            ModelState.AddModelError(nameof(siparis.Adet), "Bu seans artık satışta değil veya yeterli koltuk kalmadı.");
            ViewBag.Seans = SinemaVeri.SeansGetir(db, siparis.SeansId) ?? seans;
            return View(siparis);
        }

        var bilet = BiletGetir(eposta, kod) ?? throw new InvalidOperationException("Satılan bilet bulunamadı.");
        BiletiHatirla(bilet);
        TempData["BiletKodu"] = bilet.Kod;
        TempData["AdSoyad"] = bilet.AdSoyad;
        TempData["FilmAdi"] = bilet.FilmAdi;
        TempData["SalonAdi"] = bilet.SalonAdi;
        TempData["Tarih"] = bilet.SeansBaslangic.ToString("d MMM");
        TempData["Saat"] = bilet.SeansBaslangic.ToString("HH:mm");
        TempData["Adet"] = bilet.Adet;
        TempData["BiletTuru"] = bilet.BiletTuru;
        TempData["Toplam"] = bilet.Toplam.ToString("N2");
        TempData["SeansId"] = seans.Id;
        return RedirectToAction(nameof(Onay));
    }

    public IActionResult Onay()
    {
        if (TempData["SeansId"] is not int seansId) return RedirectToAction(nameof(Biletlerim));
        ViewBag.Seans = SinemaVeri.SeansGetir(db, seansId);
        return View();
    }

    private Bilet? BiletGetir(string eposta, string kod) =>
        db.Set<Bilet>().FromSqlInterpolated($"SELECT * FROM sinema.bilet_getir({eposta.ToLowerInvariant()}, {kod})").SingleOrDefault();

    private List<BiletAnahtari> KayitliBiletler()
    {
        if (!Request.Cookies.TryGetValue(BiletCerezi, out var deger)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<BiletAnahtari>>(_koruma.Unprotect(deger)) ?? [];
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            return [];
        }
    }

    private void BiletiHatirla(Bilet bilet)
    {
        var anahtarlar = KayitliBiletler().Where(a => a.Kod != bilet.Kod)
            .Prepend(new BiletAnahtari(bilet.Eposta, bilet.Kod)).Take(5);
        var sure = TimeSpan.FromDays(30);
        Response.Cookies.Append(BiletCerezi, _koruma.Protect(JsonSerializer.Serialize(anahtarlar), sure),
            new CookieOptions
            {
                HttpOnly = true, Secure = !ortam.IsDevelopment() || Request.IsHttps,
                SameSite = SameSiteMode.Lax, MaxAge = sure, Path = Url.Action(nameof(Biletlerim))!
            });
    }
}
