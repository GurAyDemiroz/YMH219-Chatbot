using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_Chatbot;

public class ChatServisi
{
    private const string BaglantiHatasi = "Ollama'ya bağlanılamadı. Ollama'nın bu bilgisayarda açık olduğundan emin olup tekrar deneyin.";

    private HttpClient istemci;
    private List<Mesaj> gecmis = new List<Mesaj>();

    public string Model { get; set; } = "";
    public string SistemTalimati { get; set; } = "";

    public IReadOnlyList<Mesaj> Gecmis
    {
        get { return gecmis; }
    }

    public ChatServisi()
    {
        istemci = new HttpClient();
        istemci.BaseAddress = new Uri("http://localhost:11434/");
        // Model ilk mesajda belleğe yükleniyor, yavaş bilgisayarda uzun sürebilir
        istemci.Timeout = TimeSpan.FromMinutes(5);
    }

    public async Task<List<string>> ModelleriGetirAsync()
    {
        try
        {
            string json = await istemci.GetStringAsync("api/tags");
            OllamaModelListesi? liste = JsonSerializer.Deserialize<OllamaModelListesi>(json);

            List<string> adlar = new List<string>();
            if (liste != null)
            {
                foreach (OllamaModel model in liste.Modeller)
                {
                    adlar.Add(model.Ad);
                }
            }
            return adlar;
        }
        catch (HttpRequestException)
        {
            throw new ChatHatasi(BaglantiHatasi);
        }
        catch (TaskCanceledException)
        {
            throw new ChatHatasi(BaglantiHatasi);
        }
        catch (JsonException)
        {
            throw new ChatHatasi("Ollama'dan gelen model listesi okunamadı.");
        }
    }

    public async Task<string> MesajGonderAsync(string metin)
    {
        OllamaIstek istek = new OllamaIstek();
        istek.Model = Model;

        // Talimat geçmişe yazılmıyor, rol konuşmanın ortasında da değiştirilebilsin
        if (SistemTalimati != "")
        {
            istek.Mesajlar.Add(new Mesaj("system", SistemTalimati));
        }

        // Model önceki mesajları kendisi hatırlamıyor, her istekte bütün konuşma gönderiliyor
        Mesaj soru = new Mesaj("user", metin);
        istek.Mesajlar.AddRange(gecmis);
        istek.Mesajlar.Add(soru);

        OllamaCevap cevap = await IstekGonderAsync(istek);
        if (cevap.Mesaj == null || string.IsNullOrWhiteSpace(cevap.Mesaj.Icerik))
        {
            throw new ChatHatasi("Model boş bir yanıt gönderdi. Mesajı tekrar göndermeyi deneyin.");
        }

        // Yanıt alınamazsa soru da geçmişe girmesin diye ikisi birlikte ekleniyor
        Mesaj botMesaji = new Mesaj("assistant", cevap.Mesaj.Icerik.Trim());
        gecmis.Add(soru);
        gecmis.Add(botMesaji);
        return botMesaji.Icerik;
    }

    public void Temizle()
    {
        gecmis.Clear();
    }

    public void Kaydet(string dosyaYolu)
    {
        JsonSerializerOptions ayarlar = new JsonSerializerOptions();
        ayarlar.WriteIndented = true;
        // Türkçe harfler \u0131 gibi kodlarla değil, olduğu gibi yazılsın
        ayarlar.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

        File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(gecmis, ayarlar));
    }

    public void Ac(string dosyaYolu)
    {
        List<Mesaj>? mesajlar;
        try
        {
            mesajlar = JsonSerializer.Deserialize<List<Mesaj>>(File.ReadAllText(dosyaYolu));
        }
        catch (JsonException)
        {
            throw new ChatHatasi("Bu dosya bir sohbet dosyası değil.");
        }

        if (mesajlar == null || mesajlar.Count == 0)
        {
            throw new ChatHatasi("Dosyada mesaj yok.");
        }
        // Başka bir JSON dosyası seçilirse eldeki konuşma bozulmasın
        foreach (Mesaj mesaj in mesajlar)
        {
            if (mesaj == null || mesaj.Icerik == null || (mesaj.Rol != "user" && mesaj.Rol != "assistant"))
            {
                throw new ChatHatasi("Bu dosya bir sohbet dosyası değil.");
            }
        }
        gecmis = mesajlar;
    }

    private async Task<OllamaCevap> IstekGonderAsync(OllamaIstek istek)
    {
        string json = JsonSerializer.Serialize(istek);
        StringContent govde = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage yanit = await istemci.PostAsync("api/chat", govde);
            string yanitJson = await yanit.Content.ReadAsStringAsync();

            if (yanit.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ChatHatasi(istek.Model + " modeli bu bilgisayarda yüklü değil. Komut satırında şunu çalıştırın:\n\nollama pull " + istek.Model);
            }

            OllamaCevap? cevap = JsonSerializer.Deserialize<OllamaCevap>(yanitJson);
            if (cevap == null)
            {
                throw new ChatHatasi("Ollama'dan beklenmeyen bir cevap geldi.");
            }
            if (!yanit.IsSuccessStatusCode || cevap.Hata != null)
            {
                throw new ChatHatasi("Ollama isteği yerine getiremedi (HTTP " + (int)yanit.StatusCode + "): " + cevap.Hata);
            }
            return cevap;
        }
        catch (HttpRequestException)
        {
            throw new ChatHatasi(BaglantiHatasi);
        }
        catch (TaskCanceledException)
        {
            throw new ChatHatasi("Model 5 dakika içinde yanıt vermedi. Daha kısa bir mesaj ya da daha küçük bir model deneyin.");
        }
        catch (JsonException)
        {
            throw new ChatHatasi("Ollama'dan gelen cevap okunamadı.");
        }
    }
}
