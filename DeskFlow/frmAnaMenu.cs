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
                btnMenuYonetim.Enabled = false;
                btnMenuYonetim.BackColor = Tema.Gri;
                btnMenuYonetim.Font = new Font("Segoe UI Symbol", 13F, FontStyle.Bold);
                btnMenuYonetim.Text = "🔒 Yönetim Paneli\r\nSadece yönetici girebilir";
            }

            BilgiGuncelle();
        }

        private void BilgiGuncelle()
        {
            lblKullanici.Text = Veri.Aktif.AdSoyad + " (" + Veri.Aktif.RolAdi + ")";
            lblBilgi.Visible = Veri.Aktif.YonetimPaneliGirebilir;
            lblBilgi.Text = "Açık arıza bildirimi: " + Veri.AcikBildirimSayisi()
                          + "   |   Kayıtlı kullanıcı: " + Veri.Kullanicilar.Rows.Count;
        }

        private void SayfaAc(Form sayfa)
        {
            Size boyut = sayfa.ClientSize;

            sayfa.TopLevel = false;
            sayfa.FormBorderStyle = FormBorderStyle.None;
            sayfa.Dock = DockStyle.Fill;
            sayfa.FormClosed += Sayfa_FormClosed;

            pnlMenu.Visible = false;
            Controls.Add(sayfa);
            ClientSize = boyut;
            Text = sayfa.Text;
            CenterToScreen();
            sayfa.Show();
        }

        private void Sayfa_FormClosed(object sender, FormClosedEventArgs e)
        {
            Controls.Remove((Form)sender);
            pnlMenu.Visible = true;
            ClientSize = new Size(760, 470);
            Text = "DeskFlow - Ana Menü";
            CenterToScreen();
            BilgiGuncelle();
        }

        private void btnMenuRezervasyon_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmRezervasyon());
        }

        private void btnMenuAkilliOfis_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmAkilliOfis());
        }

        private void btnMenuAriza_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmAriza());
        }

        private void btnMenuYonetim_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmYonetim());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Çıkış yapmak istiyor musunuz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Veri.Aktif = null;
                Close();
            }
        }

        private void lblKullanici_Click(object sender, EventArgs e)
        {

        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
