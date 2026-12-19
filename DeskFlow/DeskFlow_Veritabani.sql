CREATE DATABASE IF NOT EXISTS deskflow CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE deskflow;

CREATE TABLE IF NOT EXISTS pozisyonlar (
    pozisyon_id INT AUTO_INCREMENT PRIMARY KEY,
    pozisyon_adi VARCHAR(30) NOT NULL UNIQUE,
    seviye TINYINT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS alan_turleri (
    alan_turu_id INT AUTO_INCREMENT PRIMARY KEY,
    tur_adi VARCHAR(50) NOT NULL UNIQUE,
    kapasite INT NOT NULL,
    min_pozisyon_id INT NOT NULL,
    FOREIGN KEY (min_pozisyon_id) REFERENCES pozisyonlar (pozisyon_id)
);

CREATE TABLE IF NOT EXISTS alanlar (
    alan_id INT AUTO_INCREMENT PRIMARY KEY,
    alan_adi VARCHAR(60) NOT NULL UNIQUE,
    alan_turu_id INT NOT NULL,
    kat TINYINT NOT NULL,
    aktif_mi BOOLEAN NOT NULL DEFAULT TRUE,
    FOREIGN KEY (alan_turu_id) REFERENCES alan_turleri (alan_turu_id)
);

CREATE TABLE IF NOT EXISTS kullanicilar (
    Eposta VARCHAR(100) PRIMARY KEY,
    AdSoyad VARCHAR(100) NOT NULL,
    Sifre VARCHAR(50) NOT NULL,
    Rol VARCHAR(30) NOT NULL
);

CREATE TABLE IF NOT EXISTS bildirimler (
    No INT PRIMARY KEY,
    Tarih DATETIME NOT NULL,
    Gonderen VARCHAR(100) NOT NULL,
    Konum VARCHAR(100) NOT NULL,
    Tur VARCHAR(50) NOT NULL,
    Oncelik VARCHAR(10) NOT NULL,
    Aciklama TEXT NOT NULL,
    Durum VARCHAR(20) NOT NULL
);

DROP TABLE IF EXISTS rezervasyonlar;

CREATE TABLE rezervasyonlar (
    No INT AUTO_INCREMENT PRIMARY KEY,
    Eposta VARCHAR(100) NOT NULL,
    Tarih DATE NOT NULL,
    Saat VARCHAR(5) NOT NULL,
    Sure INT NOT NULL,
    Alan VARCHAR(60) NOT NULL,
    Kisi INT NOT NULL,
    Durum VARCHAR(20) NOT NULL
);

INSERT IGNORE INTO pozisyonlar (pozisyon_id, pozisyon_adi, seviye) VALUES
    (1, 'Çalışan', 1),
    (2, 'Kıdemli Çalışan', 2),
    (3, 'Takım Lideri', 3),
    (4, 'Admin', 4);

INSERT IGNORE INTO alan_turleri (alan_turu_id, tur_adi, kapasite, min_pozisyon_id) VALUES
    (1, 'Sessiz Bölge Masası', 1, 1),
    (2, 'Açık Alan Masası', 1, 1),
    (3, 'Toplantı Odası', 8, 1),
    (4, 'Podcast Odası', 3, 2);

INSERT IGNORE INTO alanlar (alan_id, alan_adi, alan_turu_id, kat) VALUES
    (1, 'Sessiz Bölge - Masa S01', 1, 2),
    (2, 'Sessiz Bölge - Masa S02', 1, 2),
    (3, 'Açık Alan - Masa A01', 2, 1),
    (4, 'Açık Alan - Masa A02', 2, 1),
    (5, 'Toplantı Odası - Mavi', 3, 3),
    (6, 'Toplantı Odası - Lacivert', 3, 3),
    (7, 'Podcast Odası - Stüdyo 1', 4, 1),
    (8, 'Sessiz Bölge - Masa S12', 1, 2);

INSERT IGNORE INTO kullanicilar VALUES
    ('admin@deskflow.com', 'Yusuf Dogan', 'admin', 'Admin'),
    ('uye@deskflow.com', 'Mehmet Kaya', '1234', 'Çalışan'),
    ('ahmtarif@deskflow.com', 'Ahmet Arif', '1111', 'Kıdemli Çalışan'),
    ('chtsitkitrnccanimbenim@deskflow.com', 'Cahit Sitki Taranci', '2222', 'Takım Lideri');

INSERT IGNORE INTO bildirimler VALUES
    (1, '2026-12-12 10:15', 'uye@deskflow.com', 'Toplantı Odası - Mavi', 'Klima / Isıtma', 'Orta',
     'Klima çalışmıyor, oda çok sıcak. Toplantı sırasında kapıyı açık tutmak zorunda kaldık.', 'Açık'),
    (2, '2026-12-13 14:40', 'ahmtarif@deskflow.com', 'Sessiz Bölge - Masa S12', 'Mobilya', 'Düşük',
     'Sandalyenin yükseklik ayarı bozuk, sürekli aşağı iniyor.', 'Çözüldü');

INSERT INTO rezervasyonlar (Eposta, Tarih, Saat, Sure, Alan, Kisi, Durum) VALUES
    ('uye@deskflow.com', '2026-12-17', '10:00', 2, 'Toplantı Odası', 6, 'Onaylandı'),
    ('ahmtarif@deskflow.com', '2026-12-17', '09:00', 8, 'Sessiz Bölge Masası', 1, 'Onaylandı');

CREATE USER IF NOT EXISTS 'deskflow'@'localhost' IDENTIFIED BY 'DfEOXvYn853Rd6LO9';
GRANT SELECT, INSERT, UPDATE, DELETE ON deskflow.* TO 'deskflow'@'localhost';
