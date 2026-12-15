using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeskFlow
{
    public partial class frmAnaMenu : Form
    {
        public frmAnaMenu()
        {
            InitializeComponent();
        }

        private void frmAnaMenu_Load(object sender, EventArgs e)
        {
            if (!Veri.Aktif.YonetimPaneliGirebilir)
            {
                btn_MenuYonetim.Enabled = false;
                btn_MenuYonetim.BackColor = Color.Silver;
                btn_MenuYonetim.Text = "Yönetim Paneli\r\nSadece yönetici girebilir";
            }

            BilgiGuncelle();
        }

        private void BilgiGuncelle()
        {
            lbl_Kullanici.Text = Veri.Aktif.AdSoyad + " (" + Veri.Aktif.RolAdi + ")";
            if (Veri.Aktif.YonetimPaneliGirebilir)
            {
                lbl_Bilgi.Visible = true;
            }
            else
            {
                lbl_Bilgi.Visible = false;
            }
            lbl_Bilgi.Text = "Açık arıza bildirimi: " + Veri.AcikBildirimSayisi()
                          + "   |   Kayıtlı kullanıcı: " + Veri.Kullanicilar.Rows.Count;
        }

        private void SayfaAc(Form sayfa)
        {
            Hide();
            sayfa.StartPosition = FormStartPosition.CenterScreen;
            sayfa.ShowDialog();
            Show();
            BilgiGuncelle();
        }

        private void btn_MenuRezervasyon_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmRezervasyon());
        }

        private void btn_MenuAkilliOfis_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmAkilliOfis());
        }

        private void btn_MenuAriza_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmAriza());
        }

        private void btn_MenuYonetim_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmYonetim());
        }

        private void btn_Cikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Çıkış yapmak istiyor musunuz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Veri.Aktif = null;
                Close();
            }
        }
    }
}
