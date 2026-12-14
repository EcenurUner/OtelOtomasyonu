using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OtelOtomasyonu.Data;

namespace OtelOtomasyonu.Services
{
    public class YapayZekaServisi
    {
        private static readonly string AnahtarDosyasi =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gemini_key.txt");

        public string ApiAnahtariGetir()
        {
            if (File.Exists(AnahtarDosyasi))
                return File.ReadAllText(AnahtarDosyasi).Trim();

            return Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
        }

        public void ApiAnahtariKaydet(string apiKey)
        {
            File.WriteAllText(AnahtarDosyasi, apiKey.Trim());
        }

        public async Task<string> OdaOnerisiAlAsync(string musteriIstegi)
        {
            using var db = new OtelDbContext();
            var bosOdalar = db.Odalar
                .AsNoTracking()
                .Where(o => o.Durum == "Boş")
                .ToList()
                .OrderBy(o => o.GecelikFiyat)
                .Select(o => $"- Oda {o.OdaNo} (Kat {o.Kat}, {o.OdaTipi}, {o.GecelikFiyat:N0} TL/gece): {o.Aciklama}")
                .ToList();

            if (bosOdalar.Count == 0)
                return "Şu anda otelde hiç boş oda bulunmamaktadır.";

            string prompt =
                "Sen profesyonel ve kibar bir otel resepsiyon asistanısın. Cevabını Türkçe, kısa ve net yaz.\n\n" +
                "Otelimizdeki şu an BOŞ olan odalar:\n" +
                string.Join("\n", bosOdalar) + "\n\n" +
                $"Müşterinin talebi: {musteriIstegi}\n\n" +
                "Görev: Yukarıdaki boş odalar arasından en uygun 1 veya 2 odayı öner, oda numarasını, fiyatını ve neden uygun olduğunu 3-4 cümleyle açıkla.";

            return await GeminiyeSorAsync(prompt);
        }

        public async Task<string> YorumlariOzetleAsync()
        {
            using var db = new OtelDbContext();
            var yorumlar = db.Rezervasyonlar
                .Include(r => r.Oda)
                .AsNoTracking()
                .Where(r => !string.IsNullOrWhiteSpace(r.MusteriYorumu))
                .Select(r => $"- Oda {(r.Oda != null ? r.Oda.OdaNo : "?")}: \"{r.MusteriYorumu}\"")
                .ToList();

            if (yorumlar.Count == 0)
                return "Henüz kayıtlı müşteri yorumu bulunmuyor. Rezervasyonlar ekranından çıkış (Check-out) yaparken yorum ekleyebilirsiniz.";

            string prompt =
                "Sen bir otel yöneticisi asistanısın. Aşağıdaki müşteri çıkış yorumlarını Türkçe olarak analiz et.\n" +
                "1) Genel memnuniyet durumu\n2) Beğenilen noktalar\n3) Geliştirilmesi gereken noktalar\n" +
                "şeklinde kısa maddeler halinde özetle:\n\n" +
                string.Join("\n", yorumlar);

            return await GeminiyeSorAsync(prompt);
        }

        private async Task<string> GeminiyeSorAsync(string prompt)
        {
            string apiKey = ApiAnahtariGetir();
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Önce yukarıdaki kutuya Google Gemini API anahtarınızı girip Kaydet'e basın.");

            string[] modeller = { "gemini-2.5-flash-lite", "gemini-3.5-flash-lite", "gemini-flash-latest", "gemini-2.5-flash" };

            var govde = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };
            string jsonIstek = JsonSerializer.Serialize(govde);

            string sonHata = "";
            foreach (string model in modeller)
            {
                try
                {
                    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
                    string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
                    using var icerik = new StringContent(jsonIstek, Encoding.UTF8, "application/json");

                    var yanit = await client.PostAsync(url, icerik);
                    string yanitMetni = await yanit.Content.ReadAsStringAsync();

                    if (yanit.IsSuccessStatusCode)
                    {
                        using var doc = JsonDocument.Parse(yanitMetni);
                        var metin = doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString();
                        return metin ?? "Yanıt alınamadı.";
                    }

                    sonHata = yanitMetni;
                    if ((int)yanit.StatusCode == 400 || (int)yanit.StatusCode == 401 || (int)yanit.StatusCode == 403)
                        break;
                }
                catch (TaskCanceledException)
                {
                    sonHata = $"{model} zaman aşımına uğradı.";
                }
            }

            throw new Exception($"Gemini API hatası: {sonHata}");
        }
    }
}