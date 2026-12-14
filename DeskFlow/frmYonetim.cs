using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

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
            ButonRenkleri.Boya(this);
            TabloAyari.Uygula(dgvKullanicilar);
            TabloAyari.Uygula(dgvBildirimler);
            cboRol.Items.AddRange(Veri.Roller);

            txtArama.TextChanged += txtArama_TextChanged;
            btnRapor.Click += btnRapor_Click;

            // arama sadece bu tabloyu süzsün diye ayrı bir görünüm
            kullaniciGorunum = new DataView(Veri.Kullanicilar);
            dgvKullanicilar.DataSource = kullaniciGorunum;
            dgvKullanicilar.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            dgvKullanicilar.Columns["Eposta"].HeaderText = "E-posta";
            dgvKullanicilar.Columns["Sifre"].HeaderText = "Şifre";
            dgvKullanicilar.Columns["Sifre"].Visible = false;
            SayilariGuncelle();

            bildirimGorunum = new DataView(Veri.Bildirimler);
            dgvBildirimler.DataSource = bildirimGorunum;
            dgvBildirimler.Columns["Ozet"].Visible = false;
            dgvBildirimler.Columns["Aciklama"].Visible = false;
            dgvBildirimler.Columns["Gonderen"].Visible = false;
            dgvBildirimler.Columns["Tarih"].Visible = false;
            dgvBildirimler.Columns["Tur"].HeaderText = "Tür";
            dgvBildirimler.Columns["Oncelik"].HeaderText = "Öncelik";

            cboDurumFiltre.Items.AddRange(new object[] { "Tümü", "Açık", "Çözüldü" });
            cboDurumFiltre.SelectedIndex = 0;

            SekmeGoster(true);
        }

        private void SekmeGoster(bool kullanicilar)
        {
            pnlListe.Visible = kullanicilar;
            pnlForm.Visible = kullanicilar;
            pnlBildirimListe.Visible = !kullanicilar;
            pnlBildirimDetay.Visible = !kullanicilar;

            btnSekmeKullanicilar.Enabled = !kullanicilar;
            btnSekmeBildirimler.Enabled = kullanicilar;
            if (kullanicilar)
            {
                btnSekmeKullanicilar.BackColor = Color.White;
            }
            else
            {
                btnSekmeBildirimler.BackColor = Color.White;
            }
        }

        private void btnSekmeKullanicilar_Click(object sender, EventArgs e)
        {
            SekmeGoster(true);
        }

        private void btnSekmeBildirimler_Click(object sender, EventArgs e)
        {
            SekmeGoster(false);
            BildirimSayisiniYaz();
        }

        private void BildirimSayisiniYaz()
        {
            lblBildirimSayisi.Text = "Açık bildirim: " + Veri.AcikBildirimSayisi() + "  |  Toplam: " + Veri.Bildirimler.Rows.Count;
        }

        private void cboDurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDurumFiltre.SelectedIndex == 0)
            {
                bildirimGorunum.RowFilter = "";
            }
            else
            {
                bildirimGorunum.RowFilter = "Durum = '" + cboDurumFiltre.Text + "'";
            }
        }

        private void dgvBildirimler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBildirimler.SelectedRows.Count == 0)
            {
                txtBildirimDetay.Text = "Listeden bir bildirim seçin.";
                btnCozuldu.Enabled = false;
                return;
            }

            DataGridViewRow b = dgvBildirimler.SelectedRows[0];
            string ad = b.Cells["Gonderen"].Value.ToString();
            DataRow gonderen = Veri.Kullanicilar.Rows.Find(ad);
            if (gonderen != null)
            {
                ad = gonderen["AdSoyad"] + " (" + ad + ")";
            }

            txtBildirimDetay.Text = "Bildirim no: " + b.Cells["No"].Value + "\r\n"
                                  + "Gönderen: " + ad + "\r\n"
                                  + "Tarih: " + b.Cells["Tarih"].Value + "\r\n"
                                  + "Konum: " + b.Cells["Konum"].Value + "\r\n"
                                  + "Tür: " + b.Cells["Tur"].Value + "\r\n"
                                  + "Öncelik: " + b.Cells["Oncelik"].Value + "\r\n"
                                  + "Durum: " + b.Cells["Durum"].Value + "\r\n\r\n"
                                  + "Açıklama:\r\n" + b.Cells["Aciklama"].Value;

            btnCozuldu.Enabled = b.Cells["Durum"].Value.ToString() == "Açık";
        }

        private void btnCozuldu_Click(object sender, EventArgs e)
        {
            if (dgvBildirimler.SelectedRows.Count == 0)
            {
                return;
            }

            int no = Convert.ToInt32(dgvBildirimler.SelectedRows[0].Cells["No"].Value);
            DialogResult cevap = MessageBox.Show("#" + no + " numaralı bildirim çözüldü olarak işaretlensin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Veri.Bildirimler.Rows.Find(no)["Durum"] = "Çözüldü";
                Veri.Kaydet();
                BildirimSayisiniYaz();
                dgvBildirimler.ClearSelection();
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            // filtreyi bozan karakterleri at
            string aranan = txtArama.Text.Trim();
            aranan = aranan.Replace("'", "").Replace("*", "").Replace("%", "").Replace("[", "").Replace("]", "");

            if (aranan == "")
            {
                kullaniciGorunum.RowFilter = "";
            }
            else
            {
                kullaniciGorunum.RowFilter = "AdSoyad LIKE '%" + aranan + "%' OR Eposta LIKE '%" + aranan + "%'";
            }
            dgvKullanicilar.ClearSelection();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = "CSV Dosyası (*.csv)|*.csv";
            kaydet.FileName = "Ariza_Raporu.csv";

            if (kaydet.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("No;Tarih;Gönderen;Konum;Tür;Öncelik;Durum;Açıklama");

            foreach (DataRow b in Veri.Bildirimler.Rows)
            {
                // açıklamadaki ; işareti sütunları kaydırmasın
                string aciklama = b["Aciklama"].ToString().Replace(";", ",");
                sb.AppendLine(b["No"] + ";" + b["Tarih"] + ";" + b["Gonderen"] + ";" + b["Konum"] + ";"
                            + b["Tur"] + ";" + b["Oncelik"] + ";" + b["Durum"] + ";" + aciklama);
            }

            try
            {
                File.WriteAllText(kaydet.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Rapor kaydedildi:\r\n" + kaydet.FileName, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException)
            {
                // dosya Excel'de açıksa yazılamaz
                MessageBox.Show("Dosya kaydedilemedi. Excel'de açıksa kapatıp tekrar deneyin.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SayilariGuncelle()
        {
            int yonetici = Veri.Kullanicilar.Select("Rol = 'Ofis Yöneticisi'").Length;
            lblToplam.Text = "Toplam: " + Veri.Kullanicilar.Rows.Count + " kullanıcı, " + yonetici + " yönetici";
        }

        private void chkSifreleriGoster_CheckedChanged(object sender, EventArgs e)
        {
            dgvKullanicilar.Columns["Sifre"].Visible = chkSifreleriGoster.Checked;
        }

        private void dgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            bool secili = dgvKullanicilar.SelectedRows.Count > 0;
            btnGuncelle.Enabled = secili;
            btnKullaniciSil.Enabled = secili;
            if (!secili)
            {
                return;
            }

            DataGridViewRow satir = dgvKullanicilar.SelectedRows[0];
            txtAdSoyad.Text = satir.Cells["AdSoyad"].Value.ToString();
            txtEposta.Text = satir.Cells["Eposta"].Value.ToString();
            txtSifre.Text = satir.Cells["Sifre"].Value.ToString();
            cboRol.SelectedItem = satir.Cells["Rol"].Value.ToString();

            if (txtEposta.Text == Veri.Aktif.Eposta)
            {
                btnKullaniciSil.Enabled = false;
                lblYonetimDurum.Text = "Bu sizin hesabınız, silinemez.";
            }
            else
            {
                lblYonetimDurum.Text = txtAdSoyad.Text + " seçildi.";
            }
        }

        private Kullanici FormdanKullaniciOlustur()
        {
            if (cboRol.SelectedIndex == -1)
            {
                Veri.Uyar("Bir rol seçin.");
                return null;
            }

            try
            {
                return Kullanici.Olustur(cboRol.Text, txtAdSoyad.Text, txtEposta.Text, txtSifre.Text);
            }
            catch (ArgumentException ex)
            {
                Veri.Uyar(ex.Message);
                return null;
            }
        }

        private void btnKullaniciEkle_Click(object sender, EventArgs e)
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

            Veri.Kullanicilar.Rows.Add(yeni.AdSoyad, yeni.Eposta, yeni.Sifre, yeni.RolAdi);
            Veri.Kaydet();
            SayilariGuncelle();
            lblYonetimDurum.Text = yeni.AdSoyad + " eklendi (" + yeni.RolAdi + ").";
            MessageBox.Show("Kullanıcı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0)
            {
                return;
            }

            Kullanici yeni = FormdanKullaniciOlustur();
            if (yeni == null)
            {
                return;
            }

            string eskiEposta = dgvKullanicilar.SelectedRows[0].Cells["Eposta"].Value.ToString();
            bool kendisi = eskiEposta == Veri.Aktif.Eposta;

            if (yeni.Eposta != eskiEposta && Veri.Kullanicilar.Rows.Find(yeni.Eposta) != null)
            {
                Veri.Uyar("Bu e-posta başka bir kullanıcıda kayıtlı.");
                return;
            }

            if (kendisi && !yeni.YonetimPaneliGirebilir)
            {
                Veri.Uyar("Kendi yönetici yetkinizi kaldıramazsınız.");
                return;
            }

            DataRow satir = Veri.Kullanicilar.Rows.Find(eskiEposta);
            satir["AdSoyad"] = yeni.AdSoyad;
            satir["Eposta"] = yeni.Eposta;
            satir["Sifre"] = yeni.Sifre;
            satir["Rol"] = yeni.RolAdi;
            Veri.Kaydet();

            if (kendisi)
            {
                Veri.Aktif = yeni;
            }

            SayilariGuncelle();
            lblYonetimDurum.Text = yeni.AdSoyad + " güncellendi.";
            MessageBox.Show("Kullanıcı bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnKullaniciSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0)
            {
                return;
            }

            string eposta = dgvKullanicilar.SelectedRows[0].Cells["Eposta"].Value.ToString();
            string ad = dgvKullanicilar.SelectedRows[0].Cells["AdSoyad"].Value.ToString();

            DialogResult cevap = MessageBox.Show(ad + " silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Veri.Kullanicilar.Rows.Remove(Veri.Kullanicilar.Rows.Find(eposta));
                Veri.Kaydet();
                SayilariGuncelle();
                Temizle();
                lblYonetimDurum.Text = ad + " silindi.";
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            dgvKullanicilar.ClearSelection();
            txtAdSoyad.Clear();
            txtEposta.Clear();
            txtSifre.Clear();
            cboRol.SelectedIndex = -1;
            btnGuncelle.Enabled = false;
            btnKullaniciSil.Enabled = false;
            txtAdSoyad.Focus();
        }

        private void pnlBildirimListe_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
