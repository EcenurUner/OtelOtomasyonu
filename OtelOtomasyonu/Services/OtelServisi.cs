using Microsoft.EntityFrameworkCore;
using OtelOtomasyonu.Data;
using OtelOtomasyonu.Models;

namespace OtelOtomasyonu.Services
{
    public class OtelServisi
    {
        
        public Kullanici? GirisYap(string kullaniciAdi, string sifre)
        {
            using var db = new OtelDbContext();
            return db.Kullanicilar
                .AsNoTracking()
                .FirstOrDefault(k => k.KullaniciAdi == kullaniciAdi.Trim() && k.Sifre == sifre);
        }

        
        public Dictionary<string, int> OdaDurumOzetiGetir()
        {
            using var db = new OtelDbContext();
            var odalar = db.Odalar.AsNoTracking().ToList();

            return new Dictionary<string, int>
            {
                ["Toplam"] = odalar.Count,
                ["Boş"] = odalar.Count(o => o.Durum == "Boş"),
                ["Dolu"] = odalar.Count(o => o.Durum == "Dolu"),
                ["Temizlikte"] = odalar.Count(o => o.Durum == "Temizlikte")
            };
        }

        
        public List<Rezervasyon> RezervasyonlariGetir()
        {
            using var db = new OtelDbContext();
            return db.Rezervasyonlar
                .Include(r => r.Oda)
                .Include(r => r.Musteri)
                .AsNoTracking()
                .OrderByDescending(r => r.Id)
                .ToList();
        }

        
        public void RezervasyonOlustur(int musteriId, int odaId, DateTime giris, DateTime cikis)
        {
            if (cikis.Date <= giris.Date)
                throw new ArgumentException("Çıkış tarihi, giriş tarihinden en az 1 gün sonra olmalıdır.");

            using var db = new OtelDbContext();
            var oda = db.Odalar.Find(odaId) ?? throw new Exception("Seçilen oda bulunamadı.");

            if (oda.Durum != "Boş")
                throw new InvalidOperationException($"Oda {oda.OdaNo} şu anda '{oda.Durum}' durumunda olduğu için rezervasyon yapılamaz.");

            int gun = (cikis.Date - giris.Date).Days;
            var yeniRez = new Rezervasyon
            {
                MusteriId = musteriId,
                OdaId = odaId,
                GirisTarihi = giris.Date,
                CikisTarihi = cikis.Date,
                ToplamUcret = gun * oda.GecelikFiyat,
                Durum = "Aktif"
            };

            oda.Durum = "Dolu";
            db.Rezervasyonlar.Add(yeniRez);
            db.SaveChanges();
        }

        
        public void RezervasyonDurumGuncelle(int rezervasyonId, string yeniDurum, string? musteriYorumu = null)
        {
            using var db = new OtelDbContext();
            var rez = db.Rezervasyonlar.Include(r => r.Oda).FirstOrDefault(r => r.Id == rezervasyonId)
                ?? throw new Exception("Rezervasyon bulunamadı.");

            rez.Durum = yeniDurum;
            if (!string.IsNullOrWhiteSpace(musteriYorumu))
                rez.MusteriYorumu = musteriYorumu.Trim();

            if (rez.Oda != null)
            {
                if (yeniDurum == "Tamamlandı")
                    rez.Oda.Durum = "Temizlikte";
                else if (yeniDurum == "İptal")
                    rez.Oda.Durum = "Boş";
            }

            db.SaveChanges();
        }
    }
}
