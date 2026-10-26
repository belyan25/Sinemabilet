using System.Text.Encodings.Web;
using System.Text.Json;
using SinemaBilet.Models;

namespace SinemaBilet.Data
{
    // Satılan biletleri App_Data/biletler.json dosyasında saklar; uygulama kapansa da biletler kaybolmaz.
    public static class BiletDeposu
    {
        private static readonly object Kilit = new();
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Türkçe karakterler dosyada okunur kalsın
        };

        private static string dosyaYolu = "";
        private static List<Bilet> biletler = new();

        // Uygulama açılışında bir kez çağrılır, varsa eski biletleri okur.
        public static void Baslat(string contentRoot)
        {
            var klasor = Path.Combine(contentRoot, "App_Data");
            Directory.CreateDirectory(klasor);
            dosyaYolu = Path.Combine(klasor, "biletler.json");

            if (File.Exists(dosyaYolu))
                biletler = JsonSerializer.Deserialize<List<Bilet>>(File.ReadAllText(dosyaYolu)) ?? new();
        }

        public static void Ekle(Bilet bilet)
        {
            lock (Kilit)
            {
                biletler.Add(bilet);
                File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(biletler, JsonAyarlari));
            }
        }

        public static List<Bilet> Hepsi()
        {
            lock (Kilit) return biletler.ToList();
        }

        // Bir e-posta adresine ait biletler, en yeni satış en üstte
        public static List<Bilet> EpostayaGore(string eposta)
        {
            lock (Kilit)
                return biletler
                    .Where(b => string.Equals(b.Eposta.Trim(), eposta.Trim(), StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(b => b.SatisZamani)
                    .ToList();
        }
    }
}
