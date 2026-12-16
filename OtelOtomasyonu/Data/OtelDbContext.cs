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
                new Oda { OdaNo = "106", Kat = 1, OdaTipi = "Tek Kişilik", GecelikFiyat = 1300, Durum = "Dolu", Aciklama = "Bahçe manzaralı, giriş katına yakın" },
                new Oda { OdaNo = "107", Kat = 1, OdaTipi = "Çift Kişilik", GecelikFiyat = 1850, Durum = "Boş", Aciklama = "Standart çift kişilik, mini barlı" },
                new Oda { OdaNo = "108", Kat = 1, OdaTipi = "Tek Kişilik", GecelikFiyat = 1200, Durum = "Boş", Aciklama = "Ekonomik tek kişilik, sessiz" },
                new Oda { OdaNo = "109", Kat = 1, OdaTipi = "Aile", GecelikFiyat = 2600, Durum = "Dolu", Aciklama = "Bahçe katı, bebek beşiğine uygun" },
                new Oda { OdaNo = "110", Kat = 1, OdaTipi = "Çift Kişilik", GecelikFiyat = 2000, Durum = "Boş", Aciklama = "Geniş yataklı, avlu manzaralı" },

                
                new Oda { OdaNo = "201", Kat = 2, OdaTipi = "Çift Kişilik", GecelikFiyat = 2200, Durum = "Boş", Aciklama = "Deniz manzaralı, balkonlu" },
                new Oda { OdaNo = "202", Kat = 2, OdaTipi = "Aile", GecelikFiyat = 2800, Durum = "Boş", Aciklama = "3-4 kişilik, çocuk yatağı mevcut, bahçe manzaralı" },
                new Oda { OdaNo = "203", Kat = 2, OdaTipi = "Aile", GecelikFiyat = 3100, Durum = "Temizlikte", Aciklama = "Geniş aile odası, deniz manzaralı, balkonlu" },
                new Oda { OdaNo = "204", Kat = 2, OdaTipi = "Çift Kişilik", GecelikFiyat = 2150, Durum = "Boş", Aciklama = "Kısmi deniz manzaralı, sessiz köşe oda" },
                new Oda { OdaNo = "205", Kat = 2, OdaTipi = "Aile", GecelikFiyat = 2950, Durum = "Dolu", Aciklama = "4 kişilik, bağlantılı iki oda, balkonlu" },
                new Oda { OdaNo = "206", Kat = 2, OdaTipi = "Çift Kişilik", GecelikFiyat = 2250, Durum = "Dolu", Aciklama = "Deniz manzaralı, kahve makineli" },
                new Oda { OdaNo = "207", Kat = 2, OdaTipi = "Tek Kişilik", GecelikFiyat = 1450, Durum = "Boş", Aciklama = "Şehir manzaralı, balkonlu" },
                new Oda { OdaNo = "208", Kat = 2, OdaTipi = "Aile", GecelikFiyat = 2900, Durum = "Dolu", Aciklama = "Arka bahçe manzaralı, çok sessiz aile odası" },
                new Oda { OdaNo = "209", Kat = 2, OdaTipi = "Çift Kişilik", GecelikFiyat = 2100, Durum = "Temizlikte", Aciklama = "İki ayrı yataklı, balkonlu" },
                new Oda { OdaNo = "210", Kat = 2, OdaTipi = "Tek Kişilik", GecelikFiyat = 1500, Durum = "Boş", Aciklama = "Çalışma masalı, iş seyahati odası" },

                
                new Oda { OdaNo = "301", Kat = 3, OdaTipi = "Suit", GecelikFiyat = 4500, Durum = "Boş", Aciklama = "Panoramik deniz manzaralı, jakuzili lüks suit" },
                new Oda { OdaNo = "302", Kat = 3, OdaTipi = "Suit", GecelikFiyat = 4200, Durum = "Boş", Aciklama = "Teraslı, sessiz, VIP kahvaltı dahil" },
                new Oda { OdaNo = "303", Kat = 3, OdaTipi = "Çift Kişilik", GecelikFiyat = 2450, Durum = "Boş", Aciklama = "Yüksek kat, panoramik şehir manzarası" },
                new Oda { OdaNo = "304", Kat = 3, OdaTipi = "Aile", GecelikFiyat = 3300, Durum = "Boş", Aciklama = "Geniş aile odası, oturma alanlı, deniz manzaralı" },
                new Oda { OdaNo = "305", Kat = 3, OdaTipi = "Suit", GecelikFiyat = 4800, Durum = "Dolu", Aciklama = "Executive suit, çalışma odası ve jakuzi" },
                new Oda { OdaNo = "306", Kat = 3, OdaTipi = "Çift Kişilik", GecelikFiyat = 2550, Durum = "Dolu", Aciklama = "Köşe oda, çift cepheli deniz manzarası" },
                new Oda { OdaNo = "307", Kat = 3, OdaTipi = "Aile", GecelikFiyat = 3400, Durum = "Boş", Aciklama = "4 kişilik geniş balkonlu aile odası" },
                new Oda { OdaNo = "308", Kat = 3, OdaTipi = "Tek Kişilik", GecelikFiyat = 1550, Durum = "Boş", Aciklama = "Yüksek kat, sessiz, deniz manzaralı" },
                new Oda { OdaNo = "309", Kat = 3, OdaTipi = "Suit", GecelikFiyat = 4600, Durum = "Dolu", Aciklama = "Özel oturma gruplu junior suit" },
                new Oda { OdaNo = "310", Kat = 3, OdaTipi = "Çift Kişilik", GecelikFiyat = 2400, Durum = "Temizlikte", Aciklama = "Modern dekorasyonlu, balkonlu" },

                
                new Oda { OdaNo = "401", Kat = 4, OdaTipi = "Çift Kişilik", GecelikFiyat = 2600, Durum = "Boş", Aciklama = "En üst kat, sessiz, özel balkon" },
                new Oda { OdaNo = "402", Kat = 4, OdaTipi = "Aile", GecelikFiyat = 3500, Durum = "Boş", Aciklama = "4 kişilik teraslı aile suiti" },
                new Oda { OdaNo = "403", Kat = 4, OdaTipi = "Suit", GecelikFiyat = 5200, Durum = "Boş", Aciklama = "Kral dairesi, geniş teras ve deniz manzarası" },
                new Oda { OdaNo = "404", Kat = 4, OdaTipi = "Tek Kişilik", GecelikFiyat = 1600, Durum = "Boş", Aciklama = "Çatı katı, sessiz, iş seyahati odası" },
                new Oda { OdaNo = "405", Kat = 4, OdaTipi = "Suit", GecelikFiyat = 5000, Durum = "Dolu", Aciklama = "Balayı suiti, jakuzi ve özel teras" },
                new Oda { OdaNo = "406", Kat = 4, OdaTipi = "Suit", GecelikFiyat = 4900, Durum = "Dolu", Aciklama = "VIP teraslı deniz manzaralı suit" },
                new Oda { OdaNo = "407", Kat = 4, OdaTipi = "Çift Kişilik", GecelikFiyat = 2700, Durum = "Boş", Aciklama = "Panoramik manzaralı, kahvaltı dahil" },
                new Oda { OdaNo = "408", Kat = 4, OdaTipi = "Aile", GecelikFiyat = 3650, Durum = "Dolu", Aciklama = "Çift banyolu lüks aile odası" },
                new Oda { OdaNo = "409", Kat = 4, OdaTipi = "Tek Kişilik", GecelikFiyat = 1650, Durum = "Boş", Aciklama = "Teraslı, sakin tek kişilik oda" },
                new Oda { OdaNo = "410", Kat = 4, OdaTipi = "Suit", GecelikFiyat = 5400, Durum = "Dolu", Aciklama = "SeMeDi Presidential Suit, özel teraslı" }
            };

            foreach (var oda in ornekOdalar)
            {
                if (!db.Odalar.Any(o => o.OdaNo == oda.OdaNo))
                    db.Odalar.Add(oda);
            }
            db.SaveChanges();

            
            var ornekMusteriler = new List<Musteri>
            {
                new Musteri { AdSoyad = "Mehmet Demir", TcKimlikNo = "12345678901", Telefon = "0532 111 2233", Email = "mehmet@ornek.com", Notlar = "Yüksek kat seviyor" },
                new Musteri { AdSoyad = "Zeynep Kaya", TcKimlikNo = "23456789012", Telefon = "0544 222 3344", Email = "zeynep@ornek.com", Notlar = "Sessiz oda tercihi" },
                new Musteri { AdSoyad = "Selin Aksoy", TcKimlikNo = "41000000001", Telefon = "0533 410 1001", Email = "selin@ornek.com", Notlar = "Erken kahvaltı istiyor" },
                new Musteri { AdSoyad = "Burak Yıldız", TcKimlikNo = "41000000002", Telefon = "0535 410 1002", Email = "burak@ornek.com", Notlar = "İş seyahati, fatura kesilecek" },
                new Musteri { AdSoyad = "Elif Şahin", TcKimlikNo = "41000000003", Telefon = "0542 410 1003", Email = "elif@ornek.com", Notlar = "Çocuk yatağı talep edildi" },
                new Musteri { AdSoyad = "Mert Öztürk", TcKimlikNo = "41000000004", Telefon = "0505 410 1004", Email = "mert@ornek.com", Notlar = "Deniz manzaralı oda tercihi" },
                new Musteri { AdSoyad = "Deniz Arslan", TcKimlikNo = "41000000005", Telefon = "0536 410 1005", Email = "deniz@ornek.com", Notlar = "Balayı misafiri" },
                new Musteri { AdSoyad = "Cemre Koç", TcKimlikNo = "41000000006", Telefon = "0543 410 1006", Email = "cemre@ornek.com", Notlar = "VIP transfer istendi" },
                new Musteri { AdSoyad = "Kaan Aydın", TcKimlikNo = "41000000007", Telefon = "0538 410 1007", Email = "kaan@ornek.com", Notlar = "Geç çıkış (14:00) talebi" },
                new Musteri { AdSoyad = "İrem Çelik", TcKimlikNo = "41000000008", Telefon = "0541 410 1008", Email = "irem@ornek.com", Notlar = "Alerji sebebiyle ekstra yastık" }
            };

            foreach (var m in ornekMusteriler)
            {
                if (!db.Musteriler.Any(x => x.TcKimlikNo == m.TcKimlikNo))
                    db.Musteriler.Add(m);
            }
            db.SaveChanges();

            
            void RezEkleYoksa(string odaNo, string tc, int baslangicGunFarki, int bitisGunFarki, string durum, string yorum)
            {
                var oda = db.Odalar.FirstOrDefault(o => o.OdaNo == odaNo);
                var musteri = db.Musteriler.FirstOrDefault(m => m.TcKimlikNo == tc);
                if (oda == null || musteri == null) return;

                if (durum == "Aktif" && db.Rezervasyonlar.Any(r => r.OdaId == oda.Id && r.Durum == "Aktif"))
                    return;
                if (durum == "Tamamlandı" && db.Rezervasyonlar.Any(r => r.OdaId == oda.Id && r.MusteriId == musteri.Id))
                    return;

                int gun = Math.Max(1, bitisGunFarki - baslangicGunFarki);
                db.Rezervasyonlar.Add(new Rezervasyon
                {
                    OdaId = oda.Id,
                    MusteriId = musteri.Id,
                    GirisTarihi = DateTime.Today.AddDays(baslangicGunFarki),
                    CikisTarihi = DateTime.Today.AddDays(bitisGunFarki),
                    ToplamUcret = oda.GecelikFiyat * gun,
                    Durum = durum,
                    MusteriYorumu = yorum
                });
            }

            RezEkleYoksa("102", "12345678901", -1, 2, "Aktif", "");
            RezEkleYoksa("106", "41000000001", 0, 3, "Aktif", "");
            RezEkleYoksa("109", "41000000003", -1, 4, "Aktif", "");
            RezEkleYoksa("206", "41000000004", 0, 2, "Aktif", "");
            RezEkleYoksa("208", "41000000002", -2, 1, "Aktif", "");
            RezEkleYoksa("306", "41000000007", 0, 3, "Aktif", "");
            RezEkleYoksa("309", "41000000008", -1, 2, "Aktif", "");
            RezEkleYoksa("406", "41000000005", -1, 4, "Aktif", "");
            RezEkleYoksa("410", "41000000006", 0, 5, "Aktif", "");

            RezEkleYoksa("201", "23456789012", -5, -3, "Tamamlandı", "Oda manzarası harikaydı fakat koridor akşamları biraz gürültülüydü.");
            RezEkleYoksa("301", "41000000005", -8, -5, "Tamamlandı", "SeMeDi Otel personeli çok ilgiliydi, jakuzili suit tertemizdi!");
            RezEkleYoksa("202", "41000000003", -10, -7, "Tamamlandı", "Çocuklu aileler için çok rahat bir otel, kahvaltı çeşitleri artırılabilir.");

            db.SaveChanges();
        }
    }
}