using SinemaBilet.Models;

namespace SinemaBilet.Data
{
    // Şimdilik bellek içi veri. İleride veritabanına (EF Core) geçişte yalnızca bu sınıf değişecek.
    //
    // Film bilgileri gerçektir:
    //  - IMDb puanı ve oy sayısı: IMDb resmi veri seti (datasets.imdbws.com, title.ratings) – Ekim 2026
    //  - Türkçe ad, yıl, süre, yönetmen: Wikidata (IMDb kimliği üzerinden eşleştirildi)
    //  - Kısa özetler ve tür/yaş sınıflandırması projede yazılmıştır.
    public static class SinemaVeri
    {
        // Afiş renk sınıfları türe göre: CSS kodu ve o türün site.css'teki palet sayısı.
        // Renklerin kendisi site.css'te ".afis-dram-1" gibi sınıflarda tanımlı.
        // (Filmler'den önce tanımlı olmalı: statik alanlar sırayla başlatılır)
        private static readonly Dictionary<string, (string Kod, int PaletSayisi)> TurPaletleri = new()
        {
            ["Dram"] = ("dram", 4),
            ["Suç"] = ("suc", 3),
            ["Aksiyon"] = ("aksiyon", 3),
            ["Bilim Kurgu"] = ("bilim-kurgu", 4),
            ["Gerilim"] = ("gerilim", 3),
            ["Animasyon"] = ("animasyon", 4),
            ["Korku"] = ("korku", 3),
            ["Komedi"] = ("komedi", 3),
            ["Romantik"] = ("romantik", 3),
            ["Fantastik"] = ("fantastik", 2),
        };

        public static readonly List<Film> Filmler = FilmleriOlustur();

        private static List<Film> FilmleriOlustur()
        {
            var liste = new List<Film>
            {
                F("tt0111161", "Esaretin Bedeli", "The Shawshank Redemption", 1994, "Dram", 142, 9.3, 3250671, "Frank Darabont", "16+", "Haksız yere ömür boyu hapse mahkûm edilen bir bankacı, Shawshank Hapishanesi'nde umudu ve dostluğu ayakta tutar."),
                F("tt0068646", "Baba", "The Godfather", 1972, "Suç", 175, 9.2, 2263619, "Francis Ford Coppola", "18+", "Corleone mafya ailesinin yaşlanan lideri, imparatorluğunu isteksiz oğlu Michael'a devretmek zorunda kalır."),
                F("tt0468569", "Kara Şövalye", "The Dark Knight", 2008, "Aksiyon", 153, 9.1, 3237655, "Christopher Nolan", "13+", "Batman, Gotham'ı kaosa sürükleyen Joker'e karşı adaletin sınırlarını sorgulamak zorunda kalır."),
                F("tt0050083", "12 Öfkeli Adam", "12 Angry Men", 1957, "Dram", 95, 9.0, 1007100, "Sidney Lumet", "7+", "Bir cinayet davasında jüri üyelerinden biri, diğer on bir kişiyi sanığın suçluluğundan şüphe etmeye ikna etmeye çalışır."),
                F("tt0108052", "Schindler'in Listesi", "Schindler's List", 1993, "Dram", 195, 9.0, 1607939, "Steven Spielberg", "16+", "Alman iş adamı Oskar Schindler, II. Dünya Savaşı sırasında fabrikasında çalıştırdığı binlerce Yahudi'nin hayatını kurtarır."),
                F("tt0110912", "Ucuz Roman", "Pulp Fiction", 1994, "Suç", 154, 8.8, 2474527, "Quentin Tarantino", "18+", "Tetikçiler, bir boksör ve bir gangsterin karısının hikâyeleri Los Angeles'ta beklenmedik biçimde kesişir."),
                F("tt0120737", "Yüzüklerin Efendisi: Yüzük Kardeşliği", "The Lord of the Rings: The Fellowship of the Ring", 2001, "Fantastik", 178, 8.9, 2243703, "Peter Jackson", "13+", "Genç hobbit Frodo, karanlık lordun güç yüzüğünü yok etmek için dokuz kişilik bir kardeşlikle yola çıkar."),
                F("tt0109830", "Forrest Gump", "Forrest Gump", 1994, "Dram", 142, 8.8, 2543158, "Robert Zemeckis", "13+", "İyi kalpli Forrest, farkında olmadan Amerikan tarihinin pek çok önemli anına tanıklık eder."),
                F("tt0137523", "Dövüş Kulübü", "Fight Club", 1999, "Gerilim", 139, 8.8, 2671075, "David Fincher", "18+", "Uykusuzluk çeken bir ofis çalışanı, karizmatik bir sabun satıcısıyla birlikte yeraltı dövüş kulübü kurar."),
                F("tt1375666", "Başlangıç", "Inception", 2010, "Bilim Kurgu", 148, 8.8, 2878164, "Christopher Nolan", "13+", "Rüyalara girerek sır çalan bir hırsıza, bu kez birinin zihnine fikir yerleştirme görevi verilir."),
                F("tt0133093", "Matrix", "The Matrix", 1999, "Bilim Kurgu", 136, 8.7, 2285173, "Lana Wachowski, Lilly Wachowski", "16+", "Bilgisayar korsanı Neo, yaşadığı dünyanın makinelerin yarattığı bir simülasyon olduğunu öğrenir."),
                F("tt0099685", "Sıkı Dostlar", "Goodfellas", 1990, "Suç", 146, 8.7, 1417861, "Martin Scorsese", "18+", "Henry Hill'in New York mafyasındaki yükselişi ve çöküşü, onlarca yıla yayılan bir hikâyeyle anlatılır."),
                F("tt0816692", "Yıldızlararası", "Interstellar", 2014, "Bilim Kurgu", 169, 8.7, 2618960, "Christopher Nolan", "13+", "Dünya yaşanmaz hale gelirken bir grup astronot, insanlığa yeni bir yuva bulmak için solucan deliğinden geçer."),
                F("tt0114369", "Yedi", "Se7en", 1995, "Gerilim", 127, 8.6, 2067121, "David Fincher", "18+", "İki dedektif, yedi ölümcül günahı temel alan cinayetler işleyen bir seri katilin peşine düşer."),
                F("tt0102926", "Kuzuların Sessizliği", "The Silence of the Lambs", 1991, "Gerilim", 118, 8.6, 1756674, "Jonathan Demme", "18+", "Genç FBI ajanı Clarice, bir seri katili yakalamak için yamyam psikiyatr Hannibal Lecter'dan yardım ister."),
                F("tt0245429", "Ruhların Kaçışı", "Spirited Away", 2001, "Animasyon", 125, 8.6, 988444, "Hayao Miyazaki", "Genel", "Ruhlar dünyasında mahsur kalan küçük Chihiro, ailesini kurtarmak için gizemli bir hamamda çalışmaya başlar."),
                F("tt0120815", "Er Ryan'ı Kurtarmak", "Saving Private Ryan", 1998, "Dram", 169, 8.6, 1666910, "Steven Spielberg", "18+", "Normandiya çıkarmasının ardından bir grup asker, cephe gerisindeki tek bir eri bulup eve göndermekle görevlendirilir."),
                F("tt0110357", "Aslan Kral", "The Lion King", 1994, "Animasyon", 88, 8.5, 1281154, "Roger Allers, Rob Minkoff", "Genel", "Babasının ölümünden kendini sorumlu tutan genç aslan Simba, krallığına geri dönmek için cesaretini toplar."),
                F("tt0172495", "Gladyatör", "Gladiator", 2000, "Aksiyon", 155, 8.5, 1887613, "Ridley Scott", "16+", "İhanete uğrayıp ailesini kaybeden Romalı general Maximus, arenada gladyatör olarak intikam peşine düşer."),
                F("tt0482571", "Prestij", "The Prestige", 2006, "Gerilim", 125, 8.5, 1632638, "Christopher Nolan", "13+", "Viktorya dönemi Londra'sında iki rakip sihirbaz, en büyük illüzyonu yaratmak için tehlikeli bir yarışa girer."),
                F("tt0088763", "Geleceğe Dönüş", "Back to the Future", 1985, "Bilim Kurgu", 115, 8.5, 1480916, "Robert Zemeckis", "7+", "Genç Marty, bir zaman makinesiyle 1955'e gider ve anne babasının tanışmasını bozmadan geri dönmelidir."),
                F("tt6751668", "Parazit", "Parasite", 2019, "Gerilim", 132, 8.5, 1201589, "Bong Joon-ho", "16+", "Yoksul Kim ailesi, zengin Park ailesinin evine tek tek sızar; ancak evin de kendine ait bir sırrı vardır."),
                F("tt0081505", "Cinnet", "The Shining", 1980, "Korku", 144, 8.4, 1247196, "Stanley Kubrick", "18+", "Kış boyunca ıssız bir otelde bekçilik yapan yazar Jack, otelin karanlık etkisiyle yavaş yavaş aklını yitirir."),
                F("tt0078748", "Yaratık", "Alien", 1979, "Korku", 117, 8.4, 1079487, "Ridley Scott", "16+", "Bir uzay gemisinin mürettebatı, gemiye sızan ölümcül bir yaratıkla hayatta kalma mücadelesi verir."),
                F("tt0910970", "VOL-İ", "WALL·E", 2008, "Animasyon", 98, 8.4, 1345285, "Andrew Stanton", "Genel", "İnsanların terk ettiği Dünya'da yalnız çalışan temizlik robotu VOL-İ, uzaydan gelen EVE'e âşık olur."),
                F("tt0114709", "Oyuncak Hikâyesi", "Toy Story", 1995, "Animasyon", 81, 8.3, 1202611, "John Lasseter", "Genel", "Kovboy oyuncak Woody, yeni gelen astronot Buzz'ı rakip olarak görür ama ikisi zamanla ayrılmaz dost olur."),
                F("tt2380307", "Coco", "Coco", 2017, "Animasyon", 109, 8.4, 730086, "Lee Unkrich, Adrian Molina", "Genel", "Müzisyen olmayı hayal eden Miguel, Ölüler Günü'nde atalarının renkli dünyasına adım atar."),
                F("tt4633694", "Örümcek-Adam: Örümcek Evreninde", "Spider-Man: Into the Spider-Verse", 2018, "Animasyon", 117, 8.4, 820145, "Bob Persichetti, Peter Ramsey, Rodney Rothman", "7+", "Genç Miles Morales, farklı evrenlerden gelen örümcek kahramanlarla birlikte çoklu evreni kurtarmaya çalışır."),
                F("tt1745960", "Top Gun: Maverick", "Top Gun: Maverick", 2022, "Aksiyon", 131, 8.2, 908893, "Joseph Kosinski", "13+", "Efsane pilot Maverick, otuz yılı aşkın hizmetin ardından tehlikeli bir görev için genç pilotları eğitir."),
                F("tt15398776", "Oppenheimer", "Oppenheimer", 2023, "Dram", 180, 8.2, 1104321, "Christopher Nolan", "16+", "Atom bombasının babası J. Robert Oppenheimer'ın Manhattan Projesi'ndeki çalışmaları ve bunun ağır bedeli."),
                F("tt1160419", "Dune: Çöl Gezegeni", "Dune", 2021, "Bilim Kurgu", 155, 8.0, 1094821, "Denis Villeneuve", "13+", "Genç Paul Atreides, evrenin en değerli kaynağına ev sahipliği yapan tehlikeli çöl gezegeni Arrakis'e gider."),
                F("tt15239678", "Dune: Çöl Gezegeni Bölüm İki", "Dune: Part Two", 2024, "Bilim Kurgu", 166, 8.4, 798342, "Denis Villeneuve", "13+", "Paul, Fremen halkıyla birleşerek ailesini yok edenlere karşı intikam savaşı başlatır."),
                F("tt1853728", "Zincirsiz", "Django Unchained", 2012, "Aksiyon", 165, 8.5, 1919337, "Quentin Tarantino", "18+", "Özgürlüğüne kavuşan Django, bir ödül avcısıyla birlikte karısını acımasız bir plantasyon sahibinden kurtarmaya çalışır."),
                F("tt2582802", "Whiplash", "Whiplash", 2014, "Dram", 106, 8.5, 1186381, "Damien Chazelle", "13+", "Genç bir caz davulcusu, acımasız hocasının gözüne girmek için kendi sınırlarını zorlar."),
                F("tt0266543", "Kayıp Balık Nemo", "Finding Nemo", 2003, "Animasyon", 100, 8.2, 1227976, "Andrew Stanton, Lee Unkrich", "Genel", "Endişeli palyaço balığı Marlin, kaçırılan oğlu Nemo'yu bulmak için okyanusu boydan boya geçer."),
                F("tt0119217", "Can Dostum", "Good Will Hunting", 1997, "Dram", 126, 8.4, 1247082, "Gus Van Sant", "13+", "MIT'de temizlikçi olarak çalışan dahi Will, bir psikolog sayesinde geçmişiyle yüzleşir."),
                F("tt0118799", "Hayat Güzeldir", "La vita è bella", 1997, "Komedi", 116, 8.6, 825129, "Roberto Benigni", "7+", "Yahudi bir baba, toplama kampında oğlunu korumak için her şeyin bir oyun olduğuna onu inandırır."),
                F("tt0476735", "Babam ve Oğlum", "Babam ve Oğlum", 2005, "Dram", 108, 8.2, 102485, "Çağan Irmak", "7+", "Yıllar sonra oğluyla köyüne dönen Sadık, babasıyla barışmaya ve geçmişin yaralarını sarmaya çalışır."),
                F("tt0252487", "Hababam Sınıfı", "Hababam Sınıfı", 1975, "Komedi", 87, 9.1, 46840, "Ertem Eğilmez", "Genel", "Özel bir lisenin yaramaz öğrencileri, yeni gelen disiplinli müdür Mahmut Hoca ile karşı karşıya gelir."),
                F("tt1675434", "Can Dostum", "Intouchables", 2011, "Komedi", 112, 8.5, 1045049, "Olivier Nakache, Éric Toledano", "13+", "Felçli zengin bir aristokrat ile banliyöden gelen bakıcısı arasında beklenmedik bir dostluk doğar."),
                F("tt7286456", "Joker", "Joker", 2019, "Suç", 122, 8.3, 1730310, "Todd Phillips", "18+", "Toplumdan dışlanmış komedyen Arthur Fleck, yavaş yavaş Gotham'ın en tehlikeli suçlusuna dönüşür."),
                F("tt2096673", "Ters Yüz", "Inside Out", 2015, "Animasyon", 94, 8.1, 935425, "Pete Docter, Ronnie del Carmen", "Genel", "On bir yaşındaki Riley'nin zihnindeki duygular, ailesi yeni bir şehre taşınınca birbirine girer."),
                F("tt0070047", "Şeytan", "The Exorcist", 1973, "Korku", 122, 8.1, 506378, "William Friedkin", "18+", "Küçük bir kızın bedenini ele geçiren karanlık bir varlığı kovmak için iki rahip harekete geçer."),
                F("tt5052448", "Kapan", "Get Out", 2017, "Korku", 104, 7.8, 841065, "Jordan Peele", "16+", "Genç bir fotoğrafçı, kız arkadaşının ailesini ziyaret ettiğinde tüyler ürpertici bir sırrı keşfeder."),
                F("tt0107048", "Bugün Aslında Dündü", "Groundhog Day", 1993, "Komedi", 101, 8.0, 741954, "Harold Ramis", "7+", "Kibirli bir hava durumu sunucusu, küçük bir kasabada aynı günü tekrar tekrar yaşamaya mahkûm olur."),
                F("tt2278388", "Büyük Budapeşte Oteli", "The Grand Budapest Hotel", 2014, "Komedi", 99, 8.1, 989023, "Wes Anderson", "13+", "Efsanevi bir otelin konsiyerji ve sadık çırağı, değerli bir tablonun çalınmasıyla başlayan bir maceraya sürüklenir."),
                F("tt0338013", "Sil Baştan", "Eternal Sunshine of the Spotless Mind", 2004, "Romantik", 108, 8.3, 1199006, "Michel Gondry", "13+", "Ayrıldığı sevgilisini hafızasından sildirmeye karar veren Joel, anılar silinirken onlara tutunmaya çalışır."),
                F("tt3783958", "Aşıklar Şehri", "La La Land", 2016, "Romantik", 128, 8.0, 781194, "Damien Chazelle", "7+", "Los Angeles'ta bir caz piyanisti ile oyuncu olmak isteyen bir genç kadın, aşk ve hayaller arasında seçim yapar."),
                F("tt0120338", "Titanik", "Titanic", 1997, "Romantik", 195, 8.0, 1416232, "James Cameron", "13+", "Farklı sınıflardan iki genç, batmaya mahkûm Titanik gemisinde birbirlerine âşık olur."),
                F("tt1827487", "Bir Zamanlar Anadolu'da", "Bir Zamanlar Anadolu'da", 2011, "Dram", 157, 7.8, 54784, "Nuri Bilge Ceylan", "13+", "Bir doktor, bir savcı ve polisler, bozkırda bir gece boyunca gömülü bir cesedi arar."),
            };

            // Id ve türe göre afiş renk sınıfı (ör. "afis-dram-2")
            var turSayaci = new Dictionary<string, int>();
            for (var i = 0; i < liste.Count; i++)
            {
                var film = liste[i];
                film.Id = i + 1;
                var sira = turSayaci.GetValueOrDefault(film.Tur);
                turSayaci[film.Tur] = sira + 1;
                var palet = TurPaletleri.GetValueOrDefault(film.Tur, TurPaletleri["Dram"]);
                film.AfisSinifi = $"afis-{palet.Kod}-{sira % palet.PaletSayisi + 1}";
            }
            return liste;
        }

        private static Film F(string imdb, string ad, string orijinal, int yil, string tur, int sure, double puan,
            int oy, string yonetmen, string yas, string ozet) => new()
        {
            ImdbId = imdb, Ad = ad, OrijinalAd = orijinal, Yil = yil, Tur = tur, SureDakika = sure,
            Puan = puan, OySayisi = oy, Yonetmen = yonetmen, YasSiniri = yas, Ozet = ozet,
        };

        public static readonly List<Salon> Salonlar = new()
        {
            new Salon { Id = 1, Ad = "Salon 1 · IMAX", Kapasite = 320, GoruntuSistemi = "IMAX Lazer 4K", SesSistemi = "12 kanal IMAX", Ikon = "🎥", Aciklama = "Dev ekran ve kristal netliğinde görüntüyle tam sinema deneyimi." },
            new Salon { Id = 2, Ad = "Salon 2 · 4DX", Kapasite = 140, GoruntuSistemi = "4K Lazer", SesSistemi = "Dolby Atmos", Ikon = "💨", Aciklama = "Hareketli koltuklar, rüzgâr, su ve koku efektleriyle filmin içinde olun." },
            new Salon { Id = 3, Ad = "Salon 3 · VIP", Kapasite = 48, GoruntuSistemi = "4K Lazer", SesSistemi = "Dolby Atmos", Ikon = "🛋️", Aciklama = "Yatabilen deri koltuklar ve koltuğa ikram servisi." },
            new Salon { Id = 4, Ad = "Salon 4 · Standart", Kapasite = 210, GoruntuSistemi = "2K Dijital", SesSistemi = "Dolby 7.1", Ikon = "🍿", Aciklama = "Uygun fiyatlı, konforlu klasik salon." },
        };

        public const int ProgramGunSayisi = 3;

        public static readonly List<Seans> Seanslar = SeanslariOlustur();

        // 3 gün × 4 salon × 5 seans = 60 seans; her film en az bir kez gösterilir
        private static List<Seans> SeanslariOlustur()
        {
            var bugun = DateTime.Today;
            var saatler = new[] { 11, 14, 17, 20, 23 };
            var rastgele = new Random(42);
            var sirali = Filmler.OrderBy(_ => rastgele.Next()).ToList();
            var liste = new List<Seans>();
            var id = 1;
            var filmSirasi = 0;

            for (var gun = 0; gun < ProgramGunSayisi; gun++)
            {
                foreach (var saat in saatler)
                {
                    foreach (var salon in Salonlar)
                    {
                        var film = sirali[filmSirasi++ % sirali.Count];
                        liste.Add(new Seans
                        {
                            Id = id++,
                            FilmId = film.Id,
                            SalonId = salon.Id,
                            Baslangic = bugun.AddDays(gun).AddHours(saat).AddMinutes((salon.Id - 1) * 15),
                            Fiyat = salon.Id switch { 1 => 280m, 2 => 320m, 3 => 400m, _ => 180m },
                            BosKoltuk = rastgele.Next(0, salon.Kapasite / 3),
                        });
                    }
                }
            }
            return liste;
        }

        // Afişler: wwwroot/img/afis/{ImdbId}.jpg|png (Wikipedia'dan indirildi). Uygulama açılışında bir kez çağrılır.
        public static void AfisleriBagla(string webRoot)
        {
            var klasor = Path.Combine(webRoot, "img", "afis");
            if (!Directory.Exists(klasor)) return;

            var dosyalar = Directory.GetFiles(klasor)
                .ToDictionary(d => Path.GetFileNameWithoutExtension(d), d => Path.GetFileName(d));
            foreach (var film in Filmler)
            {
                if (dosyalar.TryGetValue(film.ImdbId, out var dosya))
                    film.AfisYolu = $"/img/afis/{dosya}";
            }
        }

        public static IEnumerable<string> Turler() => Filmler.Select(f => f.Tur).Distinct().OrderBy(t => t);

        public static Film? FilmGetir(int id) => Filmler.FirstOrDefault(f => f.Id == id);

        public static Seans? SeansGetir(int id)
        {
            var seans = Seanslar.FirstOrDefault(s => s.Id == id);
            if (seans != null) Doldur(seans);
            return seans;
        }

        public static List<Seans> SeanslariGetir(int? filmId = null)
        {
            var sonuc = Seanslar
                .Where(s => filmId == null || s.FilmId == filmId)
                .OrderBy(s => s.Baslangic)
                .ToList();
            sonuc.ForEach(Doldur);
            return sonuc;
        }

        private static void Doldur(Seans s)
        {
            s.Film ??= FilmGetir(s.FilmId);
            s.Salon ??= Salonlar.FirstOrDefault(x => x.Id == s.SalonId);
        }
    }
}
