using System.Drawing.Drawing2D;

namespace FlappyGame.Oyun
{
    /// <summary>
    /// Üstte ve altta birer sütundan oluşan, ortasında geçiş boşluğu olan engel.
    /// Sağdan sola hareket eder; ekran dışına çıkınca sağa yeniden yerleştirilir.
    /// </summary>
    public class Engel
    {
        public const int Genislik = 70;

        public float X { get; private set; }

        /// <summary>Boşluğun üst kenarının Y koordinatı.</summary>
        public float BoslukY { get; private set; }

        public float BoslukYuksekligi { get; }

        /// <summary>Kuş bu engeli geçtiğinde true olur; skor bir kez artsın diye kullanılır.</summary>
        public bool Gecildi { get; set; }

        private readonly int _zeminY;

        public Engel(float x, float boslukYuksekligi, int zeminY, Random rastgele)
        {
            BoslukYuksekligi = boslukYuksekligi;
            _zeminY = zeminY;
            YenidenKonumlandir(x, rastgele);
        }

        public RectangleF UstSutun => new(X, 0, Genislik, BoslukY);
        public RectangleF AltSutun => new(X, BoslukY + BoslukYuksekligi, Genislik, _zeminY - (BoslukY + BoslukYuksekligi));

        public bool EkranDisinda => X + Genislik < 0;

        public void Guncelle(float hiz)
        {
            X -= hiz;
        }

        /// <summary>Engeli verilen X konumuna taşır ve boşluğun yüksekliğini rastgele seçer.</summary>
        public void YenidenKonumlandir(float x, Random rastgele)
        {
            X = x;
            int enAz = 60;
            int enCok = _zeminY - (int)BoslukYuksekligi - 60;
            BoslukY = rastgele.Next(enAz, Math.Max(enAz + 1, enCok));
            Gecildi = false;
        }

        public bool CarpiyorMu(RectangleF hedef)
        {
            return hedef.IntersectsWith(UstSutun) || hedef.IntersectsWith(AltSutun);
        }

        public void Ciz(Graphics g)
        {
            SutunCiz(g, UstSutun, ustte: true);
            SutunCiz(g, AltSutun, ustte: false);
        }

        private static void SutunCiz(Graphics g, RectangleF r, bool ustte)
        {
            if (r.Height <= 0)
                return;

            using (var firca = new LinearGradientBrush(r, Color.FromArgb(70, 120, 170), Color.FromArgb(40, 70, 120), LinearGradientMode.Horizontal))
                g.FillRectangle(firca, r);

            // Sütun başlığı (boşluğa bakan uç)
            var baslik = ustte
                ? new RectangleF(r.X - 5, r.Bottom - 20, r.Width + 10, 20)
                : new RectangleF(r.X - 5, r.Y, r.Width + 10, 20);
            using (var firca = new SolidBrush(Color.FromArgb(30, 55, 95)))
                g.FillRectangle(firca, baslik);

            using var kalem = new Pen(Color.FromArgb(20, 35, 60), 2);
            g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);
            g.DrawRectangle(kalem, baslik.X, baslik.Y, baslik.Width, baslik.Height);
        }
    }
}
