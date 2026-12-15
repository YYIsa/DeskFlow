namespace DeskFlow
{
    public class KidemliCalisan : Calisan
    {
        public KidemliCalisan(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override int Seviye
        {
            get { return 2; }
        }

        public override string RolAdi
        {
            get { return "Kıdemli Çalışan"; }
        }

        public override bool PodcastOdasiKullanabilir
        {
            get { return true; }
        }

        public override bool EkipmanKullanabilir
        {
            get { return true; }
        }

        public override string HizmetAciklamasi()
        {
            return "Kıdemli Çalışan: + podcast/prodüksiyon odası, monitör, dolap, projektör";
        }
    }
}
