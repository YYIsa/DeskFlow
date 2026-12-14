namespace DeskFlow
{
    public class KurumsalUye : ProUye
    {
        public KurumsalUye(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override string RolAdi
        {
            get { return "Kurumsal Üye"; }
        }

        public override int AylikUcret
        {
            get { return 1500; }
        }

        public override bool OtoparkKullanabilir
        {
            get { return true; }
        }

        public override double RezervasyonIndirimi
        {
            get { return 0.20; }
        }

        public override string HizmetAciklamasi()
        {
            return "Kurumsal: sınırsız saat, projektör, otopark, %20 indirim";
        }
    }
}
