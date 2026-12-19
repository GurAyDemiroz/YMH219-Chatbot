namespace YMH219_Chatbot;

public partial class Form1 : Form
{
    ChatServisi servis = new ChatServisi();

    public Form1()
    {
        InitializeComponent();
    }

    private async void btnGonder_Click(object sender, EventArgs e)
    {
        string metin = txtMesaj.Text.Trim();
        if (metin == "")
        {
            lblDurum.Text = "Önce bir mesaj yazın";
            txtMesaj.Clear();
            return;
        }

        SohbeteYaz("Siz", metin, Color.RoyalBlue);
        txtMesaj.Clear();

        // Yanıt gelmeden ikinci mesaj gönderilmesin
        btnGonder.Enabled = false;
        lblDurum.Text = "Bot yazıyor...";
        try
        {
            string yanit = await servis.MesajGonderAsync(metin);
            SohbeteYaz("Bot", yanit, Color.SeaGreen);
            lblDurum.Text = "Hazır";
        }
        catch (ChatHatasi ex)
        {
            YanitAlinamadi(metin, ex.Message);
        }
        catch (Exception ex)
        {
            YanitAlinamadi(metin, "Beklenmeyen bir hata oluştu: " + ex.Message);
        }
        finally
        {
            btnGonder.Enabled = true;
            txtMesaj.Focus();
        }
    }

    private void YanitAlinamadi(string metin, string hata)
    {
        lblDurum.Text = "Yanıt alınamadı";

        // Yanıtsız kalan mesaj ekrandan kalkıp yazı kutusuna dönüyor, yeniden yazmak gerekmesin
        SohbetiGoster();
        if (txtMesaj.Text == "")
        {
            txtMesaj.Text = metin;
            txtMesaj.SelectionStart = metin.Length;
        }
        MessageBox.Show(hata, "Yanıt alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void SohbetiGoster()
    {
        rtbSohbet.Clear();
        foreach (Mesaj mesaj in servis.Gecmis)
        {
            if (mesaj.Rol == "user")
            {
                SohbeteYaz("Siz", mesaj.Icerik, Color.RoyalBlue);
            }
            else
            {
                SohbeteYaz("Bot", mesaj.Icerik, Color.SeaGreen);
            }
        }
    }

    private void SohbeteYaz(string kim, string metin, Color renk)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionColor = renk;
        rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
        rtbSohbet.AppendText(kim + Environment.NewLine);

        rtbSohbet.SelectionColor = Color.Black;
        rtbSohbet.SelectionFont = rtbSohbet.Font;
        rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
        rtbSohbet.ScrollToCaret();
    }
}
