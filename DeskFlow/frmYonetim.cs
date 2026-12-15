using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DeskFlow
{
    public partial class frmYonetim : Form
    {
        DataView bildirimGorunum;
        DataView kullaniciGorunum;

        public frmYonetim()
        {
            InitializeComponent();
        }

        private void frmYonetim_Load(object sender, EventArgs e)
        {
            cmb_Rol.Items.AddRange(Veri.Roller);

            kullaniciGorunum = new DataView(Veri.Kullanicilar);
            dgv_Kullanicilar.DataSource = kullaniciGorunum;
            SayilariGuncelle();

            bildirimGorunum = new DataView(Veri.Bildirimler);
            dgv_Bildirimler.DataSource = bildirimGorunum;

            cmb_DurumFiltre.SelectedIndex = 0;

            btn_SekmeKullanicilar_Click(null, null);
        }

        private void btn_SekmeKullanicilar_Click(object sender, EventArgs e)
        {
            pnl_Liste.Visible = true;
            pnl_Form.Visible = true;
            pnl_BildirimListe.Visible = false;
            pnl_BildirimDetay.Visible = false;

            btn_SekmeKullanicilar.Enabled = false;
            btn_SekmeKullanicilar.BackColor = Color.White;
            btn_SekmeBildirimler.Enabled = true;
            btn_SekmeBildirimler.BackColor = Color.SteelBlue;
        }

        private void btn_SekmeBildirimler_Click(object sender, EventArgs e)
        {
            pnl_Liste.Visible = false;
            pnl_Form.Visible = false;
            pnl_BildirimListe.Visible = true;
            pnl_BildirimDetay.Visible = true;

            btn_SekmeBildirimler.Enabled = false;
            btn_SekmeBildirimler.BackColor = Color.White;
            btn_SekmeKullanicilar.Enabled = true;
            btn_SekmeKullanicilar.BackColor = Color.SteelBlue;

            BildirimSayisiniYaz();
        }

        private void BildirimSayisiniYaz()
        {
            lbl_BildirimSayisi.Text = "Açık bildirim: " + Veri.AcikBildirimSayisi() + "  |  Toplam: " + Veri.Bildirimler.Rows.Count;
        }

        private void cmb_DurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_DurumFiltre.SelectedIndex == 0)
            {
                bildirimGorunum.RowFilter = "";
            }
            else
            {
                bildirimGorunum.RowFilter = "Durum = '" + cmb_DurumFiltre.Text + "'";
            }
        }

        private void dgv_Bildirimler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_Bildirimler.SelectedRows.Count == 0)
            {
                txtb_BildirimDetay.Text = "Listeden bir bildirim seçin.";
                btn_Cozuldu.Enabled = false;
                return;
            }

            DataGridViewRow b = dgv_Bildirimler.SelectedRows[0];
            string ad = b.Cells["Gonderen"].Value.ToString();
            DataRow gonderen = Veri.Kullanicilar.Rows.Find(ad);
            if (gonderen != null)
            {
                ad = gonderen["AdSoyad"] + " (" + ad + ")";
            }

            txtb_BildirimDetay.Text = "Bildirim no: " + b.Cells["No"].Value + "\r\n"
                                  + "Gönderen: " + ad + "\r\n"
                                  + "Tarih: " + b.Cells["Tarih"].Value + "\r\n"
                                  + "Konum: " + b.Cells["Konum"].Value + "\r\n"
                                  + "Tür: " + b.Cells["Tur"].Value + "\r\n"
                                  + "Öncelik: " + b.Cells["Oncelik"].Value + "\r\n"
                                  + "Durum: " + b.Cells["Durum"].Value + "\r\n\r\n"
                                  + "Açıklama:\r\n" + b.Cells["Aciklama"].Value;

            if (b.Cells["Durum"].Value.ToString() == "Açık")
            {
                btn_Cozuldu.Enabled = true;
            }
            else
            {
                btn_Cozuldu.Enabled = false;
            }
        }

        private void btn_Cozuldu_Click(object sender, EventArgs e)
        {
            if (dgv_Bildirimler.SelectedRows.Count == 0)
            {
                return;
            }

            int no;
            try
            {
                no = Convert.ToInt32(dgv_Bildirimler.SelectedRows[0].Cells["No"].Value);
            }
            catch (FormatException)
            {
                Veri.Uyar("Bildirim numarası okunamadı.");
                return;
            }
            catch (InvalidCastException)
            {
                Veri.Uyar("Bildirim numarası boş.");
                return;
            }
            DialogResult cevap = MessageBox.Show("#" + no + " numaralı bildirim çözüldü olarak işaretlensin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                MySqlCommand komut = new MySqlCommand("UPDATE bildirimler SET Durum = 'Çözüldü' WHERE No = @no");
                komut.Parameters.AddWithValue("@no", no);
                if (!Veri.Calistir(komut))
                {
                    return;
                }
                Veri.BildirimleriYenile();
                BildirimSayisiniYaz();
                dgv_Bildirimler.ClearSelection();
            }
        }

        private void txtb_Arama_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtb_Arama.Text.Trim();
            aranan = aranan.Replace("'", "").Replace("*", "").Replace("%", "").Replace("[", "").Replace("]", "");

            if (aranan == "")
            {
                kullaniciGorunum.RowFilter = "";
            }
            else
            {
                kullaniciGorunum.RowFilter = "AdSoyad LIKE '%" + aranan + "%' OR Eposta LIKE '%" + aranan + "%'";
            }
            dgv_Kullanicilar.ClearSelection();
        }

        private void btn_Rapor_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = "CSV Dosyası (*.csv)|*.csv";
            kaydet.FileName = "Ariza_Raporu.csv";

            if (kaydet.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string metin = "No;Tarih;Gönderen;Konum;Tür;Öncelik;Durum;Açıklama\r\n";

            for (int i = 0; i < Veri.Bildirimler.Rows.Count; i++)
            {
                DataRow b = Veri.Bildirimler.Rows[i];
                string aciklama = b["Aciklama"].ToString().Replace(";", ",");
                metin += b["No"] + ";" + b["Tarih"] + ";" + b["Gonderen"] + ";" + b["Konum"] + ";"
                       + b["Tur"] + ";" + b["Oncelik"] + ";" + b["Durum"] + ";" + aciklama + "\r\n";
            }

            try
            {
                File.WriteAllText(kaydet.FileName, metin, Encoding.UTF8);
                MessageBox.Show("Rapor kaydedildi:\r\n" + kaydet.FileName, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException)
            {
                MessageBox.Show("Dosya kaydedilemedi. Excel'de açıksa kapatıp tekrar deneyin.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Bu klasöre yazma izniniz yok, başka bir yer seçin.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_AnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SayilariGuncelle()
        {
            int yonetici = Veri.Kullanicilar.Select("Rol = 'Admin'").Length;
            lbl_Toplam.Text = "Toplam: " + Veri.Kullanicilar.Rows.Count + " kullanıcı, " + yonetici + " admin";
        }

        private void chk_SifreleriGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_SifreleriGoster.Checked)
            {
                dgv_Kullanicilar.Columns["Sifre"].Visible = true;
            }
            else
            {
                dgv_Kullanicilar.Columns["Sifre"].Visible = false;
            }
        }

        private void dgv_Kullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_Kullanicilar.SelectedRows.Count == 0)
            {
                btn_Guncelle.Enabled = false;
                btn_KullaniciSil.Enabled = false;
                return;
            }
            btn_Guncelle.Enabled = true;
            btn_KullaniciSil.Enabled = true;

            DataGridViewRow satir = dgv_Kullanicilar.SelectedRows[0];
            txtb_AdSoyad.Text = satir.Cells["AdSoyad"].Value.ToString();
            txtb_Eposta.Text = satir.Cells["Eposta"].Value.ToString();
            txtb_Sifre.Text = satir.Cells["Sifre"].Value.ToString();
            cmb_Rol.SelectedItem = satir.Cells["Rol"].Value.ToString();

            if (txtb_Eposta.Text == Veri.Aktif.Eposta)
            {
                btn_KullaniciSil.Enabled = false;
                lbl_YonetimDurum.Text = "Bu sizin hesabınız, silinemez.";
            }
            else
            {
                lbl_YonetimDurum.Text = txtb_AdSoyad.Text + " seçildi.";
            }
        }

        private Kullanici FormdanKullaniciOlustur()
        {
            if (cmb_Rol.SelectedIndex == -1)
            {
                Veri.Uyar("Bir rol seçin.");
                return null;
            }

            try
            {
                return Kullanici.Olustur(cmb_Rol.Text, txtb_AdSoyad.Text, txtb_Eposta.Text, txtb_Sifre.Text);
            }
            catch (ArgumentException ex)
            {
                Veri.Uyar(ex.Message);
                return null;
            }
        }

        private void btn_KullaniciEkle_Click(object sender, EventArgs e)
        {
            Kullanici yeni = FormdanKullaniciOlustur();
            if (yeni == null)
            {
                return;
            }

            if (Veri.Kullanicilar.Rows.Find(yeni.Eposta) != null)
            {
                Veri.Uyar("Bu e-posta zaten kayıtlı.");
                return;
            }

            MySqlCommand komut = new MySqlCommand("INSERT INTO kullanicilar (AdSoyad, Eposta, Sifre, Rol) VALUES (@ad, @eposta, @sifre, @rol)");
            komut.Parameters.AddWithValue("@ad", yeni.AdSoyad);
            komut.Parameters.AddWithValue("@eposta", yeni.Eposta);
            komut.Parameters.AddWithValue("@sifre", yeni.Sifre);
            komut.Parameters.AddWithValue("@rol", yeni.RolAdi);
            if (!Veri.Calistir(komut))
            {
                return;
            }
            Veri.KullanicilariYenile();
            SayilariGuncelle();
            lbl_YonetimDurum.Text = yeni.AdSoyad + " eklendi (" + yeni.RolAdi + ").";
            MessageBox.Show("Kullanıcı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
        }

        private void btn_Guncelle_Click(object sender, EventArgs e)
        {
            if (dgv_Kullanicilar.SelectedRows.Count == 0)
            {
                return;
            }

            Kullanici yeni = FormdanKullaniciOlustur();
            if (yeni == null)
            {
                return;
            }

            string eskiEposta = dgv_Kullanicilar.SelectedRows[0].Cells["Eposta"].Value.ToString();

            if (yeni.Eposta != eskiEposta && Veri.Kullanicilar.Rows.Find(yeni.Eposta) != null)
            {
                Veri.Uyar("Bu e-posta başka bir kullanıcıda kayıtlı.");
                return;
            }

            if (eskiEposta == Veri.Aktif.Eposta && !yeni.YonetimPaneliGirebilir)
            {
                Veri.Uyar("Kendi yönetici yetkinizi kaldıramazsınız.");
                return;
            }

            MySqlCommand komut = new MySqlCommand("UPDATE kullanicilar SET AdSoyad = @ad, Eposta = @eposta, Sifre = @sifre, Rol = @rol WHERE Eposta = @eski");
            komut.Parameters.AddWithValue("@ad", yeni.AdSoyad);
            komut.Parameters.AddWithValue("@eposta", yeni.Eposta);
            komut.Parameters.AddWithValue("@sifre", yeni.Sifre);
            komut.Parameters.AddWithValue("@rol", yeni.RolAdi);
            komut.Parameters.AddWithValue("@eski", eskiEposta);
            if (!Veri.Calistir(komut))
            {
                return;
            }
            Veri.KullanicilariYenile();

            if (eskiEposta == Veri.Aktif.Eposta)
            {
                Veri.Aktif = yeni;
            }

            SayilariGuncelle();
            lbl_YonetimDurum.Text = yeni.AdSoyad + " güncellendi.";
            MessageBox.Show("Kullanıcı bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_KullaniciSil_Click(object sender, EventArgs e)
        {
            if (dgv_Kullanicilar.SelectedRows.Count == 0)
            {
                return;
            }

            string eposta = dgv_Kullanicilar.SelectedRows[0].Cells["Eposta"].Value.ToString();
            string ad = dgv_Kullanicilar.SelectedRows[0].Cells["AdSoyad"].Value.ToString();

            DialogResult cevap = MessageBox.Show(ad + " silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                MySqlCommand komut = new MySqlCommand("DELETE FROM kullanicilar WHERE Eposta = @eposta");
                komut.Parameters.AddWithValue("@eposta", eposta);
                if (!Veri.Calistir(komut))
                {
                    return;
                }
                Veri.KullanicilariYenile();
                SayilariGuncelle();
                Temizle();
                lbl_YonetimDurum.Text = ad + " silindi.";
            }
        }

        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            dgv_Kullanicilar.ClearSelection();
            txtb_AdSoyad.Clear();
            txtb_Eposta.Clear();
            txtb_Sifre.Clear();
            cmb_Rol.SelectedIndex = -1;
            btn_Guncelle.Enabled = false;
            btn_KullaniciSil.Enabled = false;
            txtb_AdSoyad.Focus();
        }
    }
}
