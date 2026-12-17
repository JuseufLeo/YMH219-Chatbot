using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Chatbot
{
    /// <summary>
    /// Bilgisayarda yerel çalışan Ollama'daki bir dil modeliyle (LLM) sohbeti yönetir.
    /// - Konuşma geçmişini List&lt;Mesaj&gt; içinde tutar; her istekte tüm geçmiş gönderildiği için
    ///   model önceki mesajların bağlamını hatırlar.
    /// - HttpClient ile /api/chat adresine JSON gövdeli POST isteği gönderir (async/await).
    /// - Hataları ChatServisiHatasi'na çevirir; arayüz yalnızca bu sınıfı kullanır.
    /// </summary>
    public class ChatServisi : IDisposable
    {
        public const string VarsayilanAdres = "http://localhost:11434";

        private static readonly JsonSerializerOptions DosyaAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe karakterler okunur kalsın
        };

        private readonly HttpClient http;
        private readonly List<Mesaj> gecmis = new List<Mesaj>();

        /// <summary>Kullanılacak modelin adı (ör. "aya-expanse:latest").</summary>
        public string Model { get; set; } = "";

        /// <summary>Bota verilen rol/talimat; her isteğin başına "system" mesajı olarak eklenir.</summary>
        public string SistemTalimati { get; set; } = "";

        /// <summary>Konuşma geçmişi (sadece okunabilir).</summary>
        public IReadOnlyList<Mesaj> Gecmis => gecmis;

        public ChatServisi(string adres = VarsayilanAdres)
        {
            // CPU'da çalışan modeller uzun cevaplarda yavaş olabileceği için süre geniş tutuldu
            http = new HttpClient { BaseAddress = new Uri(adres), Timeout = TimeSpan.FromMinutes(3) };
        }

        // ---------- Modeller ----------

        /// <summary>Ollama'da yüklü modellerin adlarını getirir (GET /api/tags).</summary>
        public async Task<List<string>> ModelleriGetirAsync(CancellationToken token = default)
        {
            string json = await IstekGonderAsync(() => http.GetAsync("/api/tags", token), token);
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                return belge.RootElement.GetProperty("models").EnumerateArray()
                    .Select(m => m.GetProperty("name").GetString())
                    .Where(ad => !string.IsNullOrWhiteSpace(ad))
                    .OrderBy(ad => ad)
                    .ToList();
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new ChatServisiHatasi("Model listesi okunamadı: servisten beklenmeyen bir cevap geldi.", ex);
            }
        }

        // ---------- Sohbet ----------

        /// <summary>
        /// Kullanıcının mesajını geçmişe ekler, tüm geçmişi modele gönderir ve botun cevabını döndürür.
        /// İstek başarısız olursa kullanıcının mesajı geçmişten geri alınır (geçmiş tutarlı kalır).
        /// </summary>
        public async Task<string> GonderAsync(string metin, CancellationToken token = default)
        {
            metin = metin?.Trim() ?? "";
            if (metin.Length == 0)
                throw new ArgumentException("Boş mesaj gönderilemez.");
            if (string.IsNullOrWhiteSpace(Model))
                throw new ArgumentException("Önce bir model seçin.");

            var kullaniciMesaji = new Mesaj(Mesaj.Kullanici, metin);
            gecmis.Add(kullaniciMesaji);
            try
            {
                // İstek gövdesi: { model, stream:false, messages:[ {role, content}, ... ] }
                var mesajlar = new List<object>();
                if (!string.IsNullOrWhiteSpace(SistemTalimati))
                    mesajlar.Add(new { role = Mesaj.Sistem, content = SistemTalimati.Trim() });
                foreach (Mesaj m in gecmis)
                    mesajlar.Add(new { role = m.Rol, content = m.Icerik });
                var govde = new { model = Model, stream = false, messages = mesajlar };

                string json = await IstekGonderAsync(() => http.PostAsJsonAsync("/api/chat", govde, token), token);
                string cevap = CevabiCozumle(json);
                gecmis.Add(new Mesaj(Mesaj.Bot, cevap));
                return cevap;
            }
            catch
            {
                gecmis.Remove(kullaniciMesaji);   // başarısız istek geçmişte kalmasın
                throw;
            }
        }

        /// <summary>Ollama cevabından botun metnini alır: { "message": { "role": "assistant", "content": "..." } }</summary>
        private static string CevabiCozumle(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                string icerik = belge.RootElement.GetProperty("message").GetProperty("content").GetString()?.Trim();
                if (string.IsNullOrEmpty(icerik))
                    throw new ChatServisiHatasi("Model boş bir cevap döndürdü.");
                return icerik;
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new ChatServisiHatasi("Modelden beklenmeyen bir cevap geldi.", ex);
            }
        }

        /// <summary>İsteği gönderir; ağ, zaman aşımı ve HTTP hatalarını anlaşılır mesajlara çevirir.</summary>
        private async Task<string> IstekGonderAsync(Func<Task<HttpResponseMessage>> istek, CancellationToken token)
        {
            HttpResponseMessage cevap;
            try
            {
                cevap = await istek();
            }
            catch (HttpRequestException ex)
            {
                throw new ChatServisiHatasi(
                    $"Ollama'ya bağlanılamadı ({http.BaseAddress}). Ollama uygulamasının açık olduğundan emin olup tekrar deneyin.", ex);
            }
            catch (TaskCanceledException ex) when (!token.IsCancellationRequested)
            {
                throw new ChatServisiHatasi("Model 3 dakika içinde cevap vermedi. Daha kısa bir soru deneyin veya daha küçük bir model seçin.", ex);
            }

            using (cevap)
            {
                string govde = await cevap.Content.ReadAsStringAsync(token);
                if (cevap.IsSuccessStatusCode)
                    return govde;

                string ayrinti = HataAyrintisi(govde);
                if (cevap.StatusCode == HttpStatusCode.NotFound)
                    throw new ChatServisiHatasi($"'{Model}' modeli bulunamadı. Komut satırında 'ollama pull {Model}' ile indirin. {ayrinti}");
                throw new ChatServisiHatasi($"Servis hata döndürdü: {(int)cevap.StatusCode} {cevap.ReasonPhrase}. {ayrinti}");
            }
        }

        private static string HataAyrintisi(string govde)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(govde);
                return belge.RootElement.TryGetProperty("error", out JsonElement e) ? "(" + e.GetString() + ")" : "";
            }
            catch (JsonException)
            {
                return "";
            }
        }

        // ---------- Geçmiş ----------

        /// <summary>Konuşma geçmişini temizler; bot önceki mesajları unutur.</summary>
        public void GecmisiTemizle() => gecmis.Clear();

        /// <summary>Sohbeti (model, talimat ve mesajlar) JSON dosyasına kaydeder.</summary>
        public void Kaydet(string dosyaYolu)
        {
            var kayit = new SohbetKaydi { Model = Model, SistemTalimati = SistemTalimati, Mesajlar = gecmis.ToList() };
            File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(kayit, DosyaAyarlari), new UTF8Encoding(false));
        }

        /// <summary>Kaydedilmiş bir sohbeti yükler; bot bu mesajların bağlamıyla devam eder.</summary>
        public SohbetKaydi Yukle(string dosyaYolu)
        {
            SohbetKaydi kayit;
            try
            {
                kayit = JsonSerializer.Deserialize<SohbetKaydi>(File.ReadAllText(dosyaYolu, Encoding.UTF8), DosyaAyarlari);
            }
            catch (JsonException ex)
            {
                throw new ChatServisiHatasi("Sohbet dosyası bozuk veya bu uygulamaya ait değil.", ex);
            }
            if (kayit?.Mesajlar == null)
                throw new ChatServisiHatasi("Sohbet dosyasında mesaj bulunamadı.");

            gecmis.Clear();
            gecmis.AddRange(kayit.Mesajlar.Where(m => m != null &&
                (m.Rol == Mesaj.Kullanici || m.Rol == Mesaj.Bot) && !string.IsNullOrWhiteSpace(m.Icerik)));
            SistemTalimati = kayit.SistemTalimati ?? "";
            return kayit;
        }

        public void Dispose() => http.Dispose();
    }

    /// <summary>Dosyaya kaydedilen sohbetin biçimi.</summary>
    public class SohbetKaydi
    {
        public string Model { get; set; } = "";
        public string SistemTalimati { get; set; } = "";
        public List<Mesaj> Mesajlar { get; set; } = new List<Mesaj>();
    }
}
