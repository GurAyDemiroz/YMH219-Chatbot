using System.Text.Json.Serialization;

namespace YMH219_Chatbot;

// Konuşmadaki bir mesaj. Rol: "user" (kullanıcı), "assistant" (bot) ya da "system" (sistem talimatı)
public class Mesaj
{
    [JsonPropertyName("role")]
    public string Rol { get; set; }

    [JsonPropertyName("content")]
    public string Icerik { get; set; }

    public Mesaj(string rol, string icerik)
    {
        this.Rol = rol;
        this.Icerik = icerik;
    }
}
