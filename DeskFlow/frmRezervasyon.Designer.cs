namespace DeskFlow
{
    partial class frmRezervasyon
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_UstBar = new System.Windows.Forms.Panel();
            this.btn_AnaMenu = new System.Windows.Forms.Button();
            this.lbl_Kullanici = new System.Windows.Forms.Label();
            this.lbl_Logo = new System.Windows.Forms.Label();
            this.pnl_RezSayisi = new System.Windows.Forms.Panel();
            this.lbl_RezSayisiBaslik = new System.Windows.Forms.Label();
            this.lbl_RezSayisi = new System.Windows.Forms.Label();
            this.pnl_Doluluk = new System.Windows.Forms.Panel();
            this.lbl_DolulukBaslik = new System.Windows.Forms.Label();
            this.lbl_Doluluk = new System.Windows.Forms.Label();
            this.pnl_BosOda = new System.Windows.Forms.Panel();
            this.lbl_BosOdaBaslik = new System.Windows.Forms.Label();
            this.lbl_BosOda = new System.Windows.Forms.Label();
            this.pnl_Pozisyon = new System.Windows.Forms.Panel();
            this.lbl_PozisyonBaslik = new System.Windows.Forms.Label();
            this.lbl_Pozisyon = new System.Windows.Forms.Label();
            this.pnl_YeniRezervasyon = new System.Windows.Forms.Panel();
            this.lbl_FormBaslik = new System.Windows.Forms.Label();
            this.lbl_AlanTuru = new System.Windows.Forms.Label();
            this.cmb_AlanTuru = new System.Windows.Forms.ComboBox();
            this.lbl_Tarih = new System.Windows.Forms.Label();
            this.dtp_Tarih = new System.Windows.Forms.DateTimePicker();
            this.lbl_Saat = new System.Windows.Forms.Label();
            this.cmb_Saat = new System.Windows.Forms.ComboBox();
            this.lbl_Sure = new System.Windows.Forms.Label();
            this.txtb_Sure = new System.Windows.Forms.TextBox();
            this.lbl_KisiSayisi = new System.Windows.Forms.Label();
            this.txtb_KisiSayisi = new System.Windows.Forms.TextBox();
            this.lbl_YetkiBilgi = new System.Windows.Forms.Label();
            this.btn_KontrolEt = new System.Windows.Forms.Button();
            this.pnl_Ozet = new System.Windows.Forms.Panel();
            this.lbl_OzetBaslik = new System.Windows.Forms.Label();
            this.lbl_SonucBaslik = new System.Windows.Forms.Label();
            this.lbl_Sonuc = new System.Windows.Forms.Label();
            this.lbl_Durum = new System.Windows.Forms.Label();
            this.pnl_Liste = new System.Windows.Forms.Panel();
            this.lbl_ListeBaslik = new System.Windows.Forms.Label();
            this.dgv_Rezervasyonlar = new System.Windows.Forms.DataGridView();
            this.col_Tarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Saat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Alan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Kisi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Sure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Calisan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Durum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Iptal = new System.Windows.Forms.Button();
            this.lbl_DurumCubugu = new System.Windows.Forms.Label();
            this.pnl_UstBar.SuspendLayout();
            this.pnl_RezSayisi.SuspendLayout();
            this.pnl_Doluluk.SuspendLayout();
            this.pnl_BosOda.SuspendLayout();
            this.pnl_Pozisyon.SuspendLayout();
            this.pnl_YeniRezervasyon.SuspendLayout();
            this.pnl_Ozet.SuspendLayout();
            this.pnl_Liste.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Rezervasyonlar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_UstBar
            // 
            this.pnl_UstBar.BackColor = System.Drawing.Color.SteelBlue;
            this.pnl_UstBar.Controls.Add(this.btn_AnaMenu);
            this.pnl_UstBar.Controls.Add(this.lbl_Kullanici);
            this.pnl_UstBar.Controls.Add(this.lbl_Logo);
            this.pnl_UstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_UstBar.Location = new System.Drawing.Point(0, 0);
            this.pnl_UstBar.Name = "pnl_UstBar";
            this.pnl_UstBar.Size = new System.Drawing.Size(1100, 64);
            this.pnl_UstBar.TabIndex = 0;
            // 
            // btn_AnaMenu
            // 
            this.btn_AnaMenu.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_AnaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AnaMenu.FlatAppearance.BorderSize = 0;
            this.btn_AnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AnaMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AnaMenu.ForeColor = System.Drawing.Color.White;
            this.btn_AnaMenu.Location = new System.Drawing.Point(936, 14);
            this.btn_AnaMenu.Name = "btn_AnaMenu";
            this.btn_AnaMenu.Size = new System.Drawing.Size(140, 36);
            this.btn_AnaMenu.TabIndex = 2;
            this.btn_AnaMenu.Text = "← Ana Menü";
            this.btn_AnaMenu.UseVisualStyleBackColor = false;
            this.btn_AnaMenu.Click += new System.EventHandler(this.btn_AnaMenu_Click);
            // 
            // lbl_Kullanici
            // 
            this.lbl_Kullanici.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lbl_Kullanici.ForeColor = System.Drawing.Color.White;
            this.lbl_Kullanici.Location = new System.Drawing.Point(590, 22);
            this.lbl_Kullanici.Name = "lbl_Kullanici";
            this.lbl_Kullanici.Size = new System.Drawing.Size(330, 20);
            this.lbl_Kullanici.TabIndex = 1;
            this.lbl_Kullanici.Text = "Kullanıcı";
            this.lbl_Kullanici.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Logo
            // 
            this.lbl_Logo.AutoSize = true;
            this.lbl_Logo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_Logo.ForeColor = System.Drawing.Color.White;
            this.lbl_Logo.Location = new System.Drawing.Point(20, 13);
            this.lbl_Logo.Name = "lbl_Logo";
            this.lbl_Logo.Size = new System.Drawing.Size(122, 32);
            this.lbl_Logo.TabIndex = 0;
            this.lbl_Logo.Text = "DeskFlow";
            // 
            // pnl_RezSayisi
            // 
            this.pnl_RezSayisi.BackColor = System.Drawing.Color.White;
            this.pnl_RezSayisi.Controls.Add(this.lbl_RezSayisiBaslik);
            this.pnl_RezSayisi.Controls.Add(this.lbl_RezSayisi);
            this.pnl_RezSayisi.Location = new System.Drawing.Point(24, 84);
            this.pnl_RezSayisi.Name = "pnl_RezSayisi";
            this.pnl_RezSayisi.Size = new System.Drawing.Size(248, 96);
            this.pnl_RezSayisi.TabIndex = 1;
            // 
            // lbl_RezSayisiBaslik
            // 
            this.lbl_RezSayisiBaslik.AutoSize = true;
            this.lbl_RezSayisiBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_RezSayisiBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_RezSayisiBaslik.Location = new System.Drawing.Point(18, 14);
            this.lbl_RezSayisiBaslik.Name = "lbl_RezSayisiBaslik";
            this.lbl_RezSayisiBaslik.Size = new System.Drawing.Size(121, 15);
            this.lbl_RezSayisiBaslik.TabIndex = 0;
            this.lbl_RezSayisiBaslik.Text = "Toplam Rezervasyon";
            // 
            // lbl_RezSayisi
            // 
            this.lbl_RezSayisi.AutoSize = true;
            this.lbl_RezSayisi.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lbl_RezSayisi.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_RezSayisi.Location = new System.Drawing.Point(14, 38);
            this.lbl_RezSayisi.Name = "lbl_RezSayisi";
            this.lbl_RezSayisi.Size = new System.Drawing.Size(35, 41);
            this.lbl_RezSayisi.TabIndex = 1;
            this.lbl_RezSayisi.Text = "0";
            // 
            // pnl_Doluluk
            // 
            this.pnl_Doluluk.BackColor = System.Drawing.Color.White;
            this.pnl_Doluluk.Controls.Add(this.lbl_DolulukBaslik);
            this.pnl_Doluluk.Controls.Add(this.lbl_Doluluk);
            this.pnl_Doluluk.Location = new System.Drawing.Point(292, 84);
            this.pnl_Doluluk.Name = "pnl_Doluluk";
            this.pnl_Doluluk.Size = new System.Drawing.Size(248, 96);
            this.pnl_Doluluk.TabIndex = 2;
            // 
            // lbl_DolulukBaslik
            // 
            this.lbl_DolulukBaslik.AutoSize = true;
            this.lbl_DolulukBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_DolulukBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_DolulukBaslik.Location = new System.Drawing.Point(18, 14);
            this.lbl_DolulukBaslik.Name = "lbl_DolulukBaslik";
            this.lbl_DolulukBaslik.Size = new System.Drawing.Size(83, 15);
            this.lbl_DolulukBaslik.TabIndex = 0;
            this.lbl_DolulukBaslik.Text = "Doluluk Oranı";
            // 
            // lbl_Doluluk
            // 
            this.lbl_Doluluk.AutoSize = true;
            this.lbl_Doluluk.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lbl_Doluluk.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_Doluluk.Location = new System.Drawing.Point(14, 38);
            this.lbl_Doluluk.Name = "lbl_Doluluk";
            this.lbl_Doluluk.Size = new System.Drawing.Size(61, 41);
            this.lbl_Doluluk.TabIndex = 1;
            this.lbl_Doluluk.Text = "%0";
            // 
            // pnl_BosOda
            // 
            this.pnl_BosOda.BackColor = System.Drawing.Color.White;
            this.pnl_BosOda.Controls.Add(this.lbl_BosOdaBaslik);
            this.pnl_BosOda.Controls.Add(this.lbl_BosOda);
            this.pnl_BosOda.Location = new System.Drawing.Point(560, 84);
            this.pnl_BosOda.Name = "pnl_BosOda";
            this.pnl_BosOda.Size = new System.Drawing.Size(248, 96);
            this.pnl_BosOda.TabIndex = 3;
            // 
            // lbl_BosOdaBaslik
            // 
            this.lbl_BosOdaBaslik.AutoSize = true;
            this.lbl_BosOdaBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_BosOdaBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_BosOdaBaslik.Location = new System.Drawing.Point(18, 14);
            this.lbl_BosOdaBaslik.Name = "lbl_BosOdaBaslik";
            this.lbl_BosOdaBaslik.Size = new System.Drawing.Size(52, 15);
            this.lbl_BosOdaBaslik.TabIndex = 0;
            this.lbl_BosOdaBaslik.Text = "Boş Oda";
            // 
            // lbl_BosOda
            // 
            this.lbl_BosOda.AutoSize = true;
            this.lbl_BosOda.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lbl_BosOda.ForeColor = System.Drawing.Color.ForestGreen;
            this.lbl_BosOda.Location = new System.Drawing.Point(14, 38);
            this.lbl_BosOda.Name = "lbl_BosOda";
            this.lbl_BosOda.Size = new System.Drawing.Size(35, 41);
            this.lbl_BosOda.TabIndex = 1;
            this.lbl_BosOda.Text = "4";
            // 
            // pnl_Pozisyon
            // 
            this.pnl_Pozisyon.BackColor = System.Drawing.Color.White;
            this.pnl_Pozisyon.Controls.Add(this.lbl_PozisyonBaslik);
            this.pnl_Pozisyon.Controls.Add(this.lbl_Pozisyon);
            this.pnl_Pozisyon.Location = new System.Drawing.Point(828, 84);
            this.pnl_Pozisyon.Name = "pnl_Pozisyon";
            this.pnl_Pozisyon.Size = new System.Drawing.Size(248, 96);
            this.pnl_Pozisyon.TabIndex = 4;
            // 
            // lbl_PozisyonBaslik
            // 
            this.lbl_PozisyonBaslik.AutoSize = true;
            this.lbl_PozisyonBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_PozisyonBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_PozisyonBaslik.Location = new System.Drawing.Point(18, 14);
            this.lbl_PozisyonBaslik.Name = "lbl_PozisyonBaslik";
            this.lbl_PozisyonBaslik.Size = new System.Drawing.Size(82, 15);
            this.lbl_PozisyonBaslik.TabIndex = 0;
            this.lbl_PozisyonBaslik.Text = "Pozisyonunuz";
            // 
            // lbl_Pozisyon
            // 
            this.lbl_Pozisyon.AutoSize = true;
            this.lbl_Pozisyon.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Pozisyon.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_Pozisyon.Location = new System.Drawing.Point(16, 44);
            this.lbl_Pozisyon.Name = "lbl_Pozisyon";
            this.lbl_Pozisyon.Size = new System.Drawing.Size(22, 30);
            this.lbl_Pozisyon.TabIndex = 1;
            this.lbl_Pozisyon.Text = "-";
            // 
            // pnl_YeniRezervasyon
            // 
            this.pnl_YeniRezervasyon.BackColor = System.Drawing.Color.White;
            this.pnl_YeniRezervasyon.Controls.Add(this.lbl_FormBaslik);
            this.pnl_YeniRezervasyon.Controls.Add(this.lbl_AlanTuru);
            this.pnl_YeniRezervasyon.Controls.Add(this.cmb_AlanTuru);
            this.pnl_YeniRezervasyon.Controls.Add(this.lbl_Tarih);
            this.pnl_YeniRezervasyon.Controls.Add(this.dtp_Tarih);
            this.pnl_YeniRezervasyon.Controls.Add(this.lbl_Saat);
            this.pnl_YeniRezervasyon.Controls.Add(this.cmb_Saat);
            this.pnl_YeniRezervasyon.Controls.Add(this.lbl_Sure);
            this.pnl_YeniRezervasyon.Controls.Add(this.txtb_Sure);
            this.pnl_YeniRezervasyon.Controls.Add(this.lbl_KisiSayisi);
            this.pnl_YeniRezervasyon.Controls.Add(this.txtb_KisiSayisi);
            this.pnl_YeniRezervasyon.Controls.Add(this.lbl_YetkiBilgi);
            this.pnl_YeniRezervasyon.Controls.Add(this.btn_KontrolEt);
            this.pnl_YeniRezervasyon.Location = new System.Drawing.Point(24, 200);
            this.pnl_YeniRezervasyon.Name = "pnl_YeniRezervasyon";
            this.pnl_YeniRezervasyon.Size = new System.Drawing.Size(440, 476);
            this.pnl_YeniRezervasyon.TabIndex = 5;
            // 
            // lbl_FormBaslik
            // 
            this.lbl_FormBaslik.AutoSize = true;
            this.lbl_FormBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_FormBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_FormBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_FormBaslik.Name = "lbl_FormBaslik";
            this.lbl_FormBaslik.Size = new System.Drawing.Size(161, 25);
            this.lbl_FormBaslik.TabIndex = 0;
            this.lbl_FormBaslik.Text = "Yeni Rezervasyon";
            // 
            // lbl_AlanTuru
            // 
            this.lbl_AlanTuru.AutoSize = true;
            this.lbl_AlanTuru.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_AlanTuru.Location = new System.Drawing.Point(22, 56);
            this.lbl_AlanTuru.Name = "lbl_AlanTuru";
            this.lbl_AlanTuru.Size = new System.Drawing.Size(56, 15);
            this.lbl_AlanTuru.TabIndex = 1;
            this.lbl_AlanTuru.Text = "Alan türü";
            // 
            // cmb_AlanTuru
            // 
            this.cmb_AlanTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_AlanTuru.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmb_AlanTuru.FormattingEnabled = true;
            this.cmb_AlanTuru.Location = new System.Drawing.Point(22, 75);
            this.cmb_AlanTuru.Name = "cmb_AlanTuru";
            this.cmb_AlanTuru.Size = new System.Drawing.Size(396, 27);
            this.cmb_AlanTuru.TabIndex = 2;
            this.cmb_AlanTuru.SelectedIndexChanged += new System.EventHandler(this.cmb_AlanTuru_SelectedIndexChanged);
            // 
            // lbl_Tarih
            // 
            this.lbl_Tarih.AutoSize = true;
            this.lbl_Tarih.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_Tarih.Location = new System.Drawing.Point(22, 114);
            this.lbl_Tarih.Name = "lbl_Tarih";
            this.lbl_Tarih.Size = new System.Drawing.Size(33, 15);
            this.lbl_Tarih.TabIndex = 3;
            this.lbl_Tarih.Text = "Tarih";
            // 
            // dtp_Tarih
            // 
            this.dtp_Tarih.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtp_Tarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_Tarih.Location = new System.Drawing.Point(22, 133);
            this.dtp_Tarih.Name = "dtp_Tarih";
            this.dtp_Tarih.Size = new System.Drawing.Size(190, 26);
            this.dtp_Tarih.TabIndex = 4;
            this.dtp_Tarih.ValueChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // lbl_Saat
            // 
            this.lbl_Saat.AutoSize = true;
            this.lbl_Saat.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_Saat.Location = new System.Drawing.Point(228, 114);
            this.lbl_Saat.Name = "lbl_Saat";
            this.lbl_Saat.Size = new System.Drawing.Size(84, 15);
            this.lbl_Saat.TabIndex = 5;
            this.lbl_Saat.Text = "Başlangıç saati";
            // 
            // cmb_Saat
            // 
            this.cmb_Saat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Saat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmb_Saat.FormattingEnabled = true;
            this.cmb_Saat.Items.AddRange(new object[] {
            "08:00",
            "09:00",
            "10:00",
            "11:00",
            "12:00",
            "13:00",
            "14:00",
            "15:00",
            "16:00",
            "17:00",
            "18:00",
            "19:00"});
            this.cmb_Saat.Location = new System.Drawing.Point(228, 133);
            this.cmb_Saat.Name = "cmb_Saat";
            this.cmb_Saat.Size = new System.Drawing.Size(190, 27);
            this.cmb_Saat.TabIndex = 6;
            this.cmb_Saat.SelectedIndexChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // lbl_Sure
            // 
            this.lbl_Sure.AutoSize = true;
            this.lbl_Sure.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_Sure.Location = new System.Drawing.Point(22, 172);
            this.lbl_Sure.Name = "lbl_Sure";
            this.lbl_Sure.Size = new System.Drawing.Size(62, 15);
            this.lbl_Sure.TabIndex = 7;
            this.lbl_Sure.Text = "Süre (saat)";
            // 
            // txtb_Sure
            // 
            this.txtb_Sure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Sure.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_Sure.Location = new System.Drawing.Point(22, 191);
            this.txtb_Sure.Name = "txtb_Sure";
            this.txtb_Sure.Size = new System.Drawing.Size(190, 26);
            this.txtb_Sure.TabIndex = 8;
            this.txtb_Sure.TextChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // lbl_KisiSayisi
            // 
            this.lbl_KisiSayisi.AutoSize = true;
            this.lbl_KisiSayisi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_KisiSayisi.Location = new System.Drawing.Point(228, 172);
            this.lbl_KisiSayisi.Name = "lbl_KisiSayisi";
            this.lbl_KisiSayisi.Size = new System.Drawing.Size(56, 15);
            this.lbl_KisiSayisi.TabIndex = 9;
            this.lbl_KisiSayisi.Text = "Kişi sayısı";
            // 
            // txtb_KisiSayisi
            // 
            this.txtb_KisiSayisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_KisiSayisi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_KisiSayisi.Location = new System.Drawing.Point(228, 191);
            this.txtb_KisiSayisi.Name = "txtb_KisiSayisi";
            this.txtb_KisiSayisi.Size = new System.Drawing.Size(190, 26);
            this.txtb_KisiSayisi.TabIndex = 10;
            this.txtb_KisiSayisi.TextChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // lbl_YetkiBilgi
            // 
            this.lbl_YetkiBilgi.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_YetkiBilgi.Location = new System.Drawing.Point(22, 240);
            this.lbl_YetkiBilgi.Name = "lbl_YetkiBilgi";
            this.lbl_YetkiBilgi.Size = new System.Drawing.Size(396, 150);
            this.lbl_YetkiBilgi.TabIndex = 13;
            this.lbl_YetkiBilgi.Text = "Pozisyon bilgisi";
            // 
            // btn_KontrolEt
            // 
            this.btn_KontrolEt.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_KontrolEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_KontrolEt.FlatAppearance.BorderSize = 0;
            this.btn_KontrolEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_KontrolEt.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btn_KontrolEt.ForeColor = System.Drawing.Color.White;
            this.btn_KontrolEt.Location = new System.Drawing.Point(22, 410);
            this.btn_KontrolEt.Name = "btn_KontrolEt";
            this.btn_KontrolEt.Size = new System.Drawing.Size(396, 44);
            this.btn_KontrolEt.TabIndex = 15;
            this.btn_KontrolEt.Text = "Boş mu? Kontrol Et ve Ayır";
            this.btn_KontrolEt.UseVisualStyleBackColor = false;
            this.btn_KontrolEt.Click += new System.EventHandler(this.btn_KontrolEt_Click);
            // 
            // pnl_Ozet
            // 
            this.pnl_Ozet.BackColor = System.Drawing.Color.White;
            this.pnl_Ozet.Controls.Add(this.lbl_OzetBaslik);
            this.pnl_Ozet.Controls.Add(this.lbl_SonucBaslik);
            this.pnl_Ozet.Controls.Add(this.lbl_Sonuc);
            this.pnl_Ozet.Controls.Add(this.lbl_Durum);
            this.pnl_Ozet.Location = new System.Drawing.Point(488, 200);
            this.pnl_Ozet.Name = "pnl_Ozet";
            this.pnl_Ozet.Size = new System.Drawing.Size(588, 150);
            this.pnl_Ozet.TabIndex = 6;
            // 
            // lbl_OzetBaslik
            // 
            this.lbl_OzetBaslik.AutoSize = true;
            this.lbl_OzetBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_OzetBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_OzetBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_OzetBaslik.Name = "lbl_OzetBaslik";
            this.lbl_OzetBaslik.Size = new System.Drawing.Size(171, 25);
            this.lbl_OzetBaslik.TabIndex = 0;
            this.lbl_OzetBaslik.Text = "Rezervasyon Özeti";
            // 
            // lbl_SonucBaslik
            // 
            this.lbl_SonucBaslik.AutoSize = true;
            this.lbl_SonucBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_SonucBaslik.Location = new System.Drawing.Point(22, 54);
            this.lbl_SonucBaslik.Name = "lbl_SonucBaslik";
            this.lbl_SonucBaslik.Size = new System.Drawing.Size(103, 15);
            this.lbl_SonucBaslik.TabIndex = 1;
            this.lbl_SonucBaslik.Text = "Seçilen saat aralığı";
            // 
            // lbl_Sonuc
            // 
            this.lbl_Sonuc.AutoSize = true;
            this.lbl_Sonuc.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lbl_Sonuc.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_Sonuc.Location = new System.Drawing.Point(16, 72);
            this.lbl_Sonuc.Name = "lbl_Sonuc";
            this.lbl_Sonuc.Size = new System.Drawing.Size(28, 37);
            this.lbl_Sonuc.TabIndex = 2;
            this.lbl_Sonuc.Text = "-";
            // 
            // lbl_Durum
            // 
            this.lbl_Durum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_Durum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Durum.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_Durum.Location = new System.Drawing.Point(380, 80);
            this.lbl_Durum.Name = "lbl_Durum";
            this.lbl_Durum.Size = new System.Drawing.Size(186, 36);
            this.lbl_Durum.TabIndex = 3;
            this.lbl_Durum.Text = "Kontrol edilmedi";
            this.lbl_Durum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_Liste
            // 
            this.pnl_Liste.BackColor = System.Drawing.Color.White;
            this.pnl_Liste.Controls.Add(this.lbl_ListeBaslik);
            this.pnl_Liste.Controls.Add(this.dgv_Rezervasyonlar);
            this.pnl_Liste.Controls.Add(this.btn_Iptal);
            this.pnl_Liste.Location = new System.Drawing.Point(488, 366);
            this.pnl_Liste.Name = "pnl_Liste";
            this.pnl_Liste.Size = new System.Drawing.Size(588, 310);
            this.pnl_Liste.TabIndex = 7;
            // 
            // lbl_ListeBaslik
            // 
            this.lbl_ListeBaslik.AutoSize = true;
            this.lbl_ListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_ListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_ListeBaslik.Location = new System.Drawing.Point(20, 14);
            this.lbl_ListeBaslik.Name = "lbl_ListeBaslik";
            this.lbl_ListeBaslik.Size = new System.Drawing.Size(143, 25);
            this.lbl_ListeBaslik.TabIndex = 0;
            this.lbl_ListeBaslik.Text = "Rezervasyonlar";
            // 
            // dgv_Rezervasyonlar
            // 
            this.dgv_Rezervasyonlar.AllowUserToAddRows = false;
            this.dgv_Rezervasyonlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Rezervasyonlar.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Rezervasyonlar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Rezervasyonlar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Rezervasyonlar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Rezervasyonlar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Rezervasyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Rezervasyonlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Tarih,
            this.col_Saat,
            this.col_Alan,
            this.col_Kisi,
            this.col_Sure,
            this.col_Calisan,
            this.col_Durum,
            this.col_No});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Rezervasyonlar.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_Rezervasyonlar.EnableHeadersVisualStyles = false;
            this.dgv_Rezervasyonlar.GridColor = System.Drawing.Color.Gainsboro;
            this.dgv_Rezervasyonlar.Location = new System.Drawing.Point(22, 48);
            this.dgv_Rezervasyonlar.MultiSelect = false;
            this.dgv_Rezervasyonlar.Name = "dgv_Rezervasyonlar";
            this.dgv_Rezervasyonlar.ReadOnly = true;
            this.dgv_Rezervasyonlar.RowHeadersVisible = false;
            this.dgv_Rezervasyonlar.RowTemplate.Height = 30;
            this.dgv_Rezervasyonlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Rezervasyonlar.Size = new System.Drawing.Size(544, 204);
            this.dgv_Rezervasyonlar.TabIndex = 1;
            this.dgv_Rezervasyonlar.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_Rezervasyonlar_CellFormatting);
            this.dgv_Rezervasyonlar.SelectionChanged += new System.EventHandler(this.dgv_Rezervasyonlar_SelectionChanged);
            // 
            // col_Tarih
            // 
            this.col_Tarih.FillWeight = 80F;
            this.col_Tarih.HeaderText = "Tarih";
            this.col_Tarih.Name = "col_Tarih";
            this.col_Tarih.ReadOnly = true;
            // 
            // col_Saat
            // 
            this.col_Saat.FillWeight = 55F;
            this.col_Saat.HeaderText = "Saat";
            this.col_Saat.Name = "col_Saat";
            this.col_Saat.ReadOnly = true;
            // 
            // col_Alan
            // 
            this.col_Alan.FillWeight = 130F;
            this.col_Alan.HeaderText = "Alan";
            this.col_Alan.Name = "col_Alan";
            this.col_Alan.ReadOnly = true;
            // 
            // col_Kisi
            // 
            this.col_Kisi.FillWeight = 40F;
            this.col_Kisi.HeaderText = "Kişi";
            this.col_Kisi.Name = "col_Kisi";
            this.col_Kisi.ReadOnly = true;
            // 
            // col_Sure
            // 
            this.col_Sure.FillWeight = 45F;
            this.col_Sure.HeaderText = "Süre";
            this.col_Sure.Name = "col_Sure";
            this.col_Sure.ReadOnly = true;
            // 
            // col_Calisan
            // 
            this.col_Calisan.FillWeight = 90F;
            this.col_Calisan.HeaderText = "Çalışan";
            this.col_Calisan.Name = "col_Calisan";
            this.col_Calisan.ReadOnly = true;
            // 
            // col_Durum
            // 
            this.col_Durum.FillWeight = 75F;
            this.col_Durum.HeaderText = "Durum";
            this.col_Durum.Name = "col_Durum";
            this.col_Durum.ReadOnly = true;
            // 
            // col_No
            // 
            this.col_No.HeaderText = "No";
            this.col_No.Name = "col_No";
            this.col_No.ReadOnly = true;
            this.col_No.Visible = false;
            // 
            // btn_Iptal
            // 
            this.btn_Iptal.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Iptal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Iptal.Enabled = false;
            this.btn_Iptal.FlatAppearance.BorderSize = 0;
            this.btn_Iptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Iptal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_Iptal.ForeColor = System.Drawing.Color.White;
            this.btn_Iptal.Location = new System.Drawing.Point(23, 254);
            this.btn_Iptal.Name = "btn_Iptal";
            this.btn_Iptal.Size = new System.Drawing.Size(544, 34);
            this.btn_Iptal.TabIndex = 2;
            this.btn_Iptal.Text = "Rezervasyonu İptal Et";
            this.btn_Iptal.UseVisualStyleBackColor = false;
            this.btn_Iptal.Click += new System.EventHandler(this.btn_Iptal_Click);
            // 
            // lbl_DurumCubugu
            // 
            this.lbl_DurumCubugu.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_DurumCubugu.Location = new System.Drawing.Point(24, 688);
            this.lbl_DurumCubugu.Name = "lbl_DurumCubugu";
            this.lbl_DurumCubugu.Size = new System.Drawing.Size(1052, 20);
            this.lbl_DurumCubugu.TabIndex = 8;
            this.lbl_DurumCubugu.Text = "Sistem hazır.";
            // 
            // frmRezervasyon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1100, 716);
            this.Controls.Add(this.lbl_DurumCubugu);
            this.Controls.Add(this.pnl_Liste);
            this.Controls.Add(this.pnl_Ozet);
            this.Controls.Add(this.pnl_YeniRezervasyon);
            this.Controls.Add(this.pnl_Pozisyon);
            this.Controls.Add(this.pnl_BosOda);
            this.Controls.Add(this.pnl_Doluluk);
            this.Controls.Add(this.pnl_RezSayisi);
            this.Controls.Add(this.pnl_UstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmRezervasyon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Rezervasyon";
            this.Load += new System.EventHandler(this.frmRezervasyon_Load);
            this.pnl_UstBar.ResumeLayout(false);
            this.pnl_UstBar.PerformLayout();
            this.pnl_RezSayisi.ResumeLayout(false);
            this.pnl_RezSayisi.PerformLayout();
            this.pnl_Doluluk.ResumeLayout(false);
            this.pnl_Doluluk.PerformLayout();
            this.pnl_BosOda.ResumeLayout(false);
            this.pnl_BosOda.PerformLayout();
            this.pnl_Pozisyon.ResumeLayout(false);
            this.pnl_Pozisyon.PerformLayout();
            this.pnl_YeniRezervasyon.ResumeLayout(false);
            this.pnl_YeniRezervasyon.PerformLayout();
            this.pnl_Ozet.ResumeLayout(false);
            this.pnl_Ozet.PerformLayout();
            this.pnl_Liste.ResumeLayout(false);
            this.pnl_Liste.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Rezervasyonlar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_UstBar;
        private System.Windows.Forms.Label lbl_Logo;
        private System.Windows.Forms.Label lbl_Kullanici;
        private System.Windows.Forms.Button btn_AnaMenu;
        private System.Windows.Forms.Panel pnl_RezSayisi;
        private System.Windows.Forms.Label lbl_RezSayisiBaslik;
        private System.Windows.Forms.Label lbl_RezSayisi;
        private System.Windows.Forms.Panel pnl_Doluluk;
        private System.Windows.Forms.Label lbl_DolulukBaslik;
        private System.Windows.Forms.Label lbl_Doluluk;
        private System.Windows.Forms.Panel pnl_BosOda;
        private System.Windows.Forms.Label lbl_BosOdaBaslik;
        private System.Windows.Forms.Label lbl_BosOda;
        private System.Windows.Forms.Panel pnl_Pozisyon;
        private System.Windows.Forms.Label lbl_PozisyonBaslik;
        private System.Windows.Forms.Label lbl_Pozisyon;
        private System.Windows.Forms.Panel pnl_YeniRezervasyon;
        private System.Windows.Forms.Label lbl_FormBaslik;
        private System.Windows.Forms.Label lbl_AlanTuru;
        private System.Windows.Forms.ComboBox cmb_AlanTuru;
        private System.Windows.Forms.Label lbl_Tarih;
        private System.Windows.Forms.DateTimePicker dtp_Tarih;
        private System.Windows.Forms.Label lbl_Saat;
        private System.Windows.Forms.ComboBox cmb_Saat;
        private System.Windows.Forms.Label lbl_Sure;
        private System.Windows.Forms.TextBox txtb_Sure;
        private System.Windows.Forms.Label lbl_KisiSayisi;
        private System.Windows.Forms.TextBox txtb_KisiSayisi;
        private System.Windows.Forms.Label lbl_YetkiBilgi;
        private System.Windows.Forms.Button btn_KontrolEt;
        private System.Windows.Forms.Panel pnl_Ozet;
        private System.Windows.Forms.Label lbl_OzetBaslik;
        private System.Windows.Forms.Label lbl_SonucBaslik;
        private System.Windows.Forms.Label lbl_Sonuc;
        private System.Windows.Forms.Label lbl_Durum;
        private System.Windows.Forms.Panel pnl_Liste;
        private System.Windows.Forms.Label lbl_ListeBaslik;
        private System.Windows.Forms.DataGridView dgv_Rezervasyonlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tarih;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Saat;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Alan;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Kisi;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Sure;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Calisan;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Durum;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_No;
        private System.Windows.Forms.Button btn_Iptal;
        private System.Windows.Forms.Label lbl_DurumCubugu;
    }
}
