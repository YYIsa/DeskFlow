using System;
using System.Data;
using System.Windows.Forms;

namespace DeskFlow
{
    public partial class frmGiris : Form
    {
        int hataSayisi = 0;
        Random rnd = new Random();

        public frmGiris()
        {
            InitializeComponent();
        }

        private void frmGiris_Load(object sender, EventArgs e)
        {
            ButonRenkleri.Boya(this);
            AcceptButton = btnGiris;
            cboEposta.DataSource = Veri.Kullanicilar;
            cboEposta.DisplayMember = "Eposta";
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            cboEposta.SelectedIndex = -1;
            cboEposta.Text = "";
            txtSifre.Clear();
            lblHata.Visible = false;
            hataSayisi = 0;
            btnGiris.Enabled = true;
            KodUret();
        }

        private void KodUret()
        {
            lblKod.Text = rnd.Next(1000, 10000).ToString();
            txtKod.Clear();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            KodUret();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void cboEposta_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView secilen = cboEposta.SelectedItem as DataRowView;
            if (secilen != null)
            {
                txtSifre.Text = secilen["Sifre"].ToString();
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string eposta = cboEposta.Text;
            string sifre = txtSifre.Text;

            if (eposta == "" || sifre == "")
            {
                Veri.Uyar("E-posta ve şifreyi doldurun.");
                return;
            }
            if (!eposta.Contains("@"))
            {
                Veri.Uyar("Geçerli bir e-posta adresi girin.");
                return;
            }
            if (txtKod.Text != lblKod.Text)
            {
                Veri.Uyar("Doğrulama kodu tutmadı, tekrar deneyin.");
                KodUret();
                return;
            }

            DataRow kullanici = Veri.Kullanicilar.Rows.Find(eposta);
            bool bilgilerDogru = false;
            if (kullanici != null)
            {
                bilgilerDogru = kullanici["Sifre"].ToString() == sifre;
            }

            if (!bilgilerDogru)
            {
                hataSayisi++;
                lblHata.Visible = true;
                lblHata.Text = "Bilgiler hatalı! Kalan hak: " + (3 - hataSayisi);
                txtSifre.Clear();
                KodUret();

                if (hataSayisi == 3)
                {
                    btnGiris.Enabled = false;
                    lblHata.Text = "3 kez yanlış girdiniz.";
                    MessageBox.Show("Giriş hakkınız bitti.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            Veri.Aktif = Kullanici.Olustur(kullanici["Rol"].ToString(), kullanici["AdSoyad"].ToString(), eposta, sifre);

            Hide();
            new frmAnaMenu().ShowDialog();

            if (Veri.Aktif == null)
            {
                FormuTemizle();
                Show();
            }
            else
            {
                Close();
            }
        }

        private void lblHata_Click(object sender, EventArgs e)
        {

        }

        private void lblOzellik2_Click(object sender, EventArgs e)
        {

        }
    }
}
