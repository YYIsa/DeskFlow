namespace DeskFlow
{
    public class TakimLideri : KidemliCalisan
    {
        public TakimLideri(string adSoyad, string eposta, string sifre) : base(adSoyad, eposta, sifre)
        {
        }

        public override int Seviye
        {
            get { return 3; }
        }

        public override string RolAdi
        {
            get { return "Takım Lideri"; }
        }

        public override bool KahveKullanabilir
        {
            get { return true; }
        }

        public override bool OtoparkKullanabilir
        {
            get { return true; }
        }

        public override string HizmetAciklamasi()
        {
            return "Takım Lideri: + kahve servisi ve kapalı otopark";
        }
    }
}
