using System.Data;
using System.IO;
using System.Windows.Forms;

namespace DeskFlow
{
    internal static class Veri
    {
        public static string[] AlanTurleri =
        {
            "Sessiz Bölge Masası (1 kişi)",
            "Açık Alan Masası (1 kişi)",
            "Toplantı Odası (en fazla 8 kişi)",
            "Podcast Odası (en fazla 3 kişi)"
        };

        public static string[] BaslangicSaatleri =
        {
            "08:00", "09:00", "10:00", "11:00", "12:00", "13:00",
            "14:00", "15:00", "16:00", "17:00", "18:00", "19:00"
        };

        public static string[] Odalar =
        {
            "Toplantı Odası - Mavi",
            "Toplantı Odası - Lacivert",
            "Podcast Odası - Stüdyo 1",
            "Sessiz Bölge - Masa 12"
        };

        public static string[] Roller = { "Standart Üye", "Pro Üye", "Kurumsal Üye", "Ofis Yöneticisi" };

        public static string[] ArizaTurleri = { "Elektrik", "İnternet / Wi-Fi", "Klima / Isıtma", "Mobilya", "Temizlik", "Diğer" };

        public static Kullanici Aktif = null;

        static string kullaniciDosyasi = Path.Combine(Application.StartupPath, "kullanicilar.xml");
        static string bildirimDosyasi = Path.Combine(Application.StartupPath, "bildirimler.xml");

        public static DataTable Kullanicilar = KullaniciTablosu();

        public static DataTable Bildirimler = BildirimTablosu();
        public static int BildirimNo = SonBildirimNo();

        static DataTable KullaniciTablosu()
        {
            DataTable tablo = new DataTable("Kullanicilar");
            tablo.Columns.Add("AdSoyad");
            tablo.Columns.Add("Eposta");
            tablo.Columns.Add("Sifre");
            tablo.Columns.Add("Rol");
            tablo.PrimaryKey = new DataColumn[] { tablo.Columns["Eposta"] };

            if (File.Exists(kullaniciDosyasi))
            {
                tablo.ReadXml(kullaniciDosyasi);
                return tablo;
            }

            tablo.Rows.Add("Ayşe Demir", "admin@deskflow.com", "admin", "Ofis Yöneticisi");
            tablo.Rows.Add("Mehmet Kaya", "uye@deskflow.com", "1234", "Standart Üye");
            tablo.Rows.Add("Zeynep Arslan", "zeynep@deskflow.com", "1111", "Pro Üye");
            tablo.Rows.Add("Can Yılmaz", "can@deskflow.com", "2222", "Kurumsal Üye");
            return tablo;
        }

        static DataTable BildirimTablosu()
        {
            DataTable tablo = new DataTable("Bildirimler");
            tablo.Columns.Add("No", typeof(int));
            tablo.Columns.Add("Tarih");
            tablo.Columns.Add("Gonderen");
            tablo.Columns.Add("Konum");
            tablo.Columns.Add("Tur");
            tablo.Columns.Add("Oncelik");
            tablo.Columns.Add("Aciklama");
            tablo.Columns.Add("Durum");
            tablo.Columns.Add("Ozet", typeof(string), "'#' + No + ' [' + Oncelik + '] ' + Konum + ' - ' + Tur + ' | ' + Durum");
            tablo.PrimaryKey = new DataColumn[] { tablo.Columns["No"] };

            if (File.Exists(bildirimDosyasi))
            {
                tablo.ReadXml(bildirimDosyasi);
                return tablo;
            }

            tablo.Rows.Add(1, "12.12.2026 10:15", "uye@deskflow.com", "Toplantı Odası - Mavi", "Klima / Isıtma", "Orta",
                "Klima çalışmıyor, oda çok sıcak. Toplantı sırasında kapıyı açık tutmak zorunda kaldık.", "Açık");
            tablo.Rows.Add(2, "13.12.2026 14:40", "zeynep@deskflow.com", "Sessiz Bölge - Masa 12", "Mobilya", "Düşük",
                "Sandalyenin yükseklik ayarı bozuk, sürekli aşağı iniyor.", "Çözüldü");
            return tablo;
        }

        static int SonBildirimNo()
        {
            int enBuyuk = 0;
            foreach (DataRow satir in Bildirimler.Rows)
            {
                int no = (int)satir["No"];
                if (no > enBuyuk)
                {
                    enBuyuk = no;
                }
            }
            return enBuyuk;
        }

        public static void Kaydet()
        {
            Kullanicilar.WriteXml(kullaniciDosyasi);
            Bildirimler.WriteXml(bildirimDosyasi);
        }

        public static int AcikBildirimSayisi()
        {
            return Bildirimler.Select("Durum = 'Açık'").Length;
        }

        public static void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
