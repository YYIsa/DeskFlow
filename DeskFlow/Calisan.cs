namespace DeskFlow
{
    public class Calisan : Kullanici
    {
        public Calisan(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override int Seviye
        {
            get { return 1; }
        }

        public override string RolAdi
        {
            get { return "Çalışan"; }
        }

        public override string HizmetAciklamasi()
        {
            return "Çalışan: masalar ve toplantı odası";
        }
    }
}
