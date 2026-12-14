namespace DeskFlow
{
    public class Yonetici : KurumsalUye
    {
        public Yonetici(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override string RolAdi
        {
            get { return "Ofis Yöneticisi"; }
        }

        public override int AylikUcret
        {
            get { return 0; }
        }

        public override bool YonetimPaneliGirebilir
        {
            get { return true; }
        }

        public override string HizmetAciklamasi()
        {
            return "Yönetici: tüm hizmetler ve yönetim paneli";
        }
    }
}
