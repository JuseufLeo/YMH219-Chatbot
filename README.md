# LLM ile Sohbet Botu (Chatbot) — YMH219

Bilgisayarda **yerel** çalışan bir büyük dil modeline (LLM) **Ollama** üzerinden bağlanıp kullanıcıyla Türkçe sohbet eden Windows Forms uygulaması. Mesajlar **HttpClient** ile **asenkron** (`async`/`await`) **POST** isteği olarak gönderilir, istek gövdesi ve cevap **JSON** olarak `System.Text.Json` ile hazırlanır/çözümlenir. Konuşma geçmişi bir koleksiyonda tutulur ve her istekte modele gönderilir; böylece bot önceki mesajların **bağlamını** hatırlar. Sohbet mantığının tamamı `ChatServisi` sınıfındadır.

Bu proje **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında hazırlanmıştır.

**Öğrenci:** Yusuf Aslan — **Numara:** 250541068

## Ekran Görüntüleri

| Bağlamı koruyan sohbet | Ollama kapalıyken hata mesajı |
|---|---|
| ![Sohbet](screenshots/01-sohbet-baglam.png) | ![Ollama kapalı](screenshots/02-ollama-kapali.png) |

Birinci görüntüde kullanıcı önce adını ve bölümünü söylüyor; ikinci soruda bot bu bilgileri önceki mesajdan hatırlayarak cevap veriyor. İkinci görüntü Ollama kapatılıp uygulama açıldığında alınmıştır: uygulama çökmez, anlaşılır bir hata mesajı gösterir.

## Model Tercihi: Yerel Ollama

- **Ollama** (https://ollama.com) ücretsizdir, model bilgisayarda çalışır, **API anahtarı gerekmez** ve sohbetler internete gönderilmez.
- Testlerde **aya-expanse:8b** modeli kullanılmıştır (Türkçede başarılı, çok dilli bir model). Uygulama Ollama'da yüklü tüm modelleri listeler; istenen model seçilebilir.
- Kullanılan uç noktalar:
  - `GET  http://localhost:11434/api/tags` — yüklü modelleri listeler
  - `POST http://localhost:11434/api/chat` — gövde: `{ "model": "...", "stream": false, "messages": [ { "role": "system|user|assistant", "content": "..." } ] }`
  - Cevap: `{ "message": { "role": "assistant", "content": "..." } }`
- Bulut tabanlı bir API'ye geçilirse anahtar koda yazılmamalı; `.gitignore`'da hariç tutulan `appsettings.local.json` / `.env` gibi yerel bir dosyada saklanmalıdır.

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `HttpClient` ile POST isteği (`PostAsJsonAsync`), `async` / `await`, `CancellationToken` ile iptal
- `System.Text.Json` (`JsonDocument`, `JsonSerializer`, `[JsonPropertyName]`)
- `List<Mesaj>` ile konuşma geçmişi (bağlam yönetimi)
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. **Ollama'yı kurun:** https://ollama.com/download adresinden indirip kurun.
2. **Bir model indirin** (komut satırında), örneğin:
   ```bash
   ollama pull aya-expanse:8b     # Türkçe için önerilir (~5 GB)
   ollama pull llama3.2           # daha küçük ve hızlı (~2 GB)
   ```
3. Ollama'nın açık olduğundan emin olun (görev çubuğunda simgesi görünür).
4. Depoyu indirin ve `YMH219-Chatbot.slnx` dosyasını **Visual Studio 2026** ile açın (.NET 10 SDK gerekir):
   ```bash
   git clone https://github.com/JuseufLeo/YMH219-Chatbot.git
   ```
5. Yeşil **▶ Chatbot** düğmesine basın (veya `F5`). Komut satırından: `dotnet run --project Chatbot`

## Kullanım

1. Üstten **Model**'i seçin (açılışta otomatik doldurulur; Ollama'yı sonradan açtıysanız **↻ Yenile**).
2. **Bot rolü** listesinden hazır bir rol seçin (yardımsever asistan, NTP ders asistanı, İngilizce öğretmeni) veya kendi talimatınızı yazın.
3. Mesajı yazıp **Gönder**'e veya **Enter**'a basın (**Shift+Enter** yeni satır). Model cevap üretirken ilerleme çubuğu döner, **İptal** ile istek durdurulabilir.
4. **🧹 Geçmişi Temizle** yeni bir sohbet başlatır (bot önceki mesajları unutur).
5. **💾 Sohbeti Kaydet** sohbeti JSON dosyasına yazar; **📂 Sohbet Yükle** kaydedilmiş sohbeti geri yükler ve bot o bağlamla devam eder.

## Özellikler

- Mesaj gönderme ve botun cevabını renkli başlık + saatle gösterme
- **Bağlam yönetimi:** tüm konuşma geçmişi her istekte modele gönderilir; bağlamdaki mesaj sayısı ekranda görünür
- **Bot rolü / sistem talimatı** (ör. ders asistanı)
- **Model seçimi** (Ollama'daki modeller otomatik listelenir)
- **Geçmişi temizleme**, sohbeti **JSON dosyasına kaydetme ve yükleme**
- Asenkron istek: arayüz donmaz, ilerleme çubuğu, iptal, cevap süresi
- Renkli durum şeridi: hazır (gri), cevap bekleniyor (turuncu), tamamlandı (yeşil), hata (kırmızı)

## Hata Yönetimi

| Durum | Davranış |
|---|---|
| Ollama kapalı / adrese ulaşılamıyor | "Ollama'ya bağlanılamadı (http://localhost:11434/). Ollama uygulamasının açık olduğundan emin olup tekrar deneyin." (`HttpRequestException` → `ChatServisiHatasi`) |
| Seçilen model yüklü değil (404) | "'model' modeli bulunamadı. Komut satırında 'ollama pull model' ile indirin." |
| Model 3 dakikada cevap vermez | Zaman aşımı mesajı, daha küçük model önerisi |
| Beklenmeyen / bozuk JSON cevap | "Modelden beklenmeyen bir cevap geldi." (`JsonException` → `ChatServisiHatasi`) |
| Boş mesaj, model seçilmemiş | İstek gönderilmez, turuncu uyarı |
| Bozuk sohbet dosyası yüklenirse | "Sohbet dosyası bozuk veya bu uygulamaya ait değil." |
| Kullanıcı İptal'e basar | İstek durur, mesaj geçmişe eklenmez ve kutuya geri konur |

Başarısız bir istekte kullanıcının mesajı geçmişten geri alınır; böylece bağlam bozulmaz. Tüm durumlarda uygulama çalışmaya devam eder.

## Proje Yapısı (Sınıflar)

| Dosya | Görevi |
|---|---|
| `ChatServisi.cs` | Konuşma geçmişi, sistem talimatı, model seçimi; Ollama'ya istek gönderme, JSON çözümleme, hata çevirme, sohbeti kaydetme/yükleme (arayüzden bağımsız) |
| `Mesaj.cs` | Tek bir mesaj: rol (user/assistant/system), içerik, zaman |
| `ChatServisiHatasi.cs` | Kullanıcıya gösterilebilecek mesaj taşıyan özel istisna sınıfı |
| `MainForm.cs` | Arayüz: model/rol seçimi, sohbet alanı, gönder/iptal, durum, geçmiş düğmeleri |

## Bilinen Sınırlamalar / Geliştirme Notları

- Model bilgisayarın işlemcisinde çalıştığı için ilk cevap ve uzun cevaplar birkaç saniye ile bir dakika arası sürebilir (testlerde 1–30 sn).
- Cevap tek parça gelir (`stream: false`); kelime kelime akış (streaming) eklenmedi.
- Geçmiş uzadıkça her istek büyür; çok uzun sohbetlerde modelin bağlam sınırı aşılabilir. Bu durumda **Geçmişi Temizle** kullanılmalıdır.
- Cevaplar düz metin olarak gösterilir; Markdown biçimlendirmesi (ör. `**kalın**`) işlenmez.
- Uygulama yalnızca eğitsel amaçlıdır; modelin verdiği bilgiler hatalı olabilir, kontrol edilmelidir.
