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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_UstBar = new System.Windows.Forms.Panel();
            this.lbl_Baslik = new System.Windows.Forms.Label();
            this.btn_AnaMenu = new System.Windows.Forms.Button();
            this.btn_SekmeKullanicilar = new System.Windows.Forms.Button();
            this.btn_SekmeBildirimler = new System.Windows.Forms.Button();
            this.pnl_Liste = new System.Windows.Forms.Panel();
            this.lbl_ListeBaslik = new System.Windows.Forms.Label();
            this.dgv_Kullanicilar = new System.Windows.Forms.DataGridView();
            this.AdSoyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Eposta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sifre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chk_SifreleriGoster = new System.Windows.Forms.CheckBox();
            this.lbl_Toplam = new System.Windows.Forms.Label();
            this.lbl_Arama = new System.Windows.Forms.Label();
            this.txtb_Arama = new System.Windows.Forms.TextBox();
            this.pnl_Form = new System.Windows.Forms.Panel();
            this.lbl_FormBaslik = new System.Windows.Forms.Label();
            this.lbl_AdSoyad = new System.Windows.Forms.Label();
            this.txtb_AdSoyad = new System.Windows.Forms.TextBox();
            this.lbl_Eposta = new System.Windows.Forms.Label();
            this.txtb_Eposta = new System.Windows.Forms.TextBox();
            this.lbl_Sifre = new System.Windows.Forms.Label();
            this.txtb_Sifre = new System.Windows.Forms.TextBox();
            this.lbl_Rol = new System.Windows.Forms.Label();
            this.cmb_Rol = new System.Windows.Forms.ComboBox();
            this.btn_KullaniciEkle = new System.Windows.Forms.Button();
            this.btn_Guncelle = new System.Windows.Forms.Button();
            this.btn_KullaniciSil = new System.Windows.Forms.Button();
            this.btn_Temizle = new System.Windows.Forms.Button();
            this.lbl_YonetimDurum = new System.Windows.Forms.Label();
            this.pnl_BildirimListe = new System.Windows.Forms.Panel();
            this.lbl_BildirimListeBaslik = new System.Windows.Forms.Label();
            this.lbl_Filtre = new System.Windows.Forms.Label();
            this.cmb_DurumFiltre = new System.Windows.Forms.ComboBox();
            this.dgv_Bildirimler = new System.Windows.Forms.DataGridView();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Gonderen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Konum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Oncelik = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Aciklama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Durum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_BildirimSayisi = new System.Windows.Forms.Label();
            this.btn_Rapor = new System.Windows.Forms.Button();
            this.pnl_BildirimDetay = new System.Windows.Forms.Panel();
            this.lbl_DetayBaslik = new System.Windows.Forms.Label();
            this.txtb_BildirimDetay = new System.Windows.Forms.TextBox();
            this.btn_Cozuldu = new System.Windows.Forms.Button();
            this.pnl_UstBar.SuspendLayout();
            this.pnl_Liste.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Kullanicilar)).BeginInit();
            this.pnl_Form.SuspendLayout();
            this.pnl_BildirimListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Bildirimler)).BeginInit();
            this.pnl_BildirimDetay.SuspendLayout();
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
            this.pnl_UstBar.Size = new System.Drawing.Size(900, 64);
            this.pnl_UstBar.TabIndex = 0;
            // 
            // lbl_Baslik
            // 
            this.lbl_Baslik.AutoSize = true;
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.White;
            this.lbl_Baslik.Location = new System.Drawing.Point(20, 15);
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Size = new System.Drawing.Size(165, 30);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Yönetim Paneli";
            // 
            // btn_AnaMenu
            // 
            this.btn_AnaMenu.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_AnaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AnaMenu.FlatAppearance.BorderSize = 0;
            this.btn_AnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AnaMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AnaMenu.ForeColor = System.Drawing.Color.White;
            this.btn_AnaMenu.Location = new System.Drawing.Point(736, 14);
            this.btn_AnaMenu.Name = "btn_AnaMenu";
            this.btn_AnaMenu.Size = new System.Drawing.Size(140, 36);
            this.btn_AnaMenu.TabIndex = 1;
            this.btn_AnaMenu.Text = "← Ana Menü";
            this.btn_AnaMenu.UseVisualStyleBackColor = false;
            this.btn_AnaMenu.Click += new System.EventHandler(this.btn_AnaMenu_Click);
            // 
            // btn_SekmeKullanicilar
            // 
            this.btn_SekmeKullanicilar.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_SekmeKullanicilar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SekmeKullanicilar.FlatAppearance.BorderSize = 0;
            this.btn_SekmeKullanicilar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SekmeKullanicilar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SekmeKullanicilar.ForeColor = System.Drawing.Color.White;
            this.btn_SekmeKullanicilar.Location = new System.Drawing.Point(24, 80);
            this.btn_SekmeKullanicilar.Name = "btn_SekmeKullanicilar";
            this.btn_SekmeKullanicilar.Size = new System.Drawing.Size(180, 34);
            this.btn_SekmeKullanicilar.TabIndex = 1;
            this.btn_SekmeKullanicilar.Text = "Kullanıcılar";
            this.btn_SekmeKullanicilar.UseVisualStyleBackColor = false;
            this.btn_SekmeKullanicilar.Click += new System.EventHandler(this.btn_SekmeKullanicilar_Click);
            // 
            // btn_SekmeBildirimler
            // 
            this.btn_SekmeBildirimler.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_SekmeBildirimler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SekmeBildirimler.FlatAppearance.BorderSize = 0;
            this.btn_SekmeBildirimler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SekmeBildirimler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SekmeBildirimler.ForeColor = System.Drawing.Color.White;
            this.btn_SekmeBildirimler.Location = new System.Drawing.Point(212, 80);
            this.btn_SekmeBildirimler.Name = "btn_SekmeBildirimler";
            this.btn_SekmeBildirimler.Size = new System.Drawing.Size(180, 34);
            this.btn_SekmeBildirimler.TabIndex = 2;
            this.btn_SekmeBildirimler.Text = "Arıza Bildirimleri";
            this.btn_SekmeBildirimler.UseVisualStyleBackColor = false;
            this.btn_SekmeBildirimler.Click += new System.EventHandler(this.btn_SekmeBildirimler_Click);
            // 
            // pnl_Liste
            // 
            this.pnl_Liste.BackColor = System.Drawing.Color.White;
            this.pnl_Liste.Controls.Add(this.lbl_ListeBaslik);
            this.pnl_Liste.Controls.Add(this.dgv_Kullanicilar);
            this.pnl_Liste.Controls.Add(this.chk_SifreleriGoster);
            this.pnl_Liste.Controls.Add(this.lbl_Toplam);
            this.pnl_Liste.Controls.Add(this.lbl_Arama);
            this.pnl_Liste.Controls.Add(this.txtb_Arama);
            this.pnl_Liste.Location = new System.Drawing.Point(24, 124);
            this.pnl_Liste.Name = "pnl_Liste";
            this.pnl_Liste.Size = new System.Drawing.Size(530, 450);
            this.pnl_Liste.TabIndex = 3;
            // 
            // lbl_ListeBaslik
            // 
            this.lbl_ListeBaslik.AutoSize = true;
            this.lbl_ListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_ListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_ListeBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_ListeBaslik.Name = "lbl_ListeBaslik";
            this.lbl_ListeBaslik.Size = new System.Drawing.Size(166, 25);
            this.lbl_ListeBaslik.TabIndex = 0;
            this.lbl_ListeBaslik.Text = "Kayıtlı Kullanıcılar";
            // 
            // dgv_Kullanicilar
            // 
            this.dgv_Kullanicilar.AllowUserToAddRows = false;
            this.dgv_Kullanicilar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Kullanicilar.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Kullanicilar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Kullanicilar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Kullanicilar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Kullanicilar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_Kullanicilar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AdSoyad,
            this.Eposta,
            this.Sifre,
            this.Rol});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Kullanicilar.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_Kullanicilar.EnableHeadersVisualStyles = false;
            this.dgv_Kullanicilar.GridColor = System.Drawing.Color.Gainsboro;
            this.dgv_Kullanicilar.Location = new System.Drawing.Point(20, 52);
            this.dgv_Kullanicilar.MultiSelect = false;
            this.dgv_Kullanicilar.Name = "dgv_Kullanicilar";
            this.dgv_Kullanicilar.ReadOnly = true;
            this.dgv_Kullanicilar.RowHeadersVisible = false;
            this.dgv_Kullanicilar.RowTemplate.Height = 30;
            this.dgv_Kullanicilar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Kullanicilar.Size = new System.Drawing.Size(490, 330);
            this.dgv_Kullanicilar.TabIndex = 1;
            this.dgv_Kullanicilar.SelectionChanged += new System.EventHandler(this.dgv_Kullanicilar_SelectionChanged);
            // 
            // AdSoyad
            // 
            this.AdSoyad.DataPropertyName = "AdSoyad";
            this.AdSoyad.HeaderText = "Ad Soyad";
            this.AdSoyad.Name = "AdSoyad";
            this.AdSoyad.ReadOnly = true;
            // 
            // Eposta
            // 
            this.Eposta.DataPropertyName = "Eposta";
            this.Eposta.HeaderText = "E-posta";
            this.Eposta.Name = "Eposta";
            this.Eposta.ReadOnly = true;
            // 
            // Sifre
            // 
            this.Sifre.DataPropertyName = "Sifre";
            this.Sifre.HeaderText = "Şifre";
            this.Sifre.Name = "Sifre";
            this.Sifre.ReadOnly = true;
            this.Sifre.Visible = false;
            // 
            // Rol
            // 
            this.Rol.DataPropertyName = "Rol";
            this.Rol.HeaderText = "Rol";
            this.Rol.Name = "Rol";
            this.Rol.ReadOnly = true;
            // 
            // chk_SifreleriGoster
            // 
            this.chk_SifreleriGoster.AutoSize = true;
            this.chk_SifreleriGoster.Location = new System.Drawing.Point(20, 400);
            this.chk_SifreleriGoster.Name = "chk_SifreleriGoster";
            this.chk_SifreleriGoster.Size = new System.Drawing.Size(101, 19);
            this.chk_SifreleriGoster.TabIndex = 2;
            this.chk_SifreleriGoster.Text = "Şifreleri göster";
            this.chk_SifreleriGoster.UseVisualStyleBackColor = true;
            this.chk_SifreleriGoster.CheckedChanged += new System.EventHandler(this.chk_SifreleriGoster_CheckedChanged);
            // 
            // lbl_Toplam
            // 
            this.lbl_Toplam.AutoSize = true;
            this.lbl_Toplam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Toplam.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_Toplam.Location = new System.Drawing.Point(200, 401);
            this.lbl_Toplam.Name = "lbl_Toplam";
            this.lbl_Toplam.Size = new System.Drawing.Size(125, 17);
            this.lbl_Toplam.TabIndex = 3;
            this.lbl_Toplam.Text = "Toplam: 0 kullanıcı";
            // 
            // lbl_Arama
            // 
            this.lbl_Arama.AutoSize = true;
            this.lbl_Arama.Location = new System.Drawing.Point(276, 22);
            this.lbl_Arama.Name = "lbl_Arama";
            this.lbl_Arama.Size = new System.Drawing.Size(28, 15);
            this.lbl_Arama.TabIndex = 4;
            this.lbl_Arama.Text = "Ara:";
            // 
            // txtb_Arama
            // 
            this.txtb_Arama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Arama.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_Arama.Location = new System.Drawing.Point(310, 17);
            this.txtb_Arama.Name = "txtb_Arama";
            this.txtb_Arama.Size = new System.Drawing.Size(200, 26);
            this.txtb_Arama.TabIndex = 5;
            this.txtb_Arama.TextChanged += new System.EventHandler(this.txtb_Arama_TextChanged);
            // 
            // pnl_Form
            // 
            this.pnl_Form.BackColor = System.Drawing.Color.White;
            this.pnl_Form.Controls.Add(this.lbl_FormBaslik);
            this.pnl_Form.Controls.Add(this.lbl_AdSoyad);
            this.pnl_Form.Controls.Add(this.txtb_AdSoyad);
            this.pnl_Form.Controls.Add(this.lbl_Eposta);
            this.pnl_Form.Controls.Add(this.txtb_Eposta);
            this.pnl_Form.Controls.Add(this.lbl_Sifre);
            this.pnl_Form.Controls.Add(this.txtb_Sifre);
            this.pnl_Form.Controls.Add(this.lbl_Rol);
            this.pnl_Form.Controls.Add(this.cmb_Rol);
            this.pnl_Form.Controls.Add(this.btn_KullaniciEkle);
            this.pnl_Form.Controls.Add(this.btn_Guncelle);
            this.pnl_Form.Controls.Add(this.btn_KullaniciSil);
            this.pnl_Form.Controls.Add(this.btn_Temizle);
            this.pnl_Form.Controls.Add(this.lbl_YonetimDurum);
            this.pnl_Form.Location = new System.Drawing.Point(574, 124);
            this.pnl_Form.Name = "pnl_Form";
            this.pnl_Form.Size = new System.Drawing.Size(302, 450);
            this.pnl_Form.TabIndex = 4;
            // 
            // lbl_FormBaslik
            // 
            this.lbl_FormBaslik.AutoSize = true;
            this.lbl_FormBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_FormBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_FormBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_FormBaslik.Name = "lbl_FormBaslik";
            this.lbl_FormBaslik.Size = new System.Drawing.Size(155, 25);
            this.lbl_FormBaslik.TabIndex = 0;
            this.lbl_FormBaslik.Text = "Kullanıcı Bilgileri";
            // 
            // lbl_AdSoyad
            // 
            this.lbl_AdSoyad.AutoSize = true;
            this.lbl_AdSoyad.Location = new System.Drawing.Point(20, 54);
            this.lbl_AdSoyad.Name = "lbl_AdSoyad";
            this.lbl_AdSoyad.Size = new System.Drawing.Size(57, 15);
            this.lbl_AdSoyad.TabIndex = 1;
            this.lbl_AdSoyad.Text = "Ad Soyad";
            // 
            // txtb_AdSoyad
            // 
            this.txtb_AdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_AdSoyad.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_AdSoyad.Location = new System.Drawing.Point(20, 74);
            this.txtb_AdSoyad.Name = "txtb_AdSoyad";
            this.txtb_AdSoyad.Size = new System.Drawing.Size(262, 26);
            this.txtb_AdSoyad.TabIndex = 2;
            // 
            // lbl_Eposta
            // 
            this.lbl_Eposta.AutoSize = true;
            this.lbl_Eposta.Location = new System.Drawing.Point(20, 112);
            this.lbl_Eposta.Name = "lbl_Eposta";
            this.lbl_Eposta.Size = new System.Drawing.Size(47, 15);
            this.lbl_Eposta.TabIndex = 3;
            this.lbl_Eposta.Text = "E-posta";
            // 
            // txtb_Eposta
            // 
            this.txtb_Eposta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Eposta.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_Eposta.Location = new System.Drawing.Point(20, 132);
            this.txtb_Eposta.Name = "txtb_Eposta";
            this.txtb_Eposta.Size = new System.Drawing.Size(262, 26);
            this.txtb_Eposta.TabIndex = 4;
            // 
            // lbl_Sifre
            // 
            this.lbl_Sifre.AutoSize = true;
            this.lbl_Sifre.Location = new System.Drawing.Point(20, 170);
            this.lbl_Sifre.Name = "lbl_Sifre";
            this.lbl_Sifre.Size = new System.Drawing.Size(30, 15);
            this.lbl_Sifre.TabIndex = 5;
            this.lbl_Sifre.Text = "Şifre";
            // 
            // txtb_Sifre
            // 
            this.txtb_Sifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Sifre.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_Sifre.Location = new System.Drawing.Point(20, 190);
            this.txtb_Sifre.Name = "txtb_Sifre";
            this.txtb_Sifre.Size = new System.Drawing.Size(262, 26);
            this.txtb_Sifre.TabIndex = 6;
            // 
            // lbl_Rol
            // 
            this.lbl_Rol.AutoSize = true;
            this.lbl_Rol.Location = new System.Drawing.Point(20, 228);
            this.lbl_Rol.Name = "lbl_Rol";
            this.lbl_Rol.Size = new System.Drawing.Size(24, 15);
            this.lbl_Rol.TabIndex = 7;
            this.lbl_Rol.Text = "Rol";
            // 
            // cmb_Rol
            // 
            this.cmb_Rol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Rol.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmb_Rol.FormattingEnabled = true;
            this.cmb_Rol.Location = new System.Drawing.Point(20, 248);
            this.cmb_Rol.Name = "cmb_Rol";
            this.cmb_Rol.Size = new System.Drawing.Size(262, 27);
            this.cmb_Rol.TabIndex = 8;
            // 
            // btn_KullaniciEkle
            // 
            this.btn_KullaniciEkle.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_KullaniciEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_KullaniciEkle.FlatAppearance.BorderSize = 0;
            this.btn_KullaniciEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_KullaniciEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_KullaniciEkle.ForeColor = System.Drawing.Color.White;
            this.btn_KullaniciEkle.Location = new System.Drawing.Point(20, 300);
            this.btn_KullaniciEkle.Name = "btn_KullaniciEkle";
            this.btn_KullaniciEkle.Size = new System.Drawing.Size(126, 38);
            this.btn_KullaniciEkle.TabIndex = 9;
            this.btn_KullaniciEkle.Text = "Ekle";
            this.btn_KullaniciEkle.UseVisualStyleBackColor = false;
            this.btn_KullaniciEkle.Click += new System.EventHandler(this.btn_KullaniciEkle_Click);
            // 
            // btn_Guncelle
            // 
            this.btn_Guncelle.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Guncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Guncelle.Enabled = false;
            this.btn_Guncelle.FlatAppearance.BorderSize = 0;
            this.btn_Guncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Guncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Guncelle.ForeColor = System.Drawing.Color.White;
            this.btn_Guncelle.Location = new System.Drawing.Point(156, 300);
            this.btn_Guncelle.Name = "btn_Guncelle";
            this.btn_Guncelle.Size = new System.Drawing.Size(126, 38);
            this.btn_Guncelle.TabIndex = 10;
            this.btn_Guncelle.Text = "Güncelle";
            this.btn_Guncelle.UseVisualStyleBackColor = false;
            this.btn_Guncelle.Click += new System.EventHandler(this.btn_Guncelle_Click);
            // 
            // btn_KullaniciSil
            // 
            this.btn_KullaniciSil.BackColor = System.Drawing.Color.Firebrick;
            this.btn_KullaniciSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_KullaniciSil.Enabled = false;
            this.btn_KullaniciSil.FlatAppearance.BorderSize = 0;
            this.btn_KullaniciSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_KullaniciSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_KullaniciSil.ForeColor = System.Drawing.Color.White;
            this.btn_KullaniciSil.Location = new System.Drawing.Point(20, 348);
            this.btn_KullaniciSil.Name = "btn_KullaniciSil";
            this.btn_KullaniciSil.Size = new System.Drawing.Size(126, 38);
            this.btn_KullaniciSil.TabIndex = 11;
            this.btn_KullaniciSil.Text = "Sil";
            this.btn_KullaniciSil.UseVisualStyleBackColor = false;
            this.btn_KullaniciSil.Click += new System.EventHandler(this.btn_KullaniciSil_Click);
            // 
            // btn_Temizle
            // 
            this.btn_Temizle.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Temizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Temizle.FlatAppearance.BorderSize = 0;
            this.btn_Temizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Temizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Temizle.ForeColor = System.Drawing.Color.White;
            this.btn_Temizle.Location = new System.Drawing.Point(156, 348);
            this.btn_Temizle.Name = "btn_Temizle";
            this.btn_Temizle.Size = new System.Drawing.Size(126, 38);
            this.btn_Temizle.TabIndex = 12;
            this.btn_Temizle.Text = "Temizle";
            this.btn_Temizle.UseVisualStyleBackColor = false;
            this.btn_Temizle.Click += new System.EventHandler(this.btn_Temizle_Click);
            // 
            // lbl_YonetimDurum
            // 
            this.lbl_YonetimDurum.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_YonetimDurum.Location = new System.Drawing.Point(20, 400);
            this.lbl_YonetimDurum.Name = "lbl_YonetimDurum";
            this.lbl_YonetimDurum.Size = new System.Drawing.Size(262, 36);
            this.lbl_YonetimDurum.TabIndex = 13;
            this.lbl_YonetimDurum.Text = "Listeden bir kullanıcı seçerek düzenleyebilirsiniz.";
            // 
            // pnl_BildirimListe
            // 
            this.pnl_BildirimListe.BackColor = System.Drawing.Color.White;
            this.pnl_BildirimListe.Controls.Add(this.lbl_BildirimListeBaslik);
            this.pnl_BildirimListe.Controls.Add(this.lbl_Filtre);
            this.pnl_BildirimListe.Controls.Add(this.cmb_DurumFiltre);
            this.pnl_BildirimListe.Controls.Add(this.dgv_Bildirimler);
            this.pnl_BildirimListe.Controls.Add(this.lbl_BildirimSayisi);
            this.pnl_BildirimListe.Controls.Add(this.btn_Rapor);
            this.pnl_BildirimListe.Location = new System.Drawing.Point(24, 124);
            this.pnl_BildirimListe.Name = "pnl_BildirimListe";
            this.pnl_BildirimListe.Size = new System.Drawing.Size(530, 450);
            this.pnl_BildirimListe.TabIndex = 5;
            this.pnl_BildirimListe.Visible = false;
            // 
            // lbl_BildirimListeBaslik
            // 
            this.lbl_BildirimListeBaslik.AutoSize = true;
            this.lbl_BildirimListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_BildirimListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_BildirimListeBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_BildirimListeBaslik.Name = "lbl_BildirimListeBaslik";
            this.lbl_BildirimListeBaslik.Size = new System.Drawing.Size(154, 25);
            this.lbl_BildirimListeBaslik.TabIndex = 0;
            this.lbl_BildirimListeBaslik.Text = "Gelen Bildirimler";
            // 
            // lbl_Filtre
            // 
            this.lbl_Filtre.AutoSize = true;
            this.lbl_Filtre.Location = new System.Drawing.Point(300, 22);
            this.lbl_Filtre.Name = "lbl_Filtre";
            this.lbl_Filtre.Size = new System.Drawing.Size(47, 15);
            this.lbl_Filtre.TabIndex = 1;
            this.lbl_Filtre.Text = "Durum:";
            // 
            // cmb_DurumFiltre
            // 
            this.cmb_DurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_DurumFiltre.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmb_DurumFiltre.FormattingEnabled = true;
            this.cmb_DurumFiltre.Items.AddRange(new object[] {
            "Tümü",
            "Açık",
            "Çözüldü"});
            this.cmb_DurumFiltre.Location = new System.Drawing.Point(350, 17);
            this.cmb_DurumFiltre.Name = "cmb_DurumFiltre";
            this.cmb_DurumFiltre.Size = new System.Drawing.Size(160, 27);
            this.cmb_DurumFiltre.TabIndex = 2;
            this.cmb_DurumFiltre.SelectedIndexChanged += new System.EventHandler(this.cmb_DurumFiltre_SelectedIndexChanged);
            // 
            // dgv_Bildirimler
            // 
            this.dgv_Bildirimler.AllowUserToAddRows = false;
            this.dgv_Bildirimler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Bildirimler.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Bildirimler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Bildirimler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Bildirimler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Bildirimler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgv_Bildirimler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.Tarih,
            this.Gonderen,
            this.Konum,
            this.Tur,
            this.Oncelik,
            this.Aciklama,
            this.Durum});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Bildirimler.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgv_Bildirimler.EnableHeadersVisualStyles = false;
            this.dgv_Bildirimler.GridColor = System.Drawing.Color.Gainsboro;
            this.dgv_Bildirimler.Location = new System.Drawing.Point(20, 52);
            this.dgv_Bildirimler.MultiSelect = false;
            this.dgv_Bildirimler.Name = "dgv_Bildirimler";
            this.dgv_Bildirimler.ReadOnly = true;
            this.dgv_Bildirimler.RowHeadersVisible = false;
            this.dgv_Bildirimler.RowTemplate.Height = 30;
            this.dgv_Bildirimler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Bildirimler.Size = new System.Drawing.Size(490, 330);
            this.dgv_Bildirimler.TabIndex = 3;
            this.dgv_Bildirimler.SelectionChanged += new System.EventHandler(this.dgv_Bildirimler_SelectionChanged);
            // 
            // No
            // 
            this.No.DataPropertyName = "No";
            this.No.HeaderText = "No";
            this.No.Name = "No";
            this.No.ReadOnly = true;
            // 
            // Tarih
            // 
            this.Tarih.DataPropertyName = "Tarih";
            this.Tarih.HeaderText = "Tarih";
            this.Tarih.Name = "Tarih";
            this.Tarih.ReadOnly = true;
            this.Tarih.Visible = false;
            // 
            // Gonderen
            // 
            this.Gonderen.DataPropertyName = "Gonderen";
            this.Gonderen.HeaderText = "Gönderen";
            this.Gonderen.Name = "Gonderen";
            this.Gonderen.ReadOnly = true;
            this.Gonderen.Visible = false;
            // 
            // Konum
            // 
            this.Konum.DataPropertyName = "Konum";
            this.Konum.HeaderText = "Konum";
            this.Konum.Name = "Konum";
            this.Konum.ReadOnly = true;
            // 
            // Tur
            // 
            this.Tur.DataPropertyName = "Tur";
            this.Tur.HeaderText = "Tür";
            this.Tur.Name = "Tur";
            this.Tur.ReadOnly = true;
            // 
            // Oncelik
            // 
            this.Oncelik.DataPropertyName = "Oncelik";
            this.Oncelik.HeaderText = "Öncelik";
            this.Oncelik.Name = "Oncelik";
            this.Oncelik.ReadOnly = true;
            // 
            // Aciklama
            // 
            this.Aciklama.DataPropertyName = "Aciklama";
            this.Aciklama.HeaderText = "Açıklama";
            this.Aciklama.Name = "Aciklama";
            this.Aciklama.ReadOnly = true;
            this.Aciklama.Visible = false;
            // 
            // Durum
            // 
            this.Durum.DataPropertyName = "Durum";
            this.Durum.HeaderText = "Durum";
            this.Durum.Name = "Durum";
            this.Durum.ReadOnly = true;
            // 
            // lbl_BildirimSayisi
            // 
            this.lbl_BildirimSayisi.AutoSize = true;
            this.lbl_BildirimSayisi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_BildirimSayisi.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_BildirimSayisi.Location = new System.Drawing.Point(20, 401);
            this.lbl_BildirimSayisi.Name = "lbl_BildirimSayisi";
            this.lbl_BildirimSayisi.Size = new System.Drawing.Size(102, 17);
            this.lbl_BildirimSayisi.TabIndex = 4;
            this.lbl_BildirimSayisi.Text = "Açık bildirim: 0";
            // 
            // btn_Rapor
            // 
            this.btn_Rapor.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Rapor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Rapor.FlatAppearance.BorderSize = 0;
            this.btn_Rapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Rapor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_Rapor.ForeColor = System.Drawing.Color.White;
            this.btn_Rapor.Location = new System.Drawing.Point(359, 392);
            this.btn_Rapor.Name = "btn_Rapor";
            this.btn_Rapor.Size = new System.Drawing.Size(140, 34);
            this.btn_Rapor.TabIndex = 5;
            this.btn_Rapor.Text = "CSV Rapor Al";
            this.btn_Rapor.UseVisualStyleBackColor = false;
            this.btn_Rapor.Click += new System.EventHandler(this.btn_Rapor_Click);
            // 
            // pnl_BildirimDetay
            // 
            this.pnl_BildirimDetay.BackColor = System.Drawing.Color.White;
            this.pnl_BildirimDetay.Controls.Add(this.lbl_DetayBaslik);
            this.pnl_BildirimDetay.Controls.Add(this.txtb_BildirimDetay);
            this.pnl_BildirimDetay.Controls.Add(this.btn_Cozuldu);
            this.pnl_BildirimDetay.Location = new System.Drawing.Point(574, 124);
            this.pnl_BildirimDetay.Name = "pnl_BildirimDetay";
            this.pnl_BildirimDetay.Size = new System.Drawing.Size(302, 450);
            this.pnl_BildirimDetay.TabIndex = 6;
            this.pnl_BildirimDetay.Visible = false;
            // 
            // lbl_DetayBaslik
            // 
            this.lbl_DetayBaslik.AutoSize = true;
            this.lbl_DetayBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_DetayBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_DetayBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_DetayBaslik.Name = "lbl_DetayBaslik";
            this.lbl_DetayBaslik.Size = new System.Drawing.Size(138, 25);
            this.lbl_DetayBaslik.TabIndex = 0;
            this.lbl_DetayBaslik.Text = "Bildirim Detayı";
            // 
            // txtb_BildirimDetay
            // 
            this.txtb_BildirimDetay.BackColor = System.Drawing.Color.White;
            this.txtb_BildirimDetay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_BildirimDetay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtb_BildirimDetay.Location = new System.Drawing.Point(20, 54);
            this.txtb_BildirimDetay.Multiline = true;
            this.txtb_BildirimDetay.Name = "txtb_BildirimDetay";
            this.txtb_BildirimDetay.ReadOnly = true;
            this.txtb_BildirimDetay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtb_BildirimDetay.Size = new System.Drawing.Size(262, 300);
            this.txtb_BildirimDetay.TabIndex = 1;
            this.txtb_BildirimDetay.Text = "Listeden bir bildirim seçiniz.";
            // 
            // btn_Cozuldu
            // 
            this.btn_Cozuldu.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Cozuldu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cozuldu.Enabled = false;
            this.btn_Cozuldu.FlatAppearance.BorderSize = 0;
            this.btn_Cozuldu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cozuldu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Cozuldu.ForeColor = System.Drawing.Color.White;
            this.btn_Cozuldu.Location = new System.Drawing.Point(20, 370);
            this.btn_Cozuldu.Name = "btn_Cozuldu";
            this.btn_Cozuldu.Size = new System.Drawing.Size(262, 40);
            this.btn_Cozuldu.TabIndex = 2;
            this.btn_Cozuldu.Text = "Çözüldü Olarak İşaretle";
            this.btn_Cozuldu.UseVisualStyleBackColor = false;
            this.btn_Cozuldu.Click += new System.EventHandler(this.btn_Cozuldu_Click);
            // 
            // frmYonetim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(900, 596);
            this.Controls.Add(this.pnl_BildirimDetay);
            this.Controls.Add(this.pnl_BildirimListe);
            this.Controls.Add(this.pnl_Form);
            this.Controls.Add(this.pnl_Liste);
            this.Controls.Add(this.btn_SekmeBildirimler);
            this.Controls.Add(this.btn_SekmeKullanicilar);
            this.Controls.Add(this.pnl_UstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmYonetim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Yönetim Paneli";
            this.Load += new System.EventHandler(this.frmYonetim_Load);
            this.pnl_UstBar.ResumeLayout(false);
            this.pnl_UstBar.PerformLayout();
            this.pnl_Liste.ResumeLayout(false);
            this.pnl_Liste.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Kullanicilar)).EndInit();
            this.pnl_Form.ResumeLayout(false);
            this.pnl_Form.PerformLayout();
            this.pnl_BildirimListe.ResumeLayout(false);
            this.pnl_BildirimListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Bildirimler)).EndInit();
            this.pnl_BildirimDetay.ResumeLayout(false);
            this.pnl_BildirimDetay.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_UstBar;
        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Button btn_AnaMenu;
        private System.Windows.Forms.Button btn_SekmeKullanicilar;
        private System.Windows.Forms.Button btn_SekmeBildirimler;
        private System.Windows.Forms.Panel pnl_Liste;
        private System.Windows.Forms.Label lbl_ListeBaslik;
        private System.Windows.Forms.DataGridView dgv_Kullanicilar;
        private System.Windows.Forms.DataGridViewTextBoxColumn AdSoyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Eposta;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sifre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rol;
        private System.Windows.Forms.CheckBox chk_SifreleriGoster;
        private System.Windows.Forms.Label lbl_Toplam;
        private System.Windows.Forms.Label lbl_Arama;
        private System.Windows.Forms.TextBox txtb_Arama;
        private System.Windows.Forms.Panel pnl_Form;
        private System.Windows.Forms.Label lbl_FormBaslik;
        private System.Windows.Forms.Label lbl_AdSoyad;
        private System.Windows.Forms.TextBox txtb_AdSoyad;
        private System.Windows.Forms.Label lbl_Eposta;
        private System.Windows.Forms.TextBox txtb_Eposta;
        private System.Windows.Forms.Label lbl_Sifre;
        private System.Windows.Forms.TextBox txtb_Sifre;
        private System.Windows.Forms.Label lbl_Rol;
        private System.Windows.Forms.ComboBox cmb_Rol;
        private System.Windows.Forms.Button btn_KullaniciEkle;
        private System.Windows.Forms.Button btn_Guncelle;
        private System.Windows.Forms.Button btn_KullaniciSil;
        private System.Windows.Forms.Button btn_Temizle;
        private System.Windows.Forms.Label lbl_YonetimDurum;
        private System.Windows.Forms.Panel pnl_BildirimListe;
        private System.Windows.Forms.Label lbl_BildirimListeBaslik;
        private System.Windows.Forms.Label lbl_Filtre;
        private System.Windows.Forms.ComboBox cmb_DurumFiltre;
        private System.Windows.Forms.DataGridView dgv_Bildirimler;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tarih;
        private System.Windows.Forms.DataGridViewTextBoxColumn Gonderen;
        private System.Windows.Forms.DataGridViewTextBoxColumn Konum;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tur;
        private System.Windows.Forms.DataGridViewTextBoxColumn Oncelik;
        private System.Windows.Forms.DataGridViewTextBoxColumn Aciklama;
        private System.Windows.Forms.DataGridViewTextBoxColumn Durum;
        private System.Windows.Forms.Label lbl_BildirimSayisi;
        private System.Windows.Forms.Button btn_Rapor;
        private System.Windows.Forms.Panel pnl_BildirimDetay;
        private System.Windows.Forms.Label lbl_DetayBaslik;
        private System.Windows.Forms.TextBox txtb_BildirimDetay;
        private System.Windows.Forms.Button btn_Cozuldu;
    }
}
