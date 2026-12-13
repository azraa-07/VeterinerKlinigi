-- Veteriner Kliniği Yönetim Sistemi
-- 07.12.2026 tarihli yedekten düzenlenmiş, 13.12.2026 tarihli örnek kayıtlarla güncellenmiştir.
-- Boş bir PostgreSQL veritabanında bir kez, bütün olarak çalıştırınız.
-- Mevcut VeterinerKlinigi veritabanında çalıştırmayınız.

BEGIN;
SET search_path TO public;

-- 1. TABLOLAR VE KISITLAMALAR

CREATE TABLE "Kisi" (
    "kisiNo" SERIAL NOT NULL,
    ad VARCHAR(50) NOT NULL,
    soyad VARCHAR(50) NOT NULL,
    "telNo" VARCHAR(20) NOT NULL,
    eposta VARCHAR(100),
    CONSTRAINT "Kisi_pkey" PRIMARY KEY ("kisiNo")
);

CREATE TABLE "Musteri" (
    "kisiNo" integer NOT NULL,
    CONSTRAINT "Musteri_pkey" PRIMARY KEY ("kisiNo"),
    CONSTRAINT "Musteri_kisiNo_fkey" FOREIGN KEY ("kisiNo") REFERENCES "Kisi"("kisiNo")
);

CREATE TABLE "Personel" (
    "kisiNo" integer NOT NULL,
    CONSTRAINT "Personel_pkey" PRIMARY KEY ("kisiNo"),
    CONSTRAINT "Personel_kisiNo_fkey" FOREIGN KEY ("kisiNo") REFERENCES "Kisi"("kisiNo")
);

CREATE TABLE "Asistan" (
    "kisiNo" integer NOT NULL,
    CONSTRAINT "Asistan_pkey" PRIMARY KEY ("kisiNo"),
    CONSTRAINT "Asistan_kisiNo_fkey" FOREIGN KEY ("kisiNo") REFERENCES "Personel"("kisiNo")
);

CREATE TABLE "Veteriner" (
    "kisiNo" integer NOT NULL,
    "diplomaNo" VARCHAR(30) NOT NULL,
    "uzmanlikAlani" VARCHAR(100),
    CONSTRAINT "Veteriner_diplomaNo_key" UNIQUE ("diplomaNo"),
    CONSTRAINT "Veteriner_pkey" PRIMARY KEY ("kisiNo"),
    CONSTRAINT "Veteriner_kisiNo_fkey" FOREIGN KEY ("kisiNo") REFERENCES "Personel"("kisiNo")
);

CREATE TABLE "HayvanTuru" (
    "turNo" SERIAL NOT NULL,
    "turAdi" VARCHAR(50) NOT NULL,
    CONSTRAINT "HayvanTuru_pkey" PRIMARY KEY ("turNo"),
    CONSTRAINT "HayvanTuru_turAdi_key" UNIQUE ("turAdi")
);

CREATE TABLE "HayvanIrki" (
    "irkNo" SERIAL NOT NULL,
    "turNo" integer NOT NULL,
    "irkAdi" VARCHAR(50) NOT NULL,
    CONSTRAINT "HayvanIrki_pkey" PRIMARY KEY ("irkNo"),
    CONSTRAINT "HayvanIrki_turNo_irkAdi_key" UNIQUE ("turNo", "irkAdi"),
    CONSTRAINT "HayvanIrki_turNo_irkNo_key" UNIQUE ("turNo", "irkNo"),
    CONSTRAINT "HayvanIrki_turNo_fkey" FOREIGN KEY ("turNo") REFERENCES "HayvanTuru"("turNo")
);

CREATE TABLE "Hayvan" (
    "hayvanNo" SERIAL NOT NULL,
    "musteriNo" integer NOT NULL,
    "turNo" integer NOT NULL,
    "irkNo" integer,
    ad VARCHAR(50) NOT NULL,
    cinsiyet VARCHAR(10) NOT NULL,
    "dogumTarihi" date,
    "kayitTarihi" date DEFAULT CURRENT_DATE NOT NULL,
    CONSTRAINT "Hayvan_pkey" PRIMARY KEY ("hayvanNo"),
    CONSTRAINT "Hayvan_musteriNo_fkey" FOREIGN KEY ("musteriNo") REFERENCES "Musteri"("kisiNo"),
    CONSTRAINT "Hayvan_turNo_fkey" FOREIGN KEY ("turNo") REFERENCES "HayvanTuru"("turNo"),
    CONSTRAINT "Hayvan_turNo_irkNo_fkey" FOREIGN KEY ("turNo", "irkNo") REFERENCES "HayvanIrki"("turNo", "irkNo")
);

CREATE TABLE "Randevu" (
    "randevuNo" SERIAL NOT NULL,
    "hayvanNo" integer NOT NULL,
    "veterinerNo" integer NOT NULL,
    "asistanNo" integer NOT NULL,
    "randevuZamani" timestamp without time zone NOT NULL,
    durum VARCHAR(20) DEFAULT 'Bekliyor'::VARCHAR NOT NULL,
    CONSTRAINT "Randevu_durum_check" CHECK (((durum)::text = ANY ((ARRAY['Bekliyor'::VARCHAR, 'Tamamlandi'::VARCHAR, 'Iptal'::VARCHAR])::text[]))),
    CONSTRAINT "Randevu_pkey" PRIMARY KEY ("randevuNo"),
    CONSTRAINT "Randevu_asistanNo_fkey" FOREIGN KEY ("asistanNo") REFERENCES "Asistan"("kisiNo"),
    CONSTRAINT "Randevu_hayvanNo_fkey" FOREIGN KEY ("hayvanNo") REFERENCES "Hayvan"("hayvanNo"),
    CONSTRAINT "Randevu_veterinerNo_fkey" FOREIGN KEY ("veterinerNo") REFERENCES "Veteriner"("kisiNo")
);

CREATE TABLE "Muayene" (
    "muayeneNo" SERIAL NOT NULL,
    "hayvanNo" integer NOT NULL,
    "veterinerNo" integer NOT NULL,
    "randevuNo" integer,
    "muayeneZamani" timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "girisTuru" VARCHAR(20) NOT NULL,
    sikayet text NOT NULL,
    teshis text,
    kilo numeric(6,2),
    "muayeneUcreti" money NOT NULL,
    CONSTRAINT "Muayene_check" CHECK ((((("girisTuru")::text = 'Randevulu'::text) AND ("randevuNo" IS NOT NULL)) OR ((("girisTuru")::text = ANY ((ARRAY['Randevusuz'::VARCHAR, 'Acil'::VARCHAR])::text[])) AND ("randevuNo" IS NULL)))),
    CONSTRAINT "Muayene_girisTuru_check" CHECK ((("girisTuru")::text = ANY ((ARRAY['Randevulu'::VARCHAR, 'Randevusuz'::VARCHAR, 'Acil'::VARCHAR])::text[]))),
    CONSTRAINT "Muayene_kilo_check" CHECK ((kilo > (0)::numeric)),
    CONSTRAINT "Muayene_muayeneUcreti_check" CHECK (("muayeneUcreti" > (0)::money)),
    CONSTRAINT "Muayene_pkey" PRIMARY KEY ("muayeneNo"),
    CONSTRAINT "Muayene_randevuNo_key" UNIQUE ("randevuNo"),
    CONSTRAINT "Muayene_hayvanNo_fkey" FOREIGN KEY ("hayvanNo") REFERENCES "Hayvan"("hayvanNo"),
    CONSTRAINT "Muayene_randevuNo_fkey" FOREIGN KEY ("randevuNo") REFERENCES "Randevu"("randevuNo"),
    CONSTRAINT "Muayene_veterinerNo_fkey" FOREIGN KEY ("veterinerNo") REFERENCES "Veteriner"("kisiNo")
);

CREATE TABLE "Ilac" (
    "ilacNo" SERIAL NOT NULL,
    "ilacAdi" VARCHAR(100) NOT NULL,
    "birimFiyati" money NOT NULL,
    "stokMiktari" integer DEFAULT 0 NOT NULL,
    CONSTRAINT "Ilac_birimFiyati_check" CHECK (("birimFiyati" >= (0)::money)),
    CONSTRAINT "Ilac_stokMiktari_check" CHECK (("stokMiktari" >= 0)),
    CONSTRAINT "Ilac_pkey" PRIMARY KEY ("ilacNo")
);

CREATE TABLE "Recete" (
    "receteNo" SERIAL NOT NULL,
    "muayeneNo" integer NOT NULL,
    "receteTarihi" date DEFAULT CURRENT_DATE NOT NULL,
    CONSTRAINT "Recete_muayeneNo_key" UNIQUE ("muayeneNo"),
    CONSTRAINT "Recete_pkey" PRIMARY KEY ("receteNo"),
    CONSTRAINT "Recete_muayeneNo_fkey" FOREIGN KEY ("muayeneNo") REFERENCES "Muayene"("muayeneNo")
);

CREATE TABLE "ReceteDetay" (
    "receteNo" integer NOT NULL,
    "ilacNo" integer NOT NULL,
    miktar integer NOT NULL,
    "kullanimAciklamasi" text,
    CONSTRAINT "ReceteDetay_miktar_check" CHECK ((miktar > 0)),
    CONSTRAINT "ReceteDetay_pkey" PRIMARY KEY ("receteNo", "ilacNo"),
    CONSTRAINT "ReceteDetay_ilacNo_fkey" FOREIGN KEY ("ilacNo") REFERENCES "Ilac"("ilacNo"),
    CONSTRAINT "ReceteDetay_receteNo_fkey" FOREIGN KEY ("receteNo") REFERENCES "Recete"("receteNo")
);

CREATE TABLE "AsiTuru" (
    "asiTuruNo" SERIAL NOT NULL,
    "asiAdi" VARCHAR(100) NOT NULL,
    "tekrarSuresi" integer,
    CONSTRAINT "AsiTuru_tekrarSuresi_check" CHECK (("tekrarSuresi" > 0)),
    CONSTRAINT "AsiTuru_asiAdi_key" UNIQUE ("asiAdi"),
    CONSTRAINT "AsiTuru_pkey" PRIMARY KEY ("asiTuruNo")
);

CREATE TABLE "AsiKaydi" (
    "asiKaydiNo" SERIAL NOT NULL,
    "hayvanNo" integer NOT NULL,
    "asiTuruNo" integer NOT NULL,
    "veterinerNo" integer NOT NULL,
    "asiTarihi" date DEFAULT CURRENT_DATE NOT NULL,
    "sonrakiAsiTarihi" date,
    "asiUcreti" money NOT NULL,
    CONSTRAINT "AsiKaydi_asiUcreti_check" CHECK (("asiUcreti" >= (0)::money)),
    CONSTRAINT "AsiKaydi_pkey" PRIMARY KEY ("asiKaydiNo"),
    CONSTRAINT "AsiKaydi_asiTuruNo_fkey" FOREIGN KEY ("asiTuruNo") REFERENCES "AsiTuru"("asiTuruNo"),
    CONSTRAINT "AsiKaydi_hayvanNo_fkey" FOREIGN KEY ("hayvanNo") REFERENCES "Hayvan"("hayvanNo"),
    CONSTRAINT "AsiKaydi_veterinerNo_fkey" FOREIGN KEY ("veterinerNo") REFERENCES "Veteriner"("kisiNo")
);

CREATE TABLE "UrunKategori" (
    "kategoriNo" SERIAL NOT NULL,
    "kategoriAdi" VARCHAR(50) NOT NULL,
    CONSTRAINT "UrunKategori_kategoriAdi_key" UNIQUE ("kategoriAdi"),
    CONSTRAINT "UrunKategori_pkey" PRIMARY KEY ("kategoriNo")
);

CREATE TABLE "Urun" (
    "urunNo" SERIAL NOT NULL,
    "kategoriNo" integer NOT NULL,
    "urunAdi" VARCHAR(100) NOT NULL,
    "birimFiyati" money NOT NULL,
    "stokMiktari" integer DEFAULT 0 NOT NULL,
    CONSTRAINT "Urun_birimFiyati_check" CHECK (("birimFiyati" >= (0)::money)),
    CONSTRAINT "Urun_stokMiktari_check" CHECK (("stokMiktari" >= 0)),
    CONSTRAINT "Urun_pkey" PRIMARY KEY ("urunNo"),
    CONSTRAINT "Urun_kategoriNo_fkey" FOREIGN KEY ("kategoriNo") REFERENCES "UrunKategori"("kategoriNo")
);

CREATE TABLE "Fatura" (
    "faturaNo" SERIAL NOT NULL,
    "musteriNo" integer NOT NULL,
    "faturaTarihi" date DEFAULT CURRENT_DATE NOT NULL,
    "toplamTutar" money DEFAULT (0)::money NOT NULL,
    durum VARCHAR(20) DEFAULT 'Odenmedi'::VARCHAR NOT NULL,
    CONSTRAINT "Fatura_durum_check" CHECK (((durum)::text = ANY ((ARRAY['Odenmedi'::VARCHAR, 'KismenOdendi'::VARCHAR, 'Odendi'::VARCHAR])::text[]))),
    CONSTRAINT "Fatura_toplamTutar_check" CHECK (("toplamTutar" >= (0)::money)),
    CONSTRAINT "Fatura_pkey" PRIMARY KEY ("faturaNo"),
    CONSTRAINT "Fatura_musteriNo_fkey" FOREIGN KEY ("musteriNo") REFERENCES "Musteri"("kisiNo")
);

CREATE TABLE "FaturaDetay" (
    "faturaDetayNo" SERIAL NOT NULL,
    "faturaNo" integer NOT NULL,
    "muayeneNo" integer,
    "ilacNo" integer,
    "asiKaydiNo" integer,
    "urunNo" integer,
    aciklama text NOT NULL,
    miktar integer NOT NULL,
    "birimFiyati" money NOT NULL,
    CONSTRAINT "FaturaDetay_birimFiyati_check" CHECK (("birimFiyati" >= (0)::money)),
    CONSTRAINT "FaturaDetay_check" CHECK ((num_nonnulls("muayeneNo", "ilacNo", "asiKaydiNo", "urunNo") = 1)),
    CONSTRAINT "FaturaDetay_check1" CHECK (((("muayeneNo" IS NULL) AND ("asiKaydiNo" IS NULL)) OR (miktar = 1))),
    CONSTRAINT "FaturaDetay_miktar_check" CHECK ((miktar > 0)),
    CONSTRAINT "FaturaDetay_asiKaydiNo_key" UNIQUE ("asiKaydiNo"),
    CONSTRAINT "FaturaDetay_muayeneNo_key" UNIQUE ("muayeneNo"),
    CONSTRAINT "FaturaDetay_pkey" PRIMARY KEY ("faturaDetayNo"),
    CONSTRAINT "FaturaDetay_asiKaydiNo_fkey" FOREIGN KEY ("asiKaydiNo") REFERENCES "AsiKaydi"("asiKaydiNo"),
    CONSTRAINT "FaturaDetay_faturaNo_fkey" FOREIGN KEY ("faturaNo") REFERENCES "Fatura"("faturaNo"),
    CONSTRAINT "FaturaDetay_ilacNo_fkey" FOREIGN KEY ("ilacNo") REFERENCES "Ilac"("ilacNo"),
    CONSTRAINT "FaturaDetay_muayeneNo_fkey" FOREIGN KEY ("muayeneNo") REFERENCES "Muayene"("muayeneNo"),
    CONSTRAINT "FaturaDetay_urunNo_fkey" FOREIGN KEY ("urunNo") REFERENCES "Urun"("urunNo")
);

CREATE TABLE "Odeme" (
    "odemeNo" SERIAL NOT NULL,
    "faturaNo" integer NOT NULL,
    "odemeTarihi" date DEFAULT CURRENT_DATE NOT NULL,
    "odemeTutari" money NOT NULL,
    CONSTRAINT "Odeme_odemeTutari_check" CHECK (("odemeTutari" > (0)::money)),
    CONSTRAINT "Odeme_pkey" PRIMARY KEY ("odemeNo"),
    CONSTRAINT "Odeme_faturaNo_fkey" FOREIGN KEY ("faturaNo") REFERENCES "Fatura"("faturaNo")
);

-- 2. NORMAL FONKSİYONLAR

CREATE OR REPLACE FUNCTION "MusteriBorcuHesapla"(p_musterino integer)
RETURNS numeric
AS $$
DECLARE
    toplamFatura NUMERIC;
    toplamOdeme NUMERIC;
BEGIN
    SELECT COALESCE(SUM("toplamTutar"::NUMERIC), 0)
    INTO toplamFatura
    FROM "Fatura"
    WHERE "musteriNo" = p_musteriNo;

    SELECT COALESCE(SUM(o."odemeTutari"::NUMERIC), 0)
    INTO toplamOdeme
    FROM "Odeme" o
    INNER JOIN "Fatura" f
    ON o."faturaNo" = f."faturaNo"
    WHERE f."musteriNo" = p_musteriNo;

    RETURN toplamFatura - toplamOdeme;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "RandevuOlustur"(p_hayvanno integer, p_veterinerno integer, p_asistanno integer, p_randevuzamani timestamp without time zone)
RETURNS integer
AS $$
DECLARE
    yeniRandevuNo INTEGER;
BEGIN
    IF EXISTS (
        SELECT 1
        FROM "Randevu"
        WHERE "veterinerNo" = p_veterinerNo
        AND "durum" <> 'Iptal'
        AND "randevuZamani" <
            p_randevuZamani + INTERVAL '30 minutes'
        AND "randevuZamani" + INTERVAL '30 minutes' >
            p_randevuZamani
    ) THEN
        RAISE EXCEPTION 'Randevu saatleri cakismaktadir.';
    END IF;

    INSERT INTO "Randevu"
        ("hayvanNo", "veterinerNo", "asistanNo",
         "randevuZamani", "durum")
    VALUES
        (p_hayvanNo, p_veterinerNo, p_asistanNo,
         p_randevuZamani, 'Bekliyor')
    RETURNING "randevuNo" INTO yeniRandevuNo;

    RETURN yeniRandevuNo;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "VeterinerMuayeneSayisi"(p_veterinerno integer)
RETURNS bigint
AS $$
DECLARE
    muayeneSayisi BIGINT;
BEGIN
    SELECT COUNT(*)
    INTO muayeneSayisi
    FROM "Muayene"
    WHERE "veterinerNo" = p_veterinerNo;

    RETURN muayeneSayisi;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "YaklasanAsilariGetir"(p_gun integer)
RETURNS TABLE("hayvanNumarasi" integer, "hayvanAdi" character varying, "asiAdi" character varying, "asiTarihi" date)
AS $$
BEGIN
    RETURN QUERY
    SELECT h."hayvanNo", h."ad", t."asiAdi", a."sonrakiAsiTarihi"
    FROM "AsiKaydi" a
    INNER JOIN "Hayvan" h
        ON a."hayvanNo" = h."hayvanNo"
    INNER JOIN "AsiTuru" t
        ON a."asiTuruNo" = t."asiTuruNo"
    WHERE a."sonrakiAsiTarihi"
        BETWEEN CURRENT_DATE AND CURRENT_DATE + p_gun
    AND NOT EXISTS (
        SELECT 1
        FROM "AsiKaydi" b
        WHERE b."hayvanNo" = a."hayvanNo"
        AND b."asiTuruNo" = a."asiTuruNo"
        AND (
            b."asiTarihi" > a."asiTarihi"
            OR (b."asiTarihi" = a."asiTarihi"
                AND b."asiKaydiNo" > a."asiKaydiNo")
        )
    )
    ORDER BY a."sonrakiAsiTarihi";
END;
$$ LANGUAGE plpgsql;

-- 3. ÖRNEK VERİLER
-- Yedekteki stok ve tutarlar zaten hesaplanmış olduğundan
-- veriler tetikleyiciler oluşturulmadan önce yüklenir.

INSERT INTO "Kisi" ("kisiNo", ad, soyad, "telNo", eposta) VALUES
    (1, 'Elif', 'Yilmaz', '05000000001', 'elif@example.com'),
    (2, 'Zeynep', 'Kaya', '05000000002', 'zeynep@example.com'),
    (3, 'Deniz', 'Demir', '05000000003', 'deniz@example.com'),
    (4, 'Ece', 'Aydin', '05000000004', 'ece@example.com');

INSERT INTO "Musteri" ("kisiNo") VALUES
    (1),
    (2);

INSERT INTO "Personel" ("kisiNo") VALUES
    (3),
    (4);

INSERT INTO "Asistan" ("kisiNo") VALUES
    (4);

INSERT INTO "Veteriner" ("kisiNo", "diplomaNo", "uzmanlikAlani") VALUES
    (3, 'VET001', 'Genel Muayene');

INSERT INTO "HayvanTuru" ("turNo", "turAdi") VALUES
    (1, 'Kedi'),
    (2, 'Kopek');

INSERT INTO "HayvanIrki" ("irkNo", "turNo", "irkAdi") VALUES
    (1, 1, 'British Shorthair'),
    (2, 1, 'Tekir'),
    (3, 2, 'Golden Retriever'),
    (4, 2, 'Poodle');

INSERT INTO "Hayvan" ("hayvanNo", "musteriNo", "turNo", "irkNo", ad, cinsiyet, "dogumTarihi", "kayitTarihi") VALUES
    (1, 1, 1, 1, 'Pamuk', 'Disi', '2023-05-10', '2026-12-07'),
    (2, 1, 1, 2, 'Misket', 'Erkek', '2024-03-15', '2026-12-07'),
    (3, 2, 2, 3, 'Max', 'Erkek', '2022-08-20', '2026-12-07');

INSERT INTO "Randevu" ("randevuNo", "hayvanNo", "veterinerNo", "asistanNo", "randevuZamani", durum) VALUES
    (1, 1, 3, 4, '2026-12-08 10:00:00', 'Bekliyor'),
    (3, 2, 3, 4, '2026-12-08 10:30:00', 'Bekliyor');

INSERT INTO "Muayene" ("muayeneNo", "hayvanNo", "veterinerNo", "randevuNo", "muayeneZamani", "girisTuru", sikayet, teshis, kilo, "muayeneUcreti") VALUES
    (1, 1, 3, NULL, '2026-12-07 14:39:28.876212', 'Randevusuz', 'Genel kontrol', 'Saglikli', 4.50, 500.00::MONEY),
    (4, 2, 3, 3, '2026-12-08 10:30:00', 'Randevulu', 'Rutin kontrol', 'Saglikli', 3.90, 650.00::MONEY);

INSERT INTO "Ilac" ("ilacNo", "ilacAdi", "birimFiyati", "stokMiktari") VALUES
    (1, 'Test Ilaci', 150.00::MONEY, 20);

INSERT INTO "Recete" ("receteNo", "muayeneNo", "receteTarihi") VALUES
    (1, 1, '2026-12-07');

INSERT INTO "AsiTuru" ("asiTuruNo", "asiAdi", "tekrarSuresi") VALUES
    (1, 'Karma Asi', 365);

INSERT INTO "AsiKaydi" ("asiKaydiNo", "hayvanNo", "asiTuruNo", "veterinerNo", "asiTarihi", "sonrakiAsiTarihi", "asiUcreti") VALUES
    (1, 1, 1, 3, '2025-12-22', '2026-12-22', 400.00::MONEY);

INSERT INTO "UrunKategori" ("kategoriNo", "kategoriAdi") VALUES
    (1, 'Mama');

INSERT INTO "Urun" ("urunNo", "kategoriNo", "urunAdi", "birimFiyati", "stokMiktari") VALUES
    (1, 1, 'Kedi Mamasi', 300.00::MONEY, 46);

INSERT INTO "Fatura" ("faturaNo", "musteriNo", "faturaTarihi", "toplamTutar", durum) VALUES
    (1, 1, '2026-12-07', 600.00::MONEY, 'KismenOdendi'),
    (3, 2, '2026-12-13', 600.00::MONEY, 'Odendi');

INSERT INTO "FaturaDetay" ("faturaDetayNo", "faturaNo", "muayeneNo", "ilacNo", "asiKaydiNo", "urunNo", aciklama, miktar, "birimFiyati") VALUES
    (2, 1, NULL, NULL, NULL, 1, 'Kedi Mamasi', 2, 300.00::MONEY),
    (3, 3, NULL, NULL, NULL, 1, 'Kedi Mamasi', 2, 300.00::MONEY);

INSERT INTO "Odeme" ("odemeNo", "faturaNo", "odemeTarihi", "odemeTutari") VALUES
    (1, 1, '2026-12-07', 200.00::MONEY),
    (2, 1, '2026-12-07', 200.00::MONEY),
    (7, 3, '2026-12-13', 600.00::MONEY);

-- 4. OTOMATİK NUMARALAR
-- Sıra numaraları örnek kayıtlarla uyumlu olacak şekilde ayarlanır.

SELECT pg_catalog.setval('public."AsiKaydi_asiKaydiNo_seq"', 1, true);

SELECT pg_catalog.setval('public."AsiTuru_asiTuruNo_seq"', 1, true);

SELECT pg_catalog.setval('public."FaturaDetay_faturaDetayNo_seq"', 3, true);

SELECT pg_catalog.setval('public."Fatura_faturaNo_seq"', 3, true);

SELECT pg_catalog.setval('public."HayvanIrki_irkNo_seq"', 4, true);

SELECT pg_catalog.setval('public."HayvanTuru_turNo_seq"', 2, true);

SELECT pg_catalog.setval('public."Hayvan_hayvanNo_seq"', 6, true);

SELECT pg_catalog.setval('public."Ilac_ilacNo_seq"', 1, true);

SELECT pg_catalog.setval('public."Kisi_kisiNo_seq"', 4, true);

SELECT pg_catalog.setval('public."Muayene_muayeneNo_seq"', 4, true);

SELECT pg_catalog.setval('public."Odeme_odemeNo_seq"', 7, true);

SELECT pg_catalog.setval('public."Randevu_randevuNo_seq"', 3, true);

SELECT pg_catalog.setval('public."Recete_receteNo_seq"', 1, true);

SELECT pg_catalog.setval('public."UrunKategori_kategoriNo_seq"', 1, true);

SELECT pg_catalog.setval('public."Urun_urunNo_seq"', 1, true);

-- 5. TETİKLEYİCİ FONKSİYONLARI

CREATE OR REPLACE FUNCTION "AsiTarihiHesapla"()
RETURNS trigger
AS $$
DECLARE
    sure INTEGER;
BEGIN
    SELECT "tekrarSuresi"
    INTO sure
    FROM "AsiTuru"
    WHERE "asiTuruNo" = NEW."asiTuruNo";

    NEW."sonrakiAsiTarihi" := NEW."asiTarihi" + sure;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "EskiFaturaTutariHesapla"()
RETURNS trigger
AS $$
DECLARE
    toplam NUMERIC;
BEGIN
    SELECT COALESCE(SUM("miktar" * "birimFiyati"::NUMERIC), 0)
    INTO toplam
    FROM "FaturaDetay"
    WHERE "faturaNo" = OLD."faturaNo";

    UPDATE "Fatura"
    SET "toplamTutar" = toplam::MONEY
    WHERE "faturaNo" = OLD."faturaNo";

    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "FaturaDurumKontrol"()
RETURNS trigger
AS $$
DECLARE
    toplamOdeme NUMERIC;
BEGIN
    SELECT COALESCE(SUM("odemeTutari"::NUMERIC), 0)
    INTO toplamOdeme
    FROM "Odeme"
    WHERE "faturaNo" = NEW."faturaNo";

    IF toplamOdeme > NEW."toplamTutar"::NUMERIC THEN
        RAISE EXCEPTION 'Odeme fatura tutarini asamaz.';
    END IF;

    IF toplamOdeme = 0 THEN
        NEW."durum" := 'Odenmedi';
    ELSIF toplamOdeme = NEW."toplamTutar"::NUMERIC THEN
        NEW."durum" := 'Odendi';
    ELSE
        NEW."durum" := 'KismenOdendi';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "FaturaTutariHesapla"()
RETURNS trigger
AS $$
DECLARE
    toplam NUMERIC;
BEGIN
    SELECT COALESCE(SUM("miktar" * "birimFiyati"::NUMERIC), 0)
    INTO toplam
    FROM "FaturaDetay"
    WHERE "faturaNo" = NEW."faturaNo";

    UPDATE "Fatura"
    SET "toplamTutar" = toplam::MONEY
    WHERE "faturaNo" = NEW."faturaNo";

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "IlacStokAzalt"()
RETURNS trigger
AS $$
BEGIN
    UPDATE "Ilac"
    SET "stokMiktari" = "stokMiktari" - NEW."miktar"
    WHERE "ilacNo" = NEW."ilacNo"
    AND "stokMiktari" >= NEW."miktar";

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Ilac stogu yetersiz.';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "IlacStokGuncelle"()
RETURNS trigger
AS $$
BEGIN
    UPDATE "Ilac"
    SET "stokMiktari" = "stokMiktari" + OLD."miktar"
    WHERE "ilacNo" = OLD."ilacNo";

    UPDATE "Ilac"
    SET "stokMiktari" = "stokMiktari" - NEW."miktar"
    WHERE "ilacNo" = NEW."ilacNo"
    AND "stokMiktari" >= NEW."miktar";

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Ilac stogu yetersiz.';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "IlacStokIade"()
RETURNS trigger
AS $$
BEGIN
    UPDATE "Ilac"
    SET "stokMiktari" = "stokMiktari" + OLD."miktar"
    WHERE "ilacNo" = OLD."ilacNo";

    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "OdemeGuncelle"()
RETURNS trigger
AS $$
BEGIN
    UPDATE "Fatura"
    SET "toplamTutar" = "toplamTutar"
    WHERE "faturaNo" = NEW."faturaNo";

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "OdemeSil"()
RETURNS trigger
AS $$
BEGIN
    UPDATE "Fatura"
    SET "toplamTutar" = "toplamTutar"
    WHERE "faturaNo" = OLD."faturaNo";

    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "RandevuCakismaKontrol"()
RETURNS trigger
AS $$
DECLARE
    sayi INTEGER;
BEGIN
    IF NEW."durum" <> 'Iptal' THEN

        SELECT COUNT(*) INTO sayi
        FROM "Randevu"
        WHERE "veterinerNo" = NEW."veterinerNo"
        AND "randevuNo" <> NEW."randevuNo"
        AND "durum" <> 'Iptal'
        AND "randevuZamani" <
            NEW."randevuZamani" + INTERVAL '30 minutes'
        AND "randevuZamani" + INTERVAL '30 minutes' >
            NEW."randevuZamani";

        IF sayi > 0 THEN
            RAISE EXCEPTION 'Randevu saatleri cakismaktadir.';
        END IF;

    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "UrunStokAzalt"()
RETURNS trigger
AS $$
BEGIN
    IF NEW."urunNo" IS NOT NULL THEN

        UPDATE "Urun"
        SET "stokMiktari" = "stokMiktari" - NEW."miktar"
        WHERE "urunNo" = NEW."urunNo"
        AND "stokMiktari" >= NEW."miktar";

        IF NOT FOUND THEN
            RAISE EXCEPTION 'Urun stogu yetersiz.';
        END IF;

    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "UrunStokGuncelle"()
RETURNS trigger
AS $$
BEGIN
    IF OLD."urunNo" IS NOT NULL THEN
        UPDATE "Urun"
        SET "stokMiktari" = "stokMiktari" + OLD."miktar"
        WHERE "urunNo" = OLD."urunNo";
    END IF;

    IF NEW."urunNo" IS NOT NULL THEN
        UPDATE "Urun"
        SET "stokMiktari" = "stokMiktari" - NEW."miktar"
        WHERE "urunNo" = NEW."urunNo"
        AND "stokMiktari" >= NEW."miktar";

        IF NOT FOUND THEN
            RAISE EXCEPTION 'Urun stogu yetersiz.';
        END IF;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION "UrunStokIade"()
RETURNS trigger
AS $$
BEGIN
    IF OLD."urunNo" IS NOT NULL THEN
        UPDATE "Urun"
        SET "stokMiktari" = "stokMiktari" + OLD."miktar"
        WHERE "urunNo" = OLD."urunNo";
    END IF;

    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

-- 6. TETİKLEYİCİLER

CREATE TRIGGER "AsiTarihiTrigger"
BEFORE INSERT OR UPDATE ON "AsiKaydi"
FOR EACH ROW
EXECUTE PROCEDURE "AsiTarihiHesapla"();

CREATE TRIGGER "EskiFaturaTutarTrigger"
AFTER DELETE OR UPDATE ON "FaturaDetay"
FOR EACH ROW
EXECUTE PROCEDURE "EskiFaturaTutariHesapla"();

CREATE TRIGGER "FaturaDurumTrigger"
BEFORE INSERT OR UPDATE ON "Fatura"
FOR EACH ROW
EXECUTE PROCEDURE "FaturaDurumKontrol"();

CREATE TRIGGER "FaturaTutarTrigger"
AFTER INSERT OR UPDATE ON "FaturaDetay"
FOR EACH ROW
EXECUTE PROCEDURE "FaturaTutariHesapla"();

CREATE TRIGGER "IlacEklemeTrigger"
BEFORE INSERT ON "ReceteDetay"
FOR EACH ROW
EXECUTE PROCEDURE "IlacStokAzalt"();

CREATE TRIGGER "IlacGuncellemeTrigger"
BEFORE UPDATE ON "ReceteDetay"
FOR EACH ROW
EXECUTE PROCEDURE "IlacStokGuncelle"();

CREATE TRIGGER "IlacSilmeTrigger"
BEFORE DELETE ON "ReceteDetay"
FOR EACH ROW
EXECUTE PROCEDURE "IlacStokIade"();

CREATE TRIGGER "OdemeGuncelleTrigger"
AFTER INSERT OR UPDATE ON "Odeme"
FOR EACH ROW
EXECUTE PROCEDURE "OdemeGuncelle"();

CREATE TRIGGER "OdemeSilmeTrigger"
AFTER DELETE OR UPDATE ON "Odeme"
FOR EACH ROW
EXECUTE PROCEDURE "OdemeSil"();

CREATE TRIGGER "RandevuCakismaTrigger"
BEFORE INSERT OR UPDATE ON "Randevu"
FOR EACH ROW
EXECUTE PROCEDURE "RandevuCakismaKontrol"();

CREATE TRIGGER "UrunEklemeTrigger"
BEFORE INSERT ON "FaturaDetay"
FOR EACH ROW
EXECUTE PROCEDURE "UrunStokAzalt"();

CREATE TRIGGER "UrunGuncellemeTrigger"
BEFORE UPDATE ON "FaturaDetay"
FOR EACH ROW
EXECUTE PROCEDURE "UrunStokGuncelle"();

CREATE TRIGGER "UrunSilmeTrigger"
BEFORE DELETE ON "FaturaDetay"
FOR EACH ROW
EXECUTE PROCEDURE "UrunStokIade"();

-- Ayni veterinerin ayni dakika icinde
-- birden fazla muayene yapmasini engeller.

CREATE UNIQUE INDEX "MuayeneZamanKontrol"
ON "Muayene" (
    "veterinerNo",
    date_trunc('minute', "muayeneZamani")
);

-- 7. EK ÖRNEK VERİLER (KURGUSAL TEST KAYITLARI)

INSERT INTO "Ilac"
("ilacAdi", "birimFiyati", "stokMiktari")
VALUES
('Ornek Ilac A', 250::MONEY, 40),
('Ornek Ilac B', 180::MONEY, 30),
('Ornek Ilac C', 350::MONEY, 25);

INSERT INTO "UrunKategori" ("kategoriAdi")
VALUES ('Aksesuar'), ('Bakim');

INSERT INTO "Urun"
("kategoriNo", "urunAdi", "birimFiyati", "stokMiktari")
VALUES
(1, 'Kopek Mamasi', 450::MONEY, 35),
(2, 'Kedi Tasmasi', 150::MONEY, 20),
(3, 'Hayvan Taragi', 200::MONEY, 25);

INSERT INTO "AsiTuru" ("asiAdi", "tekrarSuresi")
VALUES
('Ornek Asi A', 365),
('Ornek Asi B', 180);

COMMIT;
