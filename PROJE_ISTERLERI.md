# SinemaBilet | PostgreSQL proje isterleri ve sunum rehberi

Bu dosyada her puan maddesinin kodunu, çalışma mantığını ve sunumda nasıl gösterileceğini bulabilirsin. Dosya yolları depo kökünden başlar. Uygulama tabloları PostgreSQL’in `sinema` şemasındadır.

## Hızlı erişim

| İster (her biri 10 puan) | Nerede gösterilir? | Ne gösterilir? |
| --- | --- | --- |
| 1. En az 6 varlık | [Şema, satır 16–79](SinemaBilet/Database/001_postgresql.sql#L16) · Slayt 5 | Altı tablonun birincil anahtarları |
| 2. Normalizasyon ve ilişkiler | [Seanslar](SinemaBilet/Database/001_postgresql.sql#L45) ve [Biletler](SinemaBilet/Database/001_postgresql.sql#L66) · Slayt 5 | Beş adet bire çok ilişki, kayıt tekrarını azaltan tasarım |
| 3. Veri bütünlüğü | [Satış prosedürü, satır 134–172](SinemaBilet/Database/001_postgresql.sql#L134) · Slayt 8 | Son koltuğu iki kez satmayı önleyen koşullu güncelleme |
| 4. En az 3 türde 5 kısıt | [Tablo tanımları](SinemaBilet/Database/001_postgresql.sql#L16) · Slayt 6 | PK, FK, UNIQUE, CHECK ve NOT NULL |
| 5. Sorgu performansı | [İndeksler, satır 81–86](SinemaBilet/Database/001_postgresql.sql#L81) ve [ölçüm betiği](SinemaBilet/Database/performans_karsilastirma.sql) · Slayt 7 | İki sorgunun indeks öncesi ve sonrası çalışma planları ve süreleri |
| 6. En az 2 prosedür | [Satış](SinemaBilet/Database/001_postgresql.sql#L134), [arşivleme](SinemaBilet/Database/001_postgresql.sql#L174), [seans hazırlama](SinemaBilet/Database/001_postgresql.sql#L180) | Uygulamanın çağırdığı 3 prosedür |
| 7. En az 5 görünüm | [Görünümler, satır 98–125](SinemaBilet/Database/001_postgresql.sql#L98) | Seans ve bilet ekranları ile yönetimdeki 3 rapor |
| 8. En az 2 kullanıcı tanımlı fonksiyon | [Fiyat ve maskeleme](SinemaBilet/Database/001_postgresql.sql#L90), [bilet sorgusu](SinemaBilet/Database/001_postgresql.sql#L127) | İndirim, e-posta gizleme ve bilet kodu kontrolü |
| 9. Yetkilendirme ve maskeleme | [Rol izinleri](SinemaBilet/Database/001_postgresql.sql#L208), [yönetim girişi](SinemaBilet/Controllers/YonetimController.cs#L24) | Yetkisiz giriş, ham veriye erişim ve maskeli rapor |
| 10. Ön yüz | [Menü](SinemaBilet/Views/Shared/_Layout.cshtml#L28), [mobil düzen](SinemaBilet/wwwroot/css/site.css#L715) | Film arama, seans seçimi, satış ve rapor ekranları |

**Demo hazırlığı.** Yerel kurulumda [Calistir.bat](Calistir.bat) dosyasını aç ve [ana sayfaya](http://localhost:5080) git. SQL örneklerini pgAdmin Query Tool veya psql ile `sinemabilet` veritabanında çalıştır. Şema incelemesi için veritabanı sahibini kullan. Rol kontrolleri bölümündeki sorgular izinleri doğrudan rol adları üzerinden sınar. Kurulum ve taşıma ayrıntıları [README.md](README.md) dosyasında.

## 1. Altı varlık

Her tablo ayrı bir kavramı temsil eder. ER diyagramında anahtarlar ve seçili alanlar görünür. PostgreSQL’deki tablo ve sütun adları aşağıdaki yazımla eşleşir.

```mermaid
erDiagram
    Filmler ||--o{ Seanslar : FilmId
    Salonlar ||--o{ Seanslar : SalonId
    Seanslar ||--o{ Biletler : SeansId
    Musteriler ||--o{ Biletler : MusteriId
    BiletTurleri ||--o{ Biletler : BiletTuru
    Filmler {
        int Id PK
        varchar Ad
        int SureDakika
    }
    Salonlar {
        int Id PK
        text Ad UK
        int Kapasite
    }
    Seanslar {
        int Id PK
        int FilmId FK
        int SalonId FK
        timestamp Baslangic
        int BosKoltuk
    }
    Musteriler {
        int Id PK
        text Eposta UK
    }
    BiletTurleri {
        text Ad PK
        numeric IndirimOrani
    }
    Biletler {
        int Id PK
        text Kod UK
        int SeansId FK
        int MusteriId FK
        text BiletTuru FK
        int Adet
        numeric BirimFiyat
        numeric Toplam
    }
```

**PK** satırı benzersiz tanımlayan birincil anahtardır. **FK** başka bir tablodaki anahtara başvuran yabancı anahtardır. **UK** benzersiz değeri gösterir. Beş ilişki de 1:N türündedir. Örneğin bir filmin sıfır veya daha fazla seansı olabilir. Her seans tam bir filme bağlıdır.

## 2. İlişkiler ve normalizasyon

| Üst tablodaki PK | Alt tablodaki FK | İş kuralı |
| --- | --- | --- |
| `Filmler.Id` | `Seanslar.FilmId` | Bir film farklı saatlerde gösterilebilir. |
| `Salonlar.Id` | `Seanslar.SalonId` | Bir salonda farklı seanslar düzenlenebilir. |
| `Seanslar.Id` | `Biletler.SeansId` | Bir seans için birden çok satış kaydı açılabilir. |
| `Musteriler.Id` | `Biletler.MusteriId` | Müşteri aynı e-postayla tekrar bilet alabilir. |
| `BiletTurleri.Ad` | `Biletler.BiletTuru` | Tam ve öğrenci biletleri kendi indirim oranını kullanır. |

**1NF.** Bir seans satırı tek bir film, salon ve başlangıç zamanı taşır. Bir hücrede seans listesi tutulmaz. Bir satışta aynı türden kaç koltuk alındığını `Adet` gösterir.

**2NF.** Altı tablonun da birincil anahtarı tek sütunludur. Örneğin bilet türünün indirim oranı, türün adıyla birlikte `BiletTurleri` tablosunda tutulur.

**3NF için tasarım kararı.** E-postayı `Musteriler` tablosunda bir kez, indirim oranını `BiletTurleri` tablosunda bir kez tutuyoruz. Yeni bir bilet bu kayıtlara anahtarlarla bağlanır. Satış anındaki film ve salon adları ile birim fiyatı bilette ayrıca saklıyoruz. Böylece film adı sonradan değişse bile önceki biletin görünümü korunur. Bu bilinçli veri tekrarı ve üretilen `Toplam` sütunu nedeniyle bütün fiziksel şemanın eksiksiz 3NF olduğunu iddia etmiyoruz.

**Sunumda göster.** Aşağıdaki sorgu PostgreSQL kataloğundan gerçek FK tanımlarını getirir. Birinci satırdan başlayarak alt tablodaki sütunu ve başvurduğu tabloyu göster.

```sql
SELECT conrelid::regclass AS alt_tablo, pg_get_constraintdef(oid) AS baglanti
FROM pg_constraint
WHERE connamespace = 'sinema'::regnamespace AND contype = 'f'
ORDER BY 1, 2;
```

## 3. Anahtarlar ve veri bütünlüğü

[BiletController.cs:88](SinemaBilet/Controllers/BiletController.cs#L88) satış formunu parametreli bir `CALL` ile [bilet_sat](SinemaBilet/Database/001_postgresql.sql#L134) prosedürüne gönderir.

1. Prosedür film kaydını `FOR SHARE` ile kilitler. Arşivdeki filmi ve eski seansı satışa kapatır.
2. Seans başlamamışsa ve `BosKoltuk >= adet` koşulu sağlanıyorsa tek bir `UPDATE` ile koltuğu düşürür. Son koltuk için gelen ikinci istek güncel kapasiteyi görür.
3. Aynı e-postayla ikinci müşteri kaydı oluşmasını `ON CONFLICT` önler. PostgreSQL birim fiyatı hesaplar ve satışı kaydeder. Bir adım hata verirse işlem geri alınır.

**Canlı örnek.** Bir seansın kimliğini ve boş koltuk sayısını aşağıdaki sorguyla gör. Arayüzden aynı seansa iki bilet alıp sorguyu tekrar çalıştır. Boş koltuk sayısı iki azalır. Satış sırasında PostgreSQL `Toplam` değerini `Adet × BirimFiyat` olarak üretir.

```sql
SELECT "Id", "Baslangic", "BosKoltuk"
FROM sinema.seans_programi
WHERE "Baslangic" > timezone('Europe/Istanbul', now()) AND "BosKoltuk" >= 2
ORDER BY "Baslangic", "Id" LIMIT 10;
```

## 4. Kısıtlar

| Tür | Sayı | Projeden örnek |
| --- | ---: | --- |
| PRIMARY KEY | 6 | Her biletin kendi `Id` değeri vardır. Bilet türü için anahtar `Ad` alanıdır. |
| FOREIGN KEY | 5 | Var olmayan seansa satış bağlanamaz. |
| UNIQUE | 3 | Salon adı, müşteri e-postası ve bilet kodu kendi tablolarında benzersizdir. |
| CHECK | 14 | Puan 0–10, bilet adedi 1–10, boş koltuk 0–kapasite aralığında olmalıdır. |
| NOT NULL | 43 sütun | Seans başlangıcı, film ve salon kimlikleri zorunludur. |

[81. satırdaki kısmi benzersiz indeks](SinemaBilet/Database/001_postgresql.sql#L81), aynı salon ve saatte iki aktif seans açılmasını önler. Arşiv seansları bu kuralın dışındadır. Bu indeksi yukarıdaki üç `UNIQUE` kısıtına eklemedim.

```sql
SELECT contype, count(*) AS sayi
FROM pg_constraint WHERE connamespace = 'sinema'::regnamespace
GROUP BY contype ORDER BY contype;

SELECT count(*) AS zorunlu_sutun
FROM information_schema.columns
WHERE table_schema = 'sinema' AND is_nullable = 'NO'
  AND table_name IN ('Filmler','Salonlar','Seanslar','Musteriler','BiletTurleri','Biletler');
```

İlk sonuçta `p` birincil anahtarı, `f` yabancı anahtarı, `u` benzersizliği ve `c` kontrol kısıtını gösterir. İkinci sorgu yalnızca altı tablodaki zorunlu sütunları sayar.

## 5. İndeksli ve indekssiz sorgu karşılaştırması

**Deney.** PostgreSQL 17.12 üzerinde ayrı bir test veritabanında projenin şemasını kurdum. [Ölçüm betiği](SinemaBilet/Database/performans_karsilastirma.sql) geçici tablolara 100.000 seans ve 250.000 sentetik satış ekledi. Gerçek müşteri ve bilet verileri kullanılmadı. Her sorgunun aynı kayıt kimliklerini döndürdüğünü kontrol ettim.

| Sorgu ve koşul | PostgreSQL’in seçtiği erişim yolu | Medyan süre | Medyan blok erişimi | Sonuç |
| --- | --- | ---: | ---: | ---: |
| Seans, filtre indeksi yok | Seq Scan | 6,708 ms | 935 | 18 |
| Seans, yalnızca başlangıç | Index Scan | 0,512 ms | 96 | 18 |
| Seans, film ve başlangıç | Bitmap Index Scan | 0,023 ms | 21 | 18 |
| Bilet, filtre indeksi yok | Seq Scan | 18,460 ms | 3.515 | 10 |
| Bilet, müşteri ve satış zamanı | Bitmap Index Scan | 0,013 ms | 13 | 10 |

**Neden fark çıktı?** Seans sorgusunda tarih indeksi 90 günlük aralığı buldu. Bileşik indeks aynı aralıkta sadece 7 numaralı filmin kayıtlarına erişmeyi sağladı. Bilet sorgusu ise 25.000 müşteri arasından 42 numaralı müşterinin 10 kaydını seçti. İki bileşik indeksli planda da PostgreSQL önce eşleşen kayıtların yerini buldu, ardından tablo satırlarını okuyup sıraladı.

**Hesap.** Süre azalması = (indekssiz medyan − indeksli medyan) / indekssiz medyan × 100. Seans sorgusunda azalma **%99,66**, bilet sorgusunda **%99,93** oldu. Bunlar sentetik veri üzerindeki sorgu yürütme süreleridir. Ağ, ekran yükleme, planlama ve indeks oluşturma süreleri ölçüme girmez. Küçük tablolarda PostgreSQL sıralı taramayı seçebilir.

**Nasıl tekrarlanır?** Şeması kurulu PostgreSQL test veritabanında [performans_karsilastirma.sql](SinemaBilet/Database/performans_karsilastirma.sql) dosyasının tamamını pgAdmin Query Tool’da tek seferde çalıştır. Alternatif olarak depo kökünde şu komutu kullan. Kullanıcının geçici tablo oluşturma ve şema tanımlarını okuma izni gerekir.

```powershell
psql -X -h 127.0.0.1 -p 55432 -U postgres -d sinemabilet -v ON_ERROR_STOP=1 -f SinemaBilet/Database/performans_karsilastirma.sql
```

Betik `BEGIN` ile başlar, `ROLLBACK` ile biter. Geçici tabloların verileri ve indeksleri oturuma özeldir. `sinema` şemasındaki kalıcı tablolar ve indeksler yerinde kalır. Başka bir kurulumda portu ve kullanıcıyı kendi ayarlarına göre değiştir.

- **Satır 8–42:** Geçici tabloları, sentetik kayıtları ve proje indekslerinin tanımlarını hazırlar.
- **Satır 58–80:** `ANALYZE` ile istatistik toplar. Aşama 0’da ilgili filtre indeksleri yoktur. Aşama 1’de yalnızca seans başlangıç indeksini ekler. Aşama 2’de iki bileşik indeksi de ekler. PK ve benzersizlik indeksleri tüm aşamalarda korunur.
- **Satır 81–104:** Sonuç kimliklerini karşılaştırır. Her koşulda 3 ısınma çalıştırmasının ardından 11 kez `EXPLAIN (ANALYZE, BUFFERS, FORMAT JSON)` yürütür. Paralel sorgu ve JIT bu oturumda kapalıdır. Planlayıcının indeks seçimini zorlamaz.
- **Satır 106–113:** Sunucu sürümünü, planı, medyanı ve 11 ham süreyi gösterir. Blok sayısı, planın en üst düğümündeki yerel tampon isabetleri ve okumalarının toplamıdır. Bir blok 8.192 bayttır. Bu değer fiziksel disk okuma sayısı değildir.

| Sorgu | En düşük–en yüksek süre | Kullanılan indeks |
| --- | --- | --- |
| Seans, indekssiz | 6,541–6,936 ms | Yok |
| Seans, yalnızca tarih | 0,503–1,298 ms | `ix_seans_baslangic` |
| Seans, bileşik indeks | 0,016–0,106 ms | `ix_seans_film_baslangic` |
| Bilet, indekssiz | 17,569–20,342 ms | Yok |
| Bilet, bileşik indeks | 0,011–0,035 ms | `ix_bilet_musteri_zaman` |

**Uygulamadaki karşılığı.** [FilmlerController.cs:55](SinemaBilet/Controllers/FilmlerController.cs#L55) film detayında seansları filme ve güne göre getirir. [SinemaVeri.cs:21–28](SinemaBilet/Data/SinemaVeri.cs#L21) salt okunur listeyi tarihe göre sıralar. Deney, bu erişim biçimini 90 günlük bir aralıkta sınar. Müşteri geçmişi sorgusu bir rapor örneğidir. **Biletlerim** ekranı e-posta ve bilet koduyla arama yapar. Bu ekranın sorgusu [BiletController.cs:120–121](SinemaBilet/Controllers/BiletController.cs#L120) içindedir.

Diğer indeksler satışları seansa göre bulmak ve arşiv dışındaki filmleri tür ve puana göre listelemek içindir. [FilmlerController.cs:16–41](SinemaBilet/Controllers/FilmlerController.cs#L16) tür filtresini PostgreSQL’de, Türkçe metin aramasını ve liste sıralamasını uygulama belleğinde yapar.

## 6. Saklı prosedürler

| Prosedür ve SQL satırı | Uygulama çağrısı | Ne yapar? |
| --- | --- | --- |
| [bilet_sat, 134](SinemaBilet/Database/001_postgresql.sql#L134) | [BiletController.cs:88](SinemaBilet/Controllers/BiletController.cs#L88) | Saat ve koltuk kontrolü yapar, ücreti hesaplar, müşteri ile satış kaydını tek işlemde yazar. |
| [film_arsivle, 174](SinemaBilet/Database/001_postgresql.sql#L174) | [YonetimController.cs:193](SinemaBilet/Controllers/YonetimController.cs#L193) | Filmin arşiv bayrağını açar. Eski biletlerin film ve seans bağlantıları korunur. |
| [program_hazirla, 180](SinemaBilet/Database/001_postgresql.sql#L180) | [Program.cs:87](SinemaBilet/Program.cs#L87) | Üç günlük programı tamamlar. Mevcut salon ve başlangıç saatiyle çakışan satırları atlar. |

## 7. Beş görünüm

| Görünüm | Uygulama ve kullanım |
| --- | --- |
| [seans_programi, 98](SinemaBilet/Database/001_postgresql.sql#L98) | [SinemaDbContext.cs:18](SinemaBilet/Data/SinemaDbContext.cs#L18) görünümü seans modeline bağlar. Arşivdeki filmleri ve eski seansları programdan çıkarır. |
| [bilet_detayi, 103](SinemaBilet/Database/001_postgresql.sql#L103) | [bilet_getir](SinemaBilet/Database/001_postgresql.sql#L127) satış, müşteri ve seans bilgilerini bu görünümden alır. |
| [salon_dolulugu, 110](SinemaBilet/Database/001_postgresql.sql#L110) | [YonetimController.cs:90](SinemaBilet/Controllers/YonetimController.cs#L90) salon başına dolu koltukları ve kapasiteyi toplar. |
| [gunluk_satis, 118](SinemaBilet/Database/001_postgresql.sql#L118) | [YonetimController.cs:92](SinemaBilet/Controllers/YonetimController.cs#L92) satış gününe göre koltuk adedi ve hasılatı gösterir. |
| [maskeli_biletler, 122](SinemaBilet/Database/001_postgresql.sql#L122) | [YonetimController.cs:94](SinemaBilet/Controllers/YonetimController.cs#L94) satış listesindeki e-postaları maskeler. |

**Demo.** [Seanslar](http://localhost:5080/Seanslar) sayfasını aç. Bilet aldıktan sonra [Biletlerim](http://localhost:5080/Bilet/Biletlerim) ekranına geç. Yönetici oturumuyla [Raporlar](http://localhost:5080/Yonetim/Raporlar) sayfasında üç raporu göster.

## 8. Kullanıcı tanımlı fonksiyonlar

| Fonksiyon | Nasıl çalışır? |
| --- | --- |
| [bilet_birim_fiyati, 90](SinemaBilet/Database/001_postgresql.sql#L90) | Satış prosedürü seans fiyatını indirimden sonra iki ondalık basamağa yuvarlar. 200 TL’lik öğrenci biletinin birim tutarı 150 TL olur. |
| [eposta_maskele, 94](SinemaBilet/Database/001_postgresql.sql#L94) | İlk harfi ve alan adını korur. Rapor görünümü fonksiyonu her satış satırında çağırır. |
| [bilet_getir, 127](SinemaBilet/Database/001_postgresql.sql#L127) | Hem e-posta hem bilet kodu eşleştiğinde ilgili kaydı döndürür. [Biletlerim](SinemaBilet/Controllers/BiletController.cs#L32) ekranı bu fonksiyona başvurur. |

İlk iki örneği şema sahibiyle çalıştır. Üçüncü örnekte uydurma kod kullandığımız için sonuç sıfır satırdır.

```sql
SELECT sinema.bilet_birim_fiyati(200, 0.25);       -- 150.00
SELECT sinema.eposta_maskele('ayse@example.org'); -- a***@example.org
SELECT count(*) FROM sinema.bilet_getir('ayse@example.org', 'DEMO-GECERSIZ');
```

## 9. Yetkilendirme ve maskeleme

**Veritabanı.** [Şema betiğinin başı](SinemaBilet/Database/001_postgresql.sql#L1) iki grup rolü tanımlar. [Yetki bölümü](SinemaBilet/Database/001_postgresql.sql#L208) genel çalıştırma iznini kaldırıp izinleri nesne bazında dağıtır. Uygulama rolü satış prosedürünü çağırır. Raporlama rolü yalnızca üç rapor görünümünü okur. Rapor ekranında PostgreSQL e-posta adresini maskeler.

**Web uygulaması.** [Program.cs:71–72](SinemaBilet/Program.cs#L71) oturum doğrulaması ve yetki kontrolünü etkinleştirir. [YonetimController.cs:24](SinemaBilet/Controllers/YonetimController.cs#L24) yönetici rolünü zorunlu tutar. [Giriş eylemi](SinemaBilet/Controllers/YonetimController.cs#L49) geçerli parolayla oturum açar. Bilet sorgusunda kullanıcı e-posta ve kodu birlikte girer. [BiletController.cs:136](SinemaBilet/Controllers/BiletController.cs#L136) doğrulanan biletleri korumalı çerezde hatırlar.

```sql
SELECT rol,
       has_table_privilege(rol, 'sinema."Musteriler"', 'SELECT') AS ham_musteri,
       has_table_privilege(rol, 'sinema."Biletler"', 'SELECT') AS ham_bilet,
       has_table_privilege(rol, 'sinema.maskeli_biletler', 'SELECT') AS maskeli_rapor
FROM (VALUES ('sinema_uygulama'), ('sinema_raporlama')) AS roller(rol);
```

Her iki rolde de ilk iki izin `false`, maskeli rapor izni `true` olmalı. Kişisel verileri göstermeden maske kontrolü için şu sorguyu çalıştır.

```sql
SELECT count(*) AS toplam, count(*) FILTER (WHERE eposta LIKE '_***@%') AS maskeli
FROM sinema.maskeli_biletler;
```

## 10. Ön yüz tasarımı

| Ekran | Dosya ve canlı gösterim |
| --- | --- |
| Gezinti ve mobil menü | [_Layout.cshtml:28–45](SinemaBilet/Views/Shared/_Layout.cshtml#L28) ve [site.css:715 ve sonrası](SinemaBilet/wwwroot/css/site.css#L715). Pencereyi daraltıp menünün nasıl değiştiğini göster. |
| Film arama | [Filmler/Index.cshtml:16](SinemaBilet/Views/Filmler/Index.cshtml#L16). Tür seç, film veya yönetmen ara. |
| Seans seçimi | [Seanslar/Index.cshtml](SinemaBilet/Views/Seanslar/Index.cshtml). Tarihi değiştir ve açık bir seans seç. |
| Bilet alma | [Bilet/Al.cshtml:42–47](SinemaBilet/Views/Bilet/Al.cshtml#L42). Tam biletten öğrenciye geçip %25 indirimi göster. |
| Bilet sorgulama | [Bilet/Biletlerim.cshtml](SinemaBilet/Views/Bilet/Biletlerim.cshtml). Farklı bir tarayıcıda önce hatalı, sonra geçerli kodla sorgula. |
| Film ve rapor yönetimi | [Yonetim/Index.cshtml](SinemaBilet/Views/Yonetim/Index.cshtml) ve [Yonetim/Raporlar.cshtml](SinemaBilet/Views/Yonetim/Raporlar.cshtml). Yönetici girişiyle film ekle, düzenle, arşivle ve raporları göster. |

## Sunum sırasında kısa anlatım

**Slayt 5.** “Seanslar tablosu film ve salonu birleştiriyor. Biletteki üç yabancı anahtar satışın hangi seansa, müşteriye ve bilet türüne ait olduğunu gösteriyor. Bilet türünde birincil anahtar olarak tür adını kullandım.”

**Slayt 6.** “İki kişi son koltuğu aynı anda isterse PostgreSQL ikinci isteği güncel koltuk sayısıyla değerlendiriyor. Kalan koltuk sıfırsa ikinci satış gerçekleşmiyor. Geçersiz bir satışta koltuk güncellemesi de geri alınıyor.”

**Slayt 7.** “Seans sorgusunda önce tüm tabloyu, sonra yalnızca tarih aralığını, en son filmle tarihi birlikte sınadım. Her seferinde aynı 18 kaydı aldım. Ortanca süre sırasıyla 6,708, 0,512 ve 0,023 milisaniyeydi. Müşteri geçmişi sorgusu da aynı 10 bileti iki farklı planla getirdi.”

**Slayt 8.** “Şimdi öğrenci bileti alıp kodla sorgulayacağım. Yönetim panelinde satışın rapora yansıdığını ve müşteri e-postasının maskelendiğini göstereceğim.”
