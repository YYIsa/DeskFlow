using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeskFlow
{
    public static class ButonRenkleri
    {
        static readonly string[] kirmiziButonlar = { "btnIptal", "btnOdayiSerbestBirak", "btnKullaniciSil", "btnCikis" };

        public static void Boya(Control ana)
        {
            foreach (Control c in ana.Controls)
            {
                Button btn = c as Button;
                if (btn != null)
                {
                    ButonuBoya(btn);
                }
                Boya(c);
            }
        }

        static void ButonuBoya(Button btn)
        {
            Color renk;
            if (Array.IndexOf(kirmiziButonlar, btn.Name) >= 0)
            {
                renk = Tema.Kirmizi;
            }
            else
            {
                renk = Tema.Mavi;
            }

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.BackColor = btn.Enabled ? renk : Tema.Gri;
            btn.EnabledChanged += delegate (object sender, EventArgs e)
            {
                btn.BackColor = btn.Enabled ? renk : Tema.Gri;
            };
        }
    }
}
