namespace FlappyGame
{
    partial class OyunForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ustPanel = new FlowLayoutPanel();
            yeniOyunButton = new Button();
            duraklatButton = new Button();
            zorlukLabel = new Label();
            zorlukComboBox = new ComboBox();
            oyunPaneli = new OyunPaneli();
            statusStrip = new StatusStrip();
            skorLabel = new ToolStripStatusLabel();
            enYuksekLabel = new ToolStripStatusLabel();
            seviyeLabel = new ToolStripStatusLabel();
            hizLabel = new ToolStripStatusLabel();
            durumLabel = new ToolStripStatusLabel();
            oyunTimer = new System.Windows.Forms.Timer(components);
            ustPanel.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // ustPanel
            //
            ustPanel.AutoSize = true;
            ustPanel.BackColor = Color.FromArgb(30, 45, 70);
            ustPanel.Controls.Add(yeniOyunButton);
            ustPanel.Controls.Add(duraklatButton);
            ustPanel.Controls.Add(zorlukLabel);
            ustPanel.Controls.Add(zorlukComboBox);
            ustPanel.Dock = DockStyle.Top;
            ustPanel.Name = "ustPanel";
            ustPanel.Padding = new Padding(4);
            //
            // yeniOyunButton
            //
            yeniOyunButton.AutoSize = true;
            yeniOyunButton.BackColor = SystemColors.Control;
            yeniOyunButton.Name = "yeniOyunButton";
            yeniOyunButton.TabStop = false;
            yeniOyunButton.Text = "Yeni Oyun (F2)";
            yeniOyunButton.UseVisualStyleBackColor = false;
            yeniOyunButton.Click += YeniOyunButton_Click;
            //
            // duraklatButton
            //
            duraklatButton.AutoSize = true;
            duraklatButton.BackColor = SystemColors.Control;
            duraklatButton.Name = "duraklatButton";
            duraklatButton.TabStop = false;
            duraklatButton.Text = "Duraklat (P)";
            duraklatButton.UseVisualStyleBackColor = false;
            duraklatButton.Click += DuraklatButton_Click;
            //
            // zorlukLabel
            //
            zorlukLabel.Anchor = AnchorStyles.Left;
            zorlukLabel.AutoSize = true;
            zorlukLabel.ForeColor = Color.White;
            zorlukLabel.Margin = new Padding(12, 0, 0, 0);
            zorlukLabel.Name = "zorlukLabel";
            zorlukLabel.Text = "Zorluk:";
            //
            // zorlukComboBox
            //
            zorlukComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            zorlukComboBox.Margin = new Padding(3, 5, 3, 3);
            zorlukComboBox.Name = "zorlukComboBox";
            zorlukComboBox.Size = new Size(100, 23);
            zorlukComboBox.TabStop = false;
            zorlukComboBox.SelectedIndexChanged += ZorlukComboBox_SelectedIndexChanged;
            //
            // oyunPaneli
            //
            oyunPaneli.Dock = DockStyle.Fill;
            oyunPaneli.Name = "oyunPaneli";
            oyunPaneli.TabIndex = 0;
            oyunPaneli.MouseDown += OyunPaneli_MouseDown;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { skorLabel, enYuksekLabel, seviyeLabel, hizLabel, durumLabel });
            statusStrip.Name = "statusStrip";
            statusStrip.SizingGrip = false;
            //
            // skorLabel
            //
            skorLabel.Name = "skorLabel";
            skorLabel.Text = "Skor: 0";
            //
            // enYuksekLabel
            //
            enYuksekLabel.Name = "enYuksekLabel";
            enYuksekLabel.Text = "En yüksek: 0";
            //
            // seviyeLabel
            //
            seviyeLabel.Name = "seviyeLabel";
            seviyeLabel.Text = "Seviye: 1";
            //
            // hizLabel
            //
            hizLabel.Name = "hizLabel";
            hizLabel.Text = "Hız: 0";
            //
            // durumLabel
            //
            durumLabel.Name = "durumLabel";
            durumLabel.Spring = true;
            durumLabel.Text = "Hazır";
            durumLabel.TextAlign = ContentAlignment.MiddleRight;
            //
            // oyunTimer
            //
            oyunTimer.Interval = 16;
            oyunTimer.Tick += OyunTimer_Tick;
            //
            // OyunForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 700);
            Controls.Add(oyunPaneli);
            Controls.Add(statusStrip);
            Controls.Add(ustPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "OyunForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kanatlı Kaçış";
            Load += OyunForm_Load;
            KeyDown += OyunForm_KeyDown;
            ustPanel.ResumeLayout(false);
            ustPanel.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel ustPanel;
        private Button yeniOyunButton;
        private Button duraklatButton;
        private Label zorlukLabel;
        private ComboBox zorlukComboBox;
        private OyunPaneli oyunPaneli;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel skorLabel;
        private ToolStripStatusLabel enYuksekLabel;
        private ToolStripStatusLabel seviyeLabel;
        private ToolStripStatusLabel hizLabel;
        private ToolStripStatusLabel durumLabel;
        private System.Windows.Forms.Timer oyunTimer;
    }
}
