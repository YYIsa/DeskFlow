namespace DeskFlow
{
    partial class frmGiris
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
            this.pnl_Marka = new System.Windows.Forms.Panel();
            this.lbl_Ozellik3 = new System.Windows.Forms.Label();
            this.lbl_Ozellik2 = new System.Windows.Forms.Label();
            this.lbl_Ozellik1 = new System.Windows.Forms.Label();
            this.lbl_Slogan = new System.Windows.Forms.Label();
            this.lbl_Logo = new System.Windows.Forms.Label();
            this.pic_Logo = new System.Windows.Forms.PictureBox();
            this.lbl_Hosgeldin = new System.Windows.Forms.Label();
            this.lbl_AltBaslik = new System.Windows.Forms.Label();
            this.lbl_Eposta = new System.Windows.Forms.Label();
            this.txtb_Eposta = new System.Windows.Forms.TextBox();
            this.lbl_Sifre = new System.Windows.Forms.Label();
            this.txtb_Sifre = new System.Windows.Forms.TextBox();
            this.chk_SifreGoster = new System.Windows.Forms.CheckBox();
            this.btn_Giris = new System.Windows.Forms.Button();
            this.lbl_Hata = new System.Windows.Forms.Label();
            this.lbl_Dogrulama = new System.Windows.Forms.Label();
            this.lbl_Kod = new System.Windows.Forms.Label();
            this.txtb_Kod = new System.Windows.Forms.TextBox();
            this.btn_Yenile = new System.Windows.Forms.Button();
            this.pnl_Marka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_Marka
            // 
            this.pnl_Marka.BackColor = System.Drawing.Color.SteelBlue;
            this.pnl_Marka.Controls.Add(this.lbl_Ozellik3);
            this.pnl_Marka.Controls.Add(this.lbl_Ozellik2);
            this.pnl_Marka.Controls.Add(this.lbl_Ozellik1);
            this.pnl_Marka.Controls.Add(this.lbl_Slogan);
            this.pnl_Marka.Controls.Add(this.lbl_Logo);
            this.pnl_Marka.Controls.Add(this.pic_Logo);
            this.pnl_Marka.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_Marka.Location = new System.Drawing.Point(0, 0);
            this.pnl_Marka.Name = "pnl_Marka";
            this.pnl_Marka.Size = new System.Drawing.Size(320, 432);
            this.pnl_Marka.TabIndex = 0;
            // 
            // lbl_Ozellik3
            // 
            this.lbl_Ozellik3.AutoSize = true;
            this.lbl_Ozellik3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbl_Ozellik3.ForeColor = System.Drawing.Color.White;
            this.lbl_Ozellik3.Location = new System.Drawing.Point(40, 310);
            this.lbl_Ozellik3.Name = "lbl_Ozellik3";
            this.lbl_Ozellik3.Size = new System.Drawing.Size(149, 19);
            this.lbl_Ozellik3.TabIndex = 4;
            this.lbl_Ozellik3.Text = "Bilgisayar Programcılığı";
            // 
            // lbl_Ozellik2
            // 
            this.lbl_Ozellik2.AutoSize = true;
            this.lbl_Ozellik2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbl_Ozellik2.ForeColor = System.Drawing.Color.White;
            this.lbl_Ozellik2.Location = new System.Drawing.Point(40, 280);
            this.lbl_Ozellik2.Name = "lbl_Ozellik2";
            this.lbl_Ozellik2.Size = new System.Drawing.Size(123, 19);
            this.lbl_Ozellik2.TabIndex = 3;
            this.lbl_Ozellik2.Text = "Doğuş Üniversitesi";
            // 
            // lbl_Ozellik1
            // 
            this.lbl_Ozellik1.AutoSize = true;
            this.lbl_Ozellik1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbl_Ozellik1.ForeColor = System.Drawing.Color.White;
            this.lbl_Ozellik1.Location = new System.Drawing.Point(40, 250);
            this.lbl_Ozellik1.Name = "lbl_Ozellik1";
            this.lbl_Ozellik1.Size = new System.Drawing.Size(213, 19);
            this.lbl_Ozellik1.TabIndex = 2;
            this.lbl_Ozellik1.Text = "Görsel Programlama Dersi Projesi";
            // 
            // lbl_Slogan
            // 
            this.lbl_Slogan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lbl_Slogan.ForeColor = System.Drawing.Color.White;
            this.lbl_Slogan.Location = new System.Drawing.Point(40, 168);
            this.lbl_Slogan.Name = "lbl_Slogan";
            this.lbl_Slogan.Size = new System.Drawing.Size(250, 45);
            this.lbl_Slogan.TabIndex = 1;
            this.lbl_Slogan.Text = "Ofis ve Masa Rezervasyon Sistemi";
            // 
            // lbl_Logo
            // 
            this.lbl_Logo.AutoSize = true;
            this.lbl_Logo.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lbl_Logo.ForeColor = System.Drawing.Color.White;
            this.lbl_Logo.Location = new System.Drawing.Point(36, 110);
            this.lbl_Logo.Name = "lbl_Logo";
            this.lbl_Logo.Size = new System.Drawing.Size(193, 51);
            this.lbl_Logo.TabIndex = 0;
            this.lbl_Logo.Text = "DeskFlow";
            // 
            // pic_Logo
            // 
            this.pic_Logo.BackColor = System.Drawing.Color.Transparent;
            this.pic_Logo.Image = global::DeskFlow.Properties.Resources.logo;
            this.pic_Logo.Location = new System.Drawing.Point(55, 27);
            this.pic_Logo.Name = "pic_Logo";
            this.pic_Logo.Size = new System.Drawing.Size(72, 80);
            this.pic_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_Logo.TabIndex = 5;
            this.pic_Logo.TabStop = false;
            this.pic_Logo.Click += new System.EventHandler(this.pic_Logo_Click);
            // 
            // lbl_Hosgeldin
            // 
            this.lbl_Hosgeldin.AutoSize = true;
            this.lbl_Hosgeldin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_Hosgeldin.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_Hosgeldin.Location = new System.Drawing.Point(370, 40);
            this.lbl_Hosgeldin.Name = "lbl_Hosgeldin";
            this.lbl_Hosgeldin.Size = new System.Drawing.Size(179, 32);
            this.lbl_Hosgeldin.TabIndex = 1;
            this.lbl_Hosgeldin.Text = "Kullanıcı Girişi";
            // 
            // lbl_AltBaslik
            // 
            this.lbl_AltBaslik.AutoSize = true;
            this.lbl_AltBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_AltBaslik.Location = new System.Drawing.Point(372, 76);
            this.lbl_AltBaslik.Name = "lbl_AltBaslik";
            this.lbl_AltBaslik.Size = new System.Drawing.Size(139, 15);
            this.lbl_AltBaslik.TabIndex = 2;
            this.lbl_AltBaslik.Text = "Lütfen bilgilerinizi giriniz.";
            // 
            // lbl_Eposta
            // 
            this.lbl_Eposta.AutoSize = true;
            this.lbl_Eposta.Location = new System.Drawing.Point(372, 118);
            this.lbl_Eposta.Name = "lbl_Eposta";
            this.lbl_Eposta.Size = new System.Drawing.Size(47, 15);
            this.lbl_Eposta.TabIndex = 3;
            this.lbl_Eposta.Text = "E-posta";
            // 
            // txtb_Eposta
            // 
            this.txtb_Eposta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Eposta.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtb_Eposta.Location = new System.Drawing.Point(372, 138);
            this.txtb_Eposta.Name = "txtb_Eposta";
            this.txtb_Eposta.Size = new System.Drawing.Size(340, 27);
            this.txtb_Eposta.TabIndex = 4;
            // 
            // lbl_Sifre
            // 
            this.lbl_Sifre.AutoSize = true;
            this.lbl_Sifre.Location = new System.Drawing.Point(372, 180);
            this.lbl_Sifre.Name = "lbl_Sifre";
            this.lbl_Sifre.Size = new System.Drawing.Size(30, 15);
            this.lbl_Sifre.TabIndex = 5;
            this.lbl_Sifre.Text = "Şifre";
            // 
            // txtb_Sifre
            // 
            this.txtb_Sifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Sifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtb_Sifre.Location = new System.Drawing.Point(372, 200);
            this.txtb_Sifre.Name = "txtb_Sifre";
            this.txtb_Sifre.Size = new System.Drawing.Size(340, 27);
            this.txtb_Sifre.TabIndex = 6;
            this.txtb_Sifre.UseSystemPasswordChar = true;
            // 
            // chk_SifreGoster
            // 
            this.chk_SifreGoster.AutoSize = true;
            this.chk_SifreGoster.ForeColor = System.Drawing.SystemColors.GrayText;
            this.chk_SifreGoster.Location = new System.Drawing.Point(372, 233);
            this.chk_SifreGoster.Name = "chk_SifreGoster";
            this.chk_SifreGoster.Size = new System.Drawing.Size(94, 19);
            this.chk_SifreGoster.TabIndex = 7;
            this.chk_SifreGoster.Text = "Şifreyi göster";
            this.chk_SifreGoster.UseVisualStyleBackColor = true;
            this.chk_SifreGoster.CheckedChanged += new System.EventHandler(this.chk_SifreGoster_CheckedChanged);
            // 
            // btn_Giris
            // 
            this.btn_Giris.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Giris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Giris.FlatAppearance.BorderSize = 0;
            this.btn_Giris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Giris.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Giris.ForeColor = System.Drawing.Color.White;
            this.btn_Giris.Location = new System.Drawing.Point(372, 334);
            this.btn_Giris.Name = "btn_Giris";
            this.btn_Giris.Size = new System.Drawing.Size(340, 42);
            this.btn_Giris.TabIndex = 13;
            this.btn_Giris.Text = "Giriş Yap";
            this.btn_Giris.UseVisualStyleBackColor = false;
            this.btn_Giris.Click += new System.EventHandler(this.btn_Giris_Click);
            // 
            // lbl_Hata
            // 
            this.lbl_Hata.AutoSize = true;
            this.lbl_Hata.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl_Hata.Location = new System.Drawing.Point(372, 386);
            this.lbl_Hata.Name = "lbl_Hata";
            this.lbl_Hata.Size = new System.Drawing.Size(134, 15);
            this.lbl_Hata.TabIndex = 14;
            this.lbl_Hata.Text = "E-posta veya şifre hatalı.";
            this.lbl_Hata.Visible = false;
            // 
            // lbl_Dogrulama
            // 
            this.lbl_Dogrulama.AutoSize = true;
            this.lbl_Dogrulama.Location = new System.Drawing.Point(372, 266);
            this.lbl_Dogrulama.Name = "lbl_Dogrulama";
            this.lbl_Dogrulama.Size = new System.Drawing.Size(143, 15);
            this.lbl_Dogrulama.TabIndex = 10;
            this.lbl_Dogrulama.Text = "Gördüğünüz sayıyı yazınız";
            // 
            // lbl_Kod
            // 
            this.lbl_Kod.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl_Kod.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Kod.ForeColor = System.Drawing.Color.SteelBlue;
            this.lbl_Kod.Location = new System.Drawing.Point(372, 286);
            this.lbl_Kod.Name = "lbl_Kod";
            this.lbl_Kod.Size = new System.Drawing.Size(100, 30);
            this.lbl_Kod.TabIndex = 0;
            this.lbl_Kod.Text = "0000";
            this.lbl_Kod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtb_Kod
            // 
            this.txtb_Kod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtb_Kod.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtb_Kod.Location = new System.Drawing.Point(482, 287);
            this.txtb_Kod.MaxLength = 4;
            this.txtb_Kod.Name = "txtb_Kod";
            this.txtb_Kod.Size = new System.Drawing.Size(120, 27);
            this.txtb_Kod.TabIndex = 11;
            // 
            // btn_Yenile
            // 
            this.btn_Yenile.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Yenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Yenile.FlatAppearance.BorderSize = 0;
            this.btn_Yenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Yenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Yenile.ForeColor = System.Drawing.Color.White;
            this.btn_Yenile.Location = new System.Drawing.Point(612, 286);
            this.btn_Yenile.Name = "btn_Yenile";
            this.btn_Yenile.Size = new System.Drawing.Size(100, 30);
            this.btn_Yenile.TabIndex = 12;
            this.btn_Yenile.Text = "Yenile";
            this.btn_Yenile.UseVisualStyleBackColor = false;
            this.btn_Yenile.Click += new System.EventHandler(this.btn_Yenile_Click);
            // 
            // frmGiris
            // 
            this.AcceptButton = this.btn_Giris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(760, 432);
            this.Controls.Add(this.lbl_Hata);
            this.Controls.Add(this.btn_Yenile);
            this.Controls.Add(this.txtb_Kod);
            this.Controls.Add(this.lbl_Kod);
            this.Controls.Add(this.lbl_Dogrulama);
            this.Controls.Add(this.btn_Giris);
            this.Controls.Add(this.chk_SifreGoster);
            this.Controls.Add(this.txtb_Sifre);
            this.Controls.Add(this.lbl_Sifre);
            this.Controls.Add(this.txtb_Eposta);
            this.Controls.Add(this.lbl_Eposta);
            this.Controls.Add(this.lbl_AltBaslik);
            this.Controls.Add(this.lbl_Hosgeldin);
            this.Controls.Add(this.pnl_Marka);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Giriş";
            this.Load += new System.EventHandler(this.frmGiris_Load);
            this.pnl_Marka.ResumeLayout(false);
            this.pnl_Marka.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Marka;
        private System.Windows.Forms.Label lbl_Logo;
        private System.Windows.Forms.PictureBox pic_Logo;
        private System.Windows.Forms.Label lbl_Slogan;
        private System.Windows.Forms.Label lbl_Ozellik1;
        private System.Windows.Forms.Label lbl_Ozellik2;
        private System.Windows.Forms.Label lbl_Ozellik3;
        private System.Windows.Forms.Label lbl_Hosgeldin;
        private System.Windows.Forms.Label lbl_AltBaslik;
        private System.Windows.Forms.Label lbl_Eposta;
        private System.Windows.Forms.TextBox txtb_Eposta;
        private System.Windows.Forms.Label lbl_Sifre;
        private System.Windows.Forms.TextBox txtb_Sifre;
        private System.Windows.Forms.CheckBox chk_SifreGoster;
        private System.Windows.Forms.Button btn_Giris;
        private System.Windows.Forms.Label lbl_Hata;
        private System.Windows.Forms.Label lbl_Dogrulama;
        private System.Windows.Forms.Label lbl_Kod;
        private System.Windows.Forms.TextBox txtb_Kod;
        private System.Windows.Forms.Button btn_Yenile;
    }
}
