namespace YMH219_Chatbot;

// Yanıt alınamadığında kullanıcıya gösterilecek mesajı taşır
public class ChatHatasi : Exception
{
    public ChatHatasi(string mesaj) : base(mesaj)
    {
    }
}
