-- PostgreSQL 17. Şeması kurulu bir test veritabanında tüm dosyayı tek oturumda çalıştır.
-- Yalnızca geçici tablolara yazar. İşlem sonunda tüm deneyi geri alır.
BEGIN;
SET LOCAL search_path = pg_temp, pg_catalog;
SET LOCAL max_parallel_workers_per_gather = 0;
SET LOCAL jit = off;

CREATE TEMP TABLE "Seanslar" (LIKE sinema."Seanslar" INCLUDING GENERATED INCLUDING CONSTRAINTS);
CREATE TEMP TABLE "Biletler" (LIKE sinema."Biletler" INCLUDING GENERATED INCLUDING CONSTRAINTS);
ALTER TABLE pg_temp."Seanslar" ADD PRIMARY KEY ("Id");
ALTER TABLE pg_temp."Biletler" ADD PRIMARY KEY ("Id"), ADD UNIQUE ("Kod");

-- 1.000 gün, günde 20 salon ve salon başına 5 seans. Film dağılımı her gün değişir.
INSERT INTO pg_temp."Seanslar"
    ("Id","FilmId","SalonId","Baslangic","Fiyat","Kapasite","BosKoltuk","Eski")
SELECT i + 1, 1 + (37*i + 17*(i/100)) % 500, 1 + i%20,
       timestamp '2024-01-01 11:00' + (i/100)*interval '1 day' + ((i/20)%5)*interval '3 hours',
       200, 120, 120, false
FROM generate_series(0,99999) AS g(i);

-- 25.000 sentetik müşteri, kişi başına 10 satış. Uygulama verisi okunmaz.
INSERT INTO pg_temp."Biletler"
    ("Id","Kod","SeansId","MusteriId","BiletTuru","AdSoyad","FilmAdi","SalonAdi",
     "Adet","BirimFiyat","SatisZamani")
SELECT i+1, 'T-' || i, 1 + i%100000, 1 + i%25000, 'Tam', 'Demo Kullanici',
       'Film ' || s."FilmId", 'Salon ' || s."SalonId", 1, 200,
       timestamp '2023-01-01' + i*interval '1 minute'
FROM generate_series(0,249999) AS g(i)
JOIN pg_temp."Seanslar" s ON s."Id" = 1 + i%100000;

-- Birincil ve benzersiz anahtarlar her aşamada var. Sorgu indekslerini aşama aşama ekle.
CREATE TEMP TABLE tanimlar AS
SELECT indexname, replace(indexdef, ' ON sinema.', ' ON pg_temp.') AS ddl
FROM pg_indexes
WHERE schemaname = 'sinema' AND tablename IN ('Seanslar', 'Biletler')
  AND (indexname LIKE 'ix_%' OR indexname LIKE 'ux_%');

CREATE TEMP TABLE olcum (
    sorgu text, asama integer, tekrar integer, sure_ms numeric, satir integer,
    plan text, indeks text, blok integer
);
CREATE TEMP TABLE cevap (sorgu text PRIMARY KEY, kayitlar integer[]);

DO $$
DECLARE
    komut text;
    test record;
    sonuc integer[];
    beklenen integer[];
    aciklama jsonb;
    kok jsonb;
BEGIN
    FOR komut IN SELECT ddl FROM tanimlar
        WHERE indexname NOT IN ('ix_seans_baslangic','ix_seans_film_baslangic','ix_bilet_musteri_zaman')
    LOOP
        EXECUTE komut;
    END LOOP;
    ANALYZE pg_temp."Seanslar";
    ANALYZE pg_temp."Biletler";

    FOR asama_no IN 0..2 LOOP
        IF asama_no = 1 THEN
            SELECT ddl INTO STRICT komut FROM tanimlar WHERE indexname = 'ix_seans_baslangic';
            EXECUTE komut;
        ELSIF asama_no = 2 THEN
            FOR komut IN SELECT ddl FROM tanimlar
                WHERE indexname IN ('ix_seans_film_baslangic', 'ix_bilet_musteri_zaman')
            LOOP
                EXECUTE komut;
            END LOOP;
        END IF;
        FOR test IN SELECT * FROM (VALUES
            ('Seans', $q$SELECT "Id","Baslangic","Fiyat","BosKoltuk" FROM pg_temp."Seanslar"
                WHERE "FilmId" = 7 AND "Baslangic" >= timestamp '2025-01-01'
                  AND "Baslangic" < timestamp '2025-04-01' AND NOT "Eski"
                ORDER BY "Baslangic"$q$),
            ('Bilet', $q$SELECT "Id","Kod","SatisZamani","Toplam" FROM pg_temp."Biletler"
                WHERE "MusteriId" = 42 ORDER BY "SatisZamani" DESC$q$)
        ) AS t(ad, sorgu) LOOP
            IF asama_no = 1 AND test.ad = 'Bilet' THEN CONTINUE; END IF;
            EXECUTE 'SELECT array_agg("Id" ORDER BY "Id") FROM (' || test.sorgu || ') q' INTO sonuc;
            IF sonuc IS NULL THEN RAISE EXCEPTION 'Boş sonuç: %', test.ad; END IF;
            IF asama_no = 0 THEN
                INSERT INTO cevap VALUES (test.ad, sonuc);
            ELSE
                SELECT kayitlar INTO STRICT beklenen FROM cevap WHERE sorgu = test.ad;
                IF sonuc IS DISTINCT FROM beklenen THEN RAISE EXCEPTION 'Sonuçlar farklı: %', test.ad; END IF;
            END IF;
            -- İlk 3 çalıştırma önbelleği ısıtır, sonraki 11 ölçüm medyana girer.
            FOR i IN 1..14 LOOP
                EXECUTE 'EXPLAIN (ANALYZE, BUFFERS, FORMAT JSON) ' || test.sorgu INTO aciklama;
                kok := aciklama->0->'Plan';
                IF i > 3 THEN
                    INSERT INTO olcum VALUES (test.ad, asama_no, i-3,
                        (aciklama->0->>'Execution Time')::numeric, (kok->>'Actual Rows')::integer,
                        concat_ws(' / ', kok->>'Node Type', kok#>>'{Plans,0,Node Type}', kok#>>'{Plans,0,Plans,0,Node Type}'),
                        coalesce(kok->>'Index Name', kok#>>'{Plans,0,Index Name}', kok#>>'{Plans,0,Plans,0,Index Name}'),
                        (kok->>'Local Hit Blocks')::integer + (kok->>'Local Read Blocks')::integer);
                END IF;
            END LOOP;
        END LOOP;
    END LOOP;
END
$$;

SELECT current_setting('server_version') AS surum, current_setting('block_size') AS blok_bayt;
SELECT sorgu, asama, plan, indeks, satir, count(*) AS tekrar,
       min(sure_ms) AS en_az_ms, percentile_disc(0.5) WITHIN GROUP (ORDER BY sure_ms) AS medyan_ms,
       max(sure_ms) AS en_cok_ms, percentile_disc(0.5) WITHIN GROUP (ORDER BY blok) AS medyan_blok
FROM olcum GROUP BY sorgu, asama, plan, indeks, satir ORDER BY sorgu DESC, asama;
SELECT sorgu, asama, array_agg(sure_ms ORDER BY tekrar) AS sureler_ms
FROM olcum GROUP BY sorgu, asama ORDER BY sorgu DESC, asama;
ROLLBACK;
