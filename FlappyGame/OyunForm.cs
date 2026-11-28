using FlappyGame.Oyun;

namespace FlappyGame
{
    public partial class OyunForm : Form
    {
        private OyunMotoru _motor = null!;
        private readonly EnYuksekSkorDeposu _skorDeposu = new();

        public OyunForm()
        {
            InitializeComponent();
        }

        private void OyunForm_Load(object? sender, EventArgs e)
        {
            if (!_skorDeposu.Yukle())
                durumLabel.Text = "Skor dosyası okunamadı, rekorlar sıfırlandı.";

            _motor = new OyunMotoru(oyunPaneli.ClientSize.Width, oyunPaneli.ClientSize.Height);
            _motor.SkorArtti += (_, _) => BilgileriGuncelle();
            _motor.OyunBitti += Motor_OyunBitti;
            oyunPaneli.Motor = _motor;

            foreach (var zorluk in ZorlukAyari.Tumu)
                zorlukComboBox.Items.Add(zorluk);
            zorlukComboBox.SelectedItem = ZorlukAyari.Normal; // YeniOyun'u da tetikler

            // "FlappyGame.exe --demo" ile otomatik oynayan demo modu (D tuşu ile de açılıp kapanır).
            _motor.OtomatikPilot = Environment.GetCommandLineArgs().Contains("--demo");

            oyunTimer.Start();
            oyunPaneli.Focus();
        }

        // ---------------- Klavye ve fare olayları ----------------

        private void OyunForm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Space:
                case Keys.Up:
                case Keys.W:
                    _motor.Ziplat();
                    break;

                case Keys.P:
                case Keys.Escape:
                    DuraklatDevamEt();
                    break;

                case Keys.F2:
                    YeniOyun();
                    break;

                case Keys.D:
                    _motor.OtomatikPilot = !_motor.OtomatikPilot;
                    durumLabel.Text = _motor.OtomatikPilot ? "Demo modu açık" : "Demo modu kapalı";
                    break;

                case Keys.Enter when _motor.Durum == OyunDurumu.Bitti:
                    YeniOyun();
                    break;

                default:
                    return;
            }

            // Tuş işlendi; butonların veya diğer kontrollerin de tepki vermesini engelle.
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void OyunPaneli_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                _motor.Ziplat();
        }

        private void YeniOyunButton_Click(object? sender, EventArgs e)
        {
            YeniOyun();
        }

        private void DuraklatButton_Click(object? sender, EventArgs e)
        {
            DuraklatDevamEt();
        }

        private void ZorlukComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            YeniOyun();
        }

        // ---------------- Oyun döngüsü ----------------

        private void OyunTimer_Tick(object? sender, EventArgs e)
        {
            _motor.Guncelle();
            if (_motor.Durum == OyunDurumu.Oynaniyor)
                hizLabel.Text = $"Hız: {_motor.Hiz:0.0}";
            oyunPaneli.Invalidate();
        }

        private void Motor_OyunBitti(object? sender, EventArgs e)
        {
            oyunPaneli.YeniRekor = _skorDeposu.RekorKontrolEt(_motor.Zorluk, _motor.Skor);
            BilgileriGuncelle();
            System.Media.SystemSounds.Hand.Play();
        }

        // ---------------- Yardımcı metotlar ----------------

        private void YeniOyun()
        {
            var zorluk = zorlukComboBox.SelectedItem as ZorlukAyari ?? ZorlukAyari.Normal;
            _motor.YeniOyun(zorluk);
            oyunPaneli.YeniRekor = false;
            BilgileriGuncelle();
            oyunPaneli.Invalidate();
            oyunPaneli.Focus();
        }

        private void DuraklatDevamEt()
        {
            _motor.DuraklatDevamEt();
            BilgileriGuncelle();
            oyunPaneli.Focus();
        }

        private void BilgileriGuncelle()
        {
            int enYuksek = _skorDeposu.EnYuksek(_motor.Zorluk);
            oyunPaneli.EnYuksekSkor = enYuksek;

            skorLabel.Text = $"Skor: {_motor.Skor}";
            enYuksekLabel.Text = $"En yüksek: {enYuksek}";
            seviyeLabel.Text = $"Seviye: {_motor.Seviye}";
            hizLabel.Text = $"Hız: {_motor.Hiz:0.0}";
            durumLabel.Text = _motor.Durum switch
            {
                OyunDurumu.Hazir => "Hazır — Boşluk ile başla",
                OyunDurumu.Oynaniyor => "Oynanıyor",
                OyunDurumu.Duraklatildi => "Duraklatıldı",
                OyunDurumu.Bitti => "Game Over",
                _ => string.Empty
            };
            duraklatButton.Text = _motor.Durum == OyunDurumu.Duraklatildi ? "Devam Et (P)" : "Duraklat (P)";
        }
    }
}
