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
            this.pnlMarka = new System.Windows.Forms.Panel();
            this.lblOzellik3 = new System.Windows.Forms.Label();
            this.lblOzellik2 = new System.Windows.Forms.Label();
            this.lblOzellik1 = new System.Windows.Forms.Label();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblEposta = new System.Windows.Forms.Label();
            this.cboEposta = new System.Windows.Forms.ComboBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.chkSifreGoster = new System.Windows.Forms.CheckBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.lblHata = new System.Windows.Forms.Label();
            this.lblDogrulama = new System.Windows.Forms.Label();
            this.lblKod = new System.Windows.Forms.Label();
            this.txtKod = new System.Windows.Forms.TextBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.pnlMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMarka
            // 
            this.pnlMarka.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlMarka.Controls.Add(this.lblOzellik3);
            this.pnlMarka.Controls.Add(this.lblOzellik2);
            this.pnlMarka.Controls.Add(this.lblOzellik1);
            this.pnlMarka.Controls.Add(this.lblSlogan);
            this.pnlMarka.Controls.Add(this.lblLogo);
            this.pnlMarka.Controls.Add(this.picLogo);
            this.pnlMarka.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarka.Location = new System.Drawing.Point(0, 0);
            this.pnlMarka.Name = "pnlMarka";
            this.pnlMarka.Size = new System.Drawing.Size(320, 432);
            this.pnlMarka.TabIndex = 0;
            // 
            // lblOzellik3
            // 
            this.lblOzellik3.AutoSize = true;
            this.lblOzellik3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOzellik3.ForeColor = System.Drawing.Color.White;
            this.lblOzellik3.Location = new System.Drawing.Point(40, 310);
            this.lblOzellik3.Name = "lblOzellik3";
            this.lblOzellik3.Size = new System.Drawing.Size(149, 19);
            this.lblOzellik3.TabIndex = 4;
            this.lblOzellik3.Text = "Bilgisayar Programcılığı";
            // 
            // lblOzellik2
            // 
            this.lblOzellik2.AutoSize = true;
            this.lblOzellik2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOzellik2.ForeColor = System.Drawing.Color.White;
            this.lblOzellik2.Location = new System.Drawing.Point(40, 280);
            this.lblOzellik2.Name = "lblOzellik2";
            this.lblOzellik2.Size = new System.Drawing.Size(123, 19);
            this.lblOzellik2.TabIndex = 3;
            this.lblOzellik2.Text = "Doğuş Üniversitesi";
            this.lblOzellik2.Click += new System.EventHandler(this.lblOzellik2_Click);
            // 
            // lblOzellik1
            // 
            this.lblOzellik1.AutoSize = true;
            this.lblOzellik1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOzellik1.ForeColor = System.Drawing.Color.White;
            this.lblOzellik1.Location = new System.Drawing.Point(40, 250);
            this.lblOzellik1.Name = "lblOzellik1";
            this.lblOzellik1.Size = new System.Drawing.Size(213, 19);
            this.lblOzellik1.TabIndex = 2;
            this.lblOzellik1.Text = "Görsel Programlama Dersi Projesi";
            // 
            // lblSlogan
            // 
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSlogan.ForeColor = System.Drawing.Color.White;
            this.lblSlogan.Location = new System.Drawing.Point(40, 168);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(250, 45);
            this.lblSlogan.TabIndex = 1;
            this.lblSlogan.Text = "Ofis ve Masa Rezervasyon Sistemi";
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(36, 110);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(193, 51);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "DeskFlow";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::DeskFlow.Properties.Resources.logo;
            this.picLogo.Location = new System.Drawing.Point(42, 24);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(72, 80);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 5;
            this.picLogo.TabStop = false;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblHosgeldin.Location = new System.Drawing.Point(370, 40);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(179, 32);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Kullanıcı Girişi";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAltBaslik.Location = new System.Drawing.Point(372, 76);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(139, 15);
            this.lblAltBaslik.TabIndex = 2;
            this.lblAltBaslik.Text = "Lütfen bilgilerinizi giriniz.";
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.Location = new System.Drawing.Point(372, 118);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(47, 15);
            this.lblEposta.TabIndex = 3;
            this.lblEposta.Text = "E-posta";
            // 
            // cboEposta
            // 
            this.cboEposta.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboEposta.FormattingEnabled = true;
            this.cboEposta.Location = new System.Drawing.Point(372, 138);
            this.cboEposta.Name = "cboEposta";
            this.cboEposta.Size = new System.Drawing.Size(340, 28);
            this.cboEposta.TabIndex = 4;
            this.cboEposta.SelectedIndexChanged += new System.EventHandler(this.cboEposta_SelectedIndexChanged);
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(372, 180);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(30, 15);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSifre.Location = new System.Drawing.Point(372, 200);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(340, 27);
            this.txtSifre.TabIndex = 6;
            this.txtSifre.UseSystemPasswordChar = true;
            // 
            // chkSifreGoster
            // 
            this.chkSifreGoster.AutoSize = true;
            this.chkSifreGoster.ForeColor = System.Drawing.SystemColors.GrayText;
            this.chkSifreGoster.Location = new System.Drawing.Point(372, 233);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new System.Drawing.Size(94, 19);
            this.chkSifreGoster.TabIndex = 7;
            this.chkSifreGoster.Text = "Şifreyi göster";
            this.chkSifreGoster.UseVisualStyleBackColor = true;
            this.chkSifreGoster.CheckedChanged += new System.EventHandler(this.chkSifreGoster_CheckedChanged);
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.SteelBlue;
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(372, 334);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(340, 42);
            this.btnGiris.TabIndex = 13;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // lblHata
            // 
            this.lblHata.AutoSize = true;
            this.lblHata.ForeColor = System.Drawing.Color.Firebrick;
            this.lblHata.Location = new System.Drawing.Point(372, 386);
            this.lblHata.Name = "lblHata";
            this.lblHata.Size = new System.Drawing.Size(134, 15);
            this.lblHata.TabIndex = 14;
            this.lblHata.Text = "E-posta veya şifre hatalı.";
            this.lblHata.Visible = false;
            this.lblHata.Click += new System.EventHandler(this.lblHata_Click);
            // 
            // lblDogrulama
            // 
            this.lblDogrulama.AutoSize = true;
            this.lblDogrulama.Location = new System.Drawing.Point(372, 266);
            this.lblDogrulama.Name = "lblDogrulama";
            this.lblDogrulama.Size = new System.Drawing.Size(143, 15);
            this.lblDogrulama.TabIndex = 10;
            this.lblDogrulama.Text = "Gördüğünüz sayıyı yazınız";
            // 
            // lblKod
            // 
            this.lblKod.BackColor = System.Drawing.Color.Gainsboro;
            this.lblKod.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblKod.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblKod.Location = new System.Drawing.Point(372, 286);
            this.lblKod.Name = "lblKod";
            this.lblKod.Size = new System.Drawing.Size(100, 30);
            this.lblKod.TabIndex = 0;
            this.lblKod.Text = "0000";
            this.lblKod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtKod
            // 
            this.txtKod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKod.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKod.Location = new System.Drawing.Point(482, 287);
            this.txtKod.MaxLength = 4;
            this.txtKod.Name = "txtKod";
            this.txtKod.Size = new System.Drawing.Size(120, 27);
            this.txtKod.TabIndex = 11;
            // 
            // btnYenile
            // 
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.Location = new System.Drawing.Point(612, 286);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(100, 30);
            this.btnYenile.TabIndex = 12;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // frmGiris
            // 
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(760, 432);
            this.Controls.Add(this.lblHata);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.txtKod);
            this.Controls.Add(this.lblKod);
            this.Controls.Add(this.lblDogrulama);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.chkSifreGoster);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.cboEposta);
            this.Controls.Add(this.lblEposta);
            this.Controls.Add(this.lblAltBaslik);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.pnlMarka);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Giriş";
            this.Load += new System.EventHandler(this.frmGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlMarka.ResumeLayout(false);
            this.pnlMarka.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMarka;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Label lblOzellik1;
        private System.Windows.Forms.Label lblOzellik2;
        private System.Windows.Forms.Label lblOzellik3;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.ComboBox cboEposta;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.CheckBox chkSifreGoster;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label lblHata;
        private System.Windows.Forms.Label lblDogrulama;
        private System.Windows.Forms.Label lblKod;
        private System.Windows.Forms.TextBox txtKod;
        private System.Windows.Forms.Button btnYenile;
    }
}
