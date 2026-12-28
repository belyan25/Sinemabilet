using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using SinemaBilet.Models;

namespace SinemaBilet.Data;

internal static class VeritabaniBaslatici
{
    public static void Kur(string baglanti, IWebHostEnvironment ortam)
    {
        using var db = new SinemaDbContext(new DbContextOptionsBuilder<SinemaDbContext>().UseNpgsql(baglanti).Options);
        using var islem = db.Database.BeginTransaction();
        db.Database.ExecuteSqlRaw("SELECT pg_advisory_xact_lock(20261223, 5080)");
        if (db.Database.SqlQueryRaw<bool>("SELECT to_regnamespace('sinema') IS NOT NULL AS \"Value\"").Single())
        {
            Console.WriteLine("SinemaBilet PostgreSQL şeması zaten kurulu.");
            return;
        }

        using var kaynak = typeof(VeritabaniBaslatici).Assembly
            .GetManifestResourceStream("SinemaBilet.Database.001_postgresql.sql")
            ?? throw new InvalidOperationException("PostgreSQL kurulum betiği bulunamadı.");
        using var okuyucu = new StreamReader(kaynak);
#pragma warning disable EF1002 // SQL is a bundled schema file, with no user-supplied fragments.
        db.Database.ExecuteSqlRaw(okuyucu.ReadToEnd());
#pragma warning restore EF1002

        var klasor = Path.Combine(ortam.ContentRootPath, "App_Data");
        var (filmler, biletler) = EskiVeriyiOku(klasor);
        var filmSayisi = filmler.Count;
        db.Filmler.AddRange(filmSayisi > 0 ? filmler : FilmTohumu.Filmler(ortam.WebRootPath));
        db.Salonlar.AddRange(SinemaVeri.IlkSalonlar());
        db.SaveChanges();
        db.Database.ExecuteSqlRaw("""
            SELECT setval('sinema."Filmler_Id_seq"', (SELECT max("Id") FROM sinema."Filmler"));
            SELECT setval('sinema."Salonlar_Id_seq"', (SELECT max("Id") FROM sinema."Salonlar"));
            """);

        EskiBiletleriAktar(db, biletler);
        db.Database.ExecuteSqlRaw("CALL sinema.program_hazirla()");
        islem.Commit();
        Console.WriteLine($"PostgreSQL kuruldu. SQLite'tan {filmSayisi} film, eski kayıtlardan {biletler.Count} bilet aktarıldı.");
    }

    private static (List<Film>, List<Bilet>) EskiVeriyiOku(string klasor)
    {
        var filmler = new List<Film>();
        var biletler = new List<Bilet>();
        var sqliteYolu = Path.Combine(klasor, "sinema.db");
        if (File.Exists(sqliteYolu))
        {
            var ayar = new SqliteConnectionStringBuilder { DataSource = sqliteYolu, Mode = SqliteOpenMode.ReadOnly };
            using var db = new EskiSinemaDb(new DbContextOptionsBuilder<EskiSinemaDb>().UseSqlite(ayar.ToString()).Options);
            filmler = db.Set<Film>().AsNoTracking().OrderBy(f => f.Id).ToList();
            biletler = db.Set<Bilet>().AsNoTracking().OrderBy(b => b.Id).ToList();
        }
        var jsonYolu = Path.Combine(klasor, "biletler.json");
        if (biletler.Count == 0 && File.Exists(jsonYolu))
            biletler = (JsonSerializer.Deserialize<List<Bilet>>(File.ReadAllText(jsonYolu)) ?? [])
                .DistinctBy(b => b.Kod).ToList();
        return (filmler, biletler);
    }

    private static void EskiBiletleriAktar(SinemaDbContext db, List<Bilet> biletler)
    {
        var filmler = db.Filmler.AsNoTracking().OrderBy(f => f.Id).ToList()
            .DistinctBy(f => f.Ad).ToDictionary(f => f.Ad, f => f.Id);
        var salonlar = db.Salonlar.AsNoTracking().ToDictionary(s => s.Ad);
        var seanslar = new Dictionary<(int Film, int Salon, DateTime Zaman), int>();
        foreach (var bilet in biletler)
        {
            if (!filmler.TryGetValue(bilet.FilmAdi, out var filmId))
            {
                var film = new Film
                {
                    Ad = bilet.FilmAdi, Yil = 1888, SureDakika = 1, Tur = "Arşiv",
                    Vizyonda = false, Arsivde = true
                };
                db.Filmler.Add(film);
                db.SaveChanges();
                filmler.Add(bilet.FilmAdi, filmId = film.Id);
            }

            if (!salonlar.TryGetValue(bilet.SalonAdi, out var salon))
            {
                salon = new Salon { Ad = bilet.SalonAdi, Kapasite = 1 };
                db.Salonlar.Add(salon);
                db.SaveChanges();
                salonlar.Add(salon.Ad, salon);
            }

            var eposta = bilet.Eposta.Trim().ToLowerInvariant();
            var anahtar = (filmId, salon.Id, bilet.SeansBaslangic);
            if (!seanslar.TryGetValue(anahtar, out var seansId))
            {
                var baslangic = EskiZaman("baslangic", bilet.SeansBaslangic);
                seansId = db.Database.SqlQuery<int>($"""
                    WITH eklenen AS (
                        INSERT INTO sinema."Seanslar" ("FilmId","SalonId","Baslangic","Fiyat","Kapasite","BosKoltuk","Eski")
                        VALUES ({filmId},{salon.Id},{baslangic},{bilet.BirimFiyat},{salon.Kapasite},0,true)
                        RETURNING "Id"
                    ) SELECT "Id" AS "Value" FROM eklenen
                    """).AsEnumerable().Single();
                seanslar.Add(anahtar, seansId);
            }

            var satis = EskiZaman("satis", bilet.SatisZamani);
            db.Database.ExecuteSqlInterpolated($"""
                WITH musteri AS (
                    INSERT INTO sinema."Musteriler" ("Eposta") VALUES ({eposta})
                    ON CONFLICT ("Eposta") DO UPDATE SET "Eposta" = EXCLUDED."Eposta"
                    RETURNING "Id"
                )
                INSERT INTO sinema."Biletler"
                    ("Kod","SeansId","MusteriId","BiletTuru","AdSoyad","FilmAdi","SalonAdi","Adet","BirimFiyat","SatisZamani")
                SELECT {bilet.Kod},{seansId},"Id",{bilet.BiletTuru},{bilet.AdSoyad},{bilet.FilmAdi},{bilet.SalonAdi},
                       {bilet.Adet},{bilet.BirimFiyat},{satis}
                FROM musteri
                """);
        }
    }

    private static NpgsqlParameter EskiZaman(string ad, DateTime deger) =>
        new(ad, NpgsqlDbType.Timestamp) { Value = DateTime.SpecifyKind(deger, DateTimeKind.Unspecified) };

    private sealed class EskiSinemaDb(DbContextOptions<EskiSinemaDb> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Film>().ToTable("Filmler").Ignore(f => f.Arsivde);
            modelBuilder.Entity<Bilet>().ToTable("Biletler");
        }
    }
}
