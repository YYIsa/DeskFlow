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
            this.pnlUstBar = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.pnlBildirim = new System.Windows.Forms.Panel();
            this.lblBildirimBaslik = new System.Windows.Forms.Label();
            this.lblKonum = new System.Windows.Forms.Label();
            this.cboKonum = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cboTur = new System.Windows.Forms.ComboBox();
            this.grpOncelik = new System.Windows.Forms.GroupBox();
            this.rdbDusuk = new System.Windows.Forms.RadioButton();
            this.rdbOrta = new System.Windows.Forms.RadioButton();
            this.rdbAcil = new System.Windows.Forms.RadioButton();
            this.lblUyari = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.chkTekrar = new System.Windows.Forms.CheckBox();
            this.btnGonder = new System.Windows.Forms.Button();
            this.pnlBildirimListe = new System.Windows.Forms.Panel();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.lstBildirimler = new System.Windows.Forms.ListBox();
            this.lblDetay = new System.Windows.Forms.Label();
            this.txtDetay = new System.Windows.Forms.TextBox();
            this.lblAcikSayisi = new System.Windows.Forms.Label();
            this.pnlUstBar.SuspendLayout();
            this.pnlBildirim.SuspendLayout();
            this.grpOncelik.SuspendLayout();
            this.pnlBildirimListe.SuspendLayout();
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
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(159, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Arıza Bildirimi";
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
            // pnlBildirim
            // 
            this.pnlBildirim.BackColor = System.Drawing.Color.White;
            this.pnlBildirim.Controls.Add(this.lblBildirimBaslik);
            this.pnlBildirim.Controls.Add(this.lblKonum);
            this.pnlBildirim.Controls.Add(this.cboKonum);
            this.pnlBildirim.Controls.Add(this.lblTur);
            this.pnlBildirim.Controls.Add(this.cboTur);
            this.pnlBildirim.Controls.Add(this.grpOncelik);
            this.pnlBildirim.Controls.Add(this.lblUyari);
            this.pnlBildirim.Controls.Add(this.lblAciklama);
            this.pnlBildirim.Controls.Add(this.txtAciklama);
            this.pnlBildirim.Controls.Add(this.chkTekrar);
            this.pnlBildirim.Controls.Add(this.btnGonder);
            this.pnlBildirim.Location = new System.Drawing.Point(24, 84);
            this.pnlBildirim.Name = "pnlBildirim";
            this.pnlBildirim.Size = new System.Drawing.Size(390, 440);
            this.pnlBildirim.TabIndex = 1;
            // 
            // lblBildirimBaslik
            // 
            this.lblBildirimBaslik.AutoSize = true;
            this.lblBildirimBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBildirimBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBildirimBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblBildirimBaslik.Name = "lblBildirimBaslik";
            this.lblBildirimBaslik.Size = new System.Drawing.Size(118, 25);
            this.lblBildirimBaslik.TabIndex = 0;
            this.lblBildirimBaslik.Text = "Yeni Bildirim";
            // 
            // lblKonum
            // 
            this.lblKonum.AutoSize = true;
            this.lblKonum.Location = new System.Drawing.Point(20, 52);
            this.lblKonum.Name = "lblKonum";
            this.lblKonum.Size = new System.Drawing.Size(46, 15);
            this.lblKonum.TabIndex = 1;
            this.lblKonum.Text = "Konum";
            // 
            // cboKonum
            // 
            this.cboKonum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKonum.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboKonum.FormattingEnabled = true;
            this.cboKonum.Location = new System.Drawing.Point(20, 72);
            this.cboKonum.Name = "cboKonum";
            this.cboKonum.Size = new System.Drawing.Size(350, 27);
            this.cboKonum.TabIndex = 2;
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(20, 108);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(58, 15);
            this.lblTur.TabIndex = 3;
            this.lblTur.Text = "Arıza türü";
            // 
            // cboTur
            // 
            this.cboTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTur.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboTur.FormattingEnabled = true;
            this.cboTur.Location = new System.Drawing.Point(20, 128);
            this.cboTur.Name = "cboTur";
            this.cboTur.Size = new System.Drawing.Size(350, 27);
            this.cboTur.TabIndex = 4;
            this.cboTur.SelectedIndexChanged += new System.EventHandler(this.cboTur_SelectedIndexChanged);
            // 
            // grpOncelik
            // 
            this.grpOncelik.Controls.Add(this.rdbDusuk);
            this.grpOncelik.Controls.Add(this.rdbOrta);
            this.grpOncelik.Controls.Add(this.rdbAcil);
            this.grpOncelik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.grpOncelik.Location = new System.Drawing.Point(20, 166);
            this.grpOncelik.Name = "grpOncelik";
            this.grpOncelik.Size = new System.Drawing.Size(350, 56);
            this.grpOncelik.TabIndex = 5;
            this.grpOncelik.TabStop = false;
            this.grpOncelik.Text = "Öncelik";
            // 
            // rdbDusuk
            // 
            this.rdbDusuk.AutoSize = true;
            this.rdbDusuk.Checked = true;
            this.rdbDusuk.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbDusuk.Location = new System.Drawing.Point(16, 24);
            this.rdbDusuk.Name = "rdbDusuk";
            this.rdbDusuk.Size = new System.Drawing.Size(58, 19);
            this.rdbDusuk.TabIndex = 0;
            this.rdbDusuk.TabStop = true;
            this.rdbDusuk.Text = "Düşük";
            this.rdbDusuk.UseVisualStyleBackColor = true;
            this.rdbDusuk.CheckedChanged += new System.EventHandler(this.Oncelik_CheckedChanged);
            // 
            // rdbOrta
            // 
            this.rdbOrta.AutoSize = true;
            this.rdbOrta.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbOrta.Location = new System.Drawing.Point(130, 24);
            this.rdbOrta.Name = "rdbOrta";
            this.rdbOrta.Size = new System.Drawing.Size(48, 19);
            this.rdbOrta.TabIndex = 1;
            this.rdbOrta.Text = "Orta";
            this.rdbOrta.UseVisualStyleBackColor = true;
            this.rdbOrta.CheckedChanged += new System.EventHandler(this.Oncelik_CheckedChanged);
            // 
            // rdbAcil
            // 
            this.rdbAcil.AutoSize = true;
            this.rdbAcil.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdbAcil.Location = new System.Drawing.Point(240, 24);
            this.rdbAcil.Name = "rdbAcil";
            this.rdbAcil.Size = new System.Drawing.Size(45, 19);
            this.rdbAcil.TabIndex = 2;
            this.rdbAcil.Text = "Acil";
            this.rdbAcil.UseVisualStyleBackColor = true;
            this.rdbAcil.CheckedChanged += new System.EventHandler(this.Oncelik_CheckedChanged);
            // 
            // lblUyari
            // 
            this.lblUyari.AutoSize = true;
            this.lblUyari.ForeColor = System.Drawing.Color.Crimson;
            this.lblUyari.Location = new System.Drawing.Point(20, 228);
            this.lblUyari.Name = "lblUyari";
            this.lblUyari.Size = new System.Drawing.Size(225, 15);
            this.lblUyari.TabIndex = 6;
            this.lblUyari.Text = "Acil bildirimler teknik ekibe hemen iletilir.";
            this.lblUyari.Visible = false;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(20, 252);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(154, 15);
            this.lblAciklama.TabIndex = 7;
            this.lblAciklama.Text = "Açıklama (en az 10 karakter)";
            // 
            // txtAciklama
            // 
            this.txtAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAciklama.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtAciklama.Location = new System.Drawing.Point(20, 272);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(350, 26);
            this.txtAciklama.TabIndex = 8;
            // 
            // chkTekrar
            // 
            this.chkTekrar.AutoSize = true;
            this.chkTekrar.Location = new System.Drawing.Point(20, 352);
            this.chkTekrar.Name = "chkTekrar";
            this.chkTekrar.Size = new System.Drawing.Size(190, 19);
            this.chkTekrar.TabIndex = 9;
            this.chkTekrar.Text = "Bu sorun daha önce de yaşandı";
            this.chkTekrar.UseVisualStyleBackColor = true;
            // 
            // btnGonder
            // 
            this.btnGonder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Location = new System.Drawing.Point(20, 382);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(350, 40);
            this.btnGonder.TabIndex = 10;
            this.btnGonder.Text = "Bildirimi Gönder";
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // pnlBildirimListe
            // 
            this.pnlBildirimListe.BackColor = System.Drawing.Color.White;
            this.pnlBildirimListe.Controls.Add(this.lblListeBaslik);
            this.pnlBildirimListe.Controls.Add(this.lstBildirimler);
            this.pnlBildirimListe.Controls.Add(this.lblDetay);
            this.pnlBildirimListe.Controls.Add(this.txtDetay);
            this.pnlBildirimListe.Controls.Add(this.lblAcikSayisi);
            this.pnlBildirimListe.Location = new System.Drawing.Point(434, 84);
            this.pnlBildirimListe.Name = "pnlBildirimListe";
            this.pnlBildirimListe.Size = new System.Drawing.Size(402, 440);
            this.pnlBildirimListe.TabIndex = 2;
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblListeBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblListeBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(121, 25);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Bildirimlerim";
            // 
            // lstBildirimler
            // 
            this.lstBildirimler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstBildirimler.FormattingEnabled = true;
            this.lstBildirimler.ItemHeight = 15;
            this.lstBildirimler.Location = new System.Drawing.Point(20, 52);
            this.lstBildirimler.Name = "lstBildirimler";
            this.lstBildirimler.Size = new System.Drawing.Size(362, 152);
            this.lstBildirimler.TabIndex = 1;
            this.lstBildirimler.SelectedIndexChanged += new System.EventHandler(this.lstBildirimler_SelectedIndexChanged);
            // 
            // lblDetay
            // 
            this.lblDetay.AutoSize = true;
            this.lblDetay.Location = new System.Drawing.Point(20, 214);
            this.lblDetay.Name = "lblDetay";
            this.lblDetay.Size = new System.Drawing.Size(133, 15);
            this.lblDetay.TabIndex = 2;
            this.lblDetay.Text = "Seçilen bildirimin detayı";
            // 
            // txtDetay
            // 
            this.txtDetay.BackColor = System.Drawing.Color.White;
            this.txtDetay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDetay.Location = new System.Drawing.Point(20, 234);
            this.txtDetay.Multiline = true;
            this.txtDetay.Name = "txtDetay";
            this.txtDetay.ReadOnly = true;
            this.txtDetay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetay.Size = new System.Drawing.Size(362, 150);
            this.txtDetay.TabIndex = 3;
            this.txtDetay.TextChanged += new System.EventHandler(this.txtDetay_TextChanged);
            // 
            // lblAcikSayisi
            // 
            this.lblAcikSayisi.AutoSize = true;
            this.lblAcikSayisi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAcikSayisi.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblAcikSayisi.Location = new System.Drawing.Point(20, 400);
            this.lblAcikSayisi.Name = "lblAcikSayisi";
            this.lblAcikSayisi.Size = new System.Drawing.Size(102, 17);
            this.lblAcikSayisi.TabIndex = 4;
            this.lblAcikSayisi.Text = "Açık bildirim: 0";
            // 
            // frmAriza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(860, 546);
            this.Controls.Add(this.pnlBildirimListe);
            this.Controls.Add(this.pnlBildirim);
            this.Controls.Add(this.pnlUstBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAriza";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Arıza Bildirimi";
            this.Load += new System.EventHandler(this.frmAriza_Load);
            this.pnlUstBar.ResumeLayout(false);
            this.pnlUstBar.PerformLayout();
            this.pnlBildirim.ResumeLayout(false);
            this.pnlBildirim.PerformLayout();
            this.grpOncelik.ResumeLayout(false);
            this.grpOncelik.PerformLayout();
            this.pnlBildirimListe.ResumeLayout(false);
            this.pnlBildirimListe.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Panel pnlBildirim;
        private System.Windows.Forms.Label lblBildirimBaslik;
        private System.Windows.Forms.Label lblKonum;
        private System.Windows.Forms.ComboBox cboKonum;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cboTur;
        private System.Windows.Forms.GroupBox grpOncelik;
        private System.Windows.Forms.RadioButton rdbDusuk;
        private System.Windows.Forms.RadioButton rdbOrta;
        private System.Windows.Forms.RadioButton rdbAcil;
        private System.Windows.Forms.Label lblUyari;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.CheckBox chkTekrar;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Panel pnlBildirimListe;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.ListBox lstBildirimler;
        private System.Windows.Forms.Label lblDetay;
        private System.Windows.Forms.TextBox txtDetay;
        private System.Windows.Forms.Label lblAcikSayisi;
    }
}
