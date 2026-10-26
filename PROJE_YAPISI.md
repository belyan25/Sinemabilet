# SinemaBilet – Proje Yapısı ve MVC Rehberi

ASP.NET Core MVC (.NET 8) ile yazılmış sinema bileti satış sitesi.
Çalıştırmak için: `Calistir.bat` dosyasına çift tıkla, ardından **http://localhost:5080** adresini aç.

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
    ├── Program.cs            → Uygulamanın başladığı yer (ayarlar, Türkçe tarih/para, rota)
    ├── appsettings.json      → Genel ayarlar
    ├── Models/               → M: veri sınıfları
    ├── Data/SinemaVeri.cs    → "Veritabanı" görevi gören sınıf (veriler bellekte tutuluyor)
    ├── Controllers/          → C: sayfa mantığı
    ├── ViewComponents/       → Kendi verisini kendisi çeken sayfa parçaları
    ├── Views/                → V: HTML sayfalar
    └── wwwroot/              → Statik dosyalar: css, js, afiş resimleri
```

### Models (Veri sınıfları)

| Dosya | Ne tutar |
|---|---|
| `Film.cs` | Ad, OrijinalAd, Yil, Tur, SureDakika, Puan, Yonetmen, Ozet, YasSiniri, afiş... |
| `Salon.cs` | Salon adı, Kapasite, görüntü ve ses sistemi |
| `Seans.cs` | Hangi film, hangi salon, başlangıç saati, Fiyat, BosKoltuk |
| `BiletSiparis.cs` | Bilet formundan gelen bilgiler. Doğrulama kuralları da burada: `[Required]`, `[EmailAddress]`, `[Range(1,10)]` |
| `Bilet.cs` | Satılmış bilet: kod, film, salon, seans saati, müşteri, adet, tutar, satış zamanı |
| `ErrorViewModel.cs` | Hata sayfası için kullanılır |

### Data/SinemaVeri.cs (önemli)

Projede veritabanı **yok**. Bütün veriler bu dosyadaki listelerde duruyor:

- **`Filmler`** listesi: her film `F("tt...", "Ad", ...)` satırıyla ekleniyor.
- **`Salonlar`** listesi: 4 salon var (IMAX, 4DX, VIP, Standart).
- **`SeanslariOlustur()`**: 3 gün × 5 saat (11, 14, 17, 20, 23) × 4 salon = 60 seans otomatik üretiliyor. **Fiyatlar** da burada belirleniyor (IMAX 280, 4DX 320, VIP 400, Standart 180).
- Yardımcı metotlar: `FilmGetir`, `SeansGetir`, `SeanslariGetir`, `Turler`.

> Uygulama kapanınca seansların boş koltuk sayıları sıfırlanır, çünkü bu veriler bellekte tutuluyor.
> Satılan biletler ise **`Data/BiletDeposu.cs`** ile `App_Data/biletler.json` dosyasına yazılır ve kaybolmaz.
> İleride EF Core ile veritabanına geçince yalnızca bu sınıf değişecek.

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
2. `BiletController.Al (POST)` bileti `App_Data/biletler.json`'a kaydeder ve `TempData` ile **Onay** sayfasına taşır → ad, e-posta, adet × tür, tutar Onay'da görünür.
3. **Biletlerim** sayfası aynı e-postaya ait tüm biletleri (adı, adet, tür, tutar) listeler. E-posta çerezde tutulduğu için tekrar yazmaya gerek kalmaz.

### wwwroot (Statik dosyalar)

- `css/site.css`: bütün tasarım (renkler, kartlar, animasyonlar)
- `js/site.js`: sayfadaki küçük efektler
- `img/afis/`: afiş resimleri; dosya adı filmin IMDb kodudur (`tt0111161.jpg`)

---

## 3. "Şunu değiştir" denirse, nereye bakmalı?

| İstek | Dosya / Yapılacak |
|---|---|
| Yeni film ekle | `Data/SinemaVeri.cs` → `Filmler` listesine yeni bir `F(...)` satırı. Afişi `wwwroot/img/afis/ttXXXX.jpg` olarak koy |
| Bilet fiyatını değiştir | `SinemaVeri.cs` → `Fiyat = salon.Id switch { 1 => 280m, ... }` |
| Öğrenci indirimini değiştir | `BiletController.cs` → `OgrenciIndirimi = 0.25m` |
| En fazla bilet sayısını 10'dan 5'e indir | `Models/BiletSiparis.cs` → `[Range(1, 10, ...)]` |
| Seans saatlerini değiştir | `SinemaVeri.cs` → `saatler = new[] { 11, 14, 17, 20, 23 }` |
| Gösterilen gün sayısı | `SinemaVeri.cs` → `ProgramGunSayisi = 3` |
| Yeni salon ekle | `SinemaVeri.cs` → `Salonlar` listesi (fiyat switch'ine de ekle) |
| Ana sayfada 8 yerine 4 film göster | `HomeController.cs` → `.Take(8)` |
| Benzer film sayısı | `FilmlerController.cs` → `Detay` içindeki `.Take(4)` |
| Varsayılan sıralama | `FilmlerController.cs` → `sirala switch` içindeki `_ =>` satırı |
| Filme yeni alan ekle (ör. Oyuncular) | 1) `Models/Film.cs`'e property ekle 2) `SinemaVeri.cs`'te değerini ver 3) `Views/Filmler/Detay.cshtml`'de `@Model.Oyuncular` ile göster |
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
- **Yeni veri alanı** = Model → Data → View sırası.
- **Görünüm değişikliği** = View (`.cshtml`) veya `site.css`.
- **View'larda `style="..."` ve `onclick="..."` yok.** Stil `site.css`'te sınıf olarak, davranış `site.js`'te yazılır. Filme özel afiş renkleri bile `site.css`'teki `.afis-dram-1` gibi sınıflardan gelir (`Film.AfisSinifi`).
- **Hesaplama / iş kuralı değişikliği** = Controller.
