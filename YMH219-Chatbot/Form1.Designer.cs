namespace YMH219_Chatbot;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        rtbSohbet = new RichTextBox();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnYenile = new Button();
        lblRol = new Label();
        cmbRol = new ComboBox();
        btnTemizle = new Button();
        btnAc = new Button();
        btnKaydet = new Button();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // rtbSohbet
        //
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.Font = new Font("Segoe UI", 10F);
        rtbSohbet.Location = new Point(12, 52);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.Size = new Size(836, 420);
        rtbSohbet.TabIndex = 8;
        rtbSohbet.TabStop = false;
        rtbSohbet.Text = "";
        //
        // txtMesaj
        //
        txtMesaj.Font = new Font("Segoe UI", 10F);
        txtMesaj.Location = new Point(12, 484);
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın...";
        txtMesaj.Size = new Size(710, 30);
        txtMesaj.TabIndex = 0;
        //
        // btnGonder
        //
        btnGonder.Location = new Point(734, 482);
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(114, 34);
        btnGonder.TabIndex = 1;
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += btnGonder_Click;
        //
        // statusStrip1
        //
        statusStrip1.ImageScalingSize = new Size(20, 20);
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.Location = new Point(0, 528);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(860, 26);
        statusStrip1.SizingGrip = false;
        statusStrip1.TabIndex = 9;
        statusStrip1.Text = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(46, 20);
        lblDurum.Text = "Hazır";
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.Location = new Point(12, 16);
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(55, 20);
        lblModel.TabIndex = 10;
        lblModel.Text = "Model:";
        //
        // cmbModel
        //
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Location = new Point(70, 12);
        cmbModel.Name = "cmbModel";
        cmbModel.Size = new Size(190, 28);
        cmbModel.TabIndex = 2;
        cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
        //
        // btnYenile
        //
        btnYenile.Location = new Point(266, 11);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(74, 30);
        btnYenile.TabIndex = 3;
        btnYenile.Text = "Yenile";
        btnYenile.UseVisualStyleBackColor = true;
        btnYenile.Click += btnYenile_Click;
        //
        // lblRol
        //
        lblRol.AutoSize = true;
        lblRol.Location = new Point(360, 16);
        lblRol.Name = "lblRol";
        lblRol.Size = new Size(34, 20);
        lblRol.TabIndex = 11;
        lblRol.Text = "Rol:";
        //
        // cmbRol
        //
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Location = new Point(398, 12);
        cmbRol.Name = "cmbRol";
        cmbRol.Size = new Size(170, 28);
        cmbRol.TabIndex = 4;
        cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(584, 11);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(84, 30);
        btnTemizle.TabIndex = 5;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // btnAc
        //
        btnAc.Location = new Point(674, 11);
        btnAc.Name = "btnAc";
        btnAc.Size = new Size(84, 30);
        btnAc.TabIndex = 6;
        btnAc.Text = "Aç...";
        btnAc.UseVisualStyleBackColor = true;
        btnAc.Click += btnAc_Click;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(764, 11);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(84, 30);
        btnKaydet.TabIndex = 7;
        btnKaydet.Text = "Kaydet...";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // Form1
        //
        AcceptButton = btnGonder;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 554);
        Controls.Add(statusStrip1);
        Controls.Add(btnGonder);
        Controls.Add(txtMesaj);
        Controls.Add(rtbSohbet);
        Controls.Add(btnKaydet);
        Controls.Add(btnAc);
        Controls.Add(btnTemizle);
        Controls.Add(cmbRol);
        Controls.Add(lblRol);
        Controls.Add(btnYenile);
        Controls.Add(cmbModel);
        Controls.Add(lblModel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chatbot";
        Load += Form1_Load;
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private RichTextBox rtbSohbet;
    private TextBox txtMesaj;
    private Button btnGonder;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnYenile;
    private Label lblRol;
    private ComboBox cmbRol;
    private Button btnTemizle;
    private Button btnAc;
    private Button btnKaydet;
}
