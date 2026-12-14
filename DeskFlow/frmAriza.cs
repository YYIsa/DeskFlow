using System;
using System.Data;
using System.Windows.Forms;

namespace DeskFlow
{
    public partial class frmAriza : Form
    {
        DataView bildirimlerim;

        public frmAriza()
        {
            InitializeComponent();
        }

        private void frmAriza_Load(object sender, EventArgs e)
        {
            ButonRenkleri.Boya(this);
            cboKonum.Items.AddRange(Veri.Odalar);
            cboKonum.Items.Add("Açık Çalışma Alanı");
            cboKonum.Items.Add("Mutfak");
            cboTur.Items.AddRange(Veri.ArizaTurleri);

            bildirimlerim = new DataView(Veri.Bildirimler);
            if (Veri.Aktif.YonetimPaneliGirebilir)
            {
                lblListeBaslik.Text = "Tüm Bildirimler";
            }
            else
            {
                bildirimlerim.RowFilter = "Gonderen = '" + Veri.Aktif.Eposta + "'";
            }

            lstBildirimler.DataSource = bildirimlerim;
            lstBildirimler.DisplayMember = "Ozet";
            lstBildirimler.SelectedIndex = -1;
            txtDetay.Text = "Listeden bir bildirim seçin.";

            lblAcikSayisi.Text = "Açık bildirim: " + Veri.AcikBildirimSayisi();
        }

        private void cboTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool elektrik = cboTur.Text == "Elektrik";
            rdbDusuk.Enabled = !elektrik;

            if (elektrik)
            {
                rdbAcil.Checked = true;
            }
            else if (cboTur.Text == "İnternet / Wi-Fi")
            {
                rdbOrta.Checked = true;
            }
        }

        private void Oncelik_CheckedChanged(object sender, EventArgs e)
        {
            lblUyari.Visible = rdbAcil.Checked;
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (cboKonum.SelectedIndex == -1 || cboTur.SelectedIndex == -1)
            {
                Veri.Uyar("Konum ve arıza türünü seçin.");
                return;
            }

            string aciklama = txtAciklama.Text.Trim();
            if (aciklama.Length < 10)
            {
                Veri.Uyar("Açıklama biraz kısa kaldı, en az 10 karakter yazın.");
                txtAciklama.Focus();
                return;
            }

            string oncelik;
            if (rdbAcil.Checked)
            {
                oncelik = "Acil";
            }
            else if (rdbOrta.Checked)
            {
                oncelik = "Orta";
            }
            else
            {
                oncelik = "Düşük";
            }

            if (chkTekrar.Checked)
            {
                aciklama += " (Bu sorun daha önce de yaşandı.)";
            }

            Veri.BildirimNo++;
            string tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            Veri.Bildirimler.Rows.Add(Veri.BildirimNo, tarih, Veri.Aktif.Eposta, cboKonum.Text, cboTur.Text, oncelik, aciklama, "Açık");
            Veri.Kaydet();

            lblAcikSayisi.Text = "Açık bildirim: " + Veri.AcikBildirimSayisi();
            MessageBox.Show("Bildiriminizi aldık. Bildirim no: " + Veri.BildirimNo, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cboKonum.SelectedIndex = -1;
            cboTur.SelectedIndex = -1;
            rdbDusuk.Enabled = true;
            rdbDusuk.Checked = true;
            txtAciklama.Clear();
            chkTekrar.Checked = false;
        }

        private void lstBildirimler_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView b = lstBildirimler.SelectedItem as DataRowView;
            if (b == null)
            {
                txtDetay.Text = "Listeden bir bildirim seçin.";
                return;
            }

            txtDetay.Text = "Bildirim no: " + b["No"] + "\r\n"
                          + "Tarih: " + b["Tarih"] + "\r\n"
                          + "Gönderen: " + b["Gonderen"] + "\r\n"
                          + "Konum: " + b["Konum"] + "\r\n"
                          + "Tür: " + b["Tur"] + "  |  Öncelik: " + b["Oncelik"] + "\r\n"
                          + "Durum: " + b["Durum"] + "\r\n\r\n"
                          + "Açıklama:\r\n" + b["Aciklama"];
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtDetay_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
