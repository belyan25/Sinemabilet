# SinemaBilet – Sunumda Hocanın Sorabileceği Sorular

> Bu sorular SQLite sürümü için hazırlanmıştır. Güncel PostgreSQL sunumunda [README.md](README.md) dosyasındaki ister ve demo bölümünü kullanın.

Her sorunun altında **kısa cevap** (sesli söylenecek hali) ve **kodda nerede gösterilir** var.
Dosya yolları proje klasörüne göredir; `:52` gibi sayılar satır numarasıdır (kod değişirse kayabilir).

En çok sorulması beklenenler ⭐ ile işaretli. Önce onlara çalış.

---

## 0. Sunumdan önce kontrol listesi

- [ ] `Calistir.bat` ile site açık, **http://localhost:5080/Yonetim** çalışıyor.
- [ ] DB Browser for SQLite'ta `SinemaBilet\App_Data\sinema.db` açık, *Browse Data* → **Filmler** seçili.
- [ ] Siyah konsol penceresi görünür bir yerde (SQL komutları orada akar).
- [ ] Eklenecek film için örnek bilgiler hazır (ad, tür, yıl, süre, puan, yönetmen, özet).
- [ ] Veritabanı temiz başlasın istiyorsan: siteyi kapat, `App_Data\sinema.db`, `sinema.db-wal`, `sinema.db-shm` dosyalarını sil, yeniden başlat (50 film geri gelir).
- [ ] DB Browser'da **hiçbir veriyi elle değiştirme** (dosyayı kilitler, bkz. bölüm 9).

---

## 1. Ödevin ana konusu: Ekle / Güncelle / Sil

### ⭐ "Ekleme işlemini kodda göster."
**Cevap:** Form `Ekle` action'ına POST edilir. Model doğrulanır, geçerliyse `_db.Filmler.Add(film)` ile filme eklenecek diye işaret konur, `_db.SaveChanges()` çağrılınca EF Core `INSERT INTO "Filmler" ...` komutunu çalıştırır. Id'yi veritabanı verir ve kayıttan sonra `film.Id` dolu gelir.
**Kod:** `SinemaBilet/Controllers/YonetimController.cs:50-65` (özellikle `:60` Add, `:61` SaveChanges)

### ⭐ "Güncellemeyi göster. Neden sadece değişen sütunlar güncelleniyor?"
**Cevap:** Önce kayıt `Find(id)` ile veritabanından okunur. Formdan gelen değerler `CurrentValues.SetValues(form)` ile bu kaydın üzerine yazılır. EF Core her sütunun eski değerini hatırladığı için (*change tracking*) yalnızca değeri değişen sütunları `UPDATE ... SET` içine koyar. Hangi sütunların değiştiğini `IsModified` ile okuyup ekranda gösteriyoruz.
**Kod:** `YonetimController.cs:78-114` (`:82` Find, `:98` SetValues, `:100` IsModified, `:110` SaveChanges)
**Konsolda görünen:** `UPDATE "Filmler" SET "Ozet" = @p0, "Puan" = @p1 WHERE "Id" = @p2`

### ⭐ "Silmeyi göster. Neden önce bir onay sayfası var?"
**Cevap:** `GET /Yonetim/Sil/5` sadece onay sayfasını gösterir, hiçbir şey silmez. Silme yalnızca formdaki "Evet, sil" düğmesiyle gelen **POST** isteğinde olur: `Find` → `Remove` → `SaveChanges` → `DELETE FROM "Filmler" WHERE "Id" = 5`. Böylece bir link ya da adres çubuğu yanlışlıkla kayıt silemez.
**Kod:** GET `YonetimController.cs:119-127`, POST `:129-144` (`:136` Remove, `:137` SaveChanges)

### "İki metodun adı da Sil olamaz, nasıl oluyor?"
**Cevap:** C#'ta aynı parametrelerle iki metot olamaz (ikisi de `int id` alıyor). POST metodunun adı `SilOnaylandi`, ama `[ActionName("Sil")]` ile adresi yine `/Yonetim/Sil/5`. `[HttpGet]` / `[HttpPost]` hangisinin çalışacağını belirler.
**Kod:** `YonetimController.cs:129`

### ⭐ "SaveChanges çağırmasan ne olur?"
**Cevap:** Hiçbir şey veritabanına gitmez. `Add`, `Remove` veya alan değiştirmek sadece bellekte "değişti" diye işaretler; SQL'i `SaveChanges` çalıştırır.

### "Kayıttan sonra neden başka sayfaya yönlendiriyorsun (Redirect)?"
**Cevap:** *Post-Redirect-Get* kalıbı. Kayıttan sonra View döndürseydik, kullanıcı F5'e basınca tarayıcı formu tekrar gönderir ve aynı film iki kez eklenirdi. Redirect sonrası F5 sadece listeyi yeniler.
**Kod:** `YonetimController.cs:64`, `:113`, `:143`

### "Eklenen satır listede nasıl renkli çıkıyor, mesaj nereden geliyor?"
**Cevap:** Redirect'ten sonra veri `TempData` ile bir sonraki sayfaya taşınıyor: mesaj ve vurgulanacak Id. Adresin sonuna `#film-51` eklendiği için sayfa o satıra kayar.
**Kod:** `YonetimController.cs:173-177` (Bildir), `Views/Yonetim/Index.cshtml:5-6` ve `:57`

### "Silinen filmin Id'si tekrar kullanılıyor mu?"
**Cevap:** Hayır. Tablo `AUTOINCREMENT` ile oluşturuldu; SQLite verdiği en büyük numarayı `sqlite_sequence` tablosunda tutar. 51 silinirse sonraki film 52 olur. (DB Browser'da `sqlite_sequence` tablosunda görülebilir.)
**Kod:** `SinemaBilet/Migrations/20261207202943_IlkKurulum.cs:43`

### "Konsolda `RETURNING 1` ne demek?"
**Cevap:** EF Core, UPDATE/DELETE'in gerçekten bir satırı etkileyip etkilemediğini kontrol etmek için kullanıyor. Satır başka biri tarafından silinmişse 0 döner ve EF hata verir.

### "Var olmayan bir filmi düzenlemeye/silmeye çalışırsam?"
**Cevap:** `Find` null döner. Hata sayfası yerine listeye dönülür ve kırmızı "bulunamadı" mesajı gösterilir. (Dene: `/Yonetim/Duzenle/999`.)
**Kod:** `YonetimController.cs:179-184`

### "Değişiklik yapmadan Kaydet'e basarsam?"
**Cevap:** Değişen sütun yoksa `SaveChanges` hiç çağrılmaz, "değişiklik yapılmadı" mesajı çıkar.
**Kod:** `YonetimController.cs:104-111`

---

## 2. Veritabanı ve Entity Framework Core

### ⭐ "Veritabanınız nerede, hangisi?"
**Cevap:** SQLite. Tek bir dosya: `SinemaBilet/App_Data/sinema.db`. Ayrı bir sunucu kurmak gerekmiyor. Bağlantı adresi `appsettings.json`'da (`ConnectionStrings:SinemaDb`).
**Kod:** `SinemaBilet/appsettings.json`, `SinemaBilet/Program.cs:28-44`

### "Neden SQL Server değil de SQLite?"
**Cevap:** Kurulum gerektirmiyor, proje klasörüyle birlikte taşınıyor ve DB Browser ile kolayca açılıyor. EF Core kullandığımız için SQL Server'a geçmek `UseSqlite` yerine `UseSqlServer` yazıp paketi değiştirmek kadar kolay; controller kodu değişmez.

### ⭐ "Entity Framework nedir, ne işe yarar?"
**Cevap:** ORM, yani nesne ile tablo arasında köprü. C# sınıfı (`Film`) bir tabloya, nesneler satırlara karşılık gelir. Biz LINQ ve `Add`/`Remove`/`SaveChanges` yazarız, SQL'i EF Core üretir.

### ⭐ "Tablolar nasıl oluştu? Code-First mı, Database-First mı?"
**Cevap:** **Code-First.** Önce `Film` ve `Bilet` sınıflarını yazdık. `dotnet ef migrations add IlkKurulum` komutu bu sınıflardan `Migrations` klasöründeki kodu üretti (`CreateTable(...)`). Uygulama her açılışta `Database.Migrate()` çağırır: dosya yoksa oluşturur, uygulanmamış migration varsa uygular.
**Kod:** `SinemaBilet/Migrations/20261207202943_IlkKurulum.cs` → `Up()` metodu (`:12`), `SinemaBilet/Data/VeritabaniBaslatici.cs:19`

### "Migration nedir? Filme yeni bir alan eklersen ne yaparsın?"
**Cevap:** Migration, veritabanı şemasındaki bir değişikliğin kodu. Yeni alan için: 1) `Film.cs`'e property ekle, 2) `dotnet ef migrations add AlanAdi`, 3) uygulamayı başlat (Migrate yeni sütunu ekler). Mevcut veriler silinmez.

### "`__EFMigrationsHistory` tablosu ne?"
**Cevap:** EF Core'un kendi tablosu. Hangi migration'ların uygulandığını tutar, aynı migration iki kez çalışmasın diye.

### ⭐ "DbContext nedir? Controller'a nasıl geliyor?"
**Cevap:** `SinemaDbContext` veritabanı bağlantısını temsil eder. İçindeki her `DbSet` bir tablodur (`Filmler`, `Biletler`). `Program.cs`'te `AddDbContext` ile kaydedilir. Controller kurucu metotta (constructor) parametre olarak ister, ASP.NET Core da her istek için bir tane oluşturup verir. Buna **Dependency Injection** denir.
**Kod:** `SinemaBilet/Data/SinemaDbContext.cs:15-30`, `Program.cs:36`, `YonetimController.cs:26-30`

### "Her istekte yeni DbContext mi oluşuyor?"
**Cevap:** Evet. `AddDbContext` varsayılan olarak *scoped* kaydeder: bir HTTP isteği boyunca bir tane, istek bitince atılır.

### "İlk 50 film veritabanına nasıl geldi?"
**Cevap:** Uygulama açılışta Filmler tablosu boşsa `FilmTohumu.cs`'teki 50 filmi ekler (*seed*). Tablo doluysa bir şey yapmaz.
**Kod:** `SinemaBilet/Data/VeritabaniBaslatici.cs:21-25`, `SinemaBilet/Data/FilmTohumu.cs:56`

### "Biletler önceden JSON dosyasındaydı, şimdi?"
**Cevap:** Biletler de artık **Biletler** tablosunda. İlk açılışta eski `biletler.json`'daki biletler bir kez tabloya aktarıldı; dosya `biletler.json.aktarildi` adıyla yedek kaldı. Bilet Al formu her satışta `INSERT INTO "Biletler"` yapar.
**Kod:** `VeritabaniBaslatici.cs:34-48`, `SinemaBilet/Controllers/BiletController.cs:90-91`

### "Seanslar neden veritabanında değil?"
**Cevap:** Seans programı her açılışta bugünden itibaren 3 gün için otomatik üretiliyor (60 seans). Veritabanına koysaydık her gün eski seansları silip yenilerini üretecek bir mekanizma gerekirdi. Ödevin CRUD kısmı filmler üzerinde. Seansın film bilgisi ise her seferinde veritabanından okunuyor; film güncellenince seanslarda yeni adı görünüyor.
**Kod:** `SinemaBilet/Data/SinemaVeri.cs:26` (üretim), `:98` (filmi veritabanından bağlama)

### "`AsNoTracking()` ne?"
**Cevap:** Sadece okuyup ekranda göstereceğimiz sorgularda EF Core'un değişiklik takibini kapatır, daha hızlıdır. Düzenleyeceğimiz kayıtta (`Find`) kullanmıyoruz, çünkü orada takip lazım.
**Kod:** `YonetimController.cs:35` (liste), `:82` (Find: takipli)

### "`Find` ile `FirstOrDefault` farkı?"
**Cevap:** `Find` birincil anahtarla (Id) arar ve önce bellekte zaten takip edilen kayıtlara bakar. `FirstOrDefault` herhangi bir koşulla arar ve her zaman sorgu atar.

### "Filmler sayfasında filtre veritabanında mı, bellekte mi?"
**Cevap:** Tür filtresi veritabanında çalışır (`WHERE "Tur" = ...`). Arama ve sıralama bellekte, çünkü Türkçe harflerin (ı/İ, ş, ç) doğru karşılaştırılması için kültüre duyarlı karşılaştırma gerekiyor ve SQLite bunu bilmiyor. 50 film için performans farkı yok.
**Kod:** `SinemaBilet/Controllers/FilmlerController.cs:19-39`

### "DB Browser'da fiyat neden TEXT, Vizyonda neden 0/1?"
**Cevap:** SQLite'ta ayrı `decimal` ve `bool` türü yok. EF Core para değerlerini kuruş kaybı olmasın diye TEXT olarak, `bool`'u INTEGER (1 = true, 0 = false) olarak saklar. Tarihler de TEXT olarak tutulur.

### "`sinema.db` yanındaki `-wal` ve `-shm` dosyaları ne?"
**Cevap:** EF Core SQLite'ı *WAL (write-ahead log)* modunda açar: yazılanlar önce `-wal` dosyasına gider, sonra ana dosyaya aktarılır. Aynı anda okuma ve yazmayı kolaylaştırır. DB Browser üçünü birlikte okur; silerken üçünü birden sil.

### "Bilet kodu iki kez aynı çıkabilir mi?"
**Cevap:** `Kod` sütununda benzersiz indeks (*unique index*) var; veritabanı aynı kodu kabul etmez. Kod üretilirken tabloda varsa yenisi üretiliyor.
**Kod:** `SinemaDbContext.cs:25`, `BiletController.cs:72-73`

---

## 3. MVC temelleri

### ⭐ "MVC nedir, projede nerede?"
**Cevap:** Model = veri (`Models/Film.cs`), View = HTML sayfa (`Views/...cshtml`), Controller = isteği karşılayan ve hangi sayfanın açılacağına karar veren sınıf (`Controllers/...`). Örnek: `/Yonetim/Duzenle/5` → `YonetimController.Duzenle(5)` → `Views/Yonetim/Duzenle.cshtml`.

### ⭐ "Adres hangi metodu nasıl buluyor (routing)?"
**Cevap:** `Program.cs`'teki rota: `{controller=Home}/{action=Index}/{id?}`. Adres `/Controller/Metot/id` şeklinde; boşsa `Home/Index`.
**Kod:** `SinemaBilet/Program.cs:63-65`

### "View'ı nasıl buluyor?"
**Cevap:** Kural: `Views/{Controller adı}/{Action adı}.cshtml`. `return View(film)` yazınca `Views/Yonetim/Ekle.cshtml` açılır ve `film` nesnesi sayfanın en üstündeki `@model Film` ile alınır.

### "`_Layout`, `_ViewStart`, `_ViewImports` ne işe yarıyor?"
**Cevap:** `_Layout`: ortak iskelet (menü, footer); sayfanın kendi içeriği `@RenderBody()`'nin yerine gelir, sayfaya özel scriptler `@RenderSectionAsync("Scripts")`'e. `_ViewStart`: her sayfa `_Layout`'u kullansın. `_ViewImports`: ortak `using` satırları ve tag helper'lar.
**Kod:** `SinemaBilet/Views/Shared/_Layout.cshtml:52`, `:91`

### "`IActionResult` ne döndürüyor?"
**Cevap:** Cevabın türünü: `View()` sayfa, `RedirectToAction()` yönlendirme, `NotFound()` 404.

---

## 4. Sayfalar arası veri taşıma

### ⭐ "ViewBag, ViewData, TempData farkı?"
**Cevap:**
- `ViewBag` / `ViewData`: Controller'dan **aynı isteğin** View'ına ek veri (ör. seçili tür, benzer filmler). `ViewBag` aslında `ViewData`'nın dinamik hali.
- `TempData`: **bir sonraki isteğe** bir kerelik veri. Redirect'ten sonra veri taşımak için: Bilet Al → Onay, Ekle → liste mesajı. Okununca silinir.
- `return View(model)`: sayfanın ana verisi.

**Kod:** ViewBag `FilmlerController.cs:41-45`, TempData `BiletController.cs:101-107` → `Views/Bilet/Onay.cshtml:25-32`

### "Biletlerim e-postayı nasıl hatırlıyor?"
**Cevap:** Bilet alınınca e-posta 30 gün geçerli bir çereze (*cookie*) yazılıyor. Biletlerim sayfası e-posta verilmemişse çerezden okuyor.
**Kod:** `BiletController.cs:94-99` (yazma), `:23` (okuma)

### "Kullanıcının girdiği veri başka sayfada görünüyor mu?" *(önceki sunum isteri)*
**Cevap:** Evet. Bilet Al formundaki ad, e-posta, adet ve tür; TempData ile Onay sayfasında, veritabanından da Biletlerim sayfasında görünüyor. Film Yönetimi'nde eklenen film de Filmler, Ana Sayfa ve Detay sayfalarında görünüyor.

---

## 5. Formlar ve doğrulama

### ⭐ "Doğrulama nerede yapılıyor? Tarayıcıda mı sunucuda mı?"
**Cevap:** İkisinde de. Kurallar modelde attribute olarak yazılı (`[Required]`, `[Range(0, 10)]`, `[StringLength]`, `[RegularExpression]`). Tag helper bu kuralları `data-val-...` HTML özelliklerine çevirir ve jQuery Validate tarayıcıda anında kontrol eder. Sunucuda `ModelState.IsValid` tekrar kontrol eder; JavaScript kapalı olsa da hatalı kayıt girmez.
**Kod:** `SinemaBilet/Models/Film.cs:11-73`, `YonetimController.cs:55`, `Views/Shared/_ValidationScriptsPartial.cshtml`

### "Modelde olmayan bir kuralı nasıl kontrol ediyorsun?"
**Cevap:** `ModelState.AddModelError` ile. Ör. tür ve yaş sınırı yalnızca listedeki değerlerden biri olabilir (biri HTML'i değiştirip "Uydurma" gönderse bile). Bilet Al'da boş koltuktan fazla bilet istenirse de aynı yöntem kullanılıyor.
**Kod:** `YonetimController.cs:149-155`, `BiletController.cs:59`

### "Model binding nedir?"
**Cevap:** Formdaki alan adları (`name="Puan"`) ile modelin property adları eşleşir; ASP.NET Core form değerlerini otomatik olarak `Film` nesnesine doldurur. Metot parametresi `Film film` yazmak yeterli.

### "Puanda virgül mü nokta mı yazılmalı?"
**Cevap:** İkisi de olur. Site Türkçe kültürde çalıştığı için normalde sadece "8,5" kabul edilirdi. Kendi model binder'ımızı yazdık: double alanlarda virgülü noktaya çevirip okuyor. Tarayıcı tarafında da jQuery Validate'in sayı kuralını virgülü kabul edecek şekilde değiştirdik.
**Kod:** `SinemaBilet/ModelBinders/OndalikSayiBinder.cs:11`, `Program.cs:17`, `SinemaBilet/wwwroot/js/dogrulama-tr.js`

### "HtmlHelper ile Tag Helper farkı?" *(önceki sunum isteri)*
**Cevap:** İkisi de modelden form elemanı üretir.
- HtmlHelper C# çağrısıdır: `@Html.TextBoxFor(m => m.AdSoyad)` (Bilet Al formu).
- Tag Helper HTML'e özellik ekler: `<input asp-for="Ad" />` (Film Yönetimi formu).

İkisi de `[Display]` adını, doğrulama kurallarını ve POST formlarda AntiForgery token'ını otomatik ekler.
**Kod:** `SinemaBilet/Views/Bilet/Al.cshtml:20-59`, `SinemaBilet/Views/Yonetim/_FilmFormu.cshtml`

### "Ekle ve Düzenle aynı formu mu kullanıyor?"
**Cevap:** Evet. Ortak alanlar `_FilmFormu.cshtml` partial'ında; Ekle ve Düzenle sayfaları sadece `<form>` etiketini ve başlığı farklı yazıp bu partial'ı çağırıyor. Bir alan eklemek tek dosyada yapılıyor.
**Kod:** `Views/Yonetim/Ekle.cshtml:17-18`, `Views/Yonetim/Duzenle.cshtml:16-17`

### "Tür listesi nereden geliyor?"
**Cevap:** `FilmTohumu.Turler` listesinden `SelectList` ile `<select>`'e dolduruluyor (`asp-items`). Her türün afiş rengi de buna bağlı.
**Kod:** `Views/Yonetim/_FilmFormu.cshtml:23`, `SinemaBilet/Data/FilmTohumu.cs:33`

---

## 6. PartialView, ViewComponent, Layout *(önceki sunumların isterleri)*

### ⭐ "PartialView ile ViewComponent farkı?"
**Cevap:**
- **PartialView** sadece HTML parçası. Veriyi çağıran sayfa verir, kendi mantığı yok. Ör. `_FilmKarti` (film kartı), `_SeansKarti`, `_AfisResmi`, `_FilmFormu`.
- **ViewComponent** kendi C# sınıfı olan ve **verisini kendisi çeken** parça. Controller'ın bir şey hazırlamasına gerek yok; tek satırla her sayfaya eklenir. Ör. `YaklasanSeanslar`, `TurMenusu`.

**Kod:** Partial: `Views/Home/Index.cshtml:70` (`<partial name="_FilmKarti" />`), ViewComponent: `Views/Home/Index.cshtml:77` ve `:82`, sınıflar `SinemaBilet/ViewComponents/YaklasanSeanslarViewComponent.cs:16`, `SinemaBilet/ViewComponents/TurMenusuViewComponent.cs:17`

### "ViewComponent veritabanına nasıl ulaşıyor?"
**Cevap:** Controller gibi kurucu metotta `SinemaDbContext` istiyor (Dependency Injection). `TurMenusu` türleri `GROUP BY` sorgusuyla sayıyor.
**Kod:** `TurMenusuViewComponent.cs:15-32`

### "ViewComponent'e parametre verilebilir mi?"
**Cevap:** Evet: `@await Component.InvokeAsync("YaklasanSeanslar", new { adet = 4, tur = "Dram" })`. Onay sayfası az önce alınan filmle aynı türden seansları gösteriyor.
**Kod:** `Views/Bilet/Onay.cshtml:46`

### "Görünümü nerede?"
**Cevap:** `Views/Shared/Components/{Ad}/Default.cshtml`. ViewComponent içinden partial da çağrılabiliyor: `YaklasanSeanslar` her seansı `_SeansKarti` ile çiziyor.

---

## 7. Güvenlik

### ⭐ "AntiForgery token (ValidateAntiForgeryToken) ne işe yarıyor?"
**Cevap:** CSRF saldırısına karşı. Form gizli bir token taşır; başka bir siteden gelen sahte istekte bu token olmadığı için sunucu reddeder (400). Bütün POST action'larda var.
**Kod:** `YonetimController.cs:51`, `:79`, `:130`, `BiletController.cs:51`

### ⭐ "`[Bind(...)]` neden var? (overposting)"
**Cevap:** Formdan yalnızca izin verilen alanlar alınır. Biri HTML'e `Id` veya `AfisSinifi` alanı ekleyip göndermeye çalışsa bile dikkate alınmaz. Düzenlenecek kaydın Id'si adresten gelir ve kayıt veritabanından okunur.
**Kod:** `YonetimController.cs:20-21` (`FormAlanlari`), `:52`, `:80`

### "SQL Injection olabilir mi?"
**Cevap:** Hayır. EF Core değerleri SQL metnine yapıştırmaz, parametre olarak gönderir (`@p0`, `@p1`). Konsoldaki SQL'de bu görülüyor.

### "Kullanıcı özete `<script>` yazarsa?"
**Cevap:** Razor `@Model.Ozet` yazdırırken HTML'i kodlar (`<` → `&lt;`); script çalışmaz.

### "Yönetim sayfasına herkes girebiliyor mu?"
**Cevap (dürüst):** Evet, şu an giriş (login) yok; ödevin konusu CRUD ve veritabanıydı. Gerçek projede ASP.NET Core Identity ile giriş ekler ve `YonetimController`'ın üstüne `[Authorize(Roles = "Admin")]` koyardık.

---

## 8. Zayıf noktalar – sorulursa dürüst cevaplar

| Soru | Cevap |
|---|---|
| Yeni eklediğim filmin seansı neden yok? | Seans programı uygulama açılışında üretiliyor. Yeni film, uygulama yeniden başlatılınca programa giriyor. Silinen filmin seansları ise hemen kalkıyor. |
| Uygulamayı kapatıp açınca boş koltuklar sıfırlanıyor mu? | Evet, seanslar bellekte. Satılan biletler ise veritabanında kalıcı. |
| Film silinince o filme satılmış biletler ne oluyor? | Biletler tablosunda kalıyor. Film adı, salon ve saat bilet kaydına o anki haliyle yazıldığı için bilet bilgisi bozulmuyor. |
| İki kişi aynı anda aynı filmi düzenlerse? | Sonra kaydeden kazanır (*last write wins*). Gerçek projede `[ConcurrencyCheck]`/`RowVersion` ile çakışma yakalanabilir. |
| Neden Repository / Service katmanı yok? | Proje küçük. Controller doğrudan DbContext kullanıyor; büyüyünce araya servis katmanı konabilir. |
| `/Filmler/iletisim` adresi açılınca hata veriyor | `FilmlerController`'da view'ı olmayan bir `iletisim()` metodu kalmış (`FilmlerController.cs:62`). Menüde linki yok; sunumdan önce silinebilir. |

---

## 9. Canlı gösterimde ters gidebilecekler

| Ne oldu | Ne yapmalı |
|---|---|
| DB Browser'da yeni satır görünmüyor | *Browse Data* sekmesinde yenile düğmesine bas (ya da F5). Doğru tablo (Filmler) seçili mi bak. |
| Site kaydederken "database is locked" hatası | DB Browser'da elle değişiklik yapılmış ve kaydedilmemiş. DB Browser'da *Close Database* (değişiklikleri kaydetme) deyip yeniden aç. |
| DB Browser'da tablo boş ya da eski görünüyor | Yanlış dosya açılmış olabilir. Doğru yol Yönetim sayfasının üstünde yazıyor. |
| `Calistir.bat` "adres kullanımda" hatası veriyor | Site zaten açık (başka bir pencerede). O pencereyi kapatıp tekrar başlat. |
| Form kaydetmiyor, kırmızı yazılar çıkıyor | Doğrulama çalışıyor demek; bu da gösterilebilecek bir özellik. Mesajdaki alanı düzelt. |
| Gösterim için veritabanını baştaki haline döndürmek | Siteyi kapat, `App_Data\sinema.db*` dosyalarını sil, yeniden başlat. |
