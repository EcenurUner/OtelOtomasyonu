namespace OtelOtomasyonu.Models
{
    public class Kullanici : BaseEntity
    {
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string AdSoyad { get; set; } = string.Empty;
        public string Rol { get; set; } = "Resepsiyonist"; 

        public override string OzetGetir()
        {
            return $"{AdSoyad} ({Rol})";
        }
    }
}