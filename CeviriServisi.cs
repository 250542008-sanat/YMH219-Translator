using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TranslatorApp
{
    public class CeviriServisi
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        private const string ApiTemelAdres = "https://api.mymemory.translated.net/get";

        public static List<DilSecenegi> VarsayilanDilleriGetir()
        {
            return new List<DilSecenegi>
            {
                new DilSecenegi("tr", "Türkçe"),
                new DilSecenegi("en", "İngilizce"),
                new DilSecenegi("de", "Almanca"),
                new DilSecenegi("fr", "Fransızca"),
                new DilSecenegi("es", "İspanyolca"),
                new DilSecenegi("it", "İtalyanca"),
                new DilSecenegi("ru", "Rusça"),
                new DilSecenegi("ar", "Arapça")
            };
        }

        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

            if (metin.Length > 500)
                throw new ArgumentException("Ücretsiz API sınırı nedeniyle tek seferde en fazla 500 karakter çevrilebilir.");

            if (string.Equals(kaynakDil, hedefDil, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Kaynak dil ve hedef dil aynı olamaz.");

            string kodlanmisMetin = Uri.EscapeDataString(metin.Trim());
            string istekAdresi = $"{ApiTemelAdres}?q={kodlanmisMetin}&langpair={kaynakDil}|{hedefDil}";

            try
            {
                using HttpResponseMessage yanit = await _httpClient.GetAsync(istekAdresi);
                yanit.EnsureSuccessStatusCode();

                string jsonMetni = await yanit.Content.ReadAsStringAsync();
                return JsonCevabiniCozumle(jsonMetni);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException(
                    "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new InvalidOperationException(
                    "İstek zaman aşımına uğradı. Ağ bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    "Servisten gelen JSON yanıtı çözümlenemedi.", ex);
            }
        }

        private static string JsonCevabiniCozumle(string jsonMetni)
        {
            using JsonDocument belge = JsonDocument.Parse(jsonMetni);
            JsonElement kok = belge.RootElement;

            if (kok.TryGetProperty("responseStatus", out JsonElement durumAlani))
            {
                int durumKodu = durumAlani.ValueKind == JsonValueKind.Number
                    ? durumAlani.GetInt32()
                    : (int.TryParse(durumAlani.GetString(), out int parsed) ? parsed : 200);

                if (durumKodu != 200)
                {
                    string detay = kok.TryGetProperty("responseDetails", out JsonElement detayAlani)
                        ? detayAlani.GetString() ?? "Bilinmeyen servis hatası."
                        : "Çeviri servisi hata döndürdü.";

                    throw new InvalidOperationException($"API Hatası ({durumKodu}): {detay}");
                }
            }

            if (kok.TryGetProperty("responseData", out JsonElement veriAlani) &&
                veriAlani.TryGetProperty("translatedText", out JsonElement ceviriAlani))
            {
                string hamCeviri = ceviriAlani.GetString() ?? string.Empty;
                return WebUtility.HtmlDecode(hamCeviri);
            }

            throw new InvalidOperationException("API yanıtında çeviri metni bulunamadı.");
        }
    }
}
