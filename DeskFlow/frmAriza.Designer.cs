namespace DeskFlow
{
    partial class frmAriza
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
            this.pnl_UstBar = new System.Windows.Forms.Panel();
            this.lbl_Baslik = new System.Windows.Forms.Label();
            this.btn_AnaMenu = new System.Windows.Forms.Button();
            this.pnl_Bildirim = new System.Windows.Forms.Panel();
            this.lbl_BildirimBaslik = new System.Windows.Forms.Label();
            this.lbl_Konum = new System.Windows.Forms.Label();
            this.cmb_Konum = new System.Windows.Forms.ComboBox();
            this.lbl_Tur = new System.Windows.Forms.Label();
            this.cmb_Tur = new System.Windows.Forms.ComboBox();
            this.grp_Oncelik = new System.Windows.Forms.GroupBox();
            this.rdb_Dusuk = new System.Windows.Forms.RadioButton();
            this.rdb_Orta = new System.Windows.Forms.RadioButton();
            this.rdb_Acil = new System.Windows.Forms.RadioButton();
            this.lbl_Uyari = new System.Windows.Forms.Label();
            this.lbl_Aciklama = new System.Windows.Forms.Label();
            this.txtb_Aciklama = new System.Windows.Forms.TextBox();
            this.chk_Tekrar = new System.Windows.Forms.CheckBox();
            this.btn_Gonder = new System.Windows.Forms.Button();
            this.pnl_BildirimListe = new System.Windows.Forms.Panel();
            this.lbl_ListeBaslik = new System.Windows.Forms.Label();
            this.lst_Bildirimler = new System.Windows.Forms.ListBox();
            this.lbl_Detay = new System.Windows.Forms.Label();
            this.txtb_Detay = new System.Windows.Forms.TextBox();
            this.lbl_AcikSayisi = new System.Windows.Forms.Label();
            this.pnl_UstBar.SuspendLayout();
            this.pnl_Bildirim.SuspendLayout();
            this.grp_Oncelik.SuspendLayout();
            this.pnl_BildirimListe.SuspendLayout();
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
            this.lbl_Baslik.Size = new System.Drawing.Size(159, 30);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Arıza Bildirimi";
            // 
            // btn_AnaMenu
            // 
            this.btn_AnaMenu.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_AnaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AnaMenu.FlatAppearance.BorderSize = 0;
            this.btn_AnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AnaMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_AnaMenu.ForeColor = System.Drawing.Color.White;
            this.btn_AnaMenu.Location = new System.Drawing.Point(687, 15);
            this.btn_AnaMenu.Name = "btn_AnaMenu";
            this.btn_AnaMenu.Size = new System.Drawing.Size(140, 36);
            this.btn_AnaMenu.TabIndex = 1;
            this.btn_AnaMenu.Text = "← Ana Menü";
            this.btn_AnaMenu.UseVisualStyleBackColor = false;
            this.btn_AnaMenu.Click += new System.EventHandler(this.btn_AnaMenu_Click);
            // 
            // pnl_Bildirim
            // 
            this.pnl_Bildirim.BackColor = System.Drawing.Color.White;
            this.pnl_Bildirim.Controls.Add(this.lbl_BildirimBaslik);
            this.pnl_Bildirim.Controls.Add(this.lbl_Konum);
            this.pnl_Bildirim.Controls.Add(this.cmb_Konum);
            this.pnl_Bildirim.Controls.Add(this.lbl_Tur);
            this.pnl_Bildirim.Controls.Add(this.cmb_Tur);
            this.pnl_Bildirim.Controls.Add(this.grp_Oncelik);
            this.pnl_Bildirim.Controls.Add(this.lbl_Uyari);
            this.pnl_Bildirim.Controls.Add(this.lbl_Aciklama);
            this.pnl_Bildirim.Controls.Add(this.txtb_Aciklama);
            this.pnl_Bildirim.Controls.Add(this.chk_Tekrar);
            this.pnl_Bildirim.Controls.Add(this.btn_Gonder);
            this.pnl_Bildirim.Location = new System.Drawing.Point(24, 84);
            this.pnl_Bildirim.Name = "pnl_Bildirim";
            this.pnl_Bildirim.Size = new System.Drawing.Size(390, 440);
            this.pnl_Bildirim.TabIndex = 1;
            // 
            // lbl_BildirimBaslik
            // 
            this.lbl_BildirimBaslik.AutoSize = true;
            this.lbl_BildirimBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_BildirimBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_BildirimBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_BildirimBaslik.Name = "lbl_BildirimBaslik";
            this.lbl_BildirimBaslik.Size = new System.Drawing.Size(118, 25);
            this.lbl_BildirimBaslik.TabIndex = 0;
            this.lbl_BildirimBaslik.Text = "Yeni Bildirim";
            // 
            // lbl_Konum
            // 
            this.lbl_Konum.AutoSize = true;
            this.lbl_Konum.Location = new System.Drawing.Point(20, 52);
            this.lbl_Konum.Name = "lbl_Konum";
            this.lbl_Konum.Size = new System.Drawing.Size(46, 15);
            this.lbl_Konum.TabIndex = 1;
            this.lbl_Konum.Text = "Konum";
            // 
            // cmb_Konum
            // 
            this.cmb_Konum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Konum.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmb_Konum.FormattingEnabled = true;
            this.cmb_Konum.Items.AddRange(new object[] {
            "Açık Çalışma Alanı",
            "Mutfak"});
            this.cmb_Konum.Location = new System.Drawing.Point(20, 72);
            this.cmb_Konum.Name = "cmb_Konum";
            this.cmb_Konum.Size = new System.Drawing.Size(350, 27);
            this.cmb_Konum.TabIndex = 2;
            // 
            // lbl_Tur
            // 
            this.lbl_Tur.AutoSize = true;
            this.lbl_Tur.Location = new System.Drawing.Point(20, 108);
            this.lbl_Tur.Name = "lbl_Tur";
            this.lbl_Tur.Size = new System.Drawing.Size(58, 15);
            this.lbl_Tur.TabIndex = 3;
            this.lbl_Tur.Text = "Arıza türü";
            // 
            // cmb_Tur
            // 
            this.cmb_Tur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Tur.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmb_Tur.FormattingEnabled = true;
            this.cmb_Tur.Items.AddRange(new object[] {
            "Elektrik",
            "İnternet / Wi-Fi",
            "Klima / Isıtma",
            "Mobilya",
            "Temizlik",
            "Diğer"});
            this.cmb_Tur.Location = new System.Drawing.Point(20, 128);
            this.cmb_Tur.Name = "cmb_Tur";
            this.cmb_Tur.Size = new System.Drawing.Size(350, 27);
            this.cmb_Tur.TabIndex = 4;
            this.cmb_Tur.SelectedIndexChanged += new System.EventHandler(this.cmb_Tur_SelectedIndexChanged);
            // 
            // grp_Oncelik
            // 
            this.grp_Oncelik.Controls.Add(this.rdb_Dusuk);
            this.grp_Oncelik.Controls.Add(this.rdb_Orta);
            this.grp_Oncelik.Controls.Add(this.rdb_Acil);
            this.grp_Oncelik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.grp_Oncelik.Location = new System.Drawing.Point(20, 166);
            this.grp_Oncelik.Name = "grp_Oncelik";
            this.grp_Oncelik.Size = new System.Drawing.Size(350, 56);
            this.grp_Oncelik.TabIndex = 5;
            this.grp_Oncelik.TabStop = false;
            this.grp_Oncelik.Text = "Öncelik";
            // 
            // rdb_Dusuk
            // 
            this.rdb_Dusuk.AutoSize = true;
            this.rdb_Dusuk.Checked = true;
            this.rdb_Dusuk.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdb_Dusuk.Location = new System.Drawing.Point(16, 24);
            this.rdb_Dusuk.Name = "rdb_Dusuk";
            this.rdb_Dusuk.Size = new System.Drawing.Size(58, 19);
            this.rdb_Dusuk.TabIndex = 0;
            this.rdb_Dusuk.TabStop = true;
            this.rdb_Dusuk.Text = "Düşük";
            this.rdb_Dusuk.UseVisualStyleBackColor = true;
            this.rdb_Dusuk.CheckedChanged += new System.EventHandler(this.Oncelik_CheckedChanged);
            // 
            // rdb_Orta
            // 
            this.rdb_Orta.AutoSize = true;
            this.rdb_Orta.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdb_Orta.Location = new System.Drawing.Point(130, 24);
            this.rdb_Orta.Name = "rdb_Orta";
            this.rdb_Orta.Size = new System.Drawing.Size(48, 19);
            this.rdb_Orta.TabIndex = 1;
            this.rdb_Orta.Text = "Orta";
            this.rdb_Orta.UseVisualStyleBackColor = true;
            this.rdb_Orta.CheckedChanged += new System.EventHandler(this.Oncelik_CheckedChanged);
            // 
            // rdb_Acil
            // 
            this.rdb_Acil.AutoSize = true;
            this.rdb_Acil.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdb_Acil.Location = new System.Drawing.Point(240, 24);
            this.rdb_Acil.Name = "rdb_Acil";
            this.rdb_Acil.Size = new System.Drawing.Size(45, 19);
            this.rdb_Acil.TabIndex = 2;
            this.rdb_Acil.Text = "Acil";
            this.rdb_Acil.UseVisualStyleBackColor = true;
            this.rdb_Acil.CheckedChanged += new System.EventHandler(this.Oncelik_CheckedChanged);
            // 
            // lbl_Uyari
            // 
            this.lbl_Uyari.AutoSize = true;
            this.lbl_Uyari.ForeColor = System.Drawing.Color.Crimson;
            this.lbl_Uyari.Location = new System.Drawing.Point(20, 228);
            this.lbl_Uyari.Name = "lbl_Uyari";
            this.lbl_Uyari.Size = new System.Drawing.Size(225, 15);
            this.lbl_Uyari.TabIndex = 6;
            this.lbl_Uyari.Text = "Acil bildirimler teknik ekibe hemen iletilir.";
            this.lbl_Uyari.Visible = false;
            // 
            // lbl_Aciklama
            // 
            this.lbl_Aciklama.AutoSize = true;
            this.lbl_Aciklama.Location = new System.Drawing.Point(20, 252);
            this.lbl_Aciklama.Name = "lbl_Aciklama";
            this.lbl_Aciklama.Size = new System.Drawing.Size(154, 15);
            this.lbl_Aciklama.TabIndex = 7;
            this.lbl_Aciklama.Text = "Açıklama (en az 10 karakter)";
            // 
            // txtb_Aciklama
            // 
            this.txtb_Aciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Aciklama.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtb_Aciklama.Location = new System.Drawing.Point(20, 272);
            this.txtb_Aciklama.Multiline = true;
            this.txtb_Aciklama.Name = "txtb_Aciklama";
            this.txtb_Aciklama.Size = new System.Drawing.Size(350, 26);
            this.txtb_Aciklama.TabIndex = 8;
            // 
            // chk_Tekrar
            // 
            this.chk_Tekrar.AutoSize = true;
            this.chk_Tekrar.Location = new System.Drawing.Point(20, 352);
            this.chk_Tekrar.Name = "chk_Tekrar";
            this.chk_Tekrar.Size = new System.Drawing.Size(190, 19);
            this.chk_Tekrar.TabIndex = 9;
            this.chk_Tekrar.Text = "Bu sorun daha önce de yaşandı";
            this.chk_Tekrar.UseVisualStyleBackColor = true;
            // 
            // btn_Gonder
            // 
            this.btn_Gonder.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Gonder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Gonder.FlatAppearance.BorderSize = 0;
            this.btn_Gonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Gonder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Gonder.ForeColor = System.Drawing.Color.White;
            this.btn_Gonder.Location = new System.Drawing.Point(20, 382);
            this.btn_Gonder.Name = "btn_Gonder";
            this.btn_Gonder.Size = new System.Drawing.Size(350, 40);
            this.btn_Gonder.TabIndex = 10;
            this.btn_Gonder.Text = "Bildirimi Gönder";
            this.btn_Gonder.UseVisualStyleBackColor = false;
            this.btn_Gonder.Click += new System.EventHandler(this.btn_Gonder_Click);
            // 
            // pnl_BildirimListe
            // 
            this.pnl_BildirimListe.BackColor = System.Drawing.Color.White;
            this.pnl_BildirimListe.Controls.Add(this.lbl_ListeBaslik);
            this.pnl_BildirimListe.Controls.Add(this.lst_Bildirimler);
            this.pnl_BildirimListe.Controls.Add(this.lbl_Detay);
            this.pnl_BildirimListe.Controls.Add(this.txtb_Detay);
            this.pnl_BildirimListe.Controls.Add(this.lbl_AcikSayisi);
            this.pnl_BildirimListe.Location = new System.Drawing.Point(434, 84);
            this.pnl_BildirimListe.Name = "pnl_BildirimListe";
            this.pnl_BildirimListe.Size = new System.Drawing.Size(402, 440);
            this.pnl_BildirimListe.TabIndex = 2;
            // 
            // lbl_ListeBaslik
            // 
            this.lbl_ListeBaslik.AutoSize = true;
            this.lbl_ListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_ListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_ListeBaslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_ListeBaslik.Name = "lbl_ListeBaslik";
            this.lbl_ListeBaslik.Size = new System.Drawing.Size(121, 25);
            this.lbl_ListeBaslik.TabIndex = 0;
            this.lbl_ListeBaslik.Text = "Bildirimlerim";
            // 
            // lst_Bildirimler
            // 
            this.lst_Bildirimler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lst_Bildirimler.FormattingEnabled = true;
            this.lst_Bildirimler.ItemHeight = 15;
            this.lst_Bildirimler.Location = new System.Drawing.Point(20, 52);
            this.lst_Bildirimler.Name = "lst_Bildirimler";
            this.lst_Bildirimler.Size = new System.Drawing.Size(362, 152);
            this.lst_Bildirimler.TabIndex = 1;
            this.lst_Bildirimler.SelectedIndexChanged += new System.EventHandler(this.lst_Bildirimler_SelectedIndexChanged);
            // 
            // lbl_Detay
            // 
            this.lbl_Detay.AutoSize = true;
            this.lbl_Detay.Location = new System.Drawing.Point(20, 214);
            this.lbl_Detay.Name = "lbl_Detay";
            this.lbl_Detay.Size = new System.Drawing.Size(133, 15);
            this.lbl_Detay.TabIndex = 2;
            this.lbl_Detay.Text = "Seçilen bildirimin detayı";
            // 
            // txtb_Detay
            // 
            this.txtb_Detay.BackColor = System.Drawing.Color.White;
            this.txtb_Detay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Detay.Location = new System.Drawing.Point(20, 234);
            this.txtb_Detay.Multiline = true;
            this.txtb_Detay.Name = "txtb_Detay";
            this.txtb_Detay.ReadOnly = true;
            this.txtb_Detay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtb_Detay.Size = new System.Drawing.Size(362, 150);
            this.txtb_Detay.TabIndex = 3;
            // 
            // lbl_AcikSayisi
            // 
            this.lbl_AcikSayisi.AutoSize = true;
            this.lbl_AcikSayisi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_AcikSayisi.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_AcikSayisi.Location = new System.Drawing.Point(20, 400);
            this.lbl_AcikSayisi.Name = "lbl_AcikSayisi";
            this.lbl_AcikSayisi.Size = new System.Drawing.Size(102, 17);
            this.lbl_AcikSayisi.TabIndex = 4;
            this.lbl_AcikSayisi.Text = "Açık bildirim: 0";
            // 
            // frmAriza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(860, 546);
            this.Controls.Add(this.pnl_BildirimListe);
            this.Controls.Add(this.pnl_Bildirim);
            this.Controls.Add(this.pnl_UstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAriza";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Arıza Bildirimi";
            this.Load += new System.EventHandler(this.frmAriza_Load);
            this.pnl_UstBar.ResumeLayout(false);
            this.pnl_UstBar.PerformLayout();
            this.pnl_Bildirim.ResumeLayout(false);
            this.pnl_Bildirim.PerformLayout();
            this.grp_Oncelik.ResumeLayout(false);
            this.grp_Oncelik.PerformLayout();
            this.pnl_BildirimListe.ResumeLayout(false);
            this.pnl_BildirimListe.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_UstBar;
        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Button btn_AnaMenu;
        private System.Windows.Forms.Panel pnl_Bildirim;
        private System.Windows.Forms.Label lbl_BildirimBaslik;
        private System.Windows.Forms.Label lbl_Konum;
        private System.Windows.Forms.ComboBox cmb_Konum;
        private System.Windows.Forms.Label lbl_Tur;
        private System.Windows.Forms.ComboBox cmb_Tur;
        private System.Windows.Forms.GroupBox grp_Oncelik;
        private System.Windows.Forms.RadioButton rdb_Dusuk;
        private System.Windows.Forms.RadioButton rdb_Orta;
        private System.Windows.Forms.RadioButton rdb_Acil;
        private System.Windows.Forms.Label lbl_Uyari;
        private System.Windows.Forms.Label lbl_Aciklama;
        private System.Windows.Forms.TextBox txtb_Aciklama;
        private System.Windows.Forms.CheckBox chk_Tekrar;
        private System.Windows.Forms.Button btn_Gonder;
        private System.Windows.Forms.Panel pnl_BildirimListe;
        private System.Windows.Forms.Label lbl_ListeBaslik;
        private System.Windows.Forms.ListBox lst_Bildirimler;
        private System.Windows.Forms.Label lbl_Detay;
        private System.Windows.Forms.TextBox txtb_Detay;
        private System.Windows.Forms.Label lbl_AcikSayisi;
    }
}
