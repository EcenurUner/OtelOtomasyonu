namespace OtelOtomasyonu.Models
{
    public class Rezervasyon : BaseEntity
    {
        public int OdaId { get; set; }
        public Oda? Oda { get; set; }

        public int MusteriId { get; set; }
        public Musteri? Musteri { get; set; }

        public DateTime GirisTarihi { get; set; } = DateTime.Today;
        public DateTime CikisTarihi { get; set; } = DateTime.Today.AddDays(1);
        public decimal ToplamUcret { get; set; }
        public string Durum { get; set; } = "Aktif"; 
        public string MusteriYorumu { get; set; } = string.Empty;

        public int GunSayisi => Math.Max(1, (CikisTarihi.Date - GirisTarihi.Date).Days);

        public override string OzetGetir()
        {
            return $"Rez #{Id} ({GirisTarihi:dd.MM.yyyy} - {CikisTarihi:dd.MM.yyyy}) [{Durum}]";
        }
    }
}
