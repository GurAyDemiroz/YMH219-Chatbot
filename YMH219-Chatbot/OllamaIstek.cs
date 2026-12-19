using System.Text.Json.Serialization;

namespace YMH219_Chatbot;

// /api/chat adresine gönderilen JSON'un karşılığı
public class OllamaIstek
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "";

    [JsonPropertyName("messages")]
    public List<Mesaj> Mesajlar { get; set; } = new List<Mesaj>();

    // false: yanıt parça parça değil, tamamlanınca tek seferde gelsin
    [JsonPropertyName("stream")]
    public bool ParcaParca { get; set; } = false;
}
