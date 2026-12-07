namespace OtelOtomasyonu.Models
{
    public class Musteri : BaseEntity
    {
        private string _tcKimlikNo = string.Empty;

        public string AdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Notlar { get; set; } = string.Empty;

        
        public string TcKimlikNo
        {
            get => _tcKimlikNo;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (temiz.Length != 11 || !temiz.All(char.IsDigit))
                    throw new ArgumentException("TC Kimlik Numarası 11 haneli rakamlardan oluşmalıdır.");
                _tcKimlikNo = temiz;
            }
        }

        public List<Rezervasyon> Rezervasyonlar { get; set; } = new();

        public override string OzetGetir()
        {
            return $"{AdSoyad} (Tel: {Telefon})";
        }
    }
}