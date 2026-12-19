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
            this.pnl_Menu = new System.Windows.Forms.Panel();
            this.pnl_UstBar = new System.Windows.Forms.Panel();
            this.lbl_Baslik = new System.Windows.Forms.Label();
            this.lbl_Kullanici = new System.Windows.Forms.Label();
            this.btn_Cikis = new System.Windows.Forms.Button();
            this.lbl_MenuBaslik = new System.Windows.Forms.Label();
            this.lbl_MenuAciklama = new System.Windows.Forms.Label();
            this.btn_MenuRezervasyon = new System.Windows.Forms.Button();
            this.btn_MenuAkilliOfis = new System.Windows.Forms.Button();
            this.btn_MenuAriza = new System.Windows.Forms.Button();
            this.btn_MenuYonetim = new System.Windows.Forms.Button();
            this.lbl_Bilgi = new System.Windows.Forms.Label();
            this.pnl_Menu.SuspendLayout();
            this.pnl_UstBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Menu
            // 
            this.pnl_Menu.Controls.Add(this.pnl_UstBar);
            this.pnl_Menu.Controls.Add(this.lbl_MenuBaslik);
            this.pnl_Menu.Controls.Add(this.lbl_MenuAciklama);
            this.pnl_Menu.Controls.Add(this.btn_MenuRezervasyon);
            this.pnl_Menu.Controls.Add(this.btn_MenuAkilliOfis);
            this.pnl_Menu.Controls.Add(this.btn_MenuAriza);
            this.pnl_Menu.Controls.Add(this.btn_MenuYonetim);
            this.pnl_Menu.Controls.Add(this.lbl_Bilgi);
            this.pnl_Menu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Menu.Location = new System.Drawing.Point(0, 0);
            this.pnl_Menu.Name = "pnl_Menu";
            this.pnl_Menu.Size = new System.Drawing.Size(760, 470);
            this.pnl_Menu.TabIndex = 0;
            // 
            // pnl_UstBar
            // 
            this.pnl_UstBar.BackColor = System.Drawing.Color.SteelBlue;
            this.pnl_UstBar.Controls.Add(this.lbl_Baslik);
            this.pnl_UstBar.Controls.Add(this.lbl_Kullanici);
            this.pnl_UstBar.Controls.Add(this.btn_Cikis);
            this.pnl_UstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_UstBar.Location = new System.Drawing.Point(0, 0);
            this.pnl_UstBar.Name = "pnl_UstBar";
            this.pnl_UstBar.Size = new System.Drawing.Size(760, 64);
            this.pnl_UstBar.TabIndex = 0;
            // 
            // lbl_Baslik
            // 
            this.lbl_Baslik.AutoSize = true;
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.White;
            this.lbl_Baslik.Location = new System.Drawing.Point(20, 15);
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Size = new System.Drawing.Size(111, 30);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "DeskFlow";
            // 
            // lbl_Kullanici
            // 
            this.lbl_Kullanici.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbl_Kullanici.ForeColor = System.Drawing.Color.White;
            this.lbl_Kullanici.Location = new System.Drawing.Point(300, 22);
            this.lbl_Kullanici.Name = "lbl_Kullanici";
            this.lbl_Kullanici.Size = new System.Drawing.Size(320, 20);
            this.lbl_Kullanici.TabIndex = 1;
            this.lbl_Kullanici.Text = "Kullanıcı";
            this.lbl_Kullanici.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_Cikis
            // 
            this.btn_Cikis.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Cikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cikis.FlatAppearance.BorderSize = 0;
            this.btn_Cikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Cikis.ForeColor = System.Drawing.Color.White;
            this.btn_Cikis.Location = new System.Drawing.Point(644, 16);
            this.btn_Cikis.Name = "btn_Cikis";
            this.btn_Cikis.Size = new System.Drawing.Size(104, 32);
            this.btn_Cikis.TabIndex = 2;
            this.btn_Cikis.Text = "Çıkış Yap";
            this.btn_Cikis.UseVisualStyleBackColor = false;
            this.btn_Cikis.Click += new System.EventHandler(this.btn_Cikis_Click);
            // 
            // lbl_MenuBaslik
            // 
            this.lbl_MenuBaslik.AutoSize = true;
            this.lbl_MenuBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lbl_MenuBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbl_MenuBaslik.Location = new System.Drawing.Point(38, 84);
            this.lbl_MenuBaslik.Name = "lbl_MenuBaslik";
            this.lbl_MenuBaslik.Size = new System.Drawing.Size(109, 28);
            this.lbl_MenuBaslik.TabIndex = 1;
            this.lbl_MenuBaslik.Text = "Ana Menü";
            // 
            // lbl_MenuAciklama
            // 
            this.lbl_MenuAciklama.AutoSize = true;
            this.lbl_MenuAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_MenuAciklama.Location = new System.Drawing.Point(40, 116);
            this.lbl_MenuAciklama.Name = "lbl_MenuAciklama";
            this.lbl_MenuAciklama.Size = new System.Drawing.Size(180, 15);
            this.lbl_MenuAciklama.TabIndex = 2;
            this.lbl_MenuAciklama.Text = "Yapmak istediğiniz işlemi seçiniz.";
            // 
            // btn_MenuRezervasyon
            // 
            this.btn_MenuRezervasyon.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_MenuRezervasyon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuRezervasyon.FlatAppearance.BorderSize = 0;
            this.btn_MenuRezervasyon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MenuRezervasyon.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btn_MenuRezervasyon.ForeColor = System.Drawing.Color.White;
            this.btn_MenuRezervasyon.Location = new System.Drawing.Point(40, 148);
            this.btn_MenuRezervasyon.Name = "btn_MenuRezervasyon";
            this.btn_MenuRezervasyon.Size = new System.Drawing.Size(330, 120);
            this.btn_MenuRezervasyon.TabIndex = 3;
            this.btn_MenuRezervasyon.Text = "Rezervasyon\r\nMasa ve oda ayırma";
            this.btn_MenuRezervasyon.UseVisualStyleBackColor = false;
            this.btn_MenuRezervasyon.Click += new System.EventHandler(this.btn_MenuRezervasyon_Click);
            // 
            // btn_MenuAkilliOfis
            // 
            this.btn_MenuAkilliOfis.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_MenuAkilliOfis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuAkilliOfis.FlatAppearance.BorderSize = 0;
            this.btn_MenuAkilliOfis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MenuAkilliOfis.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btn_MenuAkilliOfis.ForeColor = System.Drawing.Color.White;
            this.btn_MenuAkilliOfis.Location = new System.Drawing.Point(390, 148);
            this.btn_MenuAkilliOfis.Name = "btn_MenuAkilliOfis";
            this.btn_MenuAkilliOfis.Size = new System.Drawing.Size(330, 120);
            this.btn_MenuAkilliOfis.TabIndex = 4;
            this.btn_MenuAkilliOfis.Text = "Akıllı Ofis\r\nEkipman ve oda sensörü";
            this.btn_MenuAkilliOfis.UseVisualStyleBackColor = false;
            this.btn_MenuAkilliOfis.Click += new System.EventHandler(this.btn_MenuAkilliOfis_Click);
            // 
            // btn_MenuAriza
            // 
            this.btn_MenuAriza.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_MenuAriza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuAriza.FlatAppearance.BorderSize = 0;
            this.btn_MenuAriza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MenuAriza.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btn_MenuAriza.ForeColor = System.Drawing.Color.White;
            this.btn_MenuAriza.Location = new System.Drawing.Point(40, 288);
            this.btn_MenuAriza.Name = "btn_MenuAriza";
            this.btn_MenuAriza.Size = new System.Drawing.Size(330, 120);
            this.btn_MenuAriza.TabIndex = 5;
            this.btn_MenuAriza.Text = "Arıza Bildirimi\r\nSorun bildir ve takip et";
            this.btn_MenuAriza.UseVisualStyleBackColor = false;
            this.btn_MenuAriza.Click += new System.EventHandler(this.btn_MenuAriza_Click);
            // 
            // btn_MenuYonetim
            // 
            this.btn_MenuYonetim.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_MenuYonetim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuYonetim.FlatAppearance.BorderSize = 0;
            this.btn_MenuYonetim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MenuYonetim.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btn_MenuYonetim.ForeColor = System.Drawing.Color.White;
            this.btn_MenuYonetim.Location = new System.Drawing.Point(390, 288);
            this.btn_MenuYonetim.Name = "btn_MenuYonetim";
            this.btn_MenuYonetim.Size = new System.Drawing.Size(330, 120);
            this.btn_MenuYonetim.TabIndex = 6;
            this.btn_MenuYonetim.Text = "Yönetim Paneli\r\nKullanıcılar ve bildirimler";
            this.btn_MenuYonetim.UseVisualStyleBackColor = false;
            this.btn_MenuYonetim.Click += new System.EventHandler(this.btn_MenuYonetim_Click);
            // 
            // lbl_Bilgi
            // 
            this.lbl_Bilgi.AutoSize = true;
            this.lbl_Bilgi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lbl_Bilgi.Location = new System.Drawing.Point(40, 428);
            this.lbl_Bilgi.Name = "lbl_Bilgi";
            this.lbl_Bilgi.Size = new System.Drawing.Size(116, 15);
            this.lbl_Bilgi.TabIndex = 7;
            this.lbl_Bilgi.Text = "Açık arıza bildirimi: 0";
            // 
            // frmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(760, 470);
            this.Controls.Add(this.pnl_Menu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeskFlow - Ana Menü";
            this.Load += new System.EventHandler(this.frmAnaMenu_Load);
            this.pnl_Menu.ResumeLayout(false);
            this.pnl_Menu.PerformLayout();
            this.pnl_UstBar.ResumeLayout(false);
            this.pnl_UstBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Menu;
        private System.Windows.Forms.Panel pnl_UstBar;
        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Label lbl_Kullanici;
        private System.Windows.Forms.Button btn_Cikis;
        private System.Windows.Forms.Label lbl_MenuBaslik;
        private System.Windows.Forms.Label lbl_MenuAciklama;
        private System.Windows.Forms.Button btn_MenuRezervasyon;
        private System.Windows.Forms.Button btn_MenuAkilliOfis;
        private System.Windows.Forms.Button btn_MenuAriza;
        private System.Windows.Forms.Button btn_MenuYonetim;
        private System.Windows.Forms.Label lbl_Bilgi;
    }
}
