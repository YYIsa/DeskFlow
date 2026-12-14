namespace DeskFlow
{
    partial class frmAnaMenu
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
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.pnlUstBar = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Button();
            this.lblMenuBaslik = new System.Windows.Forms.Label();
            this.lblMenuAciklama = new System.Windows.Forms.Label();
            this.btnMenuRezervasyon = new System.Windows.Forms.Button();
            this.btnMenuAkilliOfis = new System.Windows.Forms.Button();
            this.btnMenuAriza = new System.Windows.Forms.Button();
            this.btnMenuYonetim = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.pnlMenu.SuspendLayout();
            this.pnlUstBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.Controls.Add(this.pnlUstBar);
            this.pnlMenu.Controls.Add(this.lblMenuBaslik);
            this.pnlMenu.Controls.Add(this.lblMenuAciklama);
            this.pnlMenu.Controls.Add(this.btnMenuRezervasyon);
            this.pnlMenu.Controls.Add(this.btnMenuAkilliOfis);
            this.pnlMenu.Controls.Add(this.btnMenuAriza);
            this.pnlMenu.Controls.Add(this.btnMenuYonetim);
            this.pnlMenu.Controls.Add(this.lblBilgi);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(760, 470);
            this.pnlMenu.TabIndex = 0;
            this.pnlMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMenu_Paint);
            // 
            // pnlUstBar
            // 
            this.pnlUstBar.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlUstBar.Controls.Add(this.lblBaslik);
            this.pnlUstBar.Controls.Add(this.lblKullanici);
            this.pnlUstBar.Controls.Add(this.btnCikis);
            this.pnlUstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBar.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBar.Name = "pnlUstBar";
            this.pnlUstBar.Size = new System.Drawing.Size(760, 64);
            this.pnlUstBar.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(111, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "DeskFlow";
            // 
            // lblKullanici
            // 
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKullanici.ForeColor = System.Drawing.Color.White;
            this.lblKullanici.Location = new System.Drawing.Point(300, 22);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(320, 20);
            this.lblKullanici.TabIndex = 1;
            this.lblKullanici.Text = "Kullanıcı";
            this.lblKullanici.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblKullanici.Click += new System.EventHandler(this.lblKullanici_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Firebrick;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(636, 16);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(104, 32);
            this.btnCikis.TabIndex = 2;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // lblMenuBaslik
            // 
            this.lblMenuBaslik.AutoSize = true;
            this.lblMenuBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblMenuBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblMenuBaslik.Location = new System.Drawing.Point(38, 84);
            this.lblMenuBaslik.Name = "lblMenuBaslik";
            this.lblMenuBaslik.Size = new System.Drawing.Size(109, 28);
            this.lblMenuBaslik.TabIndex = 1;
            this.lblMenuBaslik.Text = "Ana Menü";
            // 
            // lblMenuAciklama
            // 
            this.lblMenuAciklama.AutoSize = true;
            this.lblMenuAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblMenuAciklama.Location = new System.Drawing.Point(40, 116);
            this.lblMenuAciklama.Name = "lblMenuAciklama";
            this.lblMenuAciklama.Size = new System.Drawing.Size(180, 15);
            this.lblMenuAciklama.TabIndex = 2;
            this.lblMenuAciklama.Text = "Yapmak istediğiniz işlemi seçiniz.";
            // 
            // btnMenuRezervasyon
            // 
            this.btnMenuRezervasyon.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMenuRezervasyon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuRezervasyon.FlatAppearance.BorderSize = 0;
            this.btnMenuRezervasyon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuRezervasyon.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnMenuRezervasyon.ForeColor = System.Drawing.Color.White;
            this.btnMenuRezervasyon.Location = new System.Drawing.Point(40, 148);
            this.btnMenuRezervasyon.Name = "btnMenuRezervasyon";
            this.btnMenuRezervasyon.Size = new System.Drawing.Size(330, 120);
            this.btnMenuRezervasyon.TabIndex = 3;
            this.btnMenuRezervasyon.Text = "Rezervasyon\r\nMasa ve oda ayırma";
            this.btnMenuRezervasyon.UseVisualStyleBackColor = false;
            this.btnMenuRezervasyon.Click += new System.EventHandler(this.btnMenuRezervasyon_Click);
            // 
            // btnMenuAkilliOfis
            // 
            this.btnMenuAkilliOfis.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMenuAkilliOfis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuAkilliOfis.FlatAppearance.BorderSize = 0;
            this.btnMenuAkilliOfis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuAkilliOfis.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnMenuAkilliOfis.ForeColor = System.Drawing.Color.White;
            this.btnMenuAkilliOfis.Location = new System.Drawing.Point(390, 148);
            this.btnMenuAkilliOfis.Name = "btnMenuAkilliOfis";
            this.btnMenuAkilliOfis.Size = new System.Drawing.Size(330, 120);
            this.btnMenuAkilliOfis.TabIndex = 4;
            this.btnMenuAkilliOfis.Text = "Akıllı Ofis\r\nÜyelik ve oda sensörü";
            this.btnMenuAkilliOfis.UseVisualStyleBackColor = false;
            this.btnMenuAkilliOfis.Click += new System.EventHandler(this.btnMenuAkilliOfis_Click);
            // 
            // btnMenuAriza
            // 
            this.btnMenuAriza.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMenuAriza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuAriza.FlatAppearance.BorderSize = 0;
            this.btnMenuAriza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuAriza.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnMenuAriza.ForeColor = System.Drawing.Color.White;
            this.btnMenuAriza.Location = new System.Drawing.Point(40, 288);
            this.btnMenuAriza.Name = "btnMenuAriza";
            this.btnMenuAriza.Size = new System.Drawing.Size(330, 120);
            this.btnMenuAriza.TabIndex = 5;
            this.btnMenuAriza.Text = "Arıza Bildirimi\r\nSorun bildir ve takip et";
            this.btnMenuAriza.UseVisualStyleBackColor = false;
            this.btnMenuAriza.Click += new System.EventHandler(this.btnMenuAriza_Click);
            // 
            // btnMenuYonetim
            // 
            this.btnMenuYonetim.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMenuYonetim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuYonetim.FlatAppearance.BorderSize = 0;
            this.btnMenuYonetim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuYonetim.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnMenuYonetim.ForeColor = System.Drawing.Color.White;
            this.btnMenuYonetim.Location = new System.Drawing.Point(390, 288);
            this.btnMenuYonetim.Name = "btnMenuYonetim";
            this.btnMenuYonetim.Size = new System.Drawing.Size(330, 120);
            this.btnMenuYonetim.TabIndex = 6;
            this.btnMenuYonetim.Text = "Yönetim Paneli\r\nKullanıcılar ve bildirimler";
            this.btnMenuYonetim.UseVisualStyleBackColor = false;
            this.btnMenuYonetim.Click += new System.EventHandler(this.btnMenuYonetim_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBilgi.Location = new System.Drawing.Point(40, 428);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(116, 15);
            this.lblBilgi.TabIndex = 7;
            this.lblBilgi.Text = "Açık arıza bildirimi: 0";
            // 
            // frmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(760, 470);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Ana Menü";
            this.Load += new System.EventHandler(this.frmAnaMenu_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlUstBar.ResumeLayout(false);
            this.pnlUstBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Label lblMenuBaslik;
        private System.Windows.Forms.Label lblMenuAciklama;
        private System.Windows.Forms.Button btnMenuRezervasyon;
        private System.Windows.Forms.Button btnMenuAkilliOfis;
        private System.Windows.Forms.Button btnMenuAriza;
        private System.Windows.Forms.Button btnMenuYonetim;
        private System.Windows.Forms.Label lblBilgi;
    }
}
