namespace DeskFlow
{
    partial class frmYonetim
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.btnSekmeKullanicilar = new System.Windows.Forms.Button();
            this.btnSekmeBildirimler = new System.Windows.Forms.Button();
            this.pnlListe = new System.Windows.Forms.Panel();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.dgvKullanicilar = new System.Windows.Forms.DataGridView();
            this.chkSifreleriGoster = new System.Windows.Forms.CheckBox();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblArama = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblFormBaslik = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.cboRol = new System.Windows.Forms.ComboBox();
            this.btnKullaniciEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKullaniciSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblYonetimDurum = new System.Windows.Forms.Label();
            this.pnlBildirimListe = new System.Windows.Forms.Panel();
            this.lblBildirimListeBaslik = new System.Windows.Forms.Label();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.cboDurumFiltre = new System.Windows.Forms.ComboBox();
            this.dgvBildirimler = new System.Windows.Forms.DataGridView();
            this.lblBildirimSayisi = new System.Windows.Forms.Label();
            this.btnRapor = new System.Windows.Forms.Button();
            this.pnlBildirimDetay = new System.Windows.Forms.Panel();
            this.lblDetayBaslik = new System.Windows.Forms.Label();
            this.txtBildirimDetay = new System.Windows.Forms.TextBox();
            this.btnCozuldu = new System.Windows.Forms.Button();
            this.pnlUstBar.SuspendLayout();
            this.pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.pnlBildirimListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBildirimler)).BeginInit();
            this.pnlBildirimDetay.SuspendLayout();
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
            this.pnlUstBar.Size = new System.Drawing.Size(900, 64);
            this.pnlUstBar.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(165, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yönetim Paneli";
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.Location = new System.Drawing.Point(736, 14);
            this.btnAnaMenu.Name = "btnAnaMenu";
            this.btnAnaMenu.Size = new System.Drawing.Size(140, 36);
            this.btnAnaMenu.TabIndex = 1;
            this.btnAnaMenu.Text = "← Ana Menü";
            this.btnAnaMenu.UseVisualStyleBackColor = false;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // btnSekmeKullanicilar
            // 
            this.btnSekmeKullanicilar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSekmeKullanicilar.Location = new System.Drawing.Point(24, 80);
            this.btnSekmeKullanicilar.Name = "btnSekmeKullanicilar";
            this.btnSekmeKullanicilar.Size = new System.Drawing.Size(180, 34);
            this.btnSekmeKullanicilar.TabIndex = 1;
            this.btnSekmeKullanicilar.Text = "Kullanıcılar";
            this.btnSekmeKullanicilar.UseVisualStyleBackColor = false;
            this.btnSekmeKullanicilar.Click += new System.EventHandler(this.btnSekmeKullanicilar_Click);
            // 
            // btnSekmeBildirimler
            // 
            this.btnSekmeBildirimler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSekmeBildirimler.Location = new System.Drawing.Point(212, 80);
            this.btnSekmeBildirimler.Name = "btnSekmeBildirimler";
            this.btnSekmeBildirimler.Size = new System.Drawing.Size(180, 34);
            this.btnSekmeBildirimler.TabIndex = 2;
            this.btnSekmeBildirimler.Text = "Arıza Bildirimleri";
            this.btnSekmeBildirimler.UseVisualStyleBackColor = false;
            this.btnSekmeBildirimler.Click += new System.EventHandler(this.btnSekmeBildirimler_Click);
            // 
            // pnlListe
            // 
            this.pnlListe.BackColor = System.Drawing.Color.White;
            this.pnlListe.Controls.Add(this.lblListeBaslik);
            this.pnlListe.Controls.Add(this.dgvKullanicilar);
            this.pnlListe.Controls.Add(this.chkSifreleriGoster);
            this.pnlListe.Controls.Add(this.lblToplam);
            this.pnlListe.Controls.Add(this.lblArama);
            this.pnlListe.Controls.Add(this.txtArama);
            this.pnlListe.Location = new System.Drawing.Point(24, 124);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Size = new System.Drawing.Size(530, 450);
            this.pnlListe.TabIndex = 3;
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblListeBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(166, 25);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Kayıtlı Kullanıcılar";
            // 
            // dgvKullanicilar
            // 
            this.dgvKullanicilar.Location = new System.Drawing.Point(20, 52);
            this.dgvKullanicilar.Name = "dgvKullanicilar";
            this.dgvKullanicilar.Size = new System.Drawing.Size(490, 330);
            this.dgvKullanicilar.TabIndex = 1;
            this.dgvKullanicilar.SelectionChanged += new System.EventHandler(this.dgvKullanicilar_SelectionChanged);
            // 
            // chkSifreleriGoster
            // 
            this.chkSifreleriGoster.AutoSize = true;
            this.chkSifreleriGoster.Location = new System.Drawing.Point(20, 400);
            this.chkSifreleriGoster.Name = "chkSifreleriGoster";
            this.chkSifreleriGoster.Size = new System.Drawing.Size(101, 19);
            this.chkSifreleriGoster.TabIndex = 2;
            this.chkSifreleriGoster.Text = "Şifreleri göster";
            this.chkSifreleriGoster.UseVisualStyleBackColor = true;
            this.chkSifreleriGoster.CheckedChanged += new System.EventHandler(this.chkSifreleriGoster_CheckedChanged);
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToplam.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblToplam.Location = new System.Drawing.Point(200, 401);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(125, 17);
            this.lblToplam.TabIndex = 3;
            this.lblToplam.Text = "Toplam: 0 kullanıcı";
            // 
            // lblArama
            // 
            this.lblArama.AutoSize = true;
            this.lblArama.Location = new System.Drawing.Point(276, 22);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(28, 15);
            this.lblArama.TabIndex = 4;
            this.lblArama.Text = "Ara:";
            // 
            // txtArama
            // 
            this.txtArama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtArama.Location = new System.Drawing.Point(310, 17);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(200, 26);
            this.txtArama.TabIndex = 5;
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.lblFormBaslik);
            this.pnlForm.Controls.Add(this.lblAdSoyad);
            this.pnlForm.Controls.Add(this.txtAdSoyad);
            this.pnlForm.Controls.Add(this.lblEposta);
            this.pnlForm.Controls.Add(this.txtEposta);
            this.pnlForm.Controls.Add(this.lblSifre);
            this.pnlForm.Controls.Add(this.txtSifre);
            this.pnlForm.Controls.Add(this.lblRol);
            this.pnlForm.Controls.Add(this.cboRol);
            this.pnlForm.Controls.Add(this.btnKullaniciEkle);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnKullaniciSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.lblYonetimDurum);
            this.pnlForm.Location = new System.Drawing.Point(574, 124);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(302, 450);
            this.pnlForm.TabIndex = 4;
            // 
            // lblFormBaslik
            // 
            this.lblFormBaslik.AutoSize = true;
            this.lblFormBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFormBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFormBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblFormBaslik.Name = "lblFormBaslik";
            this.lblFormBaslik.Size = new System.Drawing.Size(155, 25);
            this.lblFormBaslik.TabIndex = 0;
            this.lblFormBaslik.Text = "Kullanıcı Bilgileri";
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(20, 54);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(57, 15);
            this.lblAdSoyad.TabIndex = 1;
            this.lblAdSoyad.Text = "Ad Soyad";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdSoyad.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtAdSoyad.Location = new System.Drawing.Point(20, 74);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(262, 26);
            this.txtAdSoyad.TabIndex = 2;
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.Location = new System.Drawing.Point(20, 112);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(47, 15);
            this.lblEposta.TabIndex = 3;
            this.lblEposta.Text = "E-posta";
            // 
            // txtEposta
            // 
            this.txtEposta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEposta.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtEposta.Location = new System.Drawing.Point(20, 132);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(262, 26);
            this.txtEposta.TabIndex = 4;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(20, 170);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(30, 15);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSifre.Location = new System.Drawing.Point(20, 190);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(262, 26);
            this.txtSifre.TabIndex = 6;
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.Location = new System.Drawing.Point(20, 228);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(24, 15);
            this.lblRol.TabIndex = 7;
            this.lblRol.Text = "Rol";
            // 
            // cboRol
            // 
            this.cboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRol.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboRol.FormattingEnabled = true;
            this.cboRol.Location = new System.Drawing.Point(20, 248);
            this.cboRol.Name = "cboRol";
            this.cboRol.Size = new System.Drawing.Size(262, 27);
            this.cboRol.TabIndex = 8;
            // 
            // btnKullaniciEkle
            // 
            this.btnKullaniciEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKullaniciEkle.Location = new System.Drawing.Point(20, 300);
            this.btnKullaniciEkle.Name = "btnKullaniciEkle";
            this.btnKullaniciEkle.Size = new System.Drawing.Size(126, 38);
            this.btnKullaniciEkle.TabIndex = 9;
            this.btnKullaniciEkle.Text = "Ekle";
            this.btnKullaniciEkle.UseVisualStyleBackColor = false;
            this.btnKullaniciEkle.Click += new System.EventHandler(this.btnKullaniciEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Enabled = false;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.Location = new System.Drawing.Point(156, 300);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(126, 38);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnKullaniciSil
            // 
            this.btnKullaniciSil.Enabled = false;
            this.btnKullaniciSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKullaniciSil.Location = new System.Drawing.Point(20, 348);
            this.btnKullaniciSil.Name = "btnKullaniciSil";
            this.btnKullaniciSil.Size = new System.Drawing.Size(126, 38);
            this.btnKullaniciSil.TabIndex = 11;
            this.btnKullaniciSil.Text = "Sil";
            this.btnKullaniciSil.UseVisualStyleBackColor = false;
            this.btnKullaniciSil.Click += new System.EventHandler(this.btnKullaniciSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.Location = new System.Drawing.Point(156, 348);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(126, 38);
            this.btnTemizle.TabIndex = 12;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblYonetimDurum
            // 
            this.lblYonetimDurum.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblYonetimDurum.Location = new System.Drawing.Point(20, 400);
            this.lblYonetimDurum.Name = "lblYonetimDurum";
            this.lblYonetimDurum.Size = new System.Drawing.Size(262, 36);
            this.lblYonetimDurum.TabIndex = 13;
            this.lblYonetimDurum.Text = "Listeden bir kullanıcı seçerek düzenleyebilirsiniz.";
            // 
            // pnlBildirimListe
            // 
            this.pnlBildirimListe.BackColor = System.Drawing.Color.White;
            this.pnlBildirimListe.Controls.Add(this.lblBildirimListeBaslik);
            this.pnlBildirimListe.Controls.Add(this.lblFiltre);
            this.pnlBildirimListe.Controls.Add(this.cboDurumFiltre);
            this.pnlBildirimListe.Controls.Add(this.dgvBildirimler);
            this.pnlBildirimListe.Controls.Add(this.lblBildirimSayisi);
            this.pnlBildirimListe.Controls.Add(this.btnRapor);
            this.pnlBildirimListe.Location = new System.Drawing.Point(24, 124);
            this.pnlBildirimListe.Name = "pnlBildirimListe";
            this.pnlBildirimListe.Size = new System.Drawing.Size(530, 450);
            this.pnlBildirimListe.TabIndex = 5;
            this.pnlBildirimListe.Visible = false;
            this.pnlBildirimListe.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBildirimListe_Paint);
            // 
            // lblBildirimListeBaslik
            // 
            this.lblBildirimListeBaslik.AutoSize = true;
            this.lblBildirimListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBildirimListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBildirimListeBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblBildirimListeBaslik.Name = "lblBildirimListeBaslik";
            this.lblBildirimListeBaslik.Size = new System.Drawing.Size(154, 25);
            this.lblBildirimListeBaslik.TabIndex = 0;
            this.lblBildirimListeBaslik.Text = "Gelen Bildirimler";
            // 
            // lblFiltre
            // 
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Location = new System.Drawing.Point(300, 22);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(47, 15);
            this.lblFiltre.TabIndex = 1;
            this.lblFiltre.Text = "Durum:";
            // 
            // cboDurumFiltre
            // 
            this.cboDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDurumFiltre.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboDurumFiltre.FormattingEnabled = true;
            this.cboDurumFiltre.Location = new System.Drawing.Point(350, 17);
            this.cboDurumFiltre.Name = "cboDurumFiltre";
            this.cboDurumFiltre.Size = new System.Drawing.Size(160, 27);
            this.cboDurumFiltre.TabIndex = 2;
            this.cboDurumFiltre.SelectedIndexChanged += new System.EventHandler(this.cboDurumFiltre_SelectedIndexChanged);
            // 
            // dgvBildirimler
            // 
            this.dgvBildirimler.Location = new System.Drawing.Point(20, 52);
            this.dgvBildirimler.Name = "dgvBildirimler";
            this.dgvBildirimler.Size = new System.Drawing.Size(490, 330);
            this.dgvBildirimler.TabIndex = 3;
            this.dgvBildirimler.SelectionChanged += new System.EventHandler(this.dgvBildirimler_SelectionChanged);
            // 
            // lblBildirimSayisi
            // 
            this.lblBildirimSayisi.AutoSize = true;
            this.lblBildirimSayisi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBildirimSayisi.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBildirimSayisi.Location = new System.Drawing.Point(20, 401);
            this.lblBildirimSayisi.Name = "lblBildirimSayisi";
            this.lblBildirimSayisi.Size = new System.Drawing.Size(102, 17);
            this.lblBildirimSayisi.TabIndex = 4;
            this.lblBildirimSayisi.Text = "Açık bildirim: 0";
            // 
            // btnRapor
            // 
            this.btnRapor.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRapor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRapor.ForeColor = System.Drawing.Color.White;
            this.btnRapor.Location = new System.Drawing.Point(370, 393);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(140, 34);
            this.btnRapor.TabIndex = 5;
            this.btnRapor.Text = "CSV Rapor Al";
            this.btnRapor.UseVisualStyleBackColor = false;
            // 
            // pnlBildirimDetay
            // 
            this.pnlBildirimDetay.BackColor = System.Drawing.Color.White;
            this.pnlBildirimDetay.Controls.Add(this.lblDetayBaslik);
            this.pnlBildirimDetay.Controls.Add(this.txtBildirimDetay);
            this.pnlBildirimDetay.Controls.Add(this.btnCozuldu);
            this.pnlBildirimDetay.Location = new System.Drawing.Point(574, 124);
            this.pnlBildirimDetay.Name = "pnlBildirimDetay";
            this.pnlBildirimDetay.Size = new System.Drawing.Size(302, 450);
            this.pnlBildirimDetay.TabIndex = 6;
            this.pnlBildirimDetay.Visible = false;
            // 
            // lblDetayBaslik
            // 
            this.lblDetayBaslik.AutoSize = true;
            this.lblDetayBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDetayBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDetayBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Size = new System.Drawing.Size(138, 25);
            this.lblDetayBaslik.TabIndex = 0;
            this.lblDetayBaslik.Text = "Bildirim Detayı";
            // 
            // txtBildirimDetay
            // 
            this.txtBildirimDetay.BackColor = System.Drawing.Color.White;
            this.txtBildirimDetay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBildirimDetay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBildirimDetay.Location = new System.Drawing.Point(20, 54);
            this.txtBildirimDetay.Multiline = true;
            this.txtBildirimDetay.Name = "txtBildirimDetay";
            this.txtBildirimDetay.ReadOnly = true;
            this.txtBildirimDetay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBildirimDetay.Size = new System.Drawing.Size(262, 300);
            this.txtBildirimDetay.TabIndex = 1;
            this.txtBildirimDetay.Text = "Listeden bir bildirim seçiniz.";
            // 
            // btnCozuldu
            // 
            this.btnCozuldu.Enabled = false;
            this.btnCozuldu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCozuldu.Location = new System.Drawing.Point(20, 370);
            this.btnCozuldu.Name = "btnCozuldu";
            this.btnCozuldu.Size = new System.Drawing.Size(262, 40);
            this.btnCozuldu.TabIndex = 2;
            this.btnCozuldu.Text = "Çözüldü Olarak İşaretle";
            this.btnCozuldu.UseVisualStyleBackColor = false;
            this.btnCozuldu.Click += new System.EventHandler(this.btnCozuldu_Click);
            // 
            // frmYonetim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(900, 596);
            this.Controls.Add(this.pnlBildirimDetay);
            this.Controls.Add(this.pnlBildirimListe);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.btnSekmeBildirimler);
            this.Controls.Add(this.btnSekmeKullanicilar);
            this.Controls.Add(this.pnlUstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmYonetim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Yönetim Paneli";
            this.Load += new System.EventHandler(this.frmYonetim_Load);
            this.pnlUstBar.ResumeLayout(false);
            this.pnlUstBar.PerformLayout();
            this.pnlListe.ResumeLayout(false);
            this.pnlListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).EndInit();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlBildirimListe.ResumeLayout(false);
            this.pnlBildirimListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBildirimler)).EndInit();
            this.pnlBildirimDetay.ResumeLayout(false);
            this.pnlBildirimDetay.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Button btnSekmeKullanicilar;
        private System.Windows.Forms.Button btnSekmeBildirimler;
        private System.Windows.Forms.Panel pnlListe;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.DataGridView dgvKullanicilar;
        private System.Windows.Forms.CheckBox chkSifreleriGoster;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblFormBaslik;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cboRol;
        private System.Windows.Forms.Button btnKullaniciEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKullaniciSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblYonetimDurum;
        private System.Windows.Forms.Panel pnlBildirimListe;
        private System.Windows.Forms.Label lblBildirimListeBaslik;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cboDurumFiltre;
        private System.Windows.Forms.DataGridView dgvBildirimler;
        private System.Windows.Forms.Label lblBildirimSayisi;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.Panel pnlBildirimDetay;
        private System.Windows.Forms.Label lblDetayBaslik;
        private System.Windows.Forms.TextBox txtBildirimDetay;
        private System.Windows.Forms.Button btnCozuldu;
    }
}
