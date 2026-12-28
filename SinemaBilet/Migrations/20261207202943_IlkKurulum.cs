using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinemaBilet.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Biletler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kod = table.Column<string>(type: "TEXT", nullable: false),
                    SatisZamani = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SeansId = table.Column<int>(type: "INTEGER", nullable: false),
                    FilmAdi = table.Column<string>(type: "TEXT", nullable: false),
                    SalonAdi = table.Column<string>(type: "TEXT", nullable: false),
                    SeansBaslangic = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AdSoyad = table.Column<string>(type: "TEXT", nullable: false),
                    Eposta = table.Column<string>(type: "TEXT", nullable: false),
                    Adet = table.Column<int>(type: "INTEGER", nullable: false),
                    BiletTuru = table.Column<string>(type: "TEXT", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "TEXT", nullable: false),
                    Toplam = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Biletler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Filmler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ImdbId = table.Column<string>(type: "TEXT", nullable: true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    OrijinalAd = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Yil = table.Column<int>(type: "INTEGER", nullable: false),
                    Tur = table.Column<string>(type: "TEXT", nullable: false),
                    SureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                    Puan = table.Column<double>(type: "REAL", nullable: false),
                    OySayisi = table.Column<int>(type: "INTEGER", nullable: false),
                    Yonetmen = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Ozet = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    YasSiniri = table.Column<string>(type: "TEXT", nullable: false),
                    AfisSinifi = table.Column<string>(type: "TEXT", nullable: false),
                    Vizyonda = table.Column<bool>(type: "INTEGER", nullable: false),
                    AfisYolu = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Filmler", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Biletler_Eposta",
                table: "Biletler",
                column: "Eposta");

            migrationBuilder.CreateIndex(
                name: "IX_Biletler_Kod",
                table: "Biletler",
                column: "Kod",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Biletler");

            migrationBuilder.DropTable(
                name: "Filmler");
        }
    }
}
