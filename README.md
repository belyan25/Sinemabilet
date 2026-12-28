# SinemaBilet

ASP.NET Core MVC ve Razor ile film arşivi, seans programı ve sinema bileti satışı. Çalışma zamanı PostgreSQL’e Npgsql ve EF Core ile bağlanır.

## Kurulum

Bu bilgisayardaki yerel kurulum için `Calistir.bat` dosyasını çalıştırıp `http://localhost:5080` adresini aç. Betik, varsa `%LOCALAPPDATA%\SinemaBilet\PostgreSQL17` altındaki yerel sunucuyu başlatır. Yönetim ekranında geliştirme kullanıcı sırlarında bulunan `Yonetim:Parola` değeri kullanılır.

Başka bir bilgisayarda .NET 8 SDK ve PostgreSQL 17 kur. Aşağıdaki komutları depo kök dizininden çalıştır.

1. PostgreSQL’de bir veritabanı ve uygulama giriş rolü oluştur. `\password` parolayı etkileşimli olarak ister.

   ```sql
   CREATE DATABASE sinemabilet;
   CREATE ROLE sinema_web LOGIN;
   \password sinema_web
   ```

2. `ConnectionStrings__SinemaKurulum` ortam değişkenine kurulum bağlantısını gir. Kurulum hesabı veritabanında şema oluşturabilmeli ve `sinema_uygulama` ile `sinema_raporlama` rollerini oluşturabilmeli veya bu roller önceden oluşturulmuş olmalı. Bağlantı biçimi `Host=localhost;Port=5432;Database=sinemabilet;Username=postgres;Password=...` şeklindedir.

   ```powershell
   dotnet run --project SinemaBilet --no-launch-profile -- --veritabani-kur
   Remove-Item Env:ConnectionStrings__SinemaKurulum
   ```

3. Kurulum hesabıyla uygulama rolünü ver. Ayrı bir rapor kullanıcısı oluşturursan yalnızca `sinema_raporlama` rolünü ver.

   ```sql
   GRANT sinema_uygulama TO sinema_web;
   ```

4. Geliştirme ayarlarını kullanıcı sırlarında sakla. Parola en az 12 karakter olmalı.

   ```powershell
   dotnet user-secrets set "ConnectionStrings:SinemaDb" "Host=localhost;Port=5432;Database=sinemabilet;Username=sinema_web;Password=..." --project SinemaBilet
   dotnet user-secrets set "Yonetim:Parola" "<yönetim parolası>" --project SinemaBilet
   dotnet run --project SinemaBilet --launch-profile http
   ```

Canlı ortamda HTTPS kullan ve sırları ortam yapılandırmasından sağla. Uygulama hesabına kurulum yetkileri verme.

### Eski verinin aktarımı

İlk kurulumda `SinemaBilet/App_Data/sinema.db` varsa dosya salt okunur açılır. Film kimlikleri ve bilet kodları korunur. SQLite’ta bilet kaydı yoksa `App_Data/biletler.json` kullanılır. Eski biletler arşiv seanslarına bağlanır. Geçmişte film veya salon kaydı kaldırılmışsa bağlantıyı korumak için arşiv kaydı oluşturulur. Kaynak dosyalar yerinde kalır. Kurulum ve aktarım tek işlemde tamamlanır. Sonraki kurulum çağrıları var olan şemayı tekrar doldurmaz.

## İlişkisel veritabanı isterleri

Şema ve yetkiler [001_postgresql.sql](SinemaBilet/Database/001_postgresql.sql) dosyasında.

| İster | Uygulama |
| --- | --- |
| Altı varlık | Filmler, Salonlar, Seanslar, Müşteriler, Bilet Türleri, Biletler |
| Varlık ilişkileri | Film 1:N Seans, Salon 1:N Seans, Seans 1:N Bilet, Müşteri 1:N Bilet, Bilet Türü 1:N Bilet |
| Normalizasyon | Salon, seans, müşteri ve bilet türü kendi tablolarında. Bilet üzerindeki etkinlik adı, salon etiketi, alıcı adı ve kesinleşmiş ücret düzenlenebilir kayıtlardan bağımsız satış anı bilgileridir. Toplamı PostgreSQL üretir. |
| Veri bütünlüğü | PK ve FK ilişkileri, benzersiz e-posta ve bilet kodu, zorunlu alanlar, fiyat/adet/kapasite kontrolleri. Kısmi benzersiz indeks aynı salonda aynı başlangıçta ikinci aktif seansı engeller. |
| Prosedürler | `bilet_sat` kilit altında koltuğu düşürür ve bileti yazar. `film_arsivle` gösterimi kaldırır, geçmişi korur. `program_hazirla` üç günlük programı çakışma yaratmadan tamamlar. |
| Beş görünüm | `seans_programi`, `bilet_detayi`, `salon_dolulugu`, `gunluk_satis`, `maskeli_biletler` |
| Fonksiyonlar | `bilet_birim_fiyati` indirimli birim fiyatı hesaplar. `eposta_maskele` rapor için e-postayı maskeler. `bilet_getir` e-posta ve kod eşleştiğinde bilet kaydını döndürür. |
| Yetkilendirme | Uygulama ve raporlama için ayrı PostgreSQL rolleri, yönetim ekranında oturum ve rol kontrolü, bilet geçmişinde e-posta ve bilet kodu doğrulaması |
| Performans | Film/tarih ve müşteri/satış zamanı bileşik indeksleri, aktif seansların tarih indeksi, bilet kodu için benzersiz indeks, EF sorgularında tarih filtresi ve salt okunur sorgularda `AsNoTracking` |

## Sunum demosu

1. **Filmler** sayfasında tür filtrele, bir filmin seanslarını aç ve öğrenci bileti al. Onay kodunu sakla.
2. **Biletlerim** sayfasında onaylanan bileti görüntüle. Başka bir tarayıcıda e-posta ve bilet koduyla sorgula.
3. **Film Yönetimi** ekranında giriş yap. Bir film ekle, düzenle ve arşivle. Arşivlenen film programdan kalkar, satış kaydı korunur.
4. **Satış raporları** ekranında salon doluluğunu, günlük satışı ve maskeli e-postaları göster.

Sorgu planlarını PostgreSQL’e bağlanıp aşağıdaki örneklerle inceleyebilirsin. Küçük veri setinde planlayıcı sıralı tarama seçebilir.

```sql
EXPLAIN (ANALYZE, BUFFERS)
SELECT * FROM sinema.seans_programi
WHERE "FilmId" = 1 AND "Baslangic" >= CURRENT_DATE ORDER BY "Baslangic";

EXPLAIN (ANALYZE, BUFFERS)
SELECT "MusteriId", "SatisZamani" FROM sinema."Biletler"
WHERE "MusteriId" = 1 ORDER BY "SatisZamani" DESC;
```
