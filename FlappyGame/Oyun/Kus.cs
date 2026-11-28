using System.Drawing.Drawing2D;

namespace FlappyGame.Oyun
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş. Konumunu ve dikey hızını kendisi tutar;
    /// her karede yer çekimi uygulanarak aşağı düşer, zıpladığında yukarı çıkar.
    /// </summary>
    public class Kus
    {
        public const int Boyut = 34;
        private const float MaksimumDusmeHizi = 11f;

        public float X { get; }
        public float Y { get; private set; }

        /// <summary>Dikey hız (piksel/kare). Negatif değer yukarı hareket demektir.</summary>
        public float DikeyHiz { get; private set; }

        public float ZiplamaGucu { get; }

        public Kus(float x, float y, float ziplamaGucu)
        {
            X = x;
            Y = y;
            ZiplamaGucu = ziplamaGucu;
        }

        /// <summary>Çarpışma kontrolünde kullanılan dikdörtgen (kenarlardan biraz küçültülmüş).</summary>
        public RectangleF Sinirlar => new(X + 4, Y + 4, Boyut - 8, Boyut - 8);

        public void Ziplat()
        {
            DikeyHiz = -ZiplamaGucu;
        }

        /// <summary>Bir oyun karesi ilerletir: hıza yer çekimi eklenir, konum hıza göre değişir.</summary>
        public void Guncelle(float yercekimi)
        {
            DikeyHiz = Math.Min(DikeyHiz + yercekimi, MaksimumDusmeHizi);
            Y += DikeyHiz;

            // Tavana çarpınca ölmez, sadece tavanda durur.
            if (Y < 0)
            {
                Y = 0;
                DikeyHiz = 0;
            }
        }

        public void Ciz(Graphics g)
        {
            // Hıza göre kuşu hafifçe döndür: yükselirken yukarı, düşerken aşağı bakar.
            float aci = Math.Clamp(DikeyHiz * 4f, -25f, 70f);
            var durum = g.Save();
            g.TranslateTransform(X + Boyut / 2f, Y + Boyut / 2f);
            g.RotateTransform(aci);

            var govde = new RectangleF(-Boyut / 2f, -Boyut / 2f, Boyut, Boyut);
            // Gövde: pembe
            using (var firca = new LinearGradientBrush(govde, Color.FromArgb(255, 120, 190), Color.FromArgb(225, 70, 150), 90f))
                g.FillEllipse(firca, govde);
            using (var kalem = new Pen(Color.FromArgb(150, 30, 95), 2))
                g.DrawEllipse(kalem, govde);

            // Karın ve kanat: toz pembe
            using var tozPembe = new SolidBrush(Color.FromArgb(255, 209, 220));
            g.FillEllipse(tozPembe, -8, 2, 18, 12);
            float kanatY = DikeyHiz < 0 ? -10 : 0;
            g.FillEllipse(tozPembe, -14, kanatY, 16, 10);
            using (var kanatKenar = new Pen(Color.FromArgb(200, 120, 150), 1))
                g.DrawEllipse(kanatKenar, -14, kanatY, 16, 10);

            // Göz ve gaga
            g.FillEllipse(Brushes.White, 3, -11, 11, 11);
            g.FillEllipse(Brushes.Black, 8, -8, 5, 5);
            g.FillPolygon(Brushes.Gold, new[] { new PointF(13, -1), new PointF(23, 3), new PointF(13, 7) });

            g.Restore(durum);
        }
    }
}
