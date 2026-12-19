namespace YMH219_Chatbot;

// Botun nasıl davranacağını belirleyen sistem talimatı
public class BotRolu
{
    public string Ad { get; set; }
    public string Talimat { get; set; }

    public BotRolu(string ad, string talimat)
    {
        this.Ad = ad;
        this.Talimat = talimat;
    }

    // ComboBox'ta görünen yazı
    public override string ToString()
    {
        return Ad;
    }
}
