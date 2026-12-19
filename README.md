# YMH219 - Chatbot (Ollama ile Sohbet Botu)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Bilgisayarda yerel çalışan Ollama üzerinden bir büyük dil modeline (LLM) bağlanan, konuşma geçmişini tutarak önceki mesajların bağlamını koruyan bir Windows Forms sohbet uygulaması.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms (`net10.0-windows`)
- `HttpClient` ve `System.Text.Json` (.NET ile birlikte gelir, ek NuGet paketi yok)
- Ollama (yerel ve ücretsiz LLM sunucusu)

Model olarak yerel Ollama seçildi: ücretsiz, API anahtarı gerektirmiyor ve mesajlar bilgisayar dışına çıkmıyor.

## Kurulum ve Çalıştırma

1. Ollama'yı kurun: https://ollama.com/download
2. Komut satırında modeli indirin (yaklaşık 6 GB):
   ```
   ollama pull gemma4:e4b-it-qat
   ```
3. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-Chatbot.git
   ```
4. `YMH219-Chatbot.slnx` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli).
5. F5 ile çalıştırın. Komut satırından çalıştırmak için `dotnet run --project YMH219-Chatbot` yazmanız yeterli.

## Proje Yapısı

- `ChatServisi.cs`: Ollama'ya istek atan ve cevabı okuyan sınıf (`MesajGonderAsync`, `ModelleriGetirAsync`), konuşma geçmişi de burada (`Temizle`, `Kaydet`, `Ac`)
- `Mesaj.cs`: konuşmadaki bir mesaj (rol ve içerik)
- `OllamaIstek.cs`, `OllamaCevap.cs`, `OllamaModelListesi.cs`: API'ye giden ve API'den gelen JSON'un C# karşılığı
- `BotRolu.cs`: botun rolü ve o rolün sistem talimatı
- `ChatHatasi.cs`: kullanıcıya gösterilecek hata mesajını taşıyan istisna sınıfı
- `Form1.cs`: form olayları (gönder, model ve rol seçimi, temizle, aç, kaydet)

## Özellikler

Föydeki asgari gereksinimler:

- [x] Kullanıcı mesaj yazıp gönderebiliyor, botun yanıtı arayüzde görünüyor
- [x] Konuşma geçmişi tutuluyor, bot önceki mesajların bağlamını koruyor
- [x] Yerel bir model (Ollama) kullanılıyor
- [x] Servise erişilemediğinde anlaşılır bir hata mesajı gösteriliyor, uygulama çökmüyor
- [x] Sohbet mantığı ayrı bir servis sınıfında (`ChatServisi`)

İsteğe bağlı geliştirmelerden bota rol verme, model seçme, geçmişi temizleme ve sohbeti dosyaya kaydetme/okuma yapıldı.

Ayrıntılar:

- `ChatServisi.MesajGonderAsync` Ollama'nın `/api/chat` adresine `HttpClient` ile POST isteği atar, gövdeyi ve cevabı `System.Text.Json` ile çevirir
- Konuşma geçmişi `List<Mesaj>` içinde tutulur ve her istekte modele yeniden gönderilir, bot önceki mesajları bu sayede hatırlar
- Model listesi Ollama'dan okunur (`/api/tags`), bilgisayarda yüklü modellerden biri seçilebilir
- Üç hazır rol var: Genel asistan, Ders asistanı, İngilizce öğretmeni. Seçilen rolün talimatı isteğe `system` mesajı olarak eklenir
- Temizle düğmesi onay sorup konuşmayı siler, bot önceki mesajları unutur
- Kaydet düğmesi konuşmayı JSON dosyasına yazar; Aç düğmesi dosyayı geri yükler ve konuşma kaldığı yerden devam eder
- Yanıt beklenirken


 Gönder düğmesi kapanır, alt çubukta "Bot yazıyor..." yazar, pencere donmaz
- Hatalar `ChatHatasi` sınıfıyla forma taşınır ve mesaj kutusunda gösterilir, uygulama kapanmaz:
  - Ollama kapalıysa: "Ollama'ya bağlanılamadı. Ollama'nın bu bilgisayarda açık olduğundan emin olup tekrar deneyin."
  - model yüklü değilse modeli indirecek `ollama pull` komutu
  - model 5 dakikada yanıt vermezse zaman aşımı mesajı
- Yanıtsız kalan mesaj geçmişe yazılmaz, yazı kutusuna geri döner; hata giderilince Gönder'e basmak yeterli


## Ekran Görüntüleri

Kaydedilen sohbet dosyadan açılıp devam edildi, bot önceki mesajları hatırlıyor:

![Sohbet](ekran-goruntuleri/sohbet.png)

İngilizce öğretmeni rolü seçiliyken:

![Rol seçimi](ekran-goruntuleri/rol.png)

Ollama kapalıyken mesaj gönderince:

![Bağlantı hatası](ekran-goruntuleri/baglanti-hatasi.png)

## Bilinen Sınırlamalar

- Yanıt hızı bilgisayara bağlı. Ekran kartı olmayan bir sanal makinede ilk yanıt 2 dakika sürdü, sonrakiler daha kısa.
- Yanıt tamamlanınca tek seferde geliyor, kelime kelime yazılmıyor.
- Bot kod yazınca metinde ``` işaretleri görünebiliyor.

## Öğrenci


- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
