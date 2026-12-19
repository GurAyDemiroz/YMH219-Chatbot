using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot;

public class ChatServisi
{
    private HttpClient istemci;

    public string Model { get; set; } = "gemma4:e4b-it-qat";

    public ChatServisi()
    {
        istemci = new HttpClient();
        istemci.BaseAddress = new Uri("http://localhost:11434/");
        // Model ilk mesajda belleğe yükleniyor, yavaş bilgisayarda uzun sürebilir
        istemci.Timeout = TimeSpan.FromMinutes(5);
    }

    public async Task<string> MesajGonderAsync(string metin)
    {
        OllamaIstek istek = new OllamaIstek();
        istek.Model = Model;
        istek.Mesajlar.Add(new Mesaj("user", metin));

        string json = JsonSerializer.Serialize(istek);
        StringContent govde = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage yanit = await istemci.PostAsync("api/chat", govde);
        yanit.EnsureSuccessStatusCode();

        string yanitJson = await yanit.Content.ReadAsStringAsync();
        OllamaCevap? cevap = JsonSerializer.Deserialize<OllamaCevap>(yanitJson);
        if (cevap == null || cevap.Mesaj == null)
        {
            throw new Exception("Modelden beklenmeyen bir yanıt geldi.");
        }
        return cevap.Mesaj.Icerik.Trim();
    }
}
