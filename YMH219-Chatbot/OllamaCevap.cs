using System.Text.Json.Serialization;

namespace YMH219_Chatbot;

// /api/chat adresinden gelen JSON'un kullandığımız kısmı
public class OllamaCevap
{
    [JsonPropertyName("message")]
    public Mesaj? Mesaj { get; set; }

    // Yalnız hata olduğunda dolu geliyor, örnek: {"error":"model 'abc' not found"}
    [JsonPropertyName("error")]
    public string? Hata { get; set; }
}
