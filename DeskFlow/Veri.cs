using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DeskFlow
{
    public static class Veri
    {
        public static Kullanici Aktif = null;

        public static string BaglantiCumlesi = "Server=localhost;Database=deskflow;Uid=deskflow;Pwd=DfEOXvYn853Rd6LO9;CharSet=utf8mb4;";

        public static string[] AlanTurleri = Liste("SELECT GROUP_CONCAT(tur_adi ORDER BY alan_turu_id SEPARATOR '|') FROM deskflow_db.alan_turleri");
        public static string[] AlanKapasiteleri = Liste("SELECT GROUP_CONCAT(kapasite ORDER BY alan_turu_id SEPARATOR '|') FROM deskflow_db.alan_turleri");
        public static string[] AlanSeviyeleri = Liste("SELECT GROUP_CONCAT(p.seviye ORDER BY t.alan_turu_id SEPARATOR '|') FROM deskflow_db.alan_turleri t "
                                                    + "JOIN deskflow_db.pozisyonlar p ON p.pozisyon_id = t.min_pozisyon_id");
        public static string[] Odalar = Liste("SELECT GROUP_CONCAT(alan_adi ORDER BY alan_id SEPARATOR '|') FROM deskflow_db.alanlar WHERE aktif_mi = TRUE");
        public static string[] Roller = Liste("SELECT GROUP_CONCAT(pozisyon_adi ORDER BY seviye SEPARATOR '|') FROM deskflow_db.pozisyonlar");

        public static DataTable Kullanicilar = KullaniciTablosu();

        public static DataTable Bildirimler = BildirimTablosu();
        public static int BildirimNo = SonBildirimNo();

        static string[] Liste(string sorgu)
        {
            MySqlConnection baglanti = new MySqlConnection(BaglantiCumlesi);
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            try
            {
                baglanti.Open();
                object sonuc = komut.ExecuteScalar();
                if (sonuc == null || sonuc == DBNull.Value)
                {
                    return new string[0];
                }
                return sonuc.ToString().Split('|');
            }
            catch (MySqlException ex)
            {
                Uyar("deskflow_db okunamadı. Önce DeskFlow_VeriTabani.sql çalıştırılmalı.\r\n\r\n" + ex.Message);
                return new string[0];
            }
            finally
            {
                baglanti.Close();
            }
        }

        static DataTable KullaniciTablosu()
        {
            DataTable tablo = new DataTable("Kullanicilar");
            tablo.Columns.Add("AdSoyad");
            tablo.Columns.Add("Eposta");
            tablo.Columns.Add("Sifre");
            tablo.Columns.Add("Rol");
            tablo.PrimaryKey = new DataColumn[] { tablo.Columns["Eposta"] };

            Doldur(tablo, "SELECT AdSoyad, Eposta, Sifre, Rol FROM kullanicilar");
            return tablo;
        }

        static DataTable BildirimTablosu()
        {
            DataTable tablo = new DataTable("Bildirimler");
            tablo.Columns.Add("No", typeof(int));
            tablo.Columns.Add("Tarih", typeof(DateTime));
            tablo.Columns.Add("Gonderen");
            tablo.Columns.Add("Konum");
            tablo.Columns.Add("Tur");
            tablo.Columns.Add("Oncelik");
            tablo.Columns.Add("Aciklama");
            tablo.Columns.Add("Durum");
            tablo.PrimaryKey = new DataColumn[] { tablo.Columns["No"] };

            Doldur(tablo, "SELECT No, Tarih, Gonderen, Konum, Tur, Oncelik, Aciklama, Durum FROM bildirimler ORDER BY No");
            return tablo;
        }

        static void Doldur(DataTable tablo, string sorgu)
        {
            try
            {
                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, BaglantiCumlesi);
                tablo.Clear();
                adaptor.Fill(tablo);
            }
            catch (MySqlException ex)
            {
                Uyar("Veritabanına bağlanılamadı. MySQL çalışıyor mu?\r\n\r\n" + ex.Message);
            }
        }

        public static void KullanicilariYenile()
        {
            Doldur(Kullanicilar, "SELECT AdSoyad, Eposta, Sifre, Rol FROM kullanicilar");
        }

        public static void BildirimleriYenile()
        {
            Doldur(Bildirimler, "SELECT No, Tarih, Gonderen, Konum, Tur, Oncelik, Aciklama, Durum FROM bildirimler ORDER BY No");
        }

        public static bool Calistir(MySqlCommand komut)
        {
            MySqlConnection baglanti = new MySqlConnection(BaglantiCumlesi);
            komut.Connection = baglanti;
            try
            {
                baglanti.Open();
                komut.ExecuteNonQuery();
                return true;
            }
            catch (MySqlException ex)
            {
                Uyar("Veritabanı hatası:\r\n" + ex.Message);
                return false;
            }
            finally
            {
                baglanti.Close();
            }
        }

        static int SonBildirimNo()
        {
            int enBuyuk = 0;
            for (int i = 0; i < Bildirimler.Rows.Count; i++)
            {
                int no = Convert.ToInt32(Bildirimler.Rows[i]["No"]);
                if (no > enBuyuk)
                {
                    enBuyuk = no;
                }
            }
            return enBuyuk;
        }

        public static int AcikBildirimSayisi()
        {
            int sayac = 0;
            int i = 0;
            while (i < Bildirimler.Rows.Count)
            {
                if (Bildirimler.Rows[i]["Durum"].ToString() == "Açık")
                {
                    sayac++;
                }
                i++;
            }
            return sayac;
        }

        public static void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
