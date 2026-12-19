# DeskFlow - Akıllı Ofis Yönetim Sistemi

DeskFlow, bir şirketin kendi ofisinde masa ve oda rezervasyonu, arıza bildirimi ve kullanıcı yönetimi için yazdığım bir Windows Forms uygulaması. Doğuş Üniversitesi MYO Bilgisayar Programcılığı bölümünde Görsel Programlama (BLP-201) dersi için hazırlandı.

Tanıtım sitesi: http://deskflow.free.nf

## Neler yapılabiliyor

Kullanıcı e-posta, şifre ve ekrandaki doğrulama koduyla giriş yapıyor. Rezervasyon ekranında alan türü, tarih, saat, süre ve kişi sayısı seçiliyor; seçilen saat boşsa rezervasyon hemen kaydediliyor, doluysa uyarı veriliyor. Kapasite ve pozisyon yetkisi de burada kontrol ediliyor.

Akıllı ofis ekranında pozisyona göre ekipman istenebiliyor (Kıdemli Çalışan ve üstü monitör, dolap, projektör; Takım Lideri ve üstü kahve servisi ve otopark). Oda sensörü elle ya da Timer ile otomatik simüle ediliyor, oda 15 dakikadan uzun boş kalırsa serbest bırakılıyor.

Çalışanlar arıza bildirip kendi bildirimlerini takip edebiliyor. Admin yönetim panelinden kullanıcı ekleyip silebiliyor, bildirimleri durumuna göre filtreleyip CSV olarak rapor alabiliyor.

## Teknik

Kullanıcı rolleri soyut `Kullanici` sınıfından türeyen Calisan, KidemliCalisan, TakimLideri ve Yonetici sınıflarıyla tutuluyor, yetkiler bu sınıflarda override ediliyor. Veriler MySQL'de saklanıyor, ekranlarda DataTable ve DataView ile gösteriliyor.

## Çalıştırma

Önce `DeskFlow/DeskFlow_Veritabani.sql` dosyasını MySQL Workbench'te root kullanıcısıyla çalıştırın, gerekli tablolar ve örnek veriler oluşur. Sonra `DeskFlow.sln` dosyasını Visual Studio 2022 ile açıp (.NET Framework 4.7.2) F5 ile başlatabilirsiniz.
