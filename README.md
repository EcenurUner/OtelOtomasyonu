# SeMeDi Otel Otomasyonu

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü **YMH219 – Nesne Tabanlı Programlama** dersi kapsamında geliştirilen masaüstü otel yönetim uygulaması.

## Özellikler
- **Personel Girişi:** Veritabanı doğrulamalı giriş ekranı (`admin` / `1234` demo hesabı).
- **Ana Panel (Dashboard):** 4 kat ve 40 oda için canlı Boş / Dolu / Temizlikte sayıları, doluluk oranı ve toplam gelir özeti.
- **Oda Yönetimi (`UcOdalar`):** Oda ekleme, güncelleme, silme, canlı arama, durum renklendirme ve tek tıkla *Temizlendi (Boş Yap)* işlemi.
- **Müşteri Yönetimi (`UcMusteriler`):** Müşteri kayıtları, TC Kimlik No kapsülleme doğrulaması ve canlı arama.
- **Rezervasyon & Check-out (`UcRezervasyonlar`):** Tarih aralığına göre rezervasyon, otomatik ücret hesaplama, check-out yorumu alma, iptal ve Excel/PDF dışa aktarma.
- **Yapay Zeka Resepsiyon Asistanı (`UcYapayZeka`):** Google Gemini API üzerinden boş odalara göre oda önerisi ve çıkış yorumlarının özeti.

## Kullanılan Teknolojiler
- **Dil / Çatı:** C# (.NET 8)
- **Arayüz:** DevExpress WinForms UI (v26.1)
- **Veritabanı / ORM:** SQLite (`otel.db`) ve Entity Framework Core
- **Yapay Zeka:** Google Gemini REST API (`HttpClient`, `System.Text.Json`)
- **Geliştirme Ortamı:** Visual Studio 2026

## Proje Yapısı
- `OtelOtomasyonu/Data/` — Veritabanı bağlamı (`OtelDbContext`)
- `OtelOtomasyonu/Models/` — Varlık sınıfları (`BaseEntity`, `Kullanici`, `Musteri`, `Oda`, `Rezervasyon`)
- `OtelOtomasyonu/Interfaces/` — Arayüzler (`IRepository<T>`)
- `OtelOtomasyonu/Services/` — Repository ve iş servisleri (`GenericRepository<T>`, `OtelServisi`, `YapayZekaServisi`)
- `OtelOtomasyonu/Forms/` — Giriş, ana panel ve kullanıcı kontrolleri
- `SeMeDi-Otel-Otomasyonu-Rapor.pdf` — Proje raporu

## Çalıştırma ve Yapılandırma
Visual Studio olmadan doğrudan çalıştırmak için **Releases** bölümünden win-x64.zip dosyasını indirip OtelOtomasyonu.exe'yi başlatabilirsiniz.
1. Depoyu klonla veya indir ve `OtelOtomasyonu.slnx` dosyasını Visual Studio 2026 ile aç.
2. Projeyi derle (`Debug` veya `Release`). İlk çalıştırmada `otel.db` otomatik oluşturulur.
3. `admin` / `1234` bilgileriyle giriş yap.
4. Yapay Zeka sekmesi için Google AI Studio'dan aldığın API anahtarını girip **Anahtarı Kaydet** butonuna bas (anahtar yerel makinede saklanır; repoya eklenmez).

## Proje Raporu
Detaylı dokümantasyon, UML diyagramları ve ekran görüntüleri için [SeMeDi-Otel-Otomasyonu-Rapor.pdf](SeMeDi-Otel-Otomasyonu-Rapor.pdf) dosyasına bakabilirsin.

## Geliştirici
- **Ecenur Üner** (250541078)
- **Proje Yürütücüleri:** Dr. Öğr. Üyesi V. Cem Baydoğan, Arş. Gör. Beyzanur Durmuş
