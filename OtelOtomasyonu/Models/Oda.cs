namespace OtelOtomasyonu.Models
{
    public class Oda : BaseEntity
    {
        private decimal _gecelikFiyat;

        public string OdaNo { get; set; } = string.Empty;
        public int Kat { get; set; }
        public string OdaTipi { get; set; } = "Tek Kişilik"; 
        public string Durum { get; set; } = "Boş";           
        public string Aciklama { get; set; } = string.Empty;

        
        public decimal GecelikFiyat
        {
            get => _gecelikFiyat;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Gecelik fiyat sıfırdan küçük olamaz.");
                _gecelikFiyat = value;
            }
        }

        public List<Rezervasyon> Rezervasyonlar { get; set; } = new();

        public override string OzetGetir()
        {
            return $"Oda {OdaNo} - {OdaTipi} ({GecelikFiyat:N0} TL) [{Durum}]";
        }
    }
}
