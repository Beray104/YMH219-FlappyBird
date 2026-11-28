using System.Drawing.Drawing2D;
using FlappyGame.Oyun;

namespace FlappyGame
{
    /// <summary>
    /// Oyun alanını çizen kontrol. Titremeyi önlemek için çift tamponlama (DoubleBuffered) kullanır.
    /// </summary>
    public class OyunPaneli : Control
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public OyunMotoru? Motor { get; set; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int EnYuksekSkor { get; set; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool YeniRekor { get; set; }

        private float _zeminKaydirma;

        public OyunPaneli()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.Selectable, true);
            TabStop = true;
        }

        /// <summary>Ok tuşları normalde odak değiştirmek için kullanılır; oyunda KeyDown olayına gelmeleri için işaretlenir.</summary>
        protected override bool IsInputKey(Keys keyData)
        {
            return keyData is Keys.Up or Keys.Down or Keys.Space or Keys.Enter || base.IsInputKey(keyData);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            ArkaPlanCiz(g);
            if (Motor == null)
                return;

            foreach (var engel in Motor.Engeller)
                engel.Ciz(g);

            ZeminCiz(g, Motor);
            Motor.Kus.Ciz(g);

            SkorCiz(g, Motor.Skor);

            switch (Motor.Durum)
            {
                case OyunDurumu.Hazir:
                    MesajKutusuCiz(g, "HAZIR", "Başlamak için BOŞLUK / ↑ / tıkla", $"Zorluk: {Motor.Zorluk.Ad}   •   En yüksek: {EnYuksekSkor}");
                    break;
                case OyunDurumu.Duraklatildi:
                    MesajKutusuCiz(g, "DURAKLATILDI", "Devam etmek için P", null);
                    break;
                case OyunDurumu.Bitti:
                    MesajKutusuCiz(g, "GAME OVER",
                        $"Skor: {Motor.Skor}   •   En yüksek: {EnYuksekSkor}" + (YeniRekor ? "   ★ YENİ REKOR!" : ""),
                        "Yeniden başlamak için ENTER veya F2");
                    break;
            }
        }

        private void ArkaPlanCiz(Graphics g)
        {
            using var gok = new LinearGradientBrush(ClientRectangle, Color.FromArgb(120, 190, 240), Color.FromArgb(220, 240, 255), 90f);
            g.FillRectangle(gok, ClientRectangle);

            // Basit bulutlar
            using var bulut = new SolidBrush(Color.FromArgb(200, Color.White));
            g.FillEllipse(bulut, 40, 80, 90, 35);
            g.FillEllipse(bulut, 80, 65, 70, 40);
            g.FillEllipse(bulut, 290, 140, 110, 40);
            g.FillEllipse(bulut, 330, 125, 70, 40);
        }

        private void ZeminCiz(Graphics g, OyunMotoru motor)
        {
            if (motor.Durum == OyunDurumu.Oynaniyor)
                _zeminKaydirma = (_zeminKaydirma + motor.Hiz) % 40;

            var zemin = new Rectangle(0, motor.ZeminY, Width, Height - motor.ZeminY);
            using (var firca = new SolidBrush(Color.FromArgb(205, 170, 110)))
                g.FillRectangle(firca, zemin);
            using (var cim = new SolidBrush(Color.FromArgb(90, 170, 70)))
                g.FillRectangle(cim, 0, motor.ZeminY, Width, 14);

            // Kayan çizgiler hareket hissi verir
            using var kalem = new Pen(Color.FromArgb(180, 140, 85), 3);
            for (float x = -_zeminKaydirma; x < Width; x += 40)
                g.DrawLine(kalem, x, motor.ZeminY + 24, x + 20, motor.ZeminY + 40);
        }

        private void SkorCiz(Graphics g, int skor)
        {
            using var font = new Font("Segoe UI", 36, FontStyle.Bold);
            string metin = skor.ToString();
            var boyut = g.MeasureString(metin, font);
            float x = (Width - boyut.Width) / 2;
            g.DrawString(metin, font, Brushes.Black, x + 2, 22);
            g.DrawString(metin, font, Brushes.White, x, 20);
        }

        private void MesajKutusuCiz(Graphics g, string baslik, string satir1, string? satir2)
        {
            var kutu = new RectangleF(30, Height / 2f - 90, Width - 60, 150);
            using (var firca = new SolidBrush(Color.FromArgb(200, 20, 30, 50)))
                g.FillRectangle(firca, kutu);
            using (var kalem = new Pen(Color.White, 2))
                g.DrawRectangle(kalem, kutu.X, kutu.Y, kutu.Width, kutu.Height);

            var ortala = new StringFormat { Alignment = StringAlignment.Center };
            using var buyuk = new Font("Segoe UI", 26, FontStyle.Bold);
            using var kucuk = new Font("Segoe UI", 11);
            g.DrawString(baslik, buyuk, baslik == "GAME OVER" ? Brushes.OrangeRed : Brushes.White,
                new RectangleF(kutu.X, kutu.Y + 12, kutu.Width, 50), ortala);
            g.DrawString(satir1, kucuk, Brushes.White, new RectangleF(kutu.X, kutu.Y + 72, kutu.Width, 25), ortala);
            if (satir2 != null)
                g.DrawString(satir2, kucuk, Brushes.LightGray, new RectangleF(kutu.X, kutu.Y + 102, kutu.Width, 25), ortala);
        }
    }
}
