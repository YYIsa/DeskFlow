using System;
using System.Drawing;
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
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            txtb_Eposta.Clear();
            txtb_Sifre.Clear();
            lbl_Hata.Visible = false;
            hataSayisi = 0;
            btn_Giris.Enabled = true;
            KodUret();
        }

        private void KodUret()
        {
            string yeniKod;
            do
            {
                yeniKod = rnd.Next(1000, 10000).ToString();
            }
            while (yeniKod == lbl_Kod.Text);

            lbl_Kod.Text = yeniKod;
            txtb_Kod.Clear();
        }

        private void btn_Yenile_Click(object sender, EventArgs e)
        {
            KodUret();
        }

        private void chk_SifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_SifreGoster.Checked)
            {
                txtb_Sifre.UseSystemPasswordChar = false;
            }
            else
            {
                txtb_Sifre.UseSystemPasswordChar = true;
            }
        }

        private void btn_Giris_Click(object sender, EventArgs e)
        {
            string eposta = txtb_Eposta.Text.Trim();
            string sifre = txtb_Sifre.Text;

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
            if (txtb_Kod.Text != lbl_Kod.Text)
            {
                Veri.Uyar("Doğrulama kodu tutmadı, tekrar deneyin.");
                KodUret();
                return;
            }

            DataRow kullanici = Veri.Kullanicilar.Rows.Find(eposta);

            if (kullanici == null || kullanici["Sifre"].ToString() != sifre)
            {
                hataSayisi++;
                lbl_Hata.Visible = true;
                lbl_Hata.Text = "Bilgiler hatalı! Kalan hak: " + (3 - hataSayisi);
                txtb_Sifre.Clear();
                KodUret();

                if (hataSayisi == 3)
                {
                    btn_Giris.Enabled = false;
                    lbl_Hata.Text = "3 kez yanlış girdiniz.";
                    MessageBox.Show("Giriş hakkınız bitti.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            try
            {
                Veri.Aktif = Kullanici.Olustur(kullanici["Rol"].ToString(), kullanici["AdSoyad"].ToString(), eposta, sifre);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Kullanıcı kaydı hatalı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
    }
}
