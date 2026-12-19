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
        catch (Exception ex)
        {
            lblDurum.Text = "Yanıt alınamadı";
            MessageBox.Show("Yanıt alınamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGonder.Enabled = true;
            txtMesaj.Focus();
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
