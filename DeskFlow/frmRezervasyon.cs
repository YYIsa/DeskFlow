using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DeskFlow
{
    public partial class frmRezervasyon : Form
    {
        int rezervasyonSayisi = 0;
        int doluoda = 0;

        public frmRezervasyon()
        {
            InitializeComponent();
        }

        private void frmRezervasyon_Load(object sender, EventArgs e)
        {
            cmb_AlanTuru.Items.AddRange(Veri.AlanTurleri);
            lbl_Kullanici.Text = Veri.Aktif.AdSoyad + " (" + Veri.Aktif.RolAdi + ")";
            dtp_Tarih.MinDate = DateTime.Today;
            lbl_Pozisyon.Text = Veri.Aktif.RolAdi;
            YetkiBilgisiYaz();

            RezervasyonlariYukle();

            if (Veri.Aktif.YonetimPaneliGirebilir)
            {
                btn_Iptal.Visible = true;
            }
            else
            {
                btn_Iptal.Visible = false;
            }
        }

        private void RezervasyonlariYukle()
        {
            dgv_Rezervasyonlar.Rows.Clear();
            rezervasyonSayisi = 0;
            doluoda = 0;

            MySqlConnection baglanti = new MySqlConnection(Veri.BaglantiCumlesi);
            MySqlCommand komut = new MySqlCommand("SELECT r.*, k.AdSoyad FROM rezervasyonlar r "
                                                + "LEFT JOIN kullanicilar k ON k.Eposta = r.Eposta ORDER BY r.Tarih, r.Saat", baglanti);
            try
            {
                baglanti.Open();
                MySqlDataReader okuyucu = komut.ExecuteReader();
                while (okuyucu.Read())
                {
                    string alan = okuyucu["Alan"].ToString();
                    string durum = okuyucu["Durum"].ToString();
                    string tarih = Convert.ToDateTime(okuyucu["Tarih"]).ToShortDateString();

                    string calisan = okuyucu["AdSoyad"].ToString();
                    if (calisan == "")
                    {
                        calisan = okuyucu["Eposta"].ToString();
                    }

                    dgv_Rezervasyonlar.Rows.Add(tarih, okuyucu["Saat"], alan, okuyucu["Kisi"], okuyucu["Sure"] + " saat",
                        calisan, durum, okuyucu["No"]);

                    if (durum != "İptal")
                    {
                        rezervasyonSayisi++;
                        if (alan.StartsWith("Toplantı") || alan.StartsWith("Podcast"))
                        {
                            doluoda++;
                        }
                    }
                }
                okuyucu.Close();
            }
            catch (MySqlException ex)
            {
                Veri.Uyar("Rezervasyonlar okunamadı:\r\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }

            dgv_Rezervasyonlar.ClearSelection();
            SayilariYaz();
        }

        private void SayilariYaz()
        {
            lbl_RezSayisi.Text = rezervasyonSayisi.ToString();
            lbl_Doluluk.Text = "%" + (rezervasyonSayisi * 100 / 12);
            lbl_BosOda.Text = (4 - doluoda).ToString();
        }

        private void DurumYaz(string yazi, Color zemin, Color renk)
        {
            lbl_Durum.Text = yazi;
            lbl_Durum.BackColor = zemin;
            lbl_Durum.ForeColor = renk;
        }

        private void YetkiBilgisiYaz()
        {
            string yetki = Veri.Aktif.HizmetAciklamasi() + "\r\n\r\n";
            if (Veri.Aktif.PodcastOdasiKullanabilir)
            {
                yetki += "Podcast / prodüksiyon odasını ayırabilirsiniz.";
            }
            else
            {
                yetki += "Podcast / prodüksiyon odası Kıdemli Çalışan ve üstüne açıktır.";
            }
            yetki += "\r\nSeçtiğiniz saat boşsa rezervasyon hemen yapılır.";
            lbl_YetkiBilgi.Text = yetki;
        }

        private void Girdi_Degisti(object sender, EventArgs e)
        {
            lbl_Sonuc.Text = "-";
            DurumYaz("Kontrol edilmedi", Color.WhiteSmoke, Color.Black);
        }

        private void cmb_AlanTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_AlanTuru.SelectedIndex == -1)
            {
                return;
            }

            if (Veri.AlanKapasiteleri[cmb_AlanTuru.SelectedIndex] == "1")
            {
                txtb_KisiSayisi.Text = "1";
                txtb_KisiSayisi.Enabled = false;
            }
            else
            {
                txtb_KisiSayisi.Text = "";
                txtb_KisiSayisi.Enabled = true;
            }

            int gereken = Convert.ToInt32(Veri.AlanSeviyeleri[cmb_AlanTuru.SelectedIndex]);
            if (Veri.Aktif.Seviye < gereken)
            {
                lbl_DurumCubugu.Text = cmb_AlanTuru.Text + " pozisyonunuza kapalı (" + Veri.Roller[gereken - 1] + " ve üstü).";
            }
            else
            {
                lbl_DurumCubugu.Text = "Sistem hazır.";
            }

            Girdi_Degisti(sender, e);
        }

        private bool SaatBosMu(int baslangic, int bitis)
        {
            MySqlConnection baglanti = new MySqlConnection(Veri.BaglantiCumlesi);
            MySqlCommand komut = new MySqlCommand("SELECT COUNT(*) FROM rezervasyonlar "
                                                + "WHERE Tarih = @tarih AND Alan = @alan AND Durum <> 'İptal' "
                                                + "AND CAST(LEFT(Saat, 2) AS UNSIGNED) < @bitis "
                                                + "AND CAST(LEFT(Saat, 2) AS UNSIGNED) + Sure > @baslangic", baglanti);
            komut.Parameters.AddWithValue("@tarih", dtp_Tarih.Value.Date);
            komut.Parameters.AddWithValue("@alan", cmb_AlanTuru.Text);
            komut.Parameters.AddWithValue("@baslangic", baslangic);
            komut.Parameters.AddWithValue("@bitis", bitis);
            try
            {
                baglanti.Open();
                int cakisan = Convert.ToInt32(komut.ExecuteScalar());
                return cakisan == 0;
            }
            catch (MySqlException ex)
            {
                Veri.Uyar("Uygunluk kontrol edilemedi:\r\n" + ex.Message);
                return false;
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btn_KontrolEt_Click(object sender, EventArgs e)
        {
            if (cmb_AlanTuru.SelectedIndex == -1 || cmb_Saat.SelectedIndex == -1)
            {
                Veri.Uyar("Alan türü ve saat seçin.");
                return;
            }

            int secilen = cmb_AlanTuru.SelectedIndex;
            int gerekenSeviye = Convert.ToInt32(Veri.AlanSeviyeleri[secilen]);
            if (Veri.Aktif.Seviye < gerekenSeviye)
            {
                MessageBox.Show(cmb_AlanTuru.Text + " sadece " + Veri.Roller[gerekenSeviye - 1] + " ve üstü pozisyonlar içindir.\r\n"
                              + "Pozisyonunuz: " + Veri.Aktif.RolAdi, "Yetki Yok", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                DurumYaz("Yetki yok", Color.Firebrick, Color.White);
                return;
            }

            int sure;
            int kisi;
            try
            {
                sure = Convert.ToInt32(txtb_Sure.Text);
                kisi = Convert.ToInt32(txtb_KisiSayisi.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Süre ve kişi sayısına sadece rakam yazın.", "Veri Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (OverflowException)
            {
                MessageBox.Show("Girdiğiniz sayı çok büyük.", "Kapasite Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (sure <= 0 || kisi <= 0)
            {
                Veri.Uyar("Süre ve kişi sayısı 0'dan büyük olmalı.");
                return;
            }

            int kapasite = Convert.ToInt32(Veri.AlanKapasiteleri[secilen]);
            if (kisi > kapasite)
            {
                Veri.Uyar("Bu alan en fazla " + kapasite + " kişilik.");
                DurumYaz("Kapasite aşıldı", Color.Firebrick, Color.White);
                return;
            }

            int baslangic = Convert.ToInt32(cmb_Saat.Text.Substring(0, 2));
            int bitis = baslangic + sure;
            if (bitis > 20)
            {
                Veri.Uyar("Ofis 20:00'de kapanıyor. Süreyi kısaltın.");
                return;
            }

            lbl_Sonuc.Text = cmb_Saat.Text + " - " + bitis + ":00";

            if (!SaatBosMu(baslangic, bitis))
            {
                Veri.Uyar("Bu alan " + dtp_Tarih.Value.ToShortDateString() + " " + lbl_Sonuc.Text + " arasında dolu. Başka bir saat seçin.");
                DurumYaz("Dolu", Color.Firebrick, Color.White);
                lbl_DurumCubugu.Text = "Seçilen saat dolu.";
                return;
            }

            MySqlCommand komut = new MySqlCommand("INSERT INTO rezervasyonlar (Eposta, Tarih, Saat, Sure, Alan, Kisi, Durum) "
                                                + "VALUES (@eposta, @tarih, @saat, @sure, @alan, @kisi, 'Onaylandı')");
            komut.Parameters.AddWithValue("@eposta", Veri.Aktif.Eposta);
            komut.Parameters.AddWithValue("@tarih", dtp_Tarih.Value.Date);
            komut.Parameters.AddWithValue("@saat", cmb_Saat.Text);
            komut.Parameters.AddWithValue("@sure", sure);
            komut.Parameters.AddWithValue("@alan", cmb_AlanTuru.Text);
            komut.Parameters.AddWithValue("@kisi", kisi);
            if (!Veri.Calistir(komut))
            {
                return;
            }

            RezervasyonlariYukle();
            DurumYaz("Boş - Ayrıldı", Color.ForestGreen, Color.White);
            lbl_DurumCubugu.Text = "Saat boştu, rezervasyon yapıldı.";
            MessageBox.Show("Saat boş, rezervasyonunuz yapıldı.\r\n" + cmb_AlanTuru.Text + "\r\n"
                          + dtp_Tarih.Value.ToShortDateString() + " " + lbl_Sonuc.Text, "Rezervasyon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgv_Rezervasyonlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv_Rezervasyonlar.Columns[e.ColumnIndex].Name != "col_Durum" || e.Value == null)
            {
                return;
            }

            if (e.Value.ToString() == "Onaylandı")
            {
                e.CellStyle.ForeColor = Color.ForestGreen;
            }
            else if (e.Value.ToString() == "İptal")
            {
                e.CellStyle.ForeColor = Color.Firebrick;
            }
        }

        private void dgv_Rezervasyonlar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_Rezervasyonlar.SelectedRows.Count > 0)
            {
                btn_Iptal.Enabled = true;
            }
            else
            {
                btn_Iptal.Enabled = false;
            }
        }

        private void btn_Iptal_Click(object sender, EventArgs e)
        {
            DataGridViewRow satir = dgv_Rezervasyonlar.SelectedRows[0];

            if (satir.Cells["col_Durum"].Value.ToString() == "İptal")
            {
                MessageBox.Show("Bu rezervasyon zaten iptal edilmiş.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Rezervasyon iptal edilsin mi?", "İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            MySqlCommand komut = new MySqlCommand("UPDATE rezervasyonlar SET Durum = 'İptal' WHERE No = @no");
            komut.Parameters.AddWithValue("@no", satir.Cells["col_No"].Value);
            if (!Veri.Calistir(komut))
            {
                return;
            }

            RezervasyonlariYukle();
            lbl_DurumCubugu.Text = "Rezervasyon iptal edildi.";
        }

        private void btn_AnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
