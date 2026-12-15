# DeskFlow – Akıllı Ofis Yönetim Sistemi

Bir şirketin kendi ofisi için masa ve oda rezervasyonu, pozisyona göre yetki, akıllı oda sensörü ve arıza bildirimi yönetimini tek panelde toplayan bir **C# Windows Forms** masaüstü uygulaması.

Doğuş Üniversitesi MYO – Bilgisayar Programcılığı, **Görsel Programlama (BLP-201)** dersi projesi.

🌐 **Tanıtım sitesi:** http://deskflow.free.nf

## Özellikler

- **Giriş ekranı:** E-posta, şifre ve doğrulama kodu ile giriş.
- **Rezervasyon:** Alan türü, tarih, saat, süre ve kişi sayısı seçilir. Program o saat aralığının **boş olup olmadığını** kontrol eder; boşsa rezervasyonu hemen yapar. Kapasite ve pozisyon yetkisi de kontrol edilir. Para/ücret yoktur.
- **Ekipman ve Akıllı Ofis:** Pozisyona göre açılan ekipmanlar: Çalışan masa ve toplantı odası; Kıdemli Çalışan + podcast/prodüksiyon odası, monitör, dolap, projektör; Takım Lideri + kahve servisi ve otopark; Admin hepsi. Oda sensörü simülasyonu: boş kalma süresi 15 dakikayı geçince oda serbest bırakılır. **Timer** ile otomatik sensör modu vardır.
- **Arıza bildirimi:** Kullanıcı arıza bildirir ve kendi bildirimlerinin durumunu takip eder.
- **Yönetim paneli (sadece Admin):** Kullanıcı ekleme, güncelleme, silme ve arama; arıza bildirimlerini durumuna göre filtreleme; **CSV rapor** alma.

## Kullanılan yapılar

- Nesne yönelimli tasarım: soyut `Kullanici` sınıfından türeyen `Calisan → KidemliCalisan → TakimLideri → Yonetici (Admin)` hiyerarşisi, `virtual/override` ve çok biçimlilik.
- Olay yönelimli kodlama: Click, SelectedIndexChanged, CheckedChanged, Timer.Tick.
- `if / else if / else` ve `switch` karar yapıları; `Visible` ve `Enabled` özelliklerinin duruma göre değişmesi.
- `try-catch` ile hatalı girişlerin yakalanması (FormatException, OverflowException, ArgumentException, IOException).
- `DataTable` ve `DataView` ile veri tutma ve filtreleme; MySQL veritabanına kalıcı kayıt.

## Çalıştırma

1. `DeskFlow.sln` dosyasını **Visual Studio 2022** ile açın (.NET Framework 4.7.2).
2. **Build → Rebuild Solution**, ardından **F5**.

Veriler MySQL'deki `deskflow` veritabanında tutulur. İlk çalıştırmadan önce `DeskFlow/DeskFlow_Veritabani.sql` dosyasını MySQL Workbench'te root ile çalıştırın.
