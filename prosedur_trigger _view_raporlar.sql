-- 1. ELO PUANI GUNCELLEME PROCEDURE
CREATE OR ALTER PROCEDURE ELO_Guncelle
    @MacID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE O
    SET ELO_puani =
        CASE
            WHEN MO.Sonuc = 'Kazandi'
                THEN O.ELO_puani + 25

            WHEN MO.Sonuc = 'Kaybetti' THEN
                CASE
                    WHEN O.ELO_puani >= 25
                        THEN O.ELO_puani - 25
                    ELSE 0
                END
        END
    FROM Oyuncu O
    INNER JOIN MacOyuncu MO
        ON O.Oyuncu_id = MO.Oyuncu_id
    WHERE MO.Mac_id = @MacID
      AND MO.Sonuc IN ('Kazandi', 'Kaybetti');
END;
GO

-- 2. MAC OYUNCU KONTROL TRIGGER
-- Bir maca en fazla 5 oyuncu eklenebilir.

CREATE OR ALTER TRIGGER trg_MacOyuncu_Kontrol
ON MacOyuncu
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT Mac_id
        FROM MacOyuncu
        GROUP BY Mac_id
        HAVING COUNT(*) > 5
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50002,
        'Bir maca en fazla 5 oyuncu eklenebilir!', 1;
    END
END;
GO

-- 3. HILE SUPHESI TESPIT TRIGGER
-- 20 veya daha fazla oldurme yapan oyuncuyu otomatik olarak sikayet tablosuna ekler.


CREATE OR ALTER TRIGGER trg_Hile_Tespit
ON MacOyuncu
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Sikayet
        (Sikayet_eden_id, Sikayet_edilen_id, Sebep, Tarih, Durum)
    SELECT
        1,
        Oyuncu_id,
        'Otomatik hile supheleri',
        CAST(GETDATE() AS DATE),
        'Inceleniyor'
    FROM inserted
    WHERE Öldurme >= 20;
END;
GO

-- 4. ANLIK OYUNCU SIRALAMASI VIEW
-- Oyunculari ELO puanina gore siralar.

CREATE OR ALTER VIEW vw_AnlikSiralama AS
SELECT
    ROW_NUMBER() OVER (ORDER BY ELO_puani DESC) AS Sira,
    Oyuncu_id,
    Kullanici_adi,
    ELO_puani,
    Seviye
FROM Oyuncu;
GO

-- 5. OYUNCU - KARAKTER - ENVANTER JOIN
-- Oyuncularin karakterlerini ve esyalarini listeler.

SELECT
    O.Kullanici_adi,
    K.Karakter_adi,
    K.Sinif,
    K.Level,
    E.Esya_adi,
    E.Nadirlik,
    E.Adet
FROM Oyuncu O
INNER JOIN Karakter K
    ON O.Oyuncu_id = K.Oyuncu_id
INNER JOIN Envanter E
    ON K.Karakter_id = E.Karakter_id
ORDER BY O.Kullanici_adi;
GO


-- 6. OYUNCU - MAC - SUNUCU JOIN
-- Oyuncularin mac performanslarini listeler.

SELECT
    O.Kullanici_adi,
    M.Mac_id,
    S.Sunucu_adi,
    MO.Öldurme,
    MO.Ölum,
    MO.Asist,
    MO.Sonuc
FROM Oyuncu O
INNER JOIN MacOyuncu MO
    ON O.Oyuncu_id = MO.Oyuncu_id
INNER JOIN Mac M
    ON MO.Mac_id = M.Mac_id
INNER JOIN Sunucu S
    ON M.Sunucu_id = S.Sunucu_id
ORDER BY M.Mac_id, O.Kullanici_adi;
GO

-- 7. OYUNCU PERFORMANS RAPORU
-- Oyuncularin toplam performansini hesaplar.

SELECT
    O.Kullanici_adi,
    COUNT(MO.Mac_id) AS Oynanan_Mac,
    SUM(MO.Öldurme) AS Toplam_Oldurme,
    SUM(MO.Ölum) AS Toplam_Olum,
    SUM(MO.Asist) AS Toplam_Asist,
    SUM(CASE
        WHEN MO.Sonuc = 'Kazandi' THEN 1
        ELSE 0
    END) AS Galibiyet,
    SUM(CASE
        WHEN MO.Sonuc = 'Kaybetti' THEN 1
        ELSE 0
    END) AS Maglubiyet
FROM Oyuncu O
INNER JOIN MacOyuncu MO
    ON O.Oyuncu_id = MO.Oyuncu_id
GROUP BY O.Oyuncu_id, O.Kullanici_adi
ORDER BY Toplam_Oldurme DESC;
GO

-- 8. TURNUVA VE KAZANAN OYUNCU RAPORU
-- Turnuvalari ve kazanan oyunculari listeler.

SELECT
    T.Turnuva_adi,
    T.Odul_Havuzu,
    T.Baslangic_Tarihi,
    O.Kullanici_adi AS Kazanan_Oyuncu
FROM Turnuva T
LEFT JOIN Oyuncu O
    ON T.Kazanan_Oyuncu_id = O.Oyuncu_id
ORDER BY T.Baslangic_Tarihi;
GO


-- 9. SUNUCU DOLULUK RAPORU
-- Sunucularin kapasite ve doluluk oranlarini hesaplar.

SELECT
    Sunucu_adi,
    Bolge,
    Maks_oyuncu,
    Aktif_oyuncu,
    Maks_oyuncu - Aktif_oyuncu AS Bos_Kapasite,
    CAST(
        (Aktif_oyuncu * 100.0) / Maks_oyuncu
        AS DECIMAL(5,2)
    ) AS Doluluk_Orani
FROM Sunucu
ORDER BY Doluluk_Orani DESC;
Go