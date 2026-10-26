using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class BiletController : Controller
    {
        // Öğrenci bileti indirimi
        private const decimal OgrenciIndirimi = 0.25m;

        // Son bilet alınan e-postayı tarayıcıda hatırlayan çerez
        private const string EpostaCerezi = "sb_eposta";

        // /Bilet/Biletlerim?eposta=ornek@eposta.com
        public IActionResult Biletlerim(string? eposta)
        {
            eposta = string.IsNullOrWhiteSpace(eposta) ? Request.Cookies[EpostaCerezi] : eposta.Trim();

            ViewBag.Eposta = eposta;
            var biletler = string.IsNullOrWhiteSpace(eposta) ? new List<Bilet>() : BiletDeposu.EpostayaGore(eposta);
            return View(biletler);
        }

        [HttpGet]
        public IActionResult Al(int id)
        {
            var seans = SinemaVeri.SeansGetir(id);
            if (seans == null) return RedirectToAction("Index", "Seanslar");
            if (!SatistaMi(seans)) return RedirectToAction("Detay", "Filmler", new { id = seans.FilmId });

            ViewBag.Seans = seans;
            return View(new BiletSiparis { SeansId = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Al(BiletSiparis siparis)
        {
            var seans = SinemaVeri.SeansGetir(siparis.SeansId);
            if (seans == null) return RedirectToAction("Index", "Seanslar");
            if (seans.Baslangic < DateTime.Now) return RedirectToAction("Detay", "Filmler", new { id = seans.FilmId });

            if (siparis.Adet > seans.BosKoltuk)
                ModelState.AddModelError(nameof(siparis.Adet), $"Bu seansta yalnızca {seans.BosKoltuk} boş koltuk kaldı.");

            if (!ModelState.IsValid)
            {
                ViewBag.Seans = seans;
                return View(siparis);
            }

            var birimFiyat = siparis.BiletTuru == "Öğrenci" ? seans.Fiyat * (1 - OgrenciIndirimi) : seans.Fiyat;
            seans.BosKoltuk -= siparis.Adet;

            var bilet = new Bilet
            {
                Kod = $"SB-{seans.Id:D3}-{Random.Shared.Next(10000, 99999)}",
                SatisZamani = DateTime.Now,
                SeansId = seans.Id,
                FilmAdi = seans.Film?.Ad ?? "",
                SalonAdi = seans.Salon?.Ad ?? "",
                SeansBaslangic = seans.Baslangic,
                AdSoyad = siparis.AdSoyad,
                Eposta = siparis.Eposta,
                Adet = siparis.Adet,
                BiletTuru = siparis.BiletTuru,
                BirimFiyat = birimFiyat,
                Toplam = birimFiyat * siparis.Adet,
            };
            BiletDeposu.Ekle(bilet);

            // Biletlerim sayfası bu tarayıcıda e-postayı tekrar sormasın
            Response.Cookies.Append(EpostaCerezi, bilet.Eposta, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = true,
                IsEssential = true,
            });

            TempData["BiletKodu"] = bilet.Kod;
            TempData["AdSoyad"] = bilet.AdSoyad;
            TempData["Eposta"] = bilet.Eposta;
            TempData["Adet"] = bilet.Adet;
            TempData["BiletTuru"] = bilet.BiletTuru;
            TempData["Toplam"] = bilet.Toplam.ToString("N2");
            TempData["SeansId"] = seans.Id;

            return RedirectToAction(nameof(Onay));
        }

        private static bool SatistaMi(Seans seans) => seans.Baslangic >= DateTime.Now && seans.BosKoltuk > 0;

        public IActionResult Onay()
        {
            if (TempData["SeansId"] is not int seansId) return RedirectToAction("Index", "Home");

            ViewBag.Seans = SinemaVeri.SeansGetir(seansId);
            return View();
        }
    }
}
