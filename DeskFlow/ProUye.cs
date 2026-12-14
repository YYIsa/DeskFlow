namespace DeskFlow
{
    public class ProUye : StandartUye
    {
        public ProUye(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override string RolAdi
        {
            get { return "Pro Üye"; }
        }

        public override int AylikUcret
        {
            get { return 900; }
        }

        public override bool ProjektorKullanabilir
        {
            get { return true; }
        }

        public override double RezervasyonIndirimi
        {
            get { return 0.10; }
        }

        public override string HizmetAciklamasi()
        {
            return "Pro: ayda 40 saat, projektör, %10 indirim";
        }
    }
}
