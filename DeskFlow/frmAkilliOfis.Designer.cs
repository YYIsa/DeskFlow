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
            this.pnlUstBar = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.pnlUyelik = new System.Windows.Forms.Panel();
            this.lblUyelikBaslik = new System.Windows.Forms.Label();
            this.grpUyelik = new System.Windows.Forms.GroupBox();
            this.rdbStandart = new System.Windows.Forms.RadioButton();
            this.rdbPro = new System.Windows.Forms.RadioButton();
            this.rdbKurumsal = new System.Windows.Forms.RadioButton();
            this.lblUyelikAciklama = new System.Windows.Forms.Label();
            this.lblEkipman = new System.Windows.Forms.Label();
            this.chkMonitor = new System.Windows.Forms.CheckBox();
            this.chkDolap = new System.Windows.Forms.CheckBox();
            this.chkKahve = new System.Windows.Forms.CheckBox();
            this.chkProjektor = new System.Windows.Forms.CheckBox();
            this.chkOtopark = new System.Windows.Forms.CheckBox();
            this.lblEkUcret = new System.Windows.Forms.Label();
            this.btnUyelikKaydet = new System.Windows.Forms.Button();
            this.pnlSensor = new System.Windows.Forms.Panel();
            this.lblSensorBaslik = new System.Windows.Forms.Label();
            this.lblSensorAciklama = new System.Windows.Forms.Label();
            this.lblOda = new System.Windows.Forms.Label();
            this.cboOda = new System.Windows.Forms.ComboBox();
            this.lblSensorDurum = new System.Windows.Forms.Label();
            this.btnOdayiSerbestBirak = new System.Windows.Forms.Button();
            this.lstOlaylar = new System.Windows.Forms.ListBox();
            this.btnOtomatikSensor = new System.Windows.Forms.Button();
            this.tmrSensor = new System.Windows.Forms.Timer(this.components);
            this.lblAlgilananKisi = new System.Windows.Forms.Label();
            this.txtAlgilananKisi = new System.Windows.Forms.TextBox();
            this.lblBosDakika = new System.Windows.Forms.Label();
            this.txtBosDakika = new System.Windows.Forms.TextBox();
            this.btnSensorKontrol = new System.Windows.Forms.Button();
            this.pnlSensorDeger = new System.Windows.Forms.Panel();
            this.lblDegerBaslik = new System.Windows.Forms.Label();
            this.lblDegerAciklama = new System.Windows.Forms.Label();
            this.pnlUstBar.SuspendLayout();
            this.pnlUyelik.SuspendLayout();
            this.grpUyelik.SuspendLayout();
            this.pnlSensor.SuspendLayout();
            this.pnlSensorDeger.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUstBar
            // 
            this.pnlUstBar.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlUstBar.Controls.Add(this.lblBaslik);
            this.pnlUstBar.Controls.Add(this.btnAnaMenu);
            this.pnlUstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBar.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBar.Name = "pnlUstBar";
            this.pnlUstBar.Size = new System.Drawing.Size(860, 64);
            this.pnlUstBar.TabIndex = 0;
            this.pnlUstBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlUstBar_Paint);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(211, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Üyelik ve Akıllı Ofis";
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.Location = new System.Drawing.Point(696, 14);
            this.btnAnaMenu.Name = "btnAnaMenu";
            this.btnAnaMenu.Size = new System.Drawing.Size(140, 36);
            this.btnAnaMenu.TabIndex = 1;
            this.btnAnaMenu.Text = "← Ana Menü";
            this.btnAnaMenu.UseVisualStyleBackColor = false;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // pnlUyelik
            // 
            this.pnlUyelik.BackColor = System.Drawing.Color.White;
            this.pnlUyelik.Controls.Add(this.lblUyelikBaslik);
            this.pnlUyelik.Controls.Add(this.grpUyelik);
            this.pnlUyelik.Controls.Add(this.lblUyelikAciklama);
            this.pnlUyelik.Controls.Add(this.lblEkipman);
            this.pnlUyelik.Controls.Add(this.chkMonitor);
            this.pnlUyelik.Controls.Add(this.chkDolap);
            this.pnlUyelik.Controls.Add(this.chkKahve);
            this.pnlUyelik.Controls.Add(this.chkProjektor);
            this.pnlUyelik.Controls.Add(this.chkOtopark);
            this.pnlUyelik.Controls.Add(this.lblEkUcret);
            this.pnlUyelik.Controls.Add(this.btnUyelikKaydet);
            this.pnlUyelik.Location = new System.Drawing.Point(24, 88);
            this.pnlUyelik.Name = "pnlUyelik";
            this.pnlUyelik.Size = new System.Drawing.Size(390, 446);
            this.pnlUyelik.TabIndex = 1;
            this.pnlUyelik.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlUyelik_Paint);
            // 
            // lblUyelikBaslik
            // 
            this.lblUyelikBaslik.AutoSize = true;
            this.lblUyelikBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblUyelikBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblUyelikBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblUyelikBaslik.Name = "lblUyelikBaslik";
            this.lblUyelikBaslik.Size = new System.Drawing.Size(168, 25);
            this.lblUyelikBaslik.TabIndex = 0;
            this.lblUyelikBaslik.Text = "Üyelik ve Ekipman";
            // 
            // grpUyelik
            // 
            this.grpUyelik.Controls.Add(this.rdbStandart);
            this.grpUyelik.Controls.Add(this.rdbPro);
            this.grpUyelik.Controls.Add(this.rdbKurumsal);
            this.grpUyelik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.grpUyelik.Location = new System.Drawing.Point(22, 52);
            this.grpUyelik.Name = "grpUyelik";
            this.grpUyelik.Size = new System.Drawing.Size(346, 60);
            this.grpUyelik.TabIndex = 1;
            this.grpUyelik.TabStop = false;
            this.grpUyelik.Text = "Üyelik seviyesi";
            // 
            // rdbStandart
            // 
            this.rdbStandart.AutoSize = true;
            this.rdbStandart.Checked = true;
            this.rdbStandart.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbStandart.Location = new System.Drawing.Point(16, 26);
            this.rdbStandart.Name = "rdbStandart";
            this.rdbStandart.Size = new System.Drawing.Size(69, 19);
            this.rdbStandart.TabIndex = 0;
            this.rdbStandart.TabStop = true;
            this.rdbStandart.Text = "Standart";
            this.rdbStandart.UseVisualStyleBackColor = true;
            this.rdbStandart.CheckedChanged += new System.EventHandler(this.Uyelik_CheckedChanged);
            // 
            // rdbPro
            // 
            this.rdbPro.AutoSize = true;
            this.rdbPro.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbPro.Location = new System.Drawing.Point(130, 26);
            this.rdbPro.Name = "rdbPro";
            this.rdbPro.Size = new System.Drawing.Size(43, 19);
            this.rdbPro.TabIndex = 1;
            this.rdbPro.Text = "Pro";
            this.rdbPro.UseVisualStyleBackColor = true;
            this.rdbPro.CheckedChanged += new System.EventHandler(this.Uyelik_CheckedChanged);
            // 
            // rdbKurumsal
            // 
            this.rdbKurumsal.AutoSize = true;
            this.rdbKurumsal.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbKurumsal.Location = new System.Drawing.Point(230, 26);
            this.rdbKurumsal.Name = "rdbKurumsal";
            this.rdbKurumsal.Size = new System.Drawing.Size(75, 19);
            this.rdbKurumsal.TabIndex = 2;
            this.rdbKurumsal.Text = "Kurumsal";
            this.rdbKurumsal.UseVisualStyleBackColor = true;
            this.rdbKurumsal.CheckedChanged += new System.EventHandler(this.Uyelik_CheckedChanged);
            // 
            // lblUyelikAciklama
            // 
            this.lblUyelikAciklama.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblUyelikAciklama.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblUyelikAciklama.Location = new System.Drawing.Point(22, 122);
            this.lblUyelikAciklama.Name = "lblUyelikAciklama";
            this.lblUyelikAciklama.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblUyelikAciklama.Size = new System.Drawing.Size(346, 30);
            this.lblUyelikAciklama.TabIndex = 2;
            this.lblUyelikAciklama.Text = "Standart üyelik: ayda 20 saat";
            this.lblUyelikAciklama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEkipman
            // 
            this.lblEkipman.AutoSize = true;
            this.lblEkipman.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblEkipman.Location = new System.Drawing.Point(22, 168);
            this.lblEkipman.Name = "lblEkipman";
            this.lblEkipman.Size = new System.Drawing.Size(71, 15);
            this.lblEkipman.TabIndex = 3;
            this.lblEkipman.Text = "Ek hizmetler";
            // 
            // chkMonitor
            // 
            this.chkMonitor.AutoSize = true;
            this.chkMonitor.Location = new System.Drawing.Point(24, 192);
            this.chkMonitor.Name = "chkMonitor";
            this.chkMonitor.Size = new System.Drawing.Size(123, 19);
            this.chkMonitor.TabIndex = 4;
            this.chkMonitor.Text = "Ek monitör (50 TL)";
            this.chkMonitor.UseVisualStyleBackColor = true;
            // 
            // chkDolap
            // 
            this.chkDolap.AutoSize = true;
            this.chkDolap.Location = new System.Drawing.Point(24, 220);
            this.chkDolap.Name = "chkDolap";
            this.chkDolap.Size = new System.Drawing.Size(124, 19);
            this.chkDolap.TabIndex = 5;
            this.chkDolap.Text = "Kilitli dolap (30 TL)";
            this.chkDolap.UseVisualStyleBackColor = true;
            // 
            // chkKahve
            // 
            this.chkKahve.AutoSize = true;
            this.chkKahve.Location = new System.Drawing.Point(24, 248);
            this.chkKahve.Name = "chkKahve";
            this.chkKahve.Size = new System.Drawing.Size(97, 19);
            this.chkKahve.TabIndex = 6;
            this.chkKahve.Text = "Kahve (40 TL)";
            this.chkKahve.UseVisualStyleBackColor = true;
            // 
            // chkProjektor
            // 
            this.chkProjektor.AutoSize = true;
            this.chkProjektor.Enabled = false;
            this.chkProjektor.Location = new System.Drawing.Point(24, 276);
            this.chkProjektor.Name = "chkProjektor";
            this.chkProjektor.Size = new System.Drawing.Size(119, 19);
            this.chkProjektor.TabIndex = 7;
            this.chkProjektor.Text = "Projektör (100 TL)";
            this.chkProjektor.UseVisualStyleBackColor = true;
            // 
            // chkOtopark
            // 
            this.chkOtopark.AutoSize = true;
            this.chkOtopark.Enabled = false;
            this.chkOtopark.Location = new System.Drawing.Point(24, 304);
            this.chkOtopark.Name = "chkOtopark";
            this.chkOtopark.Size = new System.Drawing.Size(108, 19);
            this.chkOtopark.TabIndex = 8;
            this.chkOtopark.Text = "Otopark (75 TL)";
            this.chkOtopark.UseVisualStyleBackColor = true;
            // 
            // lblEkUcret
            // 
            this.lblEkUcret.AutoSize = true;
            this.lblEkUcret.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEkUcret.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblEkUcret.Location = new System.Drawing.Point(22, 344);
            this.lblEkUcret.Name = "lblEkUcret";
            this.lblEkUcret.Size = new System.Drawing.Size(103, 20);
            this.lblEkUcret.TabIndex = 9;
            this.lblEkUcret.Text = "Ek ücret: 0 TL";
            // 
            // btnUyelikKaydet
            // 
            this.btnUyelikKaydet.BackColor = System.Drawing.Color.SteelBlue;
            this.btnUyelikKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUyelikKaydet.FlatAppearance.BorderSize = 0;
            this.btnUyelikKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyelikKaydet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnUyelikKaydet.ForeColor = System.Drawing.Color.White;
            this.btnUyelikKaydet.Location = new System.Drawing.Point(22, 382);
            this.btnUyelikKaydet.Name = "btnUyelikKaydet";
            this.btnUyelikKaydet.Size = new System.Drawing.Size(346, 44);
            this.btnUyelikKaydet.TabIndex = 10;
            this.btnUyelikKaydet.Text = "Üyeliği Güncelle";
            this.btnUyelikKaydet.UseVisualStyleBackColor = false;
            this.btnUyelikKaydet.Click += new System.EventHandler(this.btnUyelikKaydet_Click);
            // 
            // pnlSensor
            // 
            this.pnlSensor.BackColor = System.Drawing.Color.White;
            this.pnlSensor.Controls.Add(this.lblSensorBaslik);
            this.pnlSensor.Controls.Add(this.lblSensorAciklama);
            this.pnlSensor.Controls.Add(this.lblOda);
            this.pnlSensor.Controls.Add(this.cboOda);
            this.pnlSensor.Controls.Add(this.lblSensorDurum);
            this.pnlSensor.Controls.Add(this.btnOdayiSerbestBirak);
            this.pnlSensor.Controls.Add(this.lstOlaylar);
            this.pnlSensor.Controls.Add(this.btnOtomatikSensor);
            this.pnlSensor.Location = new System.Drawing.Point(438, 88);
            this.pnlSensor.Name = "pnlSensor";
            this.pnlSensor.Size = new System.Drawing.Size(398, 446);
            this.pnlSensor.TabIndex = 2;
            // 
            // lblSensorBaslik
            // 
            this.lblSensorBaslik.AutoSize = true;
            this.lblSensorBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSensorBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblSensorBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblSensorBaslik.Name = "lblSensorBaslik";
            this.lblSensorBaslik.Size = new System.Drawing.Size(168, 25);
            this.lblSensorBaslik.TabIndex = 0;
            this.lblSensorBaslik.Text = "Akıllı Oda Sensörü";
            // 
            // lblSensorAciklama
            // 
            this.lblSensorAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSensorAciklama.Location = new System.Drawing.Point(22, 44);
            this.lblSensorAciklama.Name = "lblSensorAciklama";
            this.lblSensorAciklama.Size = new System.Drawing.Size(356, 32);
            this.lblSensorAciklama.TabIndex = 1;
            this.lblSensorAciklama.Text = "Oda 15 dakika boş kalırsa rezervasyon iptal edilir. Değerleri aşağıya giriniz.";
            // 
            // lblOda
            // 
            this.lblOda.AutoSize = true;
            this.lblOda.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblOda.Location = new System.Drawing.Point(22, 84);
            this.lblOda.Name = "lblOda";
            this.lblOda.Size = new System.Drawing.Size(29, 15);
            this.lblOda.TabIndex = 2;
            this.lblOda.Text = "Oda";
            // 
            // cboOda
            // 
            this.cboOda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOda.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboOda.FormattingEnabled = true;
            this.cboOda.Location = new System.Drawing.Point(22, 103);
            this.cboOda.Name = "cboOda";
            this.cboOda.Size = new System.Drawing.Size(356, 27);
            this.cboOda.TabIndex = 3;
            // 
            // lblSensorDurum
            // 
            this.lblSensorDurum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblSensorDurum.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSensorDurum.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblSensorDurum.Location = new System.Drawing.Point(22, 146);
            this.lblSensorDurum.Name = "lblSensorDurum";
            this.lblSensorDurum.Size = new System.Drawing.Size(356, 40);
            this.lblSensorDurum.TabIndex = 9;
            this.lblSensorDurum.Text = "Bekleniyor";
            this.lblSensorDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOdayiSerbestBirak
            // 
            this.btnOdayiSerbestBirak.BackColor = System.Drawing.Color.White;
            this.btnOdayiSerbestBirak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdayiSerbestBirak.FlatAppearance.BorderColor = System.Drawing.Color.Firebrick;
            this.btnOdayiSerbestBirak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdayiSerbestBirak.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOdayiSerbestBirak.ForeColor = System.Drawing.Color.Firebrick;
            this.btnOdayiSerbestBirak.Location = new System.Drawing.Point(22, 194);
            this.btnOdayiSerbestBirak.Name = "btnOdayiSerbestBirak";
            this.btnOdayiSerbestBirak.Size = new System.Drawing.Size(356, 32);
            this.btnOdayiSerbestBirak.TabIndex = 10;
            this.btnOdayiSerbestBirak.Text = "Odayı Boşalt";
            this.btnOdayiSerbestBirak.UseVisualStyleBackColor = false;
            this.btnOdayiSerbestBirak.Visible = false;
            this.btnOdayiSerbestBirak.Click += new System.EventHandler(this.btnOdayiSerbestBirak_Click);
            // 
            // lstOlaylar
            // 
            this.lstOlaylar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lstOlaylar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstOlaylar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstOlaylar.FormattingEnabled = true;
            this.lstOlaylar.ItemHeight = 15;
            this.lstOlaylar.Location = new System.Drawing.Point(22, 238);
            this.lstOlaylar.Name = "lstOlaylar";
            this.lstOlaylar.Size = new System.Drawing.Size(356, 135);
            this.lstOlaylar.TabIndex = 11;
            this.lstOlaylar.SelectedIndexChanged += new System.EventHandler(this.lstOlaylar_SelectedIndexChanged);
            //
            // btnOtomatikSensor
            //
            this.btnOtomatikSensor.BackColor = System.Drawing.Color.SteelBlue;
            this.btnOtomatikSensor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOtomatikSensor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOtomatikSensor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOtomatikSensor.ForeColor = System.Drawing.Color.White;
            this.btnOtomatikSensor.Location = new System.Drawing.Point(22, 384);
            this.btnOtomatikSensor.Name = "btnOtomatikSensor";
            this.btnOtomatikSensor.Size = new System.Drawing.Size(356, 38);
            this.btnOtomatikSensor.TabIndex = 12;
            this.btnOtomatikSensor.Text = "Otomatik Sensör: KAPALI";
            this.btnOtomatikSensor.UseVisualStyleBackColor = false;
            //
            // tmrSensor
            //
            this.tmrSensor.Interval = 2000;
            // 
            // lblAlgilananKisi
            // 
            this.lblAlgilananKisi.AutoSize = true;
            this.lblAlgilananKisi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAlgilananKisi.Location = new System.Drawing.Point(20, 50);
            this.lblAlgilananKisi.Name = "lblAlgilananKisi";
            this.lblAlgilananKisi.Size = new System.Drawing.Size(77, 15);
            this.lblAlgilananKisi.TabIndex = 4;
            this.lblAlgilananKisi.Text = "Algılanan kişi";
            // 
            // txtAlgilananKisi
            // 
            this.txtAlgilananKisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAlgilananKisi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtAlgilananKisi.Location = new System.Drawing.Point(116, 46);
            this.txtAlgilananKisi.Name = "txtAlgilananKisi";
            this.txtAlgilananKisi.Size = new System.Drawing.Size(120, 26);
            this.txtAlgilananKisi.TabIndex = 5;
            // 
            // lblBosDakika
            // 
            this.lblBosDakika.AutoSize = true;
            this.lblBosDakika.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBosDakika.Location = new System.Drawing.Point(262, 50);
            this.lblBosDakika.Name = "lblBosDakika";
            this.lblBosDakika.Size = new System.Drawing.Size(106, 15);
            this.lblBosDakika.TabIndex = 6;
            this.lblBosDakika.Text = "Boş kalma (dakika)";
            // 
            // txtBosDakika
            // 
            this.txtBosDakika.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBosDakika.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBosDakika.Location = new System.Drawing.Point(384, 46);
            this.txtBosDakika.Name = "txtBosDakika";
            this.txtBosDakika.Size = new System.Drawing.Size(120, 26);
            this.txtBosDakika.TabIndex = 7;
            // 
            // btnSensorKontrol
            // 
            this.btnSensorKontrol.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSensorKontrol.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSensorKontrol.FlatAppearance.BorderSize = 0;
            this.btnSensorKontrol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSensorKontrol.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSensorKontrol.ForeColor = System.Drawing.Color.White;
            this.btnSensorKontrol.Location = new System.Drawing.Point(556, 38);
            this.btnSensorKontrol.Name = "btnSensorKontrol";
            this.btnSensorKontrol.Size = new System.Drawing.Size(236, 42);
            this.btnSensorKontrol.TabIndex = 8;
            this.btnSensorKontrol.Text = "Sensörü Kontrol Et";
            this.btnSensorKontrol.UseVisualStyleBackColor = false;
            this.btnSensorKontrol.Click += new System.EventHandler(this.btnSensorKontrol_Click);
            // 
            // pnlSensorDeger
            // 
            this.pnlSensorDeger.BackColor = System.Drawing.Color.White;
            this.pnlSensorDeger.Controls.Add(this.lblDegerBaslik);
            this.pnlSensorDeger.Controls.Add(this.lblDegerAciklama);
            this.pnlSensorDeger.Controls.Add(this.lblAlgilananKisi);
            this.pnlSensorDeger.Controls.Add(this.txtAlgilananKisi);
            this.pnlSensorDeger.Controls.Add(this.lblBosDakika);
            this.pnlSensorDeger.Controls.Add(this.txtBosDakika);
            this.pnlSensorDeger.Controls.Add(this.btnSensorKontrol);
            this.pnlSensorDeger.Location = new System.Drawing.Point(24, 554);
            this.pnlSensorDeger.Name = "pnlSensorDeger";
            this.pnlSensorDeger.Size = new System.Drawing.Size(812, 96);
            this.pnlSensorDeger.TabIndex = 3;
            // 
            // lblDegerBaslik
            // 
            this.lblDegerBaslik.AutoSize = true;
            this.lblDegerBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDegerBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDegerBaslik.Location = new System.Drawing.Point(18, 12);
            this.lblDegerBaslik.Name = "lblDegerBaslik";
            this.lblDegerBaslik.Size = new System.Drawing.Size(198, 17);
            this.lblDegerBaslik.TabIndex = 0;
            this.lblDegerBaslik.Text = "Sensör yerine geçecek değerler";
            // 
            // lblDegerAciklama
            // 
            this.lblDegerAciklama.AutoSize = true;
            this.lblDegerAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDegerAciklama.Location = new System.Drawing.Point(240, 13);
            this.lblDegerAciklama.Name = "lblDegerAciklama";
            this.lblDegerAciklama.Size = new System.Drawing.Size(223, 15);
            this.lblDegerAciklama.TabIndex = 1;
            this.lblDegerAciklama.Text = "(gerçek sensör olmadığı için elle giriliyor)";
            // 
            // frmAkilliOfis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(860, 674);
            this.Controls.Add(this.pnlSensorDeger);
            this.Controls.Add(this.pnlSensor);
            this.Controls.Add(this.pnlUyelik);
            this.Controls.Add(this.pnlUstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAkilliOfis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DeskFlow - Üyelik ve Akıllı Ofis";
            this.Load += new System.EventHandler(this.frmAkilliOfis_Load);
            this.pnlUstBar.ResumeLayout(false);
            this.pnlUstBar.PerformLayout();
            this.pnlUyelik.ResumeLayout(false);
            this.pnlUyelik.PerformLayout();
            this.grpUyelik.ResumeLayout(false);
            this.grpUyelik.PerformLayout();
            this.pnlSensor.ResumeLayout(false);
            this.pnlSensor.PerformLayout();
            this.pnlSensorDeger.ResumeLayout(false);
            this.pnlSensorDeger.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Panel pnlUyelik;
        private System.Windows.Forms.Label lblUyelikBaslik;
        private System.Windows.Forms.GroupBox grpUyelik;
        private System.Windows.Forms.RadioButton rdbStandart;
        private System.Windows.Forms.RadioButton rdbPro;
        private System.Windows.Forms.RadioButton rdbKurumsal;
        private System.Windows.Forms.Label lblUyelikAciklama;
        private System.Windows.Forms.Label lblEkipman;
        private System.Windows.Forms.CheckBox chkMonitor;
        private System.Windows.Forms.CheckBox chkDolap;
        private System.Windows.Forms.CheckBox chkKahve;
        private System.Windows.Forms.CheckBox chkProjektor;
        private System.Windows.Forms.CheckBox chkOtopark;
        private System.Windows.Forms.Label lblEkUcret;
        private System.Windows.Forms.Button btnUyelikKaydet;
        private System.Windows.Forms.Panel pnlSensor;
        private System.Windows.Forms.Label lblSensorBaslik;
        private System.Windows.Forms.Label lblSensorAciklama;
        private System.Windows.Forms.Label lblOda;
        private System.Windows.Forms.ComboBox cboOda;
        private System.Windows.Forms.Label lblAlgilananKisi;
        private System.Windows.Forms.TextBox txtAlgilananKisi;
        private System.Windows.Forms.Label lblBosDakika;
        private System.Windows.Forms.TextBox txtBosDakika;
        private System.Windows.Forms.Button btnSensorKontrol;
        private System.Windows.Forms.Label lblSensorDurum;
        private System.Windows.Forms.Button btnOdayiSerbestBirak;
        private System.Windows.Forms.ListBox lstOlaylar;
        private System.Windows.Forms.Button btnOtomatikSensor;
        private System.Windows.Forms.Timer tmrSensor;
        private System.Windows.Forms.Panel pnlSensorDeger;
        private System.Windows.Forms.Label lblDegerBaslik;
        private System.Windows.Forms.Label lblDegerAciklama;
    }
}
