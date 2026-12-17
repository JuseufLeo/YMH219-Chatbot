namespace Chatbot
{
    /// <summary>
    /// Model servisine ulaşılamadığında veya servis hata döndürdüğünde fırlatılır.
    /// Message özelliği kullanıcıya doğrudan gösterilebilecek anlaşılır bir açıklamadır.
    /// </summary>
    public class ChatServisiHatasi : Exception
    {
        public ChatServisiHatasi(string mesaj) : base(mesaj) { }
        public ChatServisiHatasi(string mesaj, Exception ic) : base(mesaj, ic) { }
    }
}
