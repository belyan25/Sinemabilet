namespace SinemaBilet.Models;

public sealed record SalonDoluluk(string Salon, long Seans, long Dolu, long Kapasite);
public sealed record GunlukSatis(DateOnly Tarih, long Koltuk, decimal Hasilat);
public sealed record MaskeliBilet(DateOnly Tarih, string Film, int Adet, string Eposta);
public sealed record SatisRaporu(
    IReadOnlyList<SalonDoluluk> Salonlar,
    IReadOnlyList<GunlukSatis> Satislar,
    IReadOnlyList<MaskeliBilet> Biletler);
