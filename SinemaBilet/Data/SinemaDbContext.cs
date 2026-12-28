using Microsoft.EntityFrameworkCore;
using SinemaBilet.Models;

namespace SinemaBilet.Data;

public sealed class SinemaDbContext(DbContextOptions<SinemaDbContext> options) : DbContext(options)
{
    public DbSet<Film> Filmler => Set<Film>();
    public DbSet<Salon> Salonlar => Set<Salon>();
    public DbSet<Seans> SeansProgrami => Set<Seans>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("sinema");
        modelBuilder.Entity<Film>().HasQueryFilter(film => !film.Arsivde);
        modelBuilder.Entity<Seans>(seans =>
        {
            seans.ToView("seans_programi");
            seans.Property(s => s.Baslangic).HasColumnType("timestamp without time zone");
            seans.HasOne(s => s.Film).WithMany().HasForeignKey(s => s.FilmId).IsRequired(false);
            seans.HasOne(s => s.Salon).WithMany().HasForeignKey(s => s.SalonId).IsRequired(false);
        });
        modelBuilder.Entity<Bilet>(bilet =>
        {
            bilet.HasNoKey().ToView("bilet_detayi");
            bilet.Property(b => b.SeansBaslangic).HasColumnType("timestamp without time zone");
            bilet.Property(b => b.SatisZamani).HasColumnType("timestamp without time zone");
        });
    }
}
