using System.IO;
using Microsoft.EntityFrameworkCore;
using OtelOtomasyonu.Models;

namespace OtelOtomasyonu.Data
{
    public class OtelDbContext : DbContext
    {
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Oda> Odalar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            string dbYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "otel.db");
            optionsBuilder.UseSqlite($"Data Source={dbYolu}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rezervasyon>()
                .HasOne(r => r.Oda)
                .WithMany(o => o.Rezervasyonlar)
                .HasForeignKey(r => r.OdaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rezervasyon>()
                .HasOne(r => r.Musteri)
                .WithMany(m => m.Rezervasyonlar)
                .HasForeignKey(r => r.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        }


        public static void VeritabaniniHazirla()
        {
            using var db = new OtelDbContext();
            db.Database.EnsureCreated();

            if (!db.Kullanicilar.Any())
            {
                db.Kullanicilar.AddRange(
                    new Kullanici { KullaniciAdi = "admin", Sifre = "1234", AdSoyad = "Ecenur Üner", Rol = "Admin" },
                    new Kullanici { KullaniciAdi = "resepsiyon", Sifre = "1234", AdSoyad = "Ahmet Yılmaz", Rol = "Resepsiyonist" }
                );
                db.SaveChanges();
            }

            var ornekOdalar = new List<Oda>
            {
                
                new Oda { OdaNo = "101", Kat = 1, OdaTipi = "Tek Kişilik", GecelikFiyat = 1200, Durum = "Boş", Aciklama = "Bahçe manzaralı, sessiz, çalışma masalı" },
                new Oda { OdaNo = "102", Kat = 1, OdaTipi = "Tek Kişilik", GecelikFiyat = 1350, Durum = "Dolu", Aciklama = "Şehir manzaralı, yüksek hızlı Wi-Fi" },
                new Oda { OdaNo = "103", Kat = 1, OdaTipi = "Çift Kişilik", GecelikFiyat = 1900, Durum = "Boş", Aciklama = "Arka cephe, çok sessiz, geniş yatak" },
                new Oda { OdaNo = "104", Kat = 1, OdaTipi = "Tek Kişilik", GecelikFiyat = 1250, Durum = "Boş", Aciklama = "Avlu manzaralı, sakin tek kişilik oda" },
                new Oda { OdaNo = "105", Kat = 1, OdaTipi = "Çift Kişilik", GecelikFiyat = 1950, Durum = "Temizlikte", Aciklama = "Bahçe katı, iki ayrı yataklı" },
                
                new Oda { OdaNo = "201", Kat = 2, OdaTipi = "Çift Kişilik", GecelikFiyat = 2200, Durum = "Boş", Aciklama = "Deniz manzaralı, balkonlu" },
                new Oda { OdaNo = "202", Kat = 2, OdaTipi = "Aile", GecelikFiyat = 2800, Durum = "Boş", Aciklama = "3-4 kişilik, çocuk yatağı mevcut, bahçe manzaralı" },
                new Oda { OdaNo = "203", Kat = 2, OdaTipi = "Aile", GecelikFiyat = 3100, Durum = "Temizlikte", Aciklama = "Geniş aile odası, deniz manzaralı, balkonlu" },
                new Oda { OdaNo = "204", Kat = 2, OdaTipi = "Çift Kişilik", GecelikFiyat = 2150, Durum = "Boş", Aciklama = "Kısmi deniz manzaralı, sessiz köşe oda" },
                new Oda { OdaNo = "205", Kat = 2, OdaTipi = "Aile", GecelikFiyat = 2950, Durum = "Dolu", Aciklama = "4 kişilik, bağlantılı iki oda, balkonlu" },
                
                new Oda { OdaNo = "301", Kat = 3, OdaTipi = "Suit", GecelikFiyat = 4500, Durum = "Boş", Aciklama = "Panoramik deniz manzaralı, jakuzili lüks suit" },
                new Oda { OdaNo = "302", Kat = 3, OdaTipi = "Suit", GecelikFiyat = 4200, Durum = "Boş", Aciklama = "Teraslı, sessiz, VIP kahvaltı dahil" },
                new Oda { OdaNo = "303", Kat = 3, OdaTipi = "Çift Kişilik", GecelikFiyat = 2450, Durum = "Boş", Aciklama = "Yüksek kat, panoramik şehir manzarası" },
                new Oda { OdaNo = "304", Kat = 3, OdaTipi = "Aile", GecelikFiyat = 3300, Durum = "Boş", Aciklama = "Geniş aile odası, oturma alanlı, deniz manzaralı" },
                new Oda { OdaNo = "305", Kat = 3, OdaTipi = "Suit", GecelikFiyat = 4800, Durum = "Dolu", Aciklama = "Executive suit, çalışma odası ve jakuzi" },
                
                new Oda { OdaNo = "401", Kat = 4, OdaTipi = "Çift Kişilik", GecelikFiyat = 2600, Durum = "Boş", Aciklama = "En üst kat, sessiz, özel balkon" },
                new Oda { OdaNo = "402", Kat = 4, OdaTipi = "Aile", GecelikFiyat = 3500, Durum = "Boş", Aciklama = "4 kişilik teraslı aile suiti" },
                new Oda { OdaNo = "403", Kat = 4, OdaTipi = "Suit", GecelikFiyat = 5200, Durum = "Boş", Aciklama = "Kral dairesi, geniş teras ve deniz manzarası" },
                new Oda { OdaNo = "404", Kat = 4, OdaTipi = "Tek Kişilik", GecelikFiyat = 1600, Durum = "Boş", Aciklama = "Çatı katı, sessiz, iş seyahati odası" },
                new Oda { OdaNo = "405", Kat = 4, OdaTipi = "Suit", GecelikFiyat = 5000, Durum = "Dolu", Aciklama = "Balayı suiti, jakuzi ve özel teras" }
            };

            foreach (var oda in ornekOdalar)
            {
                if (!db.Odalar.Any(o => o.OdaNo == oda.OdaNo))
                    db.Odalar.Add(oda);
            }
            db.SaveChanges();

            if (!db.Musteriler.Any())
            {
                var m1 = new Musteri { AdSoyad = "Mehmet Demir", TcKimlikNo = "12345678901", Telefon = "0532 111 2233", Email = "mehmet@ornek.com", Notlar = "Yüksek kat seviyor" };
                var m2 = new Musteri { AdSoyad = "Zeynep Kaya", TcKimlikNo = "23456789012", Telefon = "0544 222 3344", Email = "zeynep@ornek.com", Notlar = "Sessiz oda tercihi" };
                db.Musteriler.AddRange(m1, m2);
                db.SaveChanges();

                var oda102 = db.Odalar.First(o => o.OdaNo == "102");
                var oda201 = db.Odalar.First(o => o.OdaNo == "201");

                db.Rezervasyonlar.AddRange(
                    new Rezervasyon
                    {
                        OdaId = oda102.Id,
                        MusteriId = m1.Id,
                        GirisTarihi = DateTime.Today.AddDays(-1),
                        CikisTarihi = DateTime.Today.AddDays(2),
                        ToplamUcret = oda102.GecelikFiyat * 3,
                        Durum = "Aktif",
                        MusteriYorumu = ""
                    },
                    new Rezervasyon
                    {
                        OdaId = oda201.Id,
                        MusteriId = m2.Id,
                        GirisTarihi = DateTime.Today.AddDays(-5),
                        CikisTarihi = DateTime.Today.AddDays(-3),
                        ToplamUcret = oda201.GecelikFiyat * 2,
                        Durum = "Tamamlandı",
                        MusteriYorumu = "Oda manzarası harikaydı fakat koridor akşamları biraz gürültülüydü."
                    }
                );
                db.SaveChanges();
            }
        }
    }
}