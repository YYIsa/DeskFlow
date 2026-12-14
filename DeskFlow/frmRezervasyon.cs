using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeskFlow
{
    public partial class frmRezervasyon : Form
    {
        int rezervasyonSayisi = 0;
        int doluoda = 0;
        double toplamTutar = 0;
        double ucret = 0;
        string paket = "Saatlik";
        readonly int[] saatlikUcretler = { 50, 40, 150, 120 };
        readonly int[] kapasiteler = { 1, 1, 8, 3 };

        public frmRezervasyon()
        {
            InitializeComponent();
        }

        private void frmRezervasyon_Load(object sender, EventArgs e)
        {
            ButonRenkleri.Boya(this);
            TabloAyari.Uygula(dgvRezervasyonlar);

            cboAlanTuru.Items.AddRange(Veri.AlanTurleri);
            cboSaat.Items.AddRange(Veri.BaslangicSaatleri);
            lblKullanici.Text = Veri.Aktif.AdSoyad + " (" + Veri.Aktif.RolAdi + ")";
            dtpTarih.MinDate = DateTime.Today;

            dgvRezervasyonlar.Rows.Add("15.12.2026", "10:00", "Toplantı Odası (en fazla 8 kişi)", "6", "Saatlik", "900,00 TL", "Onaylandı");
            dgvRezervasyonlar.Rows.Add("16.12.2026", "09:00", "Sessiz Bölge Masası (1 kişi)", "1", "Günlük", "320,00 TL", "Onaylandı");
            dgvRezervasyonlar.ClearSelection();
            rezervasyonSayisi = 2;
            doluoda = 1;
            toplamTutar = 1220;
            SayilariYaz();

            btnIptal.Visible = Veri.Aktif.YonetimPaneliGirebilir;
        }

        private void SayilariYaz()
        {
            lblRezSayisi.Text = rezervasyonSayisi.ToString();
            lblDoluluk.Text = "%" + (rezervasyonSayisi * 100 / 12);
            lblBosOda.Text = (4 - doluoda).ToString();
            lblToplamTutar.Text = toplamTutar + " TL";
        }

        private void DurumYaz(string yazi, Color zemin, Color renk)
        {
            lblDurum.Text = yazi;
            lblDurum.BackColor = zemin;
            lblDurum.ForeColor = renk;
        }

        private void Girdi_Degisti(object sender, EventArgs e)
        {
            btnRezervasyonYap.Enabled = false;
            DurumYaz("Hesaplanmadı", Color.WhiteSmoke, Color.Black);
        }

        private void cboAlanTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool masa = cboAlanTuru.SelectedIndex <= 1;
            if (masa)
            {
                txtKisiSayisi.Text = "1";
            }
            else
            {
                txtKisiSayisi.Text = "";
            }
            txtKisiSayisi.Enabled = !masa;

            Girdi_Degisti(sender, e);
        }

        private void Paket_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSaatlik.Checked)
            {
                paket = "Saatlik";
                txtSure.Text = "";
            }
            else if (rdbGunluk.Checked)
            {
                paket = "Günlük";
                txtSure.Text = "8";
            }
            else if (rdbAylik.Checked)
            {
                paket = "Aylık";
                txtSure.Text = "160";
            }
            txtSure.Enabled = rdbSaatlik.Checked;
        }

        private void chkKurumsalFatura_CheckedChanged(object sender, EventArgs e)
        {
            lblVergiNo.Visible = chkKurumsalFatura.Checked;
            txtVergiNo.Visible = chkKurumsalFatura.Checked;
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (cboAlanTuru.SelectedIndex == -1 || cboSaat.SelectedIndex == -1)
            {
                Veri.Uyar("Alan türü ve saat seçin.");
                return;
            }

            int sure;
            int kisi;
            try
            {
                // harf girilirse Convert hata fırlatır, program çökmesin diye yakalıyoruz
                sure = Convert.ToInt32(txtSure.Text);
                kisi = Convert.ToInt32(txtKisiSayisi.Text);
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

            int secilen = cboAlanTuru.SelectedIndex;
            if (kisi > kapasiteler[secilen])
            {
                Veri.Uyar("Bu alan en fazla " + kapasiteler[secilen] + " kişilik.");
                DurumYaz("Dolu", Tema.Kirmizi, Color.White);
                return;
            }

            if (CakismaVarMi())
            {
                Veri.Uyar("Bu alan " + dtpTarih.Value.ToShortDateString() + " " + cboSaat.Text + " için zaten rezerve edilmiş.");
                DurumYaz("Dolu", Tema.Kirmizi, Color.White);
                return;
            }

            if (chkKurumsalFatura.Checked && txtVergiNo.Text.Length != 10)
            {
                Veri.Uyar("Vergi numarası 10 haneli olmalı.");
                return;
            }

            ucret = saatlikUcretler[secilen] * sure;
            if (rdbGunluk.Checked)
            {
                ucret *= 0.80;
            }
            if (rdbAylik.Checked)
            {
                ucret *= 0.60;
            }
            ucret *= 1 - Veri.Aktif.RezervasyonIndirimi;

            lblUcret.Text = ucret.ToString("0.00") + " TL";
            DurumYaz("Uygun", Tema.Yesil, Color.White);
            btnRezervasyonYap.Enabled = true;

            lblDurumCubugu.Text = "Ücret hesaplandı.";
            if (Veri.Aktif.RezervasyonIndirimi > 0)
            {
                lblDurumCubugu.Text += " Üyelik indirimi: %" + (Veri.Aktif.RezervasyonIndirimi * 100);
            }
        }

        private bool CakismaVarMi()
        {
            string tarih = dtpTarih.Value.ToShortDateString();

            // aynı gün, aynı saat, aynı alan ve iptal edilmemişse çakışma var
            foreach (DataGridViewRow satir in dgvRezervasyonlar.Rows)
            {
                if (satir.Cells["colTarih"].Value.ToString() == tarih
                    && satir.Cells["colSaat"].Value.ToString() == cboSaat.Text
                    && satir.Cells["colAlan"].Value.ToString() == cboAlanTuru.Text
                    && satir.Cells["colDurum"].Value.ToString() != "İptal")
                {
                    return true;
                }
            }
            return false;
        }

        private void btnRezervasyonYap_Click(object sender, EventArgs e)
        {
            dgvRezervasyonlar.Rows.Add(dtpTarih.Value.ToShortDateString(), cboSaat.Text, cboAlanTuru.Text,
                txtKisiSayisi.Text, paket, ucret.ToString("0.00") + " TL", "Onaylandı");

            rezervasyonSayisi++;
            toplamTutar += ucret;
            if (cboAlanTuru.SelectedIndex >= 2)
            {
                doluoda++;
            }
            SayilariYaz();

            MessageBox.Show("Rezervasyon kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRezervasyonYap.Enabled = false;
            lblDurumCubugu.Text = "Rezervasyon eklendi.";
        }

        private void dgvRezervasyonlar_SelectionChanged(object sender, EventArgs e)
        {
            btnIptal.Enabled = dgvRezervasyonlar.SelectedRows.Count > 0;
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DataGridViewRow satir = dgvRezervasyonlar.SelectedRows[0];

            if (satir.Cells["colDurum"].Value.ToString() == "İptal")
            {
                MessageBox.Show("Bu rezervasyon zaten iptal edilmiş.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Rezervasyon iptal edilsin mi?", "İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            satir.Cells["colDurum"].Value = "İptal";
            toplamTutar -= Convert.ToDouble(satir.Cells["colUcret"].Value.ToString().Replace(" TL", ""));
            rezervasyonSayisi--;

            string alan = satir.Cells["colAlan"].Value.ToString();
            if (alan.StartsWith("Toplantı") || alan.StartsWith("Podcast"))
            {
                doluoda--;
            }

            SayilariYaz();
            lblDurumCubugu.Text = "Rezervasyon iptal edildi.";
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblDurum_Click(object sender, EventArgs e)
        {

        }

        private void dgvRezervasyonlar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
