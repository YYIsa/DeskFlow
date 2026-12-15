using System;
using System.Drawing;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DeskFlow
{
    public partial class frmAriza : Form
    {
        List<int> bildirimNolari = new List<int>();

        public frmAriza()
        {
            InitializeComponent();
        }

        private void frmAriza_Load(object sender, EventArgs e)
        {
            cmb_Konum.Items.AddRange(Veri.Odalar);

            if (Veri.Aktif.YonetimPaneliGirebilir)
            {
                lbl_ListeBaslik.Text = "Tüm Bildirimler";
            }
            ListeyiDoldur();

            lbl_AcikSayisi.Text = "Açık bildirim: " + Veri.AcikBildirimSayisi();
        }

        private void ListeyiDoldur()
        {
            lst_Bildirimler.Items.Clear();
            bildirimNolari.Clear();

            for (int i = 0; i < Veri.Bildirimler.Rows.Count; i++)
            {
                DataRow b = Veri.Bildirimler.Rows[i];

                if (Veri.Aktif.YonetimPaneliGirebilir || b["Gonderen"].ToString() == Veri.Aktif.Eposta)
                {
                    lst_Bildirimler.Items.Add("#" + b["No"] + " [" + b["Oncelik"] + "] " + b["Konum"] + " - " + b["Tur"] + " | " + b["Durum"]);
                    bildirimNolari.Add(Convert.ToInt32(b["No"]));
                }
            }
            txtb_Detay.Text = "Listeden bir bildirim seçin.";
        }

        private void cmb_Tur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_Tur.Text == "Elektrik")
            {
                rdb_Dusuk.Enabled = false;
                rdb_Acil.Checked = true;
            }
            else
            {
                rdb_Dusuk.Enabled = true;
                if (cmb_Tur.Text == "İnternet / Wi-Fi")
                {
                    rdb_Orta.Checked = true;
                }
            }
        }

        private void Oncelik_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_Acil.Checked)
            {
                lbl_Uyari.Visible = true;
            }
            else
            {
                lbl_Uyari.Visible = false;
            }
        }

        private void btn_Gonder_Click(object sender, EventArgs e)
        {
            if (cmb_Konum.SelectedIndex == -1 || cmb_Tur.SelectedIndex == -1)
            {
                Veri.Uyar("Konum ve arıza türünü seçin.");
                return;
            }

            string aciklama = txtb_Aciklama.Text.Trim();
            if (aciklama.Length < 10)
            {
                Veri.Uyar("Açıklama biraz kısa kaldı, en az 10 karakter yazın.");
                txtb_Aciklama.Focus();
                return;
            }

            string oncelik;
            if (rdb_Acil.Checked)
            {
                oncelik = "Acil";
            }
            else if (rdb_Orta.Checked)
            {
                oncelik = "Orta";
            }
            else
            {
                oncelik = "Düşük";
            }

            if (chk_Tekrar.Checked)
            {
                aciklama += " (Bu sorun daha önce de yaşandı.)";
            }

            do
            {
                Veri.BildirimNo++;
            }
            while (Veri.Bildirimler.Rows.Find(Veri.BildirimNo) != null);

            MySqlCommand komut = new MySqlCommand("INSERT INTO bildirimler (No, Tarih, Gonderen, Konum, Tur, Oncelik, Aciklama, Durum) "
                                                + "VALUES (@no, @tarih, @gonderen, @konum, @tur, @oncelik, @aciklama, 'Açık')");
            komut.Parameters.AddWithValue("@no", Veri.BildirimNo);
            komut.Parameters.AddWithValue("@tarih", DateTime.Now);
            komut.Parameters.AddWithValue("@gonderen", Veri.Aktif.Eposta);
            komut.Parameters.AddWithValue("@konum", cmb_Konum.Text);
            komut.Parameters.AddWithValue("@tur", cmb_Tur.Text);
            komut.Parameters.AddWithValue("@oncelik", oncelik);
            komut.Parameters.AddWithValue("@aciklama", aciklama);
            if (!Veri.Calistir(komut))
            {
                return;
            }
            Veri.BildirimleriYenile();
            ListeyiDoldur();

            lbl_AcikSayisi.Text = "Açık bildirim: " + Veri.AcikBildirimSayisi();
            MessageBox.Show("Bildiriminizi aldık. Bildirim no: " + Veri.BildirimNo, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cmb_Konum.SelectedIndex = -1;
            cmb_Tur.SelectedIndex = -1;
            rdb_Dusuk.Enabled = true;
            rdb_Dusuk.Checked = true;
            txtb_Aciklama.Clear();
            chk_Tekrar.Checked = false;
        }

        private void lst_Bildirimler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lst_Bildirimler.SelectedIndex == -1)
            {
                txtb_Detay.Text = "Listeden bir bildirim seçin.";
                return;
            }

            int no = bildirimNolari[lst_Bildirimler.SelectedIndex];
            DataRow b = Veri.Bildirimler.Rows.Find(no);

            txtb_Detay.Text = "Bildirim no: " + b["No"] + "\r\n"
                          + "Tarih: " + b["Tarih"] + "\r\n"
                          + "Gönderen: " + b["Gonderen"] + "\r\n"
                          + "Konum: " + b["Konum"] + "\r\n"
                          + "Tür: " + b["Tur"] + "  |  Öncelik: " + b["Oncelik"] + "\r\n"
                          + "Durum: " + b["Durum"] + "\r\n\r\n"
                          + "Açıklama:\r\n" + b["Aciklama"];
        }

        private void btn_AnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
