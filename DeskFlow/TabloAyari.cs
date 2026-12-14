using System.Drawing;
using System.Windows.Forms;

namespace DeskFlow
{
    public static class TabloAyari
    {
        public static void Uygula(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Tema.Cizgi;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 30;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Tema.Zemin;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Lacivert;
            dgv.ColumnHeadersDefaultCellStyle.Font = Tema.Kalin;

            dgv.DefaultCellStyle.Font = Tema.Normal;
            dgv.DefaultCellStyle.ForeColor = Tema.Metin;
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgv.DefaultCellStyle.SelectionForeColor = Tema.Lacivert;

            dgv.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e)
            {
                if (e.Value == null || dgv.Columns[e.ColumnIndex].Name != "colDurum")
                {
                    return;
                }

                string durum = e.Value.ToString();
                if (durum == "Onaylandı")
                {
                    e.CellStyle.ForeColor = Tema.Yesil;
                }
                else if (durum == "İptal")
                {
                    e.CellStyle.ForeColor = Tema.Kirmizi;
                }
                else if (durum == "Beklemede")
                {
                    e.CellStyle.ForeColor = Tema.Turuncu;
                }
            };
        }
    }
}
