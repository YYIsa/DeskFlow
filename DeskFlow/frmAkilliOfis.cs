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
            ButonRenkleri.Boya(this);
            cboOda.Items.AddRange(Veri.Odalar);

            tmrSensor.Tick += tmrSensor_Tick;
            btnOtomatikSensor.Click += btnOtomatikSensor_Click;

            if (Veri.Aktif is Yonetici)
            {
                grpUyelik.Enabled = false;
                chkProjektor.Enabled = true;
                chkOtopark.Enabled = true;
                lblUyelikAciklama.Text = Veri.Aktif.HizmetAciklamasi();
                return;
            }

            rdbStandart.Checked = Veri.Aktif.RolAdi == "Standart Üye";
            rdbPro.Checked = Veri.Aktif.RolAdi == "Pro Üye";
            rdbKurumsal.Checked = Veri.Aktif.RolAdi == "Kurumsal Üye";
            HizmetleriGoster();
        }

        private Kullanici SecilenUyelik()
        {
            string seviye = "Standart Üye";
            if (rdbKurumsal.Checked)
            {
                seviye = "Kurumsal Üye";
            }
            else if (rdbPro.Checked)
            {
                seviye = "Pro Üye";
            }

            return Kullanici.Olustur(seviye, Veri.Aktif.AdSoyad, Veri.Aktif.Eposta, Veri.Aktif.Sifre);
        }

        private void HizmetleriGoster()
        {
            Kullanici secilen = SecilenUyelik();

            chkProjektor.Enabled = secilen.ProjektorKullanabilir;
            chkOtopark.Enabled = secilen.OtoparkKullanabilir;
            if (!chkProjektor.Enabled)
            {
                chkProjektor.Checked = false;
            }
            if (!chkOtopark.Enabled)
            {
                chkOtopark.Checked = false;
            }

            lblUyelikAciklama.Text = secilen.HizmetAciklamasi() + " (aylık " + secilen.AylikUcret + " TL)";
        }

        private void Uyelik_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = (RadioButton)sender;
            if (rdb.Checked)
            {
                HizmetleriGoster();
            }
        }

        private void btnUyelikKaydet_Click(object sender, EventArgs e)
        {
            int ekUcret = 0;
            if (chkMonitor.Checked) ekUcret += 50;
            if (chkDolap.Checked) ekUcret += 30;
            if (chkKahve.Checked) ekUcret += 40;
            if (chkProjektor.Checked) ekUcret += 100;
            if (chkOtopark.Checked) ekUcret += 75;

            if (!(Veri.Aktif is Yonetici))
            {
                Kullanici yeni = SecilenUyelik();
                Veri.Kullanicilar.Rows.Find(Veri.Aktif.Eposta)["Rol"] = yeni.RolAdi;
                Veri.Aktif = yeni;
                Veri.Kaydet();
            }

            int toplam = Veri.Aktif.AylikUcret + ekUcret;
            lblEkUcret.Text = "Aylık: " + Veri.Aktif.AylikUcret + " + " + ekUcret + " = " + toplam + " TL";
            OlayEkle("Üyelik: " + Veri.Aktif.RolAdi + ", aylık " + toplam + " TL");
            MessageBox.Show("Üyeliğiniz güncellendi: " + Veri.Aktif.RolAdi, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OlayEkle(string olay)
        {
            lstOlaylar.Items.Add(DateTime.Now.ToShortTimeString() + " - " + olay);
        }

        private void SensorDurumu(string yazi, Color zemin, Color renk)
        {
            lblSensorDurum.Text = yazi;
            lblSensorDurum.BackColor = zemin;
            lblSensorDurum.ForeColor = renk;
        }

        private void btnSensorKontrol_Click(object sender, EventArgs e)
        {
            if (cboOda.SelectedIndex == -1)
            {
                Veri.Uyar("Önce bir oda seçin.");
                return;
            }

            int kisi;
            int bosDakika;
            try
            {
                // harf girilirse Convert hata fırlatır, program çökmesin diye yakalıyoruz
                kisi = Convert.ToInt32(txtAlgilananKisi.Text);
                bosDakika = Convert.ToInt32(txtBosDakika.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Kişi sayısı ve boş kalma süresine sadece rakam yazın.", "Veri Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (OverflowException)
            {
                MessageBox.Show("Girdiğiniz sayı çok büyük.", "Kapasite Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (kisi < 0 || bosDakika < 0)
            {
                Veri.Uyar("Değerler negatif olamaz.");
                return;
            }

            bool bosaltilmali = kisi == 0 && bosDakika >= 15;

            if (bosaltilmali)
            {
                SensorDurumu("Oda boş, rezervasyon iptal edildi", Tema.Kirmizi, Color.White);
            }
            else if (kisi == 0)
            {
                SensorDurumu("Oda boş, kullanıcı bekleniyor", Tema.Turuncu, Color.White);
            }
            else
            {
                SensorDurumu("Oda kullanımda", Tema.Yesil, Color.White);
            }

            btnOdayiSerbestBirak.Visible = bosaltilmali;
            OlayEkle(cboOda.Text + ": " + lblSensorDurum.Text);
        }

        private void btnOdayiSerbestBirak_Click(object sender, EventArgs e)
        {
            OlayEkle(cboOda.Text + " boşaltıldı.");
            MessageBox.Show(cboOda.Text + " tekrar rezervasyona açıldı.");

            btnOdayiSerbestBirak.Visible = false;
            SensorDurumu("Bekleniyor", Color.WhiteSmoke, Color.Black);
        }

        private void btnOtomatikSensor_Click(object sender, EventArgs e)
        {
            if (tmrSensor.Enabled)
            {
                tmrSensor.Stop();
                btnOtomatikSensor.Text = "Otomatik Sensör: KAPALI";
                OlayEkle("Otomatik sensör durduruldu.");
            }
            else
            {
                if (cboOda.SelectedIndex == -1)
                {
                    cboOda.SelectedIndex = 0;
                }
                bosSure = 0;
                tmrSensor.Start();
                btnOtomatikSensor.Text = "Otomatik Sensör: AÇIK";
                OlayEkle("Otomatik sensör başladı.");
            }
        }

        private void tmrSensor_Tick(object sender, EventArgs e)
        {
            // oda boşaldıysa büyük ihtimalle boş kalsın, yoksa rastgele 0-3 kişi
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

            txtAlgilananKisi.Text = kisi.ToString();
            txtBosDakika.Text = bosSure.ToString();
            btnSensorKontrol_Click(sender, e);

            // oda boşaltılacaksa sensörü durdur, kullanıcı "Odayı Boşalt" desin
            if (btnOdayiSerbestBirak.Visible)
            {
                tmrSensor.Stop();
                btnOtomatikSensor.Text = "Otomatik Sensör: KAPALI";
            }
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pnlUyelik_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstOlaylar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnlUstBar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
