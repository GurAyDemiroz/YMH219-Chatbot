# YMH219 - Chatbot (Ollama ile Sohbet Botu)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Bilgisayarda yerel çalışan Ollama üzerinden bir büyük dil modeline (LLM) bağlanan, konuşma geçmişini tutarak önceki mesajların bağlamını koruyan bir Windows Forms sohbet uygulaması geliştirilecek.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms (`net10.0-windows`)
- `HttpClient` ve `System.Text.Json` (.NET ile birlikte gelir, ek NuGet paketi yok)
- Ollama (yerel ve ücretsiz LLM sunucusu)

Model olarak yerel Ollama seçildi: ücretsiz, API anahtarı gerektirmiyor ve mesajlar bilgisayar dışına çıkmıyor.

## Kurulum ve Çalıştırma

1. Ollama'yı kurun: https://ollama.com/download
2. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-Chatbot.git
   ```
3. `YMH219-Chatbot.slnx` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli).
4. F5 ile çalıştırın. Komut satırından çalıştırmak için `dotnet run --project YMH219-Chatbot` yazmanız yeterli.

## Özellikler

Geliştirme devam ediyor. Föydeki asgari gereksinimler:

- [ ] Kullanıcı mesaj yazıp gönderebilecek, botun yanıtı arayüzde görünecek
- [ ] Konuşma geçmişi tutulacak, bot önceki mesajların bağlamını koruyacak
- [ ] Yerel bir model (Ollama) kullanılacak
- [ ] Servise erişilemediğinde anlaşılır bir hata mesajı gösterilecek, uygulama çökmeyecek
- [ ] Sohbet mantığı ayrı bir servis sınıfında (`ChatServisi`) olacak

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
