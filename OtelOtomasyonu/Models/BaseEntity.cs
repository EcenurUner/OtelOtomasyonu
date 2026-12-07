namespace OtelOtomasyonu.Models
{
    
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        
        public virtual string OzetGetir()
        {
            return $"Kayıt No: {Id}";
        }
    }
}
