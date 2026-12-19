using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeskFlow
{
    public partial class frmAkilliOfis : Form
    {
        Random rnd = new Random();
        int bosSure = 0;

        public frmAkilliOfis()
        {
            InitializeComponent();
        }

        private void frmAkilliOfis_Load(object sender, EventArgs e)
        {
            cmb_Oda.Items.AddRange(Veri.Odalar);

            lbl_PozisyonAciklama.Text = "Pozisyonunuz: " + Veri.Aktif.RolAdi + "\r\n" + Veri.Aktif.HizmetAciklamasi();

            chk_Monitor.Enabled = Veri.Aktif.EkipmanKullanabilir;
            chk_Dolap.Enabled = Veri.Aktif.EkipmanKullanabilir;
            chk_Projektor.Enabled = Veri.Aktif.EkipmanKullanabilir;
            chk_Kahve.Enabled = Veri.Aktif.KahveKullanabilir;
            chk_Otopark.Enabled = Veri.Aktif.OtoparkKullanabilir;

            if (!Veri.Aktif.EkipmanKullanabilir)
            {
                lbl_TalepOzet.Text = "Ekipman Kıdemli Çalışan ve üstüne açıktır.";
                btn_TalepGonder.Enabled = false;
            }
        }

        private void btn_TalepGonder_Click(object sender, EventArgs e)
        {
            string secilenler = "";
            if (chk_Monitor.Checked)
            {
                secilenler += "Ek monitör, ";
            }
            if (chk_Dolap.Checked)
            {
                secilenler += "Kilitli dolap, ";
            }
            if (chk_Kahve.Checked)
            {
                secilenler += "Kahve servisi, ";
            }
            if (chk_Projektor.Checked)
            {
                secilenler += "Projektör, ";
            }
            if (chk_Otopark.Checked)
            {
                secilenler += "Kapalı otopark, ";
            }

            if (secilenler == "")
            {
                Veri.Uyar("En az bir ekipman seçin.");
                return;
            }

            secilenler = secilenler.Substring(0, secilenler.Length - 2);
            lbl_TalepOzet.Text = "Seçilen ekipman: " + secilenler;
            OlayEkle(Veri.Aktif.AdSoyad + " talep etti: " + secilenler);
            MessageBox.Show("Ekipman talebiniz alındı:\r\n" + secilenler, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OlayEkle(string olay)
        {
            lst_Olaylar.Items.Add(DateTime.Now.ToShortTimeString() + " - " + olay);
        }

        private void btn_SensorKontrol_Click(object sender, EventArgs e)
        {
            if (cmb_Oda.SelectedIndex == -1)
            {
                Veri.Uyar("Önce bir oda seçin.");
                return;
            }

            int kisi;
            int bosDakika;
            if (!int.TryParse(txtb_AlgilananKisi.Text, out kisi) || !int.TryParse(txtb_BosDakika.Text, out bosDakika)
                || kisi < 0 || bosDakika < 0)
            {
                Veri.Uyar("Kişi ve dakika için 0 veya daha büyük bir sayı girin.");
                return;
            }

            if (kisi == 0 && bosDakika >= 15)
            {
                lbl_SensorDurum.Text = "Oda boş, rezervasyon iptal edildi";
                lbl_SensorDurum.BackColor = Color.Firebrick;
            }
            else if (kisi == 0)
            {
                lbl_SensorDurum.Text = "Oda boş, kullanıcı bekleniyor";
                lbl_SensorDurum.BackColor = Color.DarkOrange;
            }
            else
            {
                lbl_SensorDurum.Text = "Oda kullanımda";
                lbl_SensorDurum.BackColor = Color.ForestGreen;
            }
            lbl_SensorDurum.ForeColor = Color.White;
            btn_OdayiSerbestBirak.Visible = kisi == 0 && bosDakika >= 15;
            OlayEkle(cmb_Oda.Text + ": " + lbl_SensorDurum.Text);
        }

        private void btn_OdayiSerbestBirak_Click(object sender, EventArgs e)
        {
            OlayEkle(cmb_Oda.Text + " boşaltıldı.");
            MessageBox.Show(cmb_Oda.Text + " tekrar rezervasyona açıldı.");

            btn_OdayiSerbestBirak.Visible = false;
            lbl_SensorDurum.Text = "Bekleniyor";
            lbl_SensorDurum.BackColor = Color.WhiteSmoke;
            lbl_SensorDurum.ForeColor = Color.Black;
        }

        private void btn_OtomatikSensor_Click(object sender, EventArgs e)
        {
            if (tmr_Sensor.Enabled)
            {
                tmr_Sensor.Stop();
                btn_OtomatikSensor.Text = "Otomatik Sensör: KAPALI";
                OlayEkle("Otomatik sensör durduruldu.");
            }
            else
            {
                if (cmb_Oda.SelectedIndex == -1)
                {
                    cmb_Oda.SelectedIndex = 0;
                }
                bosSure = 0;
                tmr_Sensor.Start();
                btn_OtomatikSensor.Text = "Otomatik Sensör: AÇIK";
                OlayEkle("Otomatik sensör başladı.");
            }
        }

        private void tmr_Sensor_Tick(object sender, EventArgs e)
        {
            int kisi;
            if (bosSure > 0 && rnd.Next(0, 10) < 8)
            {
                kisi = 0;
            }
            else
            {
                kisi = rnd.Next(0, 4);
            }

            if (kisi == 0)
            {
                bosSure += 5;
            }
            else
            {
                bosSure = 0;
            }

            txtb_AlgilananKisi.Text = kisi.ToString();
            txtb_BosDakika.Text = bosSure.ToString();
            btn_SensorKontrol_Click(sender, e);

            if (btn_OdayiSerbestBirak.Visible)
            {
                tmr_Sensor.Stop();
                btn_OtomatikSensor.Text = "Otomatik Sensör: KAPALI";
            }
        }

        private void btn_AnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
