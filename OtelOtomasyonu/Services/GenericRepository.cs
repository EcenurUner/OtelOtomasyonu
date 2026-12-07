using Microsoft.EntityFrameworkCore;
using OtelOtomasyonu.Data;
using OtelOtomasyonu.Interfaces;
using OtelOtomasyonu.Models;

namespace OtelOtomasyonu.Services
{
    public class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        public List<T> TumunuGetir()
        {
            using var db = new OtelDbContext();
            return db.Set<T>().AsNoTracking().ToList();
        }

        public T? IdIleGetir(int id)
        {
            using var db = new OtelDbContext();
            return db.Set<T>().Find(id);
        }

        public void Ekle(T varlik)
        {
            using var db = new OtelDbContext();
            db.Set<T>().Add(varlik);
            db.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            using var db = new OtelDbContext();
            db.Set<T>().Update(varlik);
            db.SaveChanges();
        }

        public void Sil(int id)
        {
            using var db = new OtelDbContext();
            var kayit = db.Set<T>().Find(id);
            if (kayit != null)
            {
                db.Set<T>().Remove(kayit);
                db.SaveChanges();
            }
        }
    }
}