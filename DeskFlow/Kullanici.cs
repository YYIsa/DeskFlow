using System;

namespace DeskFlow
{
    public abstract class Kullanici
    {
        private string adSoyad;
        private string eposta;
        private string sifre;

        public Kullanici(string adSoyad, string eposta, string sifre)
        {
            AdSoyad = adSoyad;
            Eposta = eposta;
            Sifre = sifre;
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                if (value.Trim() == "")
                {
                    throw new ArgumentException("Ad soyad boş olamaz.");
                }
                adSoyad = value.Trim();
            }
        }

        public string Eposta
        {
            get { return eposta; }
            set
            {
                if (!value.Contains("@") || !value.Contains("."))
                {
                    throw new ArgumentException("Geçerli bir e-posta adresi girin.");
                }
                eposta = value.Trim().ToLower();
            }
        }

        public string Sifre
        {
            get { return sifre; }
            set
            {
                if (value.Length < 4)
                {
                    throw new ArgumentException("Şifre en az 4 karakter olmalı.");
                }
                sifre = value;
            }
        }

        public abstract string RolAdi { get; }
        public abstract int Seviye { get; }
        public abstract string HizmetAciklamasi();

        public virtual bool YonetimPaneliGirebilir
        {
            get { return false; }
        }

        public virtual bool PodcastOdasiKullanabilir
        {
            get { return false; }
        }

        public virtual bool EkipmanKullanabilir
        {
            get { return false; }
        }

        public virtual bool KahveKullanabilir
        {
            get { return false; }
        }

        public virtual bool OtoparkKullanabilir
        {
            get { return false; }
        }

        public static Kullanici Olustur(string rol, string adSoyad, string eposta, string sifre)
        {
            switch (rol)
            {
                case "Admin":
                    return new Yonetici(adSoyad, eposta, sifre);
                case "Takım Lideri":
                    return new TakimLideri(adSoyad, eposta, sifre);
                case "Kıdemli Çalışan":
                    return new KidemliCalisan(adSoyad, eposta, sifre);
                default:
                    return new Calisan(adSoyad, eposta, sifre);
            }
        }
    }
}
