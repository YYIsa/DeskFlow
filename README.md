# DeskFlow – Akıllı Ofis Yönetim Sistemi

Ortak çalışma alanları (coworking) için masa ve oda rezervasyonu, üyelik, akıllı oda sensörü ve arıza bildirimi yönetimini tek panelde toplayan bir **C# Windows Forms** masaüstü uygulaması.

Doğuş Üniversitesi MYO – Bilgisayar Programcılığı, **Görsel Programlama (BLP-201)** dersi projesi.

🌐 **Tanıtım sitesi:** http://deskflow.free.nf

## Özellikler

- **Giriş ekranı:** E-posta, şifre ve doğrulama kodu ile giriş.
- **Rezervasyon:** Alan türü, tarih, saat, süre ve kişi sayısına göre ücret hesabı. Kapasite ve aynı saat **çakışma** kontrolü yapılır. Saatlik, günlük (%20) ve aylık (%40) paket indirimleri ile üyelik indirimi uygulanır.
- **Üyelik ve Akıllı Ofis:** Standart, Pro ve Kurumsal üyelik; üyeliğe göre açılan ek hizmetler. Oda sensörü simülasyonu: boş kalma süresi 15 dakikayı geçince oda serbest bırakılır. **Timer** ile otomatik sensör modu vardır.
- **Arıza bildirimi:** Kullanıcı arıza bildirir ve kendi bildirimlerinin durumunu takip eder.
- **Yönetim paneli (sadece yönetici):** Kullanıcı ekleme, güncelleme, silme ve arama; arıza bildirimlerini durumuna göre filtreleme; **CSV rapor** alma.

## Kullanılan yapılar

- Nesne yönelimli tasarım: soyut `Kullanici` sınıfından türeyen `StandartUye → ProUye → KurumsalUye → Yonetici` hiyerarşisi, `virtual/override` ve çok biçimlilik.
- Olay yönelimli kodlama: Click, SelectedIndexChanged, CheckedChanged, Timer.Tick.
- `if / else if / else` ve `switch` karar yapıları; `Visible` ve `Enabled` özelliklerinin duruma göre değişmesi.
- `try-catch` ile hatalı girişlerin yakalanması (FormatException, OverflowException, ArgumentException, IOException).
- `DataTable` ve `DataView` ile veri tutma ve filtreleme; XML dosyasına kalıcı kayıt.

## Çalıştırma

1. `DeskFlow.sln` dosyasını **Visual Studio 2022** ile açın (.NET Framework 4.7.2).
2. **Build → Rebuild Solution**, ardından **F5**.

Kullanıcı ve bildirim verileri `DeskFlow/bin/Debug` klasöründeki `kullanicilar.xml` ve `bildirimler.xml` dosyalarında tutulur.
