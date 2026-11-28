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
        private float _yildizKaydirma;

        /// <summary>Uzay arka planındaki yıldızlar: konum, boyut ve parıldama fazı.</summary>
        private readonly List<(float X, float Y, float Boyut, float Faz)> _yildizlar = new();

        public OyunPaneli()
        {
            // Yıldızlar bir kez rastgele üretilir (sabit tohum: her açılışta aynı gökyüzü)
            var rastgele = new Random(219);
            for (int i = 0; i < 120; i++)
                _yildizlar.Add((rastgele.Next(0, 1000), rastgele.Next(0, 1000), 1 + (float)rastgele.NextDouble() * 2.2f,
                                (float)(rastgele.NextDouble() * Math.PI * 2)));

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

            if (Motor?.Durum == OyunDurumu.Oynaniyor)
                _yildizKaydirma += Motor.Hiz * 0.15f; // yıldızlar engellerden yavaş kayar (derinlik hissi)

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
            if (Width <= 0 || Height <= 0)
                return;

            // Uzay: koyu laciverden mora geçiş
            using (var uzay = new LinearGradientBrush(ClientRectangle, Color.FromArgb(8, 6, 30), Color.FromArgb(45, 20, 75), 90f))
                g.FillRectangle(uzay, ClientRectangle);

            // Bulutsu (nebula): yarı saydam mor/pembe lekeler
            using (var nebula1 = new SolidBrush(Color.FromArgb(35, 200, 80, 220)))
                g.FillEllipse(nebula1, -60, Height * 0.35f, 300, 160);
            using (var nebula2 = new SolidBrush(Color.FromArgb(28, 90, 120, 255)))
                g.FillEllipse(nebula2, Width - 220, Height * 0.15f, 320, 180);

            // Parıldayan ve yavaşça kayan yıldızlar
            double zaman = Environment.TickCount64 / 400.0;
            foreach (var (x, y, boyut, faz) in _yildizlar)
            {
                float sx = ((x - _yildizKaydirma * (boyut / 2)) % Width + Width) % Width;
                float sy = y % Height;
                int parlaklik = (int)(150 + 105 * Math.Sin(zaman + faz));
                using var yildiz = new SolidBrush(Color.FromArgb(Math.Clamp(parlaklik, 60, 255), 255, 255, 240));
                g.FillEllipse(yildiz, sx, sy, boyut, boyut);
            }

            // Halkalı gezegen
            var gezegen = new RectangleF(Width - 150, 60, 90, 90);
            using (var firca = new LinearGradientBrush(gezegen, Color.FromArgb(255, 170, 90), Color.FromArgb(170, 70, 120), 45f))
                g.FillEllipse(firca, gezegen);
            using (var halka = new Pen(Color.FromArgb(180, 255, 220, 180), 4))
                g.DrawEllipse(halka, gezegen.X - 28, gezegen.Y + 34, gezegen.Width + 56, 22);

            // Küçük uydu
            using (var uydu = new SolidBrush(Color.FromArgb(200, 210, 210, 230)))
                g.FillEllipse(uydu, 60, 140, 26, 26);
        }

        private void ZeminCiz(Graphics g, OyunMotoru motor)
        {
            if (motor.Durum == OyunDurumu.Oynaniyor)
                _zeminKaydirma = (_zeminKaydirma + motor.Hiz) % 40;

            // Ay yüzeyi gibi gri-mor zemin
            var zemin = new Rectangle(0, motor.ZeminY, Width, Height - motor.ZeminY);
            using (var firca = new SolidBrush(Color.FromArgb(95, 85, 120)))
                g.FillRectangle(firca, zemin);
            using (var ust = new SolidBrush(Color.FromArgb(150, 140, 175)))
                g.FillRectangle(ust, 0, motor.ZeminY, Width, 8);

            // Kayan kraterler hareket hissi verir
            using var krater = new SolidBrush(Color.FromArgb(70, 62, 92));
            for (float x = -_zeminKaydirma; x < Width; x += 40)
                g.FillEllipse(krater, x, motor.ZeminY + 22, 22, 9);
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
            // Kutu kuşun başlangıç konumunun altında durur, böylece kuş görünür kalır
            var kutu = new RectangleF(30, Height * 0.55f - 60, Width - 60, 150);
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
