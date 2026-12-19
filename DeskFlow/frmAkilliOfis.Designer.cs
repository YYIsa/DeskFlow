namespace DeskFlow
{
    partial class frmAkilliOfis
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnl_UstBar = new System.Windows.Forms.Panel();
            this.lbl_Baslik = new System.Windows.Forms.Label();
            this.btn_AnaMenu = new System.Windows.Forms.Button();
            this.pnl_Pozisyon = new System.Windows.Forms.Panel();
            this.lbl_PozisyonBaslik = new System.Windows.Forms.Label();
            this.lbl_PozisyonAciklama = new System.Windows.Forms.Label();
            this.lbl_Ekipman = new System.Windows.Forms.Label();
            this.chk_Monitor = new System.Windows.Forms.CheckBox();
            this.chk_Dolap = new System.Windows.Forms.CheckBox();
            this.chk_Kahve = new System.Windows.Forms.CheckBox();
            this.chk_Projektor = new System.Windows.Forms.CheckBox();
            this.chk_Otopark = new System.Windows.Forms.CheckBox();
            this.lbl_TalepOzet = new System.Windows.Forms.Label();
            this.btn_TalepGonder = new System.Windows.Forms.Button();
            this.pnl_Sensor = new System.Windows.Forms.Panel();
            this.lbl_SensorBaslik = new System.Windows.Forms.Label();
            this.lbl_SensorAciklama = new System.Windows.Forms.Label();
            this.lbl_Oda = new System.Windows.Forms.Label();
            this.cmb_Oda = new System.Windows.Forms.ComboBox();
            this.lbl_SensorDurum = new System.Windows.Forms.Label();
            this.btn_OdayiSerbestBirak = new System.Windows.Forms.Button();
            this.lst_Olaylar = new System.Windows.Forms.ListBox();
            this.btn_OtomatikSensor = new System.Windows.Forms.Button();
            this.tmr_Sensor = new System.Windows.Forms.Timer(this.components);
            this.lbl_AlgilananKisi = new System.Windows.Forms.Label();
            this.txtb_AlgilananKisi = new System.Windows.Forms.TextBox();
            this.lbl_BosDakika = new System.Windows.Forms.Label();
            this.txtb_BosDakika = new System.Windows.Forms.TextBox();
            this.btn_SensorKontrol = new System.Windows.Forms.Button();
            this.pnl_SensorDeger = new System.Windows.Forms.Panel();
            this.lbl_DegerBaslik = new System.Windows.Forms.Label();
            this.lbl_DegerAciklama = new System.Windows.Forms.Label();
            this.pnl_UstBar.SuspendLayout();
            this.pnl_Pozisyon.SuspendLayout();
            this.pnl_Sensor.SuspendLayout();
            this.pnl_SensorDeger.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_UstBar
            // 
            this.pnl_UstBar.BackColor = System.Drawing.Color.SteelBlue;
            this.pnl_UstBar.Controls.Add(this.lbl_Baslik);
            this.pnl_UstBar.Controls.Add(this.btn_AnaMenu);
            this.pnl_UstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_UstBar.Location = new System.Drawing.Point(0, 0);
            this.pnl_UstBar.Name = "pnl_UstBar";
            this.pnl_UstBar.Size = new System.Drawing.Size(860, 64);
            this.pnl_UstBar.TabIndex = 0;
            // 
            // lbl_Baslik
            // 
            this.lbl_Baslik.AutoSize = true;
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.White;
            this.lbl_Baslik.Location = new System.Drawing.Point(20, 15);
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Size = new System.Drawing.Size(236, 30);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Ekipman ve Akıllı Ofis";
            // 
            // btn_AnaMenu
            // 
            this.btn_AnaMenu.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_AnaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AnaMenu.FlatAppearance.BorderSize = 0;
            this.btn_AnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AnaMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AnaMenu.ForeColor = System.Drawing.Color.White;
            this.btn_AnaMenu.Location = new System.Drawing.Point(696, 14);
            this.btn_AnaMenu.Name = "btn_AnaMenu";
            this.btn_AnaMenu.Size = new System.Drawing.Size(140, 36);
            this.btn_AnaMenu.TabIndex = 1;
            this.btn_AnaMenu.Text = "← Ana Menü";
            this.btn_AnaMenu.UseVisualStyleBackColor = false;
            this.btn_AnaMenu.Click += new System.EventHandler(this.btn_AnaMenu_Click);
            // 
            // pnl_Pozisyon
            // 
            this.pnl_Pozisyon.BackColor = System.Drawing.Color.White;
            this.pnl_Pozisyon.Controls.Add(this.lbl_PozisyonBaslik);
            this.pnl_Pozisyon.Controls.Add(this.lbl_PozisyonAciklama);
            this.pnl_Pozisyon.Controls.Add(this.lbl_Ekipman);
            this.pnl_Pozisyon.Controls.Add(this.chk_Monitor);
            this.pnl_Pozisyon.Controls.Add(this.chk_Dolap);
            this.pnl_Pozisyon.Controls.Add(this.chk_Kahve);
            this.pnl_Pozisyon.Controls.Add(this.chk_Projektor);
            this.pnl_Pozisyon.Controls.Add(this.chk_Otopark);
            this.pnl_Pozisyon.Controls.Add(this.lbl_TalepOzet);
            this.pnl_Pozisyon.Controls.Add(this.btn_TalepGonder);
            this.pnl_Pozisyon.Location = new System.Drawing.Point(24, 88);
            this.pnl_Pozisyon.Name = "pnl_Pozisyon";
            this.pnl_Pozisyon.Size = new System.Drawing.Size(390, 446);
            this.pnl_Pozisyon.TabIndex = 1;
            // 
            // lbl_PozisyonBaslik
            // 
            this.lbl_PozisyonBaslik.AutoSize = true;
            this.lbl_PozisyonBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_PozisyonBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_PozisyonBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_PozisyonBaslik.Name = "lbl_PozisyonBaslik";
            this.lbl_PozisyonBaslik.Size = new System.Drawing.Size(190, 25);
            this.lbl_PozisyonBaslik.TabIndex = 0;
            this.lbl_PozisyonBaslik.Text = "Pozisyon ve Ekipman";
            // 
            // lbl_PozisyonAciklama
            // 
            this.lbl_PozisyonAciklama.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_PozisyonAciklama.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_PozisyonAciklama.Location = new System.Drawing.Point(22, 52);
            this.lbl_PozisyonAciklama.Name = "lbl_PozisyonAciklama";
            this.lbl_PozisyonAciklama.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lbl_PozisyonAciklama.Size = new System.Drawing.Size(346, 100);
            this.lbl_PozisyonAciklama.TabIndex = 2;
            this.lbl_PozisyonAciklama.Text = "Pozisyonunuz";
            this.lbl_PozisyonAciklama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Ekipman
            // 
            this.lbl_Ekipman.AutoSize = true;
            this.lbl_Ekipman.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_Ekipman.Location = new System.Drawing.Point(22, 168);
            this.lbl_Ekipman.Name = "lbl_Ekipman";
            this.lbl_Ekipman.Size = new System.Drawing.Size(258, 15);
            this.lbl_Ekipman.TabIndex = 3;
            this.lbl_Ekipman.Text = "Ekipman (pozisyonunuzun izin verdikleri açıktır)";
            // 
            // chk_Monitor
            // 
            this.chk_Monitor.AutoSize = true;
            this.chk_Monitor.Location = new System.Drawing.Point(24, 192);
            this.chk_Monitor.Name = "chk_Monitor";
            this.chk_Monitor.Size = new System.Drawing.Size(84, 19);
            this.chk_Monitor.TabIndex = 4;
            this.chk_Monitor.Text = "Ek monitör";
            this.chk_Monitor.UseVisualStyleBackColor = true;
            // 
            // chk_Dolap
            // 
            this.chk_Dolap.AutoSize = true;
            this.chk_Dolap.Location = new System.Drawing.Point(24, 220);
            this.chk_Dolap.Name = "chk_Dolap";
            this.chk_Dolap.Size = new System.Drawing.Size(85, 19);
            this.chk_Dolap.TabIndex = 5;
            this.chk_Dolap.Text = "Kilitli dolap";
            this.chk_Dolap.UseVisualStyleBackColor = true;
            // 
            // chk_Kahve
            // 
            this.chk_Kahve.AutoSize = true;
            this.chk_Kahve.Location = new System.Drawing.Point(24, 248);
            this.chk_Kahve.Name = "chk_Kahve";
            this.chk_Kahve.Size = new System.Drawing.Size(209, 19);
            this.chk_Kahve.TabIndex = 6;
            this.chk_Kahve.Text = "Kahve servisi (Takım Lideri ve üstü)";
            this.chk_Kahve.UseVisualStyleBackColor = true;
            // 
            // chk_Projektor
            // 
            this.chk_Projektor.AutoSize = true;
            this.chk_Projektor.Enabled = false;
            this.chk_Projektor.Location = new System.Drawing.Point(24, 276);
            this.chk_Projektor.Name = "chk_Projektor";
            this.chk_Projektor.Size = new System.Drawing.Size(74, 19);
            this.chk_Projektor.TabIndex = 7;
            this.chk_Projektor.Text = "Projektör";
            this.chk_Projektor.UseVisualStyleBackColor = true;
            // 
            // chk_Otopark
            // 
            this.chk_Otopark.AutoSize = true;
            this.chk_Otopark.Enabled = false;
            this.chk_Otopark.Location = new System.Drawing.Point(24, 304);
            this.chk_Otopark.Name = "chk_Otopark";
            this.chk_Otopark.Size = new System.Drawing.Size(218, 19);
            this.chk_Otopark.TabIndex = 8;
            this.chk_Otopark.Text = "Kapalı otopark (Takım Lideri ve üstü)";
            this.chk_Otopark.UseVisualStyleBackColor = true;
            // 
            // lbl_TalepOzet
            // 
            this.lbl_TalepOzet.AutoSize = true;
            this.lbl_TalepOzet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_TalepOzet.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_TalepOzet.Location = new System.Drawing.Point(22, 344);
            this.lbl_TalepOzet.Name = "lbl_TalepOzet";
            this.lbl_TalepOzet.Size = new System.Drawing.Size(135, 20);
            this.lbl_TalepOzet.TabIndex = 9;
            this.lbl_TalepOzet.Text = "Seçilen ekipman: -";
            // 
            // btn_TalepGonder
            // 
            this.btn_TalepGonder.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_TalepGonder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_TalepGonder.FlatAppearance.BorderSize = 0;
            this.btn_TalepGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TalepGonder.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btn_TalepGonder.ForeColor = System.Drawing.Color.White;
            this.btn_TalepGonder.Location = new System.Drawing.Point(22, 382);
            this.btn_TalepGonder.Name = "btn_TalepGonder";
            this.btn_TalepGonder.Size = new System.Drawing.Size(346, 44);
            this.btn_TalepGonder.TabIndex = 10;
            this.btn_TalepGonder.Text = "Ekipman Talebi Gönder";
            this.btn_TalepGonder.UseVisualStyleBackColor = false;
            this.btn_TalepGonder.Click += new System.EventHandler(this.btn_TalepGonder_Click);
            // 
            // pnl_Sensor
            // 
            this.pnl_Sensor.BackColor = System.Drawing.Color.White;
            this.pnl_Sensor.Controls.Add(this.lbl_SensorBaslik);
            this.pnl_Sensor.Controls.Add(this.lbl_SensorAciklama);
            this.pnl_Sensor.Controls.Add(this.lbl_Oda);
            this.pnl_Sensor.Controls.Add(this.cmb_Oda);
            this.pnl_Sensor.Controls.Add(this.lbl_SensorDurum);
            this.pnl_Sensor.Controls.Add(this.btn_OdayiSerbestBirak);
            this.pnl_Sensor.Controls.Add(this.lst_Olaylar);
            this.pnl_Sensor.Controls.Add(this.btn_OtomatikSensor);
            this.pnl_Sensor.Location = new System.Drawing.Point(438, 88);
            this.pnl_Sensor.Name = "pnl_Sensor";
            this.pnl_Sensor.Size = new System.Drawing.Size(398, 446);
            this.pnl_Sensor.TabIndex = 2;
            // 
            // lbl_SensorBaslik
            // 
            this.lbl_SensorBaslik.AutoSize = true;
            this.lbl_SensorBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_SensorBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_SensorBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_SensorBaslik.Name = "lbl_SensorBaslik";
            this.lbl_SensorBaslik.Size = new System.Drawing.Size(168, 25);
            this.lbl_SensorBaslik.TabIndex = 0;
            this.lbl_SensorBaslik.Text = "Akıllı Oda Sensörü";
            // 
            // lbl_SensorAciklama
            // 
            this.lbl_SensorAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_SensorAciklama.Location = new System.Drawing.Point(22, 44);
            this.lbl_SensorAciklama.Name = "lbl_SensorAciklama";
            this.lbl_SensorAciklama.Size = new System.Drawing.Size(356, 32);
            this.lbl_SensorAciklama.TabIndex = 1;
            this.lbl_SensorAciklama.Text = "Oda 15 dakika boş kalırsa rezervasyon iptal edilir. Değerleri aşağıya giriniz.";
            // 
            // lbl_Oda
            // 
            this.lbl_Oda.AutoSize = true;
            this.lbl_Oda.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_Oda.Location = new System.Drawing.Point(22, 84);
            this.lbl_Oda.Name = "lbl_Oda";
            this.lbl_Oda.Size = new System.Drawing.Size(29, 15);
            this.lbl_Oda.TabIndex = 2;
            this.lbl_Oda.Text = "Oda";
            // 
            // cmb_Oda
            // 
            this.cmb_Oda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Oda.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmb_Oda.FormattingEnabled = true;
            this.cmb_Oda.Location = new System.Drawing.Point(22, 103);
            this.cmb_Oda.Name = "cmb_Oda";
            this.cmb_Oda.Size = new System.Drawing.Size(356, 27);
            this.cmb_Oda.TabIndex = 3;
            // 
            // lbl_SensorDurum
            // 
            this.lbl_SensorDurum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_SensorDurum.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_SensorDurum.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_SensorDurum.Location = new System.Drawing.Point(22, 146);
            this.lbl_SensorDurum.Name = "lbl_SensorDurum";
            this.lbl_SensorDurum.Size = new System.Drawing.Size(356, 40);
            this.lbl_SensorDurum.TabIndex = 9;
            this.lbl_SensorDurum.Text = "Bekleniyor";
            this.lbl_SensorDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_OdayiSerbestBirak
            // 
            this.btn_OdayiSerbestBirak.BackColor = System.Drawing.Color.Firebrick;
            this.btn_OdayiSerbestBirak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_OdayiSerbestBirak.FlatAppearance.BorderColor = System.Drawing.Color.Firebrick;
            this.btn_OdayiSerbestBirak.FlatAppearance.BorderSize = 0;
            this.btn_OdayiSerbestBirak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_OdayiSerbestBirak.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_OdayiSerbestBirak.ForeColor = System.Drawing.Color.White;
            this.btn_OdayiSerbestBirak.Location = new System.Drawing.Point(22, 194);
            this.btn_OdayiSerbestBirak.Name = "btn_OdayiSerbestBirak";
            this.btn_OdayiSerbestBirak.Size = new System.Drawing.Size(356, 32);
            this.btn_OdayiSerbestBirak.TabIndex = 10;
            this.btn_OdayiSerbestBirak.Text = "Odayı Boşalt";
            this.btn_OdayiSerbestBirak.UseVisualStyleBackColor = false;
            this.btn_OdayiSerbestBirak.Visible = false;
            this.btn_OdayiSerbestBirak.Click += new System.EventHandler(this.btn_OdayiSerbestBirak_Click);
            // 
            // lst_Olaylar
            // 
            this.lst_Olaylar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lst_Olaylar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lst_Olaylar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lst_Olaylar.FormattingEnabled = true;
            this.lst_Olaylar.ItemHeight = 15;
            this.lst_Olaylar.Location = new System.Drawing.Point(22, 238);
            this.lst_Olaylar.Name = "lst_Olaylar";
            this.lst_Olaylar.Size = new System.Drawing.Size(356, 135);
            this.lst_Olaylar.TabIndex = 11;
            // 
            // btn_OtomatikSensor
            // 
            this.btn_OtomatikSensor.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_OtomatikSensor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_OtomatikSensor.FlatAppearance.BorderSize = 0;
            this.btn_OtomatikSensor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_OtomatikSensor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_OtomatikSensor.ForeColor = System.Drawing.Color.White;
            this.btn_OtomatikSensor.Location = new System.Drawing.Point(22, 385);
            this.btn_OtomatikSensor.Name = "btn_OtomatikSensor";
            this.btn_OtomatikSensor.Size = new System.Drawing.Size(356, 38);
            this.btn_OtomatikSensor.TabIndex = 12;
            this.btn_OtomatikSensor.Text = "Otomatik Sensör: KAPALI";
            this.btn_OtomatikSensor.UseVisualStyleBackColor = false;
            this.btn_OtomatikSensor.Click += new System.EventHandler(this.btn_OtomatikSensor_Click);
            // 
            // tmr_Sensor
            // 
            this.tmr_Sensor.Interval = 2000;
            this.tmr_Sensor.Tick += new System.EventHandler(this.tmr_Sensor_Tick);
            // 
            // lbl_AlgilananKisi
            // 
            this.lbl_AlgilananKisi.AutoSize = true;
            this.lbl_AlgilananKisi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_AlgilananKisi.Location = new System.Drawing.Point(20, 50);
            this.lbl_AlgilananKisi.Name = "lbl_AlgilananKisi";
            this.lbl_AlgilananKisi.Size = new System.Drawing.Size(77, 15);
            this.lbl_AlgilananKisi.TabIndex = 4;
            this.lbl_AlgilananKisi.Text = "Algılanan kişi";
            // 
            // txtb_AlgilananKisi
            // 
            this.txtb_AlgilananKisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_AlgilananKisi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_AlgilananKisi.Location = new System.Drawing.Point(116, 46);
            this.txtb_AlgilananKisi.Name = "txtb_AlgilananKisi";
            this.txtb_AlgilananKisi.Size = new System.Drawing.Size(120, 26);
            this.txtb_AlgilananKisi.TabIndex = 5;
            // 
            // lbl_BosDakika
            // 
            this.lbl_BosDakika.AutoSize = true;
            this.lbl_BosDakika.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_BosDakika.Location = new System.Drawing.Point(262, 50);
            this.lbl_BosDakika.Name = "lbl_BosDakika";
            this.lbl_BosDakika.Size = new System.Drawing.Size(106, 15);
            this.lbl_BosDakika.TabIndex = 6;
            this.lbl_BosDakika.Text = "Boş kalma (dakika)";
            // 
            // txtb_BosDakika
            // 
            this.txtb_BosDakika.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_BosDakika.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_BosDakika.Location = new System.Drawing.Point(384, 46);
            this.txtb_BosDakika.Name = "txtb_BosDakika";
            this.txtb_BosDakika.Size = new System.Drawing.Size(120, 26);
            this.txtb_BosDakika.TabIndex = 7;
            // 
            // btn_SensorKontrol
            // 
            this.btn_SensorKontrol.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_SensorKontrol.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SensorKontrol.FlatAppearance.BorderSize = 0;
            this.btn_SensorKontrol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SensorKontrol.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btn_SensorKontrol.ForeColor = System.Drawing.Color.White;
            this.btn_SensorKontrol.Location = new System.Drawing.Point(556, 38);
            this.btn_SensorKontrol.Name = "btn_SensorKontrol";
            this.btn_SensorKontrol.Size = new System.Drawing.Size(236, 42);
            this.btn_SensorKontrol.TabIndex = 8;
            this.btn_SensorKontrol.Text = "Sensörü Kontrol Et";
            this.btn_SensorKontrol.UseVisualStyleBackColor = false;
            this.btn_SensorKontrol.Click += new System.EventHandler(this.btn_SensorKontrol_Click);
            // 
            // pnl_SensorDeger
            // 
            this.pnl_SensorDeger.BackColor = System.Drawing.Color.White;
            this.pnl_SensorDeger.Controls.Add(this.lbl_DegerBaslik);
            this.pnl_SensorDeger.Controls.Add(this.lbl_DegerAciklama);
            this.pnl_SensorDeger.Controls.Add(this.lbl_AlgilananKisi);
            this.pnl_SensorDeger.Controls.Add(this.txtb_AlgilananKisi);
            this.pnl_SensorDeger.Controls.Add(this.lbl_BosDakika);
            this.pnl_SensorDeger.Controls.Add(this.txtb_BosDakika);
            this.pnl_SensorDeger.Controls.Add(this.btn_SensorKontrol);
            this.pnl_SensorDeger.Location = new System.Drawing.Point(24, 554);
            this.pnl_SensorDeger.Name = "pnl_SensorDeger";
            this.pnl_SensorDeger.Size = new System.Drawing.Size(812, 96);
            this.pnl_SensorDeger.TabIndex = 3;
            // 
            // lbl_DegerBaslik
            // 
            this.lbl_DegerBaslik.AutoSize = true;
            this.lbl_DegerBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_DegerBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_DegerBaslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_DegerBaslik.Name = "lbl_DegerBaslik";
            this.lbl_DegerBaslik.Size = new System.Drawing.Size(198, 17);
            this.lbl_DegerBaslik.TabIndex = 0;
            this.lbl_DegerBaslik.Text = "Sensör yerine geçecek değerler";
            // 
            // lbl_DegerAciklama
            // 
            this.lbl_DegerAciklama.AutoSize = true;
            this.lbl_DegerAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_DegerAciklama.Location = new System.Drawing.Point(240, 13);
            this.lbl_DegerAciklama.Name = "lbl_DegerAciklama";
            this.lbl_DegerAciklama.Size = new System.Drawing.Size(223, 15);
            this.lbl_DegerAciklama.TabIndex = 1;
            this.lbl_DegerAciklama.Text = "(gerçek sensör olmadığı için elle giriliyor)";
            // 
            // frmAkilliOfis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(860, 674);
            this.Controls.Add(this.pnl_SensorDeger);
            this.Controls.Add(this.pnl_Sensor);
            this.Controls.Add(this.pnl_Pozisyon);
            this.Controls.Add(this.pnl_UstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAkilliOfis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DeskFlow - Ekipman ve Akıllı Ofis";
            this.Load += new System.EventHandler(this.frmAkilliOfis_Load);
            this.pnl_UstBar.ResumeLayout(false);
            this.pnl_UstBar.PerformLayout();
            this.pnl_Pozisyon.ResumeLayout(false);
            this.pnl_Pozisyon.PerformLayout();
            this.pnl_Sensor.ResumeLayout(false);
            this.pnl_Sensor.PerformLayout();
            this.pnl_SensorDeger.ResumeLayout(false);
            this.pnl_SensorDeger.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_UstBar;
        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Button btn_AnaMenu;
        private System.Windows.Forms.Panel pnl_Pozisyon;
        private System.Windows.Forms.Label lbl_PozisyonBaslik;
        private System.Windows.Forms.Label lbl_PozisyonAciklama;
        private System.Windows.Forms.Label lbl_Ekipman;
        private System.Windows.Forms.CheckBox chk_Monitor;
        private System.Windows.Forms.CheckBox chk_Dolap;
        private System.Windows.Forms.CheckBox chk_Kahve;
        private System.Windows.Forms.CheckBox chk_Projektor;
        private System.Windows.Forms.CheckBox chk_Otopark;
        private System.Windows.Forms.Label lbl_TalepOzet;
        private System.Windows.Forms.Button btn_TalepGonder;
        private System.Windows.Forms.Panel pnl_Sensor;
        private System.Windows.Forms.Label lbl_SensorBaslik;
        private System.Windows.Forms.Label lbl_SensorAciklama;
        private System.Windows.Forms.Label lbl_Oda;
        private System.Windows.Forms.ComboBox cmb_Oda;
        private System.Windows.Forms.Label lbl_AlgilananKisi;
        private System.Windows.Forms.TextBox txtb_AlgilananKisi;
        private System.Windows.Forms.Label lbl_BosDakika;
        private System.Windows.Forms.TextBox txtb_BosDakika;
        private System.Windows.Forms.Button btn_SensorKontrol;
        private System.Windows.Forms.Label lbl_SensorDurum;
        private System.Windows.Forms.Button btn_OdayiSerbestBirak;
        private System.Windows.Forms.ListBox lst_Olaylar;
        private System.Windows.Forms.Button btn_OtomatikSensor;
        private System.Windows.Forms.Timer tmr_Sensor;
        private System.Windows.Forms.Panel pnl_SensorDeger;
        private System.Windows.Forms.Label lbl_DegerBaslik;
        private System.Windows.Forms.Label lbl_DegerAciklama;
    }
}
