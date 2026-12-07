using OtelOtomasyonu.Models;

namespace OtelOtomasyonu.Interfaces
{
    
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> TumunuGetir();
        T? IdIleGetir(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
    }
}