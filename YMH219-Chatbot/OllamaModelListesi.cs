using System.Text.Json.Serialization;

namespace YMH219_Chatbot;

// /api/tags adresinden gelen JSON'un kullandığımız kısmı (bilgisayarda yüklü modeller)
public class OllamaModelListesi
{
    [JsonPropertyName("models")]
    public List<OllamaModel> Modeller { get; set; } = new List<OllamaModel>();
}

public class OllamaModel
{
    [JsonPropertyName("name")]
    public string Ad { get; set; } = "";
}
