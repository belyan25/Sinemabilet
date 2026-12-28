# SinemaBilet – Proje Yapısı ve MVC Rehberi

> Bu belge SQLite sürümüne aittir. PostgreSQL kurulumu, güncel veri modeli ve demo adımları için [README.md](README.md) dosyasına bakın.

ASP.NET Core MVC (.NET 8) ile yazılmış sinema bileti satış sitesi.
Veritabanı: **SQLite** (Entity Framework Core ile), dosyası `SinemaBilet/App_Data/sinema.db`.
Çalıştırmak için: `Calistir.bat` dosyasına çift tıkla, ardından **http://localhost:5080** adresini aç.
Veritabanı ilk açılışta kendiliğinden oluşur, elle bir şey kurmak gerekmez.

---

## 1. MVC Nedir?

| Katman | Görevi | Benzetme |
|---|---|---|
| **Model** | Verinin şekli: film neye sahip (ad, yıl, puan…), seans neye sahip | Mutfaktaki malzemeler |
| **View** | Kullanıcının gördüğü HTML sayfa (`.cshtml`) | Masaya gelen tabak |
| **Controller** | İsteği karşılar, veriyi hazırlar, hangi sayfanın gösterileceğine karar verir | Garson |

**Örnek akış:** Tarayıcıda `/Filmler/Detay/5` açılır
→ `FilmlerController` içindeki `Detay(5)` metodu çalışır
→ `SinemaVeri`'den 5 numaralı filmi alır
→ filmi `Views/Filmler/Detay.cshtml` dosyasına gönderir
→ sayfa HTML olarak ekrana gelir.

Bu eşleşme `Program.cs` içindeki rotadan gelir:

```csharp
pattern: "{controller=Home}/{action=Index}/{id?}"
```

Adres **/Controller adı/Metot adı/id** şeklindedir. Bir şey yazılmazsa varsayılan olarak `Home/Index` açılır.

---

## 2. Klasör Yapısı

```
SinemaBilet/
├── Calistir.bat              → Çift tıklayınca projeyi başlatır (http://localhost:5080)
└── SinemaBilet/
    ├── Program.cs            → Uygulamanın başladığı yer (ayarlar, Türkçe tarih/para, veritabanı, rota)
    ├── appsettings.json      → Genel ayarlar + veritabanı bağlantı adresi (ConnectionStrings:SinemaDb)
    ├── Models/               → M: veri sınıfları (Film ve Bilet aynı zamanda veritabanı tablolarıdır)
    ├── Data/
    │   ├── SinemaDbContext.cs      → EF Core veritabanı bağlantısı: Filmler ve Biletler tabloları
    │   ├── VeritabaniBaslatici.cs  → Açılışta veritabanını kurar, ilk 50 filmi ekler
    │   ├── FilmTohumu.cs           → İlk 50 film + türe göre afiş rengi kuralları
    │   └── SinemaVeri.cs           → Salonlar ve seans programı (bellekte)
    ├── Migrations/           → Tabloları oluşturan EF Core migration kodu (dotnet ef ile üretildi)
    ├── ModelBinders/         → Formda "8,5" ve "8.5" ondalık yazımının ikisini de kabul eden binder
    ├── App_Data/sinema.db    → SQLite veritabanı dosyası (ilk açılışta oluşur, git'e eklenmez)
    ├── Controllers/          → C: sayfa mantığı
    ├── ViewComponents/       → Kendi verisini kendisi çeken sayfa parçaları
    ├── Views/                → V: HTML sayfalar
    └── wwwroot/              → Statik dosyalar: css, js, afiş resimleri
```

### Models (Veri sınıfları)

| Dosya | Ne tutar |
|---|---|
| `Film.cs` | Ad, OrijinalAd, Yil, Tur, SureDakika, Puan, Yonetmen, Ozet, YasSiniri, afiş... **Filmler** tablosunun satırı. Film Yönetimi formunun doğrulama kuralları da burada: `[Required]`, `[Range(0, 10)]`, `[StringLength]`, `[RegularExpression]` |
| `Salon.cs` | Salon adı, Kapasite, görüntü ve ses sistemi |
| `Seans.cs` | Hangi film, hangi salon, başlangıç saati, Fiyat, BosKoltuk |
| `BiletSiparis.cs` | Bilet formundan gelen bilgiler. Doğrulama kuralları da burada: `[Required]`, `[EmailAddress]`, `[Range(1,10)]` |
| `Bilet.cs` | Satılmış bilet: kod, film, salon, seans saati, müşteri, adet, tutar, satış zamanı. **Biletler** tablosunun satırı |
| `ErrorViewModel.cs` | Hata sayfası için kullanılır |

### Veritabanı (EF Core + SQLite) — önemli

Filmler ve satılan biletler **SQLite veritabanında** (`App_Data/sinema.db`) durur. Veritabanıyla konuşan katman
**Entity Framework Core**'dur: C# nesneleriyle çalışırız, SQL'i EF Core yazar.

| Tablo | Model | Nereden değişir |
|---|---|---|
| **Filmler** | `Film` | Film Yönetimi sayfası: **ekle / güncelle / sil** (`YonetimController`) |
| **Biletler** | `Bilet` | Bilet Al formu her satışta bir satır **ekler** (`BiletController`) |
| `__EFMigrationsHistory` | – | EF Core'un kendi tablosu: hangi migration'ların uygulandığını tutar |

- **`Data/SinemaDbContext.cs`**: `DbSet<Film> Filmler`, `DbSet<Bilet> Biletler`. Her `DbSet` bir tablodur.
- **`Program.cs`**: `AddDbContext<SinemaDbContext>(... UseSqlite(...))` ile bağlantı kaydedilir. Controller'lar onu
  kurucu metotta (constructor) parametre olarak alır: `public FilmlerController(SinemaDbContext db)` (*dependency injection*).
- **`Migrations/`**: tabloları oluşturan kod. `dotnet ef migrations add IlkKurulum` komutuyla üretildi.
- **`Data/VeritabaniBaslatici.cs`**: uygulama her açıldığında
  1. `Database.Migrate()` → veritabanı dosyası yoksa oluşturur, tabloları kurar,
  2. Filmler tablosu boşsa `FilmTohumu.cs`'teki 50 filmi ekler,
  3. eski sürümden kalan `App_Data/biletler.json` varsa biletleri Biletler tablosuna bir kez aktarır (dosya `biletler.json.aktarildi` adıyla yedek kalır),
  4. seans programını veritabanındaki filmlerle oluşturur.
- **SQL'i görmek:** uygulama penceresinde (Calistir.bat'ın açtığı siyah pencere) EF Core'un çalıştırdığı her SQL komutu
  değerleriyle birlikte yazılır: `INSERT INTO "Filmler" ...`, `UPDATE "Filmler" SET ...`, `DELETE FROM "Filmler" ...`

**Temel EF Core işlemleri (YonetimController'da):**

```csharp
_db.Filmler.Add(film);          _db.SaveChanges();   // INSERT
var film = _db.Filmler.Find(id);                     // SELECT ... WHERE "Id" = id
film.Puan = 9.0;                _db.SaveChanges();   // UPDATE (yalnızca değişen sütunlar)
_db.Filmler.Remove(film);       _db.SaveChanges();   // DELETE
```

### Data/SinemaVeri.cs (bellekteki veriler)

- **`Salonlar`** listesi: 4 salon var (IMAX, 4DX, VIP, Standart).
- **`SeanslariOlustur()`**: 3 gün × 5 saat (11, 14, 17, 20, 23) × 4 salon = 60 seans, veritabanındaki filmlerden otomatik üretilir. **Fiyatlar** da burada belirleniyor (IMAX 280, 4DX 320, VIP 400, Standart 180).
- Yardımcı metotlar: `SeansGetir(db, id)`, `SeanslariGetir(db, filmId)`, `FilminSeanslariniKaldir(filmId)`. Seansın film bilgisi her seferinde veritabanından güncel haliyle okunur; film güncellenince seanslarda da yeni adı görünür.

> Seanslar bellekte tutulduğu için uygulama kapanınca boş koltuk sayıları sıfırlanır ve program bugünden başlayarak yeniden üretilir.
> Sitede yeni eklenen bir filmin seansı, uygulama yeniden başlatılınca programa girer. Silinen filmin seansları hemen programdan kalkar.

### Controllers (Sayfa mantığı)

| Controller | Metot (Action) | Adres | Ne yapar |
|---|---|---|---|
| **HomeController** | `Index` | `/` | Ana sayfa: puanı en yüksek 8 vizyon filmi |
| | `Hakkimizda` | `/Home/Hakkimizda` | Film, salon ve koltuk sayıları |
| | `Error` | | Hata sayfası |
| **FilmlerController** | `Index` | `/Filmler?tur=Dram&ara=baba&sirala=yil` | Film listesi; türe göre filtre, arama, sıralama |
| | `Detay` | `/Filmler/Detay/5` | Film detayı, seansları, benzer 4 film |
| **SeanslarController** | `Index` | `/Seanslar?gun=1` | Günlük seans tablosu (0 bugün, 1 yarın, 2 öbür gün) |
| | `Salonlar` | `/Seanslar/Salonlar` | Salon kartları |
| **BiletController** | `Al` (GET) | `/Bilet/Al/12` | Bilet formunu gösterir |
| | `Al` (POST) | | Formu kontrol eder, koltuk düşer, fiyatı hesaplar (öğrenciye %25 indirim) |
| | `Onay` | `/Bilet/Onay` | Bilet kodu ve özet |
| | `Biletlerim` | `/Bilet/Biletlerim?eposta=...` | E-postaya ait kayıtlı biletler (son kullanılan e-posta çerezde hatırlanır) |
| **YonetimController** | `Index` | `/Yonetim` | Filmler tablosunun tamamı (Id sırasıyla); son işlem yapılan satır renkli |
| | `Ekle` (GET / POST) | `/Yonetim/Ekle` | Yeni film formu → **INSERT** |
| | `Duzenle` (GET / POST) | `/Yonetim/Duzenle/5` | Formu filmin bilgileriyle doldurur → **UPDATE**; hangi sütunların değiştiğini yazar |
| | `Sil` (GET) / `SilOnaylandi` (POST) | `/Yonetim/Sil/5` | Önce onay sayfası, silme yalnızca POST ile → **DELETE** |

**Controller'ın View'a veri göndermesinin yolları:**

- `return View(model)`: ana veri (View'ın en üstündeki `@model` satırıyla alınır)
- `ViewBag.X = ...`: ek veriler (seçili tür, gün, benzer filmler gibi)
- `TempData["X"] = ...`: bir sayfadan sonraki sayfaya bir kerelik veri taşır (Al → Onay)

### Views (Sayfalar)

**Kural:** `Views/{Controller adı}/{Action adı}.cshtml`
Örneğin `FilmlerController.Detay` metodu `Views/Filmler/Detay.cshtml` dosyasını açar.

```
Views/
├── _ViewStart.cshtml      → Her sayfa _Layout'u kullansın
├── _ViewImports.cshtml    → Ortak using satırları ve tag helper'lar
├── Home/       Index, Hakkimizda
├── Filmler/    Index, Detay
├── Seanslar/   Index, Salonlar
├── Bilet/      Al (form), Onay, Biletlerim
├── Yonetim/    Index (tablo), Ekle, Duzenle, Sil (onay), _FilmFormu (Ekle ve Düzenle'nin ortak form alanları)
└── Shared/
    ├── _Layout.cshtml     → Ortak iskelet: üst menü (navbar), footer, CSS/JS bağlantıları
    ├── _FilmKarti.cshtml  → Tekrar kullanılan film kartı (partial)
    ├── _AfisResmi.cshtml  → Afiş resmi; resim yoksa renkli kutu gösterir (partial)
    ├── _SeansKarti.cshtml → Tek seans kartı: saat, fiyat, salon, doluluk, Bilet Al (partial)
    ├── _ValidationScriptsPartial.cshtml → Formun tarayıcıda doğrulanması
    ├── Components/
    │   └── YaklasanSeanslar/Default.cshtml → YaklasanSeanslar ViewComponent'inin görünümü
    └── Error.cshtml
```

- Adı `_` ile başlayan dosyalar **partial**'dır, yani sayfa parçasıdır. Başka sayfalara şöyle gömülürler:
  `<partial name="_FilmKarti" model="film" />`
- Linkler tag helper ile yazılır:
  `asp-controller="Filmler" asp-action="Detay" asp-route-id="5"` → `/Filmler/Detay/5` adresini üretir.

### PartialView, ViewComponent ve HtmlHelper

**PartialView** = yalnızca HTML parçası. Veriyi onu çağıran sayfa verir, kendi mantığı yoktur.

| Partial | Nerede kullanılıyor |
|---|---|
| `_FilmKarti` | Ana sayfa, Filmler listesi, Film detayındaki "Benzer filmler" |
| `_AfisResmi` | `_FilmKarti`, Ana sayfa afiş yığını, Film detayı, Bilet Al |
| `_SeansKarti` | Film detayındaki seanslar, `YaklasanSeanslar` ViewComponent'i |

`_SeansKarti`, `ViewData["FilmAdiGoster"] = true` ise kartta film adını da yazar. Film detayında gerek yok (tek film var), ViewComponent'te gerekli (farklı filmler karışık).

**ViewComponent** = kendi C# sınıfı olan, veriyi **kendisi çeken** parça. Controller'ın `ViewBag`'e bir şey koymasına gerek kalmaz.

- Sınıf: `ViewComponents/YaklasanSeanslarViewComponent.cs` → `Invoke(int adet = 4, string? tur = null)`: başlamamış ve boş koltuğu olan en yakın seanslar
- Görünüm: `Views/Shared/Components/YaklasanSeanslar/Default.cshtml` (kartlar için `_SeansKarti` partial'ını kullanır)
- Çağrıldığı yerler:

| Sayfa | Çağrı | Senaryo |
|---|---|---|
| Ana sayfa | `@await Component.InvokeAsync("YaklasanSeanslar", new { adet = 4 })` | Hemen başlayacak seanslar |
| Bilet Onay | `... new { adet = 4, tur = seans?.Film?.Tur }` | Az önce alınan filmle aynı türden seanslar |
| Biletlerim | `... new { adet = 4 }` | Yeni bilet almak için kısa yol |

**HtmlHelper ile form ve sayfalar arası veri:**
Bilet Al (`Views/Bilet/Al.cshtml`) ve Biletlerim arama formu `@Html.BeginForm`, `@Html.LabelFor`, `@Html.TextBoxFor`, `@Html.RadioButtonFor`, `@Html.HiddenFor`, `@Html.ValidationMessageFor`, `@Html.TextBox` ile yazılmıştır.
`BeginForm` POST formlarda AntiForgery token'ını kendisi ekler.

Kullanıcının girdiği veri başka sayfalarda görünür:
1. **Bilet Al** formuna ad soyad, e-posta, bilet türü ve adet girilir.
2. `BiletController.Al (POST)` bileti veritabanındaki **Biletler** tablosuna kaydeder ve `TempData` ile **Onay** sayfasına taşır → ad, e-posta, adet × tür, tutar Onay'da görünür.
3. **Biletlerim** sayfası aynı e-postaya ait tüm biletleri (adı, adet, tür, tutar) listeler. E-posta çerezde tutulduğu için tekrar yazmaya gerek kalmaz.

### wwwroot (Statik dosyalar)

- `css/site.css`: bütün tasarım (renkler, kartlar, animasyonlar)
- `js/site.js`: sayfadaki küçük efektler
- `img/afis/`: afiş resimleri; dosya adı filmin IMDb kodudur (`tt0111161.jpg`)

---

## 3. "Şunu değiştir" denirse, nereye bakmalı?

| İstek | Dosya / Yapılacak |
|---|---|
| Yeni film ekle / film bilgisi değiştir / film sil | Sitede **Yönetim** menüsü (`/Yonetim`). Afiş için resmi `wwwroot/img/afis/ttXXXX.jpg` olarak koyup formda IMDb kodunu yaz ya da afiş adresine bir internet adresi gir |
| İlk açılıştaki 50 filmi değiştir | `Data/FilmTohumu.cs` → `F(...)` satırları. Yalnızca veritabanı boşken eklenir: `App_Data/sinema.db` dosyasını silip uygulamayı yeniden başlat |
| Veritabanını sıfırla (50 film, sıfır değişiklik) | Uygulamayı kapat, `App_Data/sinema.db` (varsa `-wal` ve `-shm` dosyalarıyla) sil, yeniden başlat |
| Bilet fiyatını değiştir | `SinemaVeri.cs` → `Fiyat = salon.Id switch { 1 => 280m, ... }` |
| Öğrenci indirimini değiştir | `BiletController.cs` → `OgrenciIndirimi = 0.25m` |
| En fazla bilet sayısını 10'dan 5'e indir | `Models/BiletSiparis.cs` → `[Range(1, 10, ...)]` |
| Seans saatlerini değiştir | `SinemaVeri.cs` → `saatler = new[] { 11, 14, 17, 20, 23 }` |
| Gösterilen gün sayısı | `SinemaVeri.cs` → `ProgramGunSayisi = 3` |
| Yeni salon ekle | `SinemaVeri.cs` → `Salonlar` listesi (fiyat switch'ine de ekle) |
| Ana sayfada 8 yerine 4 film göster | `HomeController.cs` → `.Take(8)` |
| Benzer film sayısı | `FilmlerController.cs` → `Detay` içindeki `.Take(4)` |
| Varsayılan sıralama | `FilmlerController.cs` → `sirala switch` içindeki `_ =>` satırı |
| Filme yeni alan ekle (ör. Oyuncular) | 1) `Models/Film.cs`'e property ekle 2) proje klasöründe `dotnet tool restore` ve `dotnet ef migrations add Oyuncular` (yeni sütun için migration) 3) `Views/Yonetim/_FilmFormu.cshtml`'e input, `YonetimController`'daki `FormAlanlari`'na alan adı ekle 4) `Views/Filmler/Detay.cshtml`'de `@Model.Oyuncular` ile göster. Uygulama açılışta yeni migration'ı kendisi uygular |
| Bilet formuna yeni alan (ör. Telefon) | 1) `BiletSiparis.cs`'e property ve doğrulama ekle 2) `Views/Bilet/Al.cshtml`'e input ekle 3) `BiletController`'da `TempData`'ya ekle, `Onay.cshtml`'de göster |
| Menüye link ekle, logo değiştir | `Views/Shared/_Layout.cshtml` |
| Renk, yazı tipi, tasarım | `wwwroot/css/site.css` |
| Yeni sayfa ekle (ör. İletişim) | 1) `HomeController`'a `public IActionResult Iletisim() => View();` ekle 2) `Views/Home/Iletisim.cshtml` oluştur 3) `_Layout.cshtml` menüsüne link koy |
| Film kartının görünümü | `Views/Shared/_FilmKarti.cshtml` (değişiklik kartın kullanıldığı her sayfaya yansır) |
| Seans kartının görünümü | `Views/Shared/_SeansKarti.cshtml` (Film detayı ve "Yaklaşan seanslar" birlikte değişir) |
| "Yaklaşan seanslar"da 4 yerine 6 kart | Çağrıldığı sayfada `new { adet = 6 }` |
| "Yaklaşan seanslar"ı başka sayfaya ekle | O sayfaya `@await Component.InvokeAsync("YaklasanSeanslar", new { adet = 4 })` satırı |

### Altın kurallar

- **Yeni sayfa** = Controller'a metot + aynı isimde View.
- **Yeni veri alanı** = Model → Migration → View sırası.
- **Veritabanına yazmak** = `_db.Filmler.Add / Remove` ya da nesnenin alanını değiştirmek, ardından **`_db.SaveChanges()`**. `SaveChanges` çağrılmadan hiçbir şey veritabanına gitmez.
- **Görünüm değişikliği** = View (`.cshtml`) veya `site.css`.
- **View'larda `style="..."` ve `onclick="..."` yok.** Stil `site.css`'te sınıf olarak, davranış `site.js`'te yazılır. Filme özel afiş renkleri bile `site.css`'teki `.afis-dram-1` gibi sınıflardan gelir (`Film.AfisSinifi`).
- **Hesaplama / iş kuralı değişikliği** = Controller.

---

## 4. Sunum: Ekle / Güncelle / Sil işlemlerini canlı veritabanında gösterme

Ödevde istenen üç işlem **Film Yönetimi** sayfasındadır (menüde **Yönetim**, adres `/Yonetim`).
Her işlem `SaveChanges()` çağrıldığı anda `App_Data/sinema.db` dosyasına yazılır.

### Hazırlık (sunumdan önce)

1. `Calistir.bat` ile siteyi aç, **Yönetim** sayfasına gir. Sayfanın üstünde veritabanı dosyasının tam yolu yazar.
2. **DB Browser for SQLite**'ı aç → *Open Database* (salt okunur açmak için *Open Database Read Only*) → o yoldaki `sinema.db` dosyasını seç.
3. *Browse Data* sekmesinde tablo olarak **Filmler**'i seç. 50 satır görünür.
4. Ekranı ikiye böl: solda tarayıcı, sağda DB Browser. Uygulamanın siyah konsol penceresi de görünürse SQL komutları canlı akar.

> DB Browser'da veri **düzenleme**. Düzenleyip *Write Changes* demezsen dosya kilitli kalır ve sitedeki kaydetme
> "database is locked" hatası verir. Yalnızca bakmak için kullan; şüphede kalırsan *Close Database* deyip yeniden aç.

### 1) EKLE → INSERT

1. Yönetim → **+ Yeni film ekle**. Formu doldur (ör. *Ad:* Sunum Filmi, *Tür:* Bilim Kurgu, *Yaş:* 13+, *Yıl:* 2025, *Süre:* 120, *Puan:* 8,4, *Yönetmen*, *Özet*).
2. **Filmi kaydet** → liste açılır, yeşil mesaj "… Id = 51 olan yeni satır yazıldı" der ve satır renklenir.
3. DB Browser'da **F5** (ya da *Browse Data*'daki yenile düğmesi) → tablonun en altında Id 51 satırı belirir.
4. Filmler sayfasında da yeni film görünür.

Boş alan veya 10'dan büyük puan girersen kayıt yapılmaz, form Türkçe hata mesajı gösterir (doğrulama).

### 2) GÜNCELLE → UPDATE

1. Listede bir filmin **✎ Düzenle** düğmesine bas (ya da film sayfasındaki ✎ Düzenle).
2. Ör. *IMDb puanı*nı ve *Özet*i değiştir → **Değişiklikleri kaydet**.
3. Mesaj hangi sütunların değiştiğini yazar: "… değişen sütunlar: Ozet, Puan".
4. DB Browser'da F5 → o satırdaki değerler değişmiştir. Film sayfası da yeni puanı gösterir.

### 3) SİL → DELETE

1. Listede bir filmin **Sil** düğmesine bas → onay sayfası (film, kaç seansının kalkacağı, çalışacak SQL).
2. **Evet, sil** → mesaj "… Id = 51 olan satır kaldırıldı".
3. DB Browser'da F5 → satır yok. Film, Filmler ve Seanslar sayfalarından da kalkmıştır.

### Bonus: Bilet Al da veritabanına yazar

Seanslar → bir seansta **Bilet Al** → formu gönder. DB Browser'da **Biletler** tablosunda yeni satır görünür;
Biletlerim sayfası da biletleri bu tablodan okur.

### Hocanın sorabileceği sorular

Ayrıntılı liste (cevaplar ve kodda nerede gösterileceği): **[SUNUM_SORULARI.md](SUNUM_SORULARI.md)**

| Soru | Cevap |
|---|---|
| Veritabanı nerede? | `SinemaBilet/App_Data/sinema.db`, SQLite. Bağlantı adresi `appsettings.json`'da |
| Tablolar nasıl oluştu? | EF Core **Code-First**: önce `Film`/`Bilet` sınıfları yazıldı, `dotnet ef migrations add IlkKurulum` ile `Migrations/` üretildi, uygulama açılışta `Database.Migrate()` ile tabloları kurar |
| SQL nerede? | EF Core LINQ/metot çağrılarını SQL'e çevirir. Çalışan SQL konsol penceresinde görünür |
| Güncellemede neden tüm sütunlar yazılmıyor? | `CurrentValues.SetValues` sonrası EF Core yalnızca değeri değişen sütunlar için `UPDATE ... SET` üretir |
| Silme neden GET ile değil? | Bir link ya da adres çubuğuyla kayıt silinmesin diye silme yalnızca POST + AntiForgery token ile yapılır; GET yalnızca onay sayfasını gösterir |
| Formdan Id gönderip başka filmi değiştiremez mi? | `[Bind(...)]` yalnızca izin verilen alanları alır; Id adresten gelir ve kayıt veritabanından `Find(id)` ile okunur |
