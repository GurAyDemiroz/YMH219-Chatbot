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
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // rtbSohbet
        //
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.Font = new Font("Segoe UI", 10F);
        rtbSohbet.Location = new Point(12, 12);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.Size = new Size(736, 420);
        rtbSohbet.TabIndex = 2;
        rtbSohbet.TabStop = false;
        rtbSohbet.Text = "";
        //
        // txtMesaj
        //
        txtMesaj.Font = new Font("Segoe UI", 10F);
        txtMesaj.Location = new Point(12, 444);
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın...";
        txtMesaj.Size = new Size(610, 30);
        txtMesaj.TabIndex = 0;
        //
        // btnGonder
        //
        btnGonder.Location = new Point(634, 442);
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
        statusStrip1.Location = new Point(0, 488);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(760, 26);
        statusStrip1.SizingGrip = false;
        statusStrip1.TabIndex = 3;
        statusStrip1.Text = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(46, 20);
        lblDurum.Text = "Hazır";
        //
        // Form1
        //
        AcceptButton = btnGonder;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 514);
        Controls.Add(statusStrip1);
        Controls.Add(btnGonder);
        Controls.Add(txtMesaj);
        Controls.Add(rtbSohbet);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chatbot";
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
}
