namespace DeskFlow
{
    public class Yonetici : TakimLideri
    {
        public Yonetici(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override int Seviye
        {
            get { return 4; }
        }

        public override string RolAdi
        {
            get { return "Admin"; }
        }

        public override bool YonetimPaneliGirebilir
        {
            get { return true; }
        }

        public override string HizmetAciklamasi()
        {
            return "Admin: tüm hizmetler ve yönetim paneli";
        }
    }
}
