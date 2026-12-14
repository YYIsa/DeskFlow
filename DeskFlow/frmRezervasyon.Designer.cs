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
            this.pnlUstBar = new System.Windows.Forms.Panel();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlRezSayisi = new System.Windows.Forms.Panel();
            this.lblRezSayisiBaslik = new System.Windows.Forms.Label();
            this.lblRezSayisi = new System.Windows.Forms.Label();
            this.pnlDoluluk = new System.Windows.Forms.Panel();
            this.lblDolulukBaslik = new System.Windows.Forms.Label();
            this.lblDoluluk = new System.Windows.Forms.Label();
            this.pnlBosOda = new System.Windows.Forms.Panel();
            this.lblBosOdaBaslik = new System.Windows.Forms.Label();
            this.lblBosOda = new System.Windows.Forms.Label();
            this.pnlToplamTutar = new System.Windows.Forms.Panel();
            this.lblToplamTutarBaslik = new System.Windows.Forms.Label();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.pnlYeniRezervasyon = new System.Windows.Forms.Panel();
            this.lblFormBaslik = new System.Windows.Forms.Label();
            this.lblAlanTuru = new System.Windows.Forms.Label();
            this.cboAlanTuru = new System.Windows.Forms.ComboBox();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.lblSaat = new System.Windows.Forms.Label();
            this.cboSaat = new System.Windows.Forms.ComboBox();
            this.lblSure = new System.Windows.Forms.Label();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.lblKisiSayisi = new System.Windows.Forms.Label();
            this.txtKisiSayisi = new System.Windows.Forms.TextBox();
            this.grpPaket = new System.Windows.Forms.GroupBox();
            this.rdbSaatlik = new System.Windows.Forms.RadioButton();
            this.rdbGunluk = new System.Windows.Forms.RadioButton();
            this.rdbAylik = new System.Windows.Forms.RadioButton();
            this.chkKurumsalFatura = new System.Windows.Forms.CheckBox();
            this.lblVergiNo = new System.Windows.Forms.Label();
            this.txtVergiNo = new System.Windows.Forms.TextBox();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.pnlOzet = new System.Windows.Forms.Panel();
            this.lblOzetBaslik = new System.Windows.Forms.Label();
            this.lblUcretBaslik = new System.Windows.Forms.Label();
            this.lblUcret = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnRezervasyonYap = new System.Windows.Forms.Button();
            this.pnlListe = new System.Windows.Forms.Panel();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.dgvRezervasyonlar = new System.Windows.Forms.DataGridView();
            this.colTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKisi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaket = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUcret = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnIptal = new System.Windows.Forms.Button();
            this.lblDurumCubugu = new System.Windows.Forms.Label();
            this.pnlUstBar.SuspendLayout();
            this.pnlRezSayisi.SuspendLayout();
            this.pnlDoluluk.SuspendLayout();
            this.pnlBosOda.SuspendLayout();
            this.pnlToplamTutar.SuspendLayout();
            this.pnlYeniRezervasyon.SuspendLayout();
            this.grpPaket.SuspendLayout();
            this.pnlOzet.SuspendLayout();
            this.pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervasyonlar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUstBar
            // 
            this.pnlUstBar.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlUstBar.Controls.Add(this.btnAnaMenu);
            this.pnlUstBar.Controls.Add(this.lblKullanici);
            this.pnlUstBar.Controls.Add(this.lblLogo);
            this.pnlUstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBar.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBar.Name = "pnlUstBar";
            this.pnlUstBar.Size = new System.Drawing.Size(1100, 64);
            this.pnlUstBar.TabIndex = 0;
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.ForeColor = System.Drawing.Color.White;
            this.btnAnaMenu.Location = new System.Drawing.Point(936, 14);
            this.btnAnaMenu.Name = "btnAnaMenu";
            this.btnAnaMenu.Size = new System.Drawing.Size(140, 36);
            this.btnAnaMenu.TabIndex = 2;
            this.btnAnaMenu.Text = "← Ana Menü";
            this.btnAnaMenu.UseVisualStyleBackColor = false;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // lblKullanici
            // 
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKullanici.ForeColor = System.Drawing.Color.White;
            this.lblKullanici.Location = new System.Drawing.Point(590, 22);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(330, 20);
            this.lblKullanici.TabIndex = 1;
            this.lblKullanici.Text = "Kullanıcı";
            this.lblKullanici.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(20, 13);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(122, 32);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "DeskFlow";
            // 
            // pnlRezSayisi
            // 
            this.pnlRezSayisi.BackColor = System.Drawing.Color.White;
            this.pnlRezSayisi.Controls.Add(this.lblRezSayisiBaslik);
            this.pnlRezSayisi.Controls.Add(this.lblRezSayisi);
            this.pnlRezSayisi.Location = new System.Drawing.Point(24, 84);
            this.pnlRezSayisi.Name = "pnlRezSayisi";
            this.pnlRezSayisi.Size = new System.Drawing.Size(248, 96);
            this.pnlRezSayisi.TabIndex = 1;
            // 
            // lblRezSayisiBaslik
            // 
            this.lblRezSayisiBaslik.AutoSize = true;
            this.lblRezSayisiBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRezSayisiBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRezSayisiBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblRezSayisiBaslik.Name = "lblRezSayisiBaslik";
            this.lblRezSayisiBaslik.Size = new System.Drawing.Size(121, 15);
            this.lblRezSayisiBaslik.TabIndex = 0;
            this.lblRezSayisiBaslik.Text = "Toplam Rezervasyon";
            // 
            // lblRezSayisi
            // 
            this.lblRezSayisi.AutoSize = true;
            this.lblRezSayisi.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblRezSayisi.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblRezSayisi.Location = new System.Drawing.Point(14, 38);
            this.lblRezSayisi.Name = "lblRezSayisi";
            this.lblRezSayisi.Size = new System.Drawing.Size(35, 41);
            this.lblRezSayisi.TabIndex = 1;
            this.lblRezSayisi.Text = "0";
            // 
            // pnlDoluluk
            // 
            this.pnlDoluluk.BackColor = System.Drawing.Color.White;
            this.pnlDoluluk.Controls.Add(this.lblDolulukBaslik);
            this.pnlDoluluk.Controls.Add(this.lblDoluluk);
            this.pnlDoluluk.Location = new System.Drawing.Point(292, 84);
            this.pnlDoluluk.Name = "pnlDoluluk";
            this.pnlDoluluk.Size = new System.Drawing.Size(248, 96);
            this.pnlDoluluk.TabIndex = 2;
            // 
            // lblDolulukBaslik
            // 
            this.lblDolulukBaslik.AutoSize = true;
            this.lblDolulukBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDolulukBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDolulukBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblDolulukBaslik.Name = "lblDolulukBaslik";
            this.lblDolulukBaslik.Size = new System.Drawing.Size(83, 15);
            this.lblDolulukBaslik.TabIndex = 0;
            this.lblDolulukBaslik.Text = "Doluluk Oranı";
            // 
            // lblDoluluk
            // 
            this.lblDoluluk.AutoSize = true;
            this.lblDoluluk.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblDoluluk.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDoluluk.Location = new System.Drawing.Point(14, 38);
            this.lblDoluluk.Name = "lblDoluluk";
            this.lblDoluluk.Size = new System.Drawing.Size(61, 41);
            this.lblDoluluk.TabIndex = 1;
            this.lblDoluluk.Text = "%0";
            // 
            // pnlBosOda
            // 
            this.pnlBosOda.BackColor = System.Drawing.Color.White;
            this.pnlBosOda.Controls.Add(this.lblBosOdaBaslik);
            this.pnlBosOda.Controls.Add(this.lblBosOda);
            this.pnlBosOda.Location = new System.Drawing.Point(560, 84);
            this.pnlBosOda.Name = "pnlBosOda";
            this.pnlBosOda.Size = new System.Drawing.Size(248, 96);
            this.pnlBosOda.TabIndex = 3;
            // 
            // lblBosOdaBaslik
            // 
            this.lblBosOdaBaslik.AutoSize = true;
            this.lblBosOdaBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBosOdaBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBosOdaBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblBosOdaBaslik.Name = "lblBosOdaBaslik";
            this.lblBosOdaBaslik.Size = new System.Drawing.Size(52, 15);
            this.lblBosOdaBaslik.TabIndex = 0;
            this.lblBosOdaBaslik.Text = "Boş Oda";
            // 
            // lblBosOda
            // 
            this.lblBosOda.AutoSize = true;
            this.lblBosOda.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBosOda.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblBosOda.Location = new System.Drawing.Point(14, 38);
            this.lblBosOda.Name = "lblBosOda";
            this.lblBosOda.Size = new System.Drawing.Size(35, 41);
            this.lblBosOda.TabIndex = 1;
            this.lblBosOda.Text = "4";
            // 
            // pnlToplamTutar
            // 
            this.pnlToplamTutar.BackColor = System.Drawing.Color.White;
            this.pnlToplamTutar.Controls.Add(this.lblToplamTutarBaslik);
            this.pnlToplamTutar.Controls.Add(this.lblToplamTutar);
            this.pnlToplamTutar.Location = new System.Drawing.Point(828, 84);
            this.pnlToplamTutar.Name = "pnlToplamTutar";
            this.pnlToplamTutar.Size = new System.Drawing.Size(248, 96);
            this.pnlToplamTutar.TabIndex = 4;
            // 
            // lblToplamTutarBaslik
            // 
            this.lblToplamTutarBaslik.AutoSize = true;
            this.lblToplamTutarBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutarBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblToplamTutarBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblToplamTutarBaslik.Name = "lblToplamTutarBaslik";
            this.lblToplamTutarBaslik.Size = new System.Drawing.Size(79, 15);
            this.lblToplamTutarBaslik.TabIndex = 0;
            this.lblToplamTutarBaslik.Text = "Toplam Tutar";
            // 
            // lblToplamTutar
            // 
            this.lblToplamTutar.AutoSize = true;
            this.lblToplamTutar.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutar.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblToplamTutar.Location = new System.Drawing.Point(14, 38);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(76, 41);
            this.lblToplamTutar.TabIndex = 1;
            this.lblToplamTutar.Text = "0 TL";
            // 
            // pnlYeniRezervasyon
            // 
            this.pnlYeniRezervasyon.BackColor = System.Drawing.Color.White;
            this.pnlYeniRezervasyon.Controls.Add(this.lblFormBaslik);
            this.pnlYeniRezervasyon.Controls.Add(this.lblAlanTuru);
            this.pnlYeniRezervasyon.Controls.Add(this.cboAlanTuru);
            this.pnlYeniRezervasyon.Controls.Add(this.lblTarih);
            this.pnlYeniRezervasyon.Controls.Add(this.dtpTarih);
            this.pnlYeniRezervasyon.Controls.Add(this.lblSaat);
            this.pnlYeniRezervasyon.Controls.Add(this.cboSaat);
            this.pnlYeniRezervasyon.Controls.Add(this.lblSure);
            this.pnlYeniRezervasyon.Controls.Add(this.txtSure);
            this.pnlYeniRezervasyon.Controls.Add(this.lblKisiSayisi);
            this.pnlYeniRezervasyon.Controls.Add(this.txtKisiSayisi);
            this.pnlYeniRezervasyon.Controls.Add(this.grpPaket);
            this.pnlYeniRezervasyon.Controls.Add(this.chkKurumsalFatura);
            this.pnlYeniRezervasyon.Controls.Add(this.lblVergiNo);
            this.pnlYeniRezervasyon.Controls.Add(this.txtVergiNo);
            this.pnlYeniRezervasyon.Controls.Add(this.btnHesapla);
            this.pnlYeniRezervasyon.Location = new System.Drawing.Point(24, 200);
            this.pnlYeniRezervasyon.Name = "pnlYeniRezervasyon";
            this.pnlYeniRezervasyon.Size = new System.Drawing.Size(440, 476);
            this.pnlYeniRezervasyon.TabIndex = 5;
            // 
            // lblFormBaslik
            // 
            this.lblFormBaslik.AutoSize = true;
            this.lblFormBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFormBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFormBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblFormBaslik.Name = "lblFormBaslik";
            this.lblFormBaslik.Size = new System.Drawing.Size(161, 25);
            this.lblFormBaslik.TabIndex = 0;
            this.lblFormBaslik.Text = "Yeni Rezervasyon";
            // 
            // lblAlanTuru
            // 
            this.lblAlanTuru.AutoSize = true;
            this.lblAlanTuru.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAlanTuru.Location = new System.Drawing.Point(22, 56);
            this.lblAlanTuru.Name = "lblAlanTuru";
            this.lblAlanTuru.Size = new System.Drawing.Size(56, 15);
            this.lblAlanTuru.TabIndex = 1;
            this.lblAlanTuru.Text = "Alan türü";
            // 
            // cboAlanTuru
            // 
            this.cboAlanTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlanTuru.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboAlanTuru.FormattingEnabled = true;
            this.cboAlanTuru.Location = new System.Drawing.Point(22, 75);
            this.cboAlanTuru.Name = "cboAlanTuru";
            this.cboAlanTuru.Size = new System.Drawing.Size(396, 27);
            this.cboAlanTuru.TabIndex = 2;
            this.cboAlanTuru.SelectedIndexChanged += new System.EventHandler(this.cboAlanTuru_SelectedIndexChanged);
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTarih.Location = new System.Drawing.Point(22, 114);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(33, 15);
            this.lblTarih.TabIndex = 3;
            this.lblTarih.Text = "Tarih";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(22, 133);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(190, 26);
            this.dtpTarih.TabIndex = 4;
            this.dtpTarih.ValueChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // lblSaat
            // 
            this.lblSaat.AutoSize = true;
            this.lblSaat.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSaat.Location = new System.Drawing.Point(228, 114);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(84, 15);
            this.lblSaat.TabIndex = 5;
            this.lblSaat.Text = "Başlangıç saati";
            // 
            // cboSaat
            // 
            this.cboSaat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSaat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboSaat.FormattingEnabled = true;
            this.cboSaat.Location = new System.Drawing.Point(228, 133);
            this.cboSaat.Name = "cboSaat";
            this.cboSaat.Size = new System.Drawing.Size(190, 27);
            this.cboSaat.TabIndex = 6;
            this.cboSaat.SelectedIndexChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSure.Location = new System.Drawing.Point(22, 172);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(62, 15);
            this.lblSure.TabIndex = 7;
            this.lblSure.Text = "Süre (saat)";
            // 
            // txtSure
            // 
            this.txtSure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSure.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSure.Location = new System.Drawing.Point(22, 191);
            this.txtSure.Name = "txtSure";
            this.txtSure.Size = new System.Drawing.Size(190, 26);
            this.txtSure.TabIndex = 8;
            this.txtSure.TextChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // lblKisiSayisi
            // 
            this.lblKisiSayisi.AutoSize = true;
            this.lblKisiSayisi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblKisiSayisi.Location = new System.Drawing.Point(228, 172);
            this.lblKisiSayisi.Name = "lblKisiSayisi";
            this.lblKisiSayisi.Size = new System.Drawing.Size(56, 15);
            this.lblKisiSayisi.TabIndex = 9;
            this.lblKisiSayisi.Text = "Kişi sayısı";
            // 
            // txtKisiSayisi
            // 
            this.txtKisiSayisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKisiSayisi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtKisiSayisi.Location = new System.Drawing.Point(228, 191);
            this.txtKisiSayisi.Name = "txtKisiSayisi";
            this.txtKisiSayisi.Size = new System.Drawing.Size(190, 26);
            this.txtKisiSayisi.TabIndex = 10;
            this.txtKisiSayisi.TextChanged += new System.EventHandler(this.Girdi_Degisti);
            // 
            // grpPaket
            // 
            this.grpPaket.Controls.Add(this.rdbSaatlik);
            this.grpPaket.Controls.Add(this.rdbGunluk);
            this.grpPaket.Controls.Add(this.rdbAylik);
            this.grpPaket.ForeColor = System.Drawing.Color.MidnightBlue;
            this.grpPaket.Location = new System.Drawing.Point(22, 232);
            this.grpPaket.Name = "grpPaket";
            this.grpPaket.Size = new System.Drawing.Size(396, 62);
            this.grpPaket.TabIndex = 11;
            this.grpPaket.TabStop = false;
            this.grpPaket.Text = "Paket";
            // 
            // rdbSaatlik
            // 
            this.rdbSaatlik.AutoSize = true;
            this.rdbSaatlik.Checked = true;
            this.rdbSaatlik.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbSaatlik.Location = new System.Drawing.Point(16, 26);
            this.rdbSaatlik.Name = "rdbSaatlik";
            this.rdbSaatlik.Size = new System.Drawing.Size(59, 19);
            this.rdbSaatlik.TabIndex = 0;
            this.rdbSaatlik.TabStop = true;
            this.rdbSaatlik.Text = "Saatlik";
            this.rdbSaatlik.UseVisualStyleBackColor = true;
            this.rdbSaatlik.CheckedChanged += new System.EventHandler(this.Paket_CheckedChanged);
            // 
            // rdbGunluk
            // 
            this.rdbGunluk.AutoSize = true;
            this.rdbGunluk.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbGunluk.Location = new System.Drawing.Point(130, 26);
            this.rdbGunluk.Name = "rdbGunluk";
            this.rdbGunluk.Size = new System.Drawing.Size(96, 19);
            this.rdbGunluk.TabIndex = 1;
            this.rdbGunluk.Text = "Günlük (%20)";
            this.rdbGunluk.UseVisualStyleBackColor = true;
            this.rdbGunluk.CheckedChanged += new System.EventHandler(this.Paket_CheckedChanged);
            // 
            // rdbAylik
            // 
            this.rdbAylik.AutoSize = true;
            this.rdbAylik.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbAylik.Location = new System.Drawing.Point(266, 26);
            this.rdbAylik.Name = "rdbAylik";
            this.rdbAylik.Size = new System.Drawing.Size(84, 19);
            this.rdbAylik.TabIndex = 2;
            this.rdbAylik.Text = "Aylık (%40)";
            this.rdbAylik.UseVisualStyleBackColor = true;
            this.rdbAylik.CheckedChanged += new System.EventHandler(this.Paket_CheckedChanged);
            // 
            // chkKurumsalFatura
            // 
            this.chkKurumsalFatura.AutoSize = true;
            this.chkKurumsalFatura.Location = new System.Drawing.Point(22, 308);
            this.chkKurumsalFatura.Name = "chkKurumsalFatura";
            this.chkKurumsalFatura.Size = new System.Drawing.Size(110, 19);
            this.chkKurumsalFatura.TabIndex = 12;
            this.chkKurumsalFatura.Text = "Kurumsal fatura";
            this.chkKurumsalFatura.UseVisualStyleBackColor = true;
            this.chkKurumsalFatura.CheckedChanged += new System.EventHandler(this.chkKurumsalFatura_CheckedChanged);
            // 
            // lblVergiNo
            // 
            this.lblVergiNo.AutoSize = true;
            this.lblVergiNo.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblVergiNo.Location = new System.Drawing.Point(22, 336);
            this.lblVergiNo.Name = "lblVergiNo";
            this.lblVergiNo.Size = new System.Drawing.Size(50, 15);
            this.lblVergiNo.TabIndex = 13;
            this.lblVergiNo.Text = "Vergi no";
            this.lblVergiNo.Visible = false;
            // 
            // txtVergiNo
            // 
            this.txtVergiNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVergiNo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtVergiNo.Location = new System.Drawing.Point(22, 355);
            this.txtVergiNo.Name = "txtVergiNo";
            this.txtVergiNo.Size = new System.Drawing.Size(396, 26);
            this.txtVergiNo.TabIndex = 14;
            this.txtVergiNo.Visible = false;
            // 
            // btnHesapla
            // 
            this.btnHesapla.BackColor = System.Drawing.Color.SteelBlue;
            this.btnHesapla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHesapla.ForeColor = System.Drawing.Color.White;
            this.btnHesapla.Location = new System.Drawing.Point(22, 410);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(396, 44);
            this.btnHesapla.TabIndex = 15;
            this.btnHesapla.Text = "Ücret Hesapla";
            this.btnHesapla.UseVisualStyleBackColor = false;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // pnlOzet
            // 
            this.pnlOzet.BackColor = System.Drawing.Color.White;
            this.pnlOzet.Controls.Add(this.lblOzetBaslik);
            this.pnlOzet.Controls.Add(this.lblUcretBaslik);
            this.pnlOzet.Controls.Add(this.lblUcret);
            this.pnlOzet.Controls.Add(this.lblDurum);
            this.pnlOzet.Controls.Add(this.btnRezervasyonYap);
            this.pnlOzet.Location = new System.Drawing.Point(488, 200);
            this.pnlOzet.Name = "pnlOzet";
            this.pnlOzet.Size = new System.Drawing.Size(588, 150);
            this.pnlOzet.TabIndex = 6;
            // 
            // lblOzetBaslik
            // 
            this.lblOzetBaslik.AutoSize = true;
            this.lblOzetBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblOzetBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblOzetBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblOzetBaslik.Name = "lblOzetBaslik";
            this.lblOzetBaslik.Size = new System.Drawing.Size(171, 25);
            this.lblOzetBaslik.TabIndex = 0;
            this.lblOzetBaslik.Text = "Rezervasyon Özeti";
            // 
            // lblUcretBaslik
            // 
            this.lblUcretBaslik.AutoSize = true;
            this.lblUcretBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblUcretBaslik.Location = new System.Drawing.Point(22, 54);
            this.lblUcretBaslik.Name = "lblUcretBaslik";
            this.lblUcretBaslik.Size = new System.Drawing.Size(77, 15);
            this.lblUcretBaslik.TabIndex = 1;
            this.lblUcretBaslik.Text = "Toplam ücret";
            // 
            // lblUcret
            // 
            this.lblUcret.AutoSize = true;
            this.lblUcret.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblUcret.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblUcret.Location = new System.Drawing.Point(16, 72);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.Size = new System.Drawing.Size(89, 47);
            this.lblUcret.TabIndex = 2;
            this.lblUcret.Text = "0 TL";
            // 
            // lblDurum
            // 
            this.lblDurum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDurum.Location = new System.Drawing.Point(226, 86);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(136, 28);
            this.lblDurum.TabIndex = 3;
            this.lblDurum.Text = "Hesaplanmadı";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDurum.Click += new System.EventHandler(this.lblDurum_Click);
            // 
            // btnRezervasyonYap
            // 
            this.btnRezervasyonYap.BackColor = System.Drawing.Color.ForestGreen;
            this.btnRezervasyonYap.Enabled = false;
            this.btnRezervasyonYap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRezervasyonYap.ForeColor = System.Drawing.Color.White;
            this.btnRezervasyonYap.Location = new System.Drawing.Point(380, 78);
            this.btnRezervasyonYap.Name = "btnRezervasyonYap";
            this.btnRezervasyonYap.Size = new System.Drawing.Size(186, 44);
            this.btnRezervasyonYap.TabIndex = 4;
            this.btnRezervasyonYap.Text = "Onayla";
            this.btnRezervasyonYap.UseVisualStyleBackColor = false;
            this.btnRezervasyonYap.Click += new System.EventHandler(this.btnRezervasyonYap_Click);
            // 
            // pnlListe
            // 
            this.pnlListe.BackColor = System.Drawing.Color.White;
            this.pnlListe.Controls.Add(this.lblListeBaslik);
            this.pnlListe.Controls.Add(this.dgvRezervasyonlar);
            this.pnlListe.Controls.Add(this.btnIptal);
            this.pnlListe.Location = new System.Drawing.Point(488, 366);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Size = new System.Drawing.Size(588, 310);
            this.pnlListe.TabIndex = 7;
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblListeBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(143, 25);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Rezervasyonlar";
            // 
            // dgvRezervasyonlar
            // 
            this.dgvRezervasyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRezervasyonlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTarih,
            this.colSaat,
            this.colAlan,
            this.colKisi,
            this.colPaket,
            this.colUcret,
            this.colDurum});
            this.dgvRezervasyonlar.Location = new System.Drawing.Point(22, 48);
            this.dgvRezervasyonlar.Name = "dgvRezervasyonlar";
            this.dgvRezervasyonlar.Size = new System.Drawing.Size(544, 204);
            this.dgvRezervasyonlar.TabIndex = 1;
            this.dgvRezervasyonlar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRezervasyonlar_CellContentClick);
            this.dgvRezervasyonlar.SelectionChanged += new System.EventHandler(this.dgvRezervasyonlar_SelectionChanged);
            // 
            // colTarih
            // 
            this.colTarih.FillWeight = 80F;
            this.colTarih.HeaderText = "Tarih";
            this.colTarih.Name = "colTarih";
            // 
            // colSaat
            // 
            this.colSaat.FillWeight = 55F;
            this.colSaat.HeaderText = "Saat";
            this.colSaat.Name = "colSaat";
            // 
            // colAlan
            // 
            this.colAlan.FillWeight = 130F;
            this.colAlan.HeaderText = "Alan";
            this.colAlan.Name = "colAlan";
            // 
            // colKisi
            // 
            this.colKisi.FillWeight = 40F;
            this.colKisi.HeaderText = "Kişi";
            this.colKisi.Name = "colKisi";
            // 
            // colPaket
            // 
            this.colPaket.FillWeight = 60F;
            this.colPaket.HeaderText = "Paket";
            this.colPaket.Name = "colPaket";
            // 
            // colUcret
            // 
            this.colUcret.FillWeight = 70F;
            this.colUcret.HeaderText = "Ücret";
            this.colUcret.Name = "colUcret";
            // 
            // colDurum
            // 
            this.colDurum.FillWeight = 75F;
            this.colDurum.HeaderText = "Durum";
            this.colDurum.Name = "colDurum";
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.Firebrick;
            this.btnIptal.Enabled = false;
            this.btnIptal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnIptal.ForeColor = System.Drawing.Color.White;
            this.btnIptal.Location = new System.Drawing.Point(22, 262);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(544, 34);
            this.btnIptal.TabIndex = 2;
            this.btnIptal.Text = "Rezervasyonu İptal Et";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // lblDurumCubugu
            // 
            this.lblDurumCubugu.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDurumCubugu.Location = new System.Drawing.Point(24, 688);
            this.lblDurumCubugu.Name = "lblDurumCubugu";
            this.lblDurumCubugu.Size = new System.Drawing.Size(1052, 20);
            this.lblDurumCubugu.TabIndex = 8;
            this.lblDurumCubugu.Text = "Sistem hazır.";
            // 
            // frmRezervasyon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1100, 716);
            this.Controls.Add(this.lblDurumCubugu);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlOzet);
            this.Controls.Add(this.pnlYeniRezervasyon);
            this.Controls.Add(this.pnlToplamTutar);
            this.Controls.Add(this.pnlBosOda);
            this.Controls.Add(this.pnlDoluluk);
            this.Controls.Add(this.pnlRezSayisi);
            this.Controls.Add(this.pnlUstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmRezervasyon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Rezervasyon";
            this.Load += new System.EventHandler(this.frmRezervasyon_Load);
            this.pnlUstBar.ResumeLayout(false);
            this.pnlUstBar.PerformLayout();
            this.pnlRezSayisi.ResumeLayout(false);
            this.pnlRezSayisi.PerformLayout();
            this.pnlDoluluk.ResumeLayout(false);
            this.pnlDoluluk.PerformLayout();
            this.pnlBosOda.ResumeLayout(false);
            this.pnlBosOda.PerformLayout();
            this.pnlToplamTutar.ResumeLayout(false);
            this.pnlToplamTutar.PerformLayout();
            this.pnlYeniRezervasyon.ResumeLayout(false);
            this.pnlYeniRezervasyon.PerformLayout();
            this.grpPaket.ResumeLayout(false);
            this.grpPaket.PerformLayout();
            this.pnlOzet.ResumeLayout(false);
            this.pnlOzet.PerformLayout();
            this.pnlListe.ResumeLayout(false);
            this.pnlListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervasyonlar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Panel pnlRezSayisi;
        private System.Windows.Forms.Label lblRezSayisiBaslik;
        private System.Windows.Forms.Label lblRezSayisi;
        private System.Windows.Forms.Panel pnlDoluluk;
        private System.Windows.Forms.Label lblDolulukBaslik;
        private System.Windows.Forms.Label lblDoluluk;
        private System.Windows.Forms.Panel pnlBosOda;
        private System.Windows.Forms.Label lblBosOdaBaslik;
        private System.Windows.Forms.Label lblBosOda;
        private System.Windows.Forms.Panel pnlToplamTutar;
        private System.Windows.Forms.Label lblToplamTutarBaslik;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.Panel pnlYeniRezervasyon;
        private System.Windows.Forms.Label lblFormBaslik;
        private System.Windows.Forms.Label lblAlanTuru;
        private System.Windows.Forms.ComboBox cboAlanTuru;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.ComboBox cboSaat;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.TextBox txtSure;
        private System.Windows.Forms.Label lblKisiSayisi;
        private System.Windows.Forms.TextBox txtKisiSayisi;
        private System.Windows.Forms.GroupBox grpPaket;
        private System.Windows.Forms.RadioButton rdbSaatlik;
        private System.Windows.Forms.RadioButton rdbGunluk;
        private System.Windows.Forms.RadioButton rdbAylik;
        private System.Windows.Forms.CheckBox chkKurumsalFatura;
        private System.Windows.Forms.Label lblVergiNo;
        private System.Windows.Forms.TextBox txtVergiNo;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Panel pnlOzet;
        private System.Windows.Forms.Label lblOzetBaslik;
        private System.Windows.Forms.Label lblUcretBaslik;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Button btnRezervasyonYap;
        private System.Windows.Forms.Panel pnlListe;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.DataGridView dgvRezervasyonlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTarih;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKisi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaket;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUcret;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Label lblDurumCubugu;
    }
}
