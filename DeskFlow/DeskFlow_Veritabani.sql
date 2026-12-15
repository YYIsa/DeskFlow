CREATE DATABASE IF NOT EXISTS deskflow CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE deskflow;

CREATE TABLE IF NOT EXISTS kullanicilar (
    Eposta  VARCHAR(100) PRIMARY KEY,
    AdSoyad VARCHAR(100) NOT NULL,
    Sifre   VARCHAR(50)  NOT NULL,
    Rol     VARCHAR(30)  NOT NULL
);

CREATE TABLE IF NOT EXISTS bildirimler (
    No       INT PRIMARY KEY,
    Tarih    DATETIME     NOT NULL,
    Gonderen VARCHAR(100) NOT NULL,
    Konum    VARCHAR(100) NOT NULL,
    Tur      VARCHAR(50)  NOT NULL,
    Oncelik  VARCHAR(10)  NOT NULL,
    Aciklama TEXT         NOT NULL,
    Durum    VARCHAR(20)  NOT NULL
);

DROP TABLE IF EXISTS rezervasyonlar;

CREATE TABLE rezervasyonlar (
    No     INT AUTO_INCREMENT PRIMARY KEY,
    Eposta VARCHAR(100) NOT NULL,
    Tarih  DATE         NOT NULL,
    Saat   VARCHAR(5)   NOT NULL,
    Sure   INT          NOT NULL,
    Alan   VARCHAR(60)  NOT NULL,
    Kisi   INT          NOT NULL,
    Durum  VARCHAR(20)  NOT NULL
);

DROP TABLE IF EXISTS rezervasyonlar;

CREATE TABLE rezervasyonlar (
    No     INT AUTO_INCREMENT PRIMARY KEY,
    Eposta VARCHAR(100) NOT NULL,
    Tarih  DATE         NOT NULL,
    Saat   VARCHAR(5)   NOT NULL,
    Sure   INT          NOT NULL,
    Alan   VARCHAR(60)  NOT NULL,
    Kisi   INT          NOT NULL,
    Durum  VARCHAR(20)  NOT NULL
);

INSERT IGNORE INTO kullanicilar VALUES
    ('admin@deskflow.com',                  'Yusuf Dogan',         'admin', 'Admin'),
    ('uye@deskflow.com',                    'Mehmet Kaya',         '1234',  'Çalışan'),
    ('ahmtarif@deskflow.com',               'Ahmet Arif',          '1111',  'Kıdemli Çalışan'),
    ('chtsitkitrnccanimbenim@deskflow.com', 'Cahit Sitki Taranci', '2222',  'Takım Lideri');

UPDATE kullanicilar SET Rol = 'Admin'           WHERE Rol = 'Ofis Yöneticisi';
UPDATE kullanicilar SET Rol = 'Takım Lideri'    WHERE Rol = 'Kurumsal Üye';
UPDATE kullanicilar SET Rol = 'Kıdemli Çalışan' WHERE Rol = 'Pro Üye';
UPDATE kullanicilar SET Rol = 'Çalışan'         WHERE Rol = 'Standart Üye';

INSERT IGNORE INTO bildirimler VALUES
    (1, '2026-12-12 10:15', 'uye@deskflow.com', 'Toplantı Odası - Mavi', 'Klima / Isıtma', 'Orta',
     'Klima çalışmıyor, oda çok sıcak. Toplantı sırasında kapıyı açık tutmak zorunda kaldık.', 'Açık'),
    (2, '2026-12-13 14:40', 'zeynep@deskflow.com', 'Sessiz Bölge - Masa 12', 'Mobilya', 'Düşük',
     'Sandalyenin yükseklik ayarı bozuk, sürekli aşağı iniyor.', 'Çözüldü');

INSERT INTO rezervasyonlar (Eposta, Tarih, Saat, Sure, Alan, Kisi, Durum) VALUES
    ('uye@deskflow.com',      '2026-12-17', '10:00', 2, 'Toplantı Odası', 6, 'Onaylandı'),
    ('ahmtarif@deskflow.com', '2026-12-17', '09:00', 8, 'Sessiz Bölge Masası', 1, 'Onaylandı');

CREATE USER IF NOT EXISTS 'deskflow'@'localhost' IDENTIFIED BY 'DfEOXvYn853Rd6LO9';
GRANT SELECT, INSERT, UPDATE, DELETE ON deskflow.* TO 'deskflow'@'localhost';
GRANT SELECT ON deskflow_db.* TO 'deskflow'@'localhost';
