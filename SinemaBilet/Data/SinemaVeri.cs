using Microsoft.EntityFrameworkCore;
using SinemaBilet.Models;

namespace SinemaBilet.Data
{
    public static class SinemaVeri
    {
        private static readonly TimeZoneInfo SinemaSaatDilimi = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        public static DateTime Simdi => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, SinemaSaatDilimi);
        public const int ProgramGunSayisi = 3;

        internal static List<Salon> IlkSalonlar() => new()
        {
            new Salon { Id = 1, Ad = "Salon 1 · IMAX", Kapasite = 320, GoruntuSistemi = "IMAX Lazer 4K", SesSistemi = "12 kanal IMAX", Ikon = "🎥", Aciklama = "Dev ekran ve kristal netliğinde görüntüyle tam sinema deneyimi." },
            new Salon { Id = 2, Ad = "Salon 2 · 4DX", Kapasite = 140, GoruntuSistemi = "4K Lazer", SesSistemi = "Dolby Atmos", Ikon = "💨", Aciklama = "Hareketli koltuklar, rüzgâr, su ve koku efektleriyle filmin içinde olun." },
            new Salon { Id = 3, Ad = "Salon 3 · VIP", Kapasite = 48, GoruntuSistemi = "4K Lazer", SesSistemi = "Dolby Atmos", Ikon = "🛋️", Aciklama = "Yatabilen deri koltuklar ve koltuğa ikram servisi." },
            new Salon { Id = 4, Ad = "Salon 4 · Standart", Kapasite = 210, GoruntuSistemi = "2K Dijital", SesSistemi = "Dolby 7.1", Ikon = "🍿", Aciklama = "Uygun fiyatlı, konforlu klasik salon." },
        };

        public static IQueryable<Seans> Seanslar(SinemaDbContext db) =>
            db.SeansProgrami.AsNoTracking();

        public static Seans? SeansGetir(SinemaDbContext db, int id) =>
            Seanslar(db).Include(s => s.Film).Include(s => s.Salon).SingleOrDefault(s => s.Id == id);

        public static IQueryable<Seans> SeanslariGetir(SinemaDbContext db, int? filmId = null) =>
            Seanslar(db).Where(s => filmId == null || s.FilmId == filmId)
                .Include(s => s.Film).Include(s => s.Salon).OrderBy(s => s.Baslangic);
    }
}
