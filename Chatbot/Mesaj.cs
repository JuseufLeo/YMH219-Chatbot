using System.Text.Json.Serialization;

namespace Chatbot
{
    /// <summary>
    /// Sohbetteki tek bir mesaj. Rol: "user" (kullanıcı), "assistant" (bot) veya "system" (talimat).
    /// Rol ve İçerik alanları Ollama API'sinin beklediği adlarla ("role", "content") serileştirilir.
    /// </summary>
    public class Mesaj
    {
        public const string Kullanici = "user";
        public const string Bot = "assistant";
        public const string Sistem = "system";

        [JsonPropertyName("role")]
        public string Rol { get; set; } = "";

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = "";

        /// <summary>Mesajın zamanı; API'ye gönderilmez, sadece dosyaya kaydedilir.</summary>
        [JsonPropertyName("time")]
        public DateTime Zaman { get; set; } = DateTime.Now;

        public Mesaj() { }   // JSON için

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
            Zaman = DateTime.Now;
        }
    }
}
