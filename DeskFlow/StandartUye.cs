namespace DeskFlow
{
    public class StandartUye : Kullanici
    {
        public StandartUye(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override string RolAdi
        {
            get { return "Standart Üye"; }
        }

        public override int AylikUcret
        {
            get { return 500; }
        }

        public override string HizmetAciklamasi()
        {
            return "Standart: ayda 20 saat, temel hizmetler";
        }
    }
}
