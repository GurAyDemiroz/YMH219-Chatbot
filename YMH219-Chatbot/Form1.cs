namespace YMH219_Chatbot;

public partial class Form1 : Form
{
    ChatServisi servis = new ChatServisi();

    public Form1()
    {
        InitializeComponent();
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
        string ortak = " Türkçe ve kısa yanıt ver. Düz metin yaz; yıldız, kare gibi Markdown işaretleri kullanma.";
        cmbRol.Items.Add(new BotRolu("Genel asistan", "Yardımsever bir sohbet asistanısın." + ortak));
        cmbRol.Items.Add(new BotRolu("Ders asistanı", "Nesne Tabanlı Programlama dersinin asistanısın. Soruları C# örnekleriyle, yeni öğrenen bir öğrenciye anlatır gibi açıkla." + ortak));
        cmbRol.Items.Add(new BotRolu("İngilizce öğretmeni", "İngilizce öğretmenisin. Öğrencinin İngilizce cümlelerindeki hataları düzelt ve nedenini Türkçe açıkla." + ortak));
        cmbRol.SelectedIndex = 0;

        // Ollama kapalıysa açılışta pencere çıkmasın, durum çubuğunda yazması yeterli
        try
        {
            await ModelleriYukleAsync();
        }
        catch (ChatHatasi)
        {
            lblDurum.Text = "Ollama'ya bağlanılamadı. Ollama'yı açıp Yenile düğmesine basın.";
        }
    }

    private async Task ModelleriYukleAsync()
    {
        string secili = cmbModel.Text;
        List<string> modeller = await servis.ModelleriGetirAsync();

        cmbModel.Items.Clear();
        foreach (string model in modeller)
        {
            cmbModel.Items.Add(model);
        }

        if (modeller.Count == 0)
        {
            lblDurum.Text = "Ollama'da yüklü model yok";
            return;
        }
        // Önceki seçim hâlâ listedeyse korunsun
        cmbModel.SelectedIndex = Math.Max(0, modeller.IndexOf(secili));
        lblDurum.Text = "Hazır";
    }

    private async void btnYenile_Click(object sender, EventArgs e)
    {
        btnYenile.Enabled = false;
        try
        {
            await ModelleriYukleAsync();
        }
        catch (ChatHatasi ex)
        {
            lblDurum.Text = "Model listesi alınamadı";
            MessageBox.Show(ex.Message, "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnYenile.Enabled = true;
        }
    }

    private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
    {
        servis.Model = cmbModel.Text;
    }

    private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
    {
        BotRolu rol = (BotRolu)cmbRol.SelectedItem!;
        servis.SistemTalimati = rol.Talimat;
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

        Mesgul(true);
        try
        {
            // Uygulama Ollama'dan önce açıldıysa model listesi boş kalmış olabilir
            if (cmbModel.Items.Count == 0)
            {
                await ModelleriYukleAsync();
            }
            if (cmbModel.Items.Count == 0)
            {
                throw new ChatHatasi("Ollama'da yüklü model yok. Komut satırında şunu çalıştırın:\n\nollama pull gemma4:e4b-it-qat");
            }

            lblDurum.Text = "Bot yazıyor...";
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
            Mesgul(false);
            txtMesaj.Focus();
        }
    }

    // Yanıt beklenirken ikinci mesaj gönderilmesin, konuşma değiştirilmesin
    private void Mesgul(bool mesgul)
    {
        btnGonder.Enabled = !mesgul;
        btnYenile.Enabled = !mesgul;
        cmbModel.Enabled = !mesgul;
        cmbRol.Enabled = !mesgul;
        btnTemizle.Enabled = !mesgul;
        btnAc.Enabled = !mesgul;
        btnKaydet.Enabled = !mesgul;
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

    private void btnTemizle_Click(object sender, EventArgs e)
    {
        if (servis.Gecmis.Count == 0)
        {
            return;
        }
        DialogResult cevap = MessageBox.Show("Konuşma silinsin mi? Bot önceki mesajları unutacak.", "Sohbeti temizle",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.Yes)
        {
            servis.Temizle();
            SohbetiGoster();
            lblDurum.Text = "Sohbet temizlendi";
            txtMesaj.Focus();
        }
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        if (servis.Gecmis.Count == 0)
        {
            MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "Sohbet dosyası (*.json)|*.json";
        dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        dialog.FileName = "sohbet-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".json";
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            servis.Kaydet(dialog.FileName);
            lblDurum.Text = servis.Gecmis.Count + " mesaj kaydedildi: " + Path.GetFileName(dialog.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAc_Click(object sender, EventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "Sohbet dosyası (*.json)|*.json";
        dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            servis.Ac(dialog.FileName);
            SohbetiGoster();
            lblDurum.Text = servis.Gecmis.Count + " mesaj açıldı, konuşmaya kaldığınız yerden devam edebilirsiniz";
            txtMesaj.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Dosya açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
