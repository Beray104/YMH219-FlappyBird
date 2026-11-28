namespace FlappyGame.Oyun
{
    public enum OyunDurumu
    {
        Hazir,          // Oyun başlamayı bekliyor
        Oynaniyor,
        Duraklatildi,
        Bitti           // Game Over
    }

    /// <summary>
    /// Oyunun tüm durumunu (kuş, engeller, skor, seviye, hız) yöneten sınıf.
    /// Form yalnızca zamanlayıcı ile <see cref="Guncelle"/> metodunu çağırır ve sonucu çizer.
    /// </summary>
    public class OyunMotoru
    {
        public const int EngelSayisi = 3;
        public const int EngelAraligi = 230;
        public const int SeviyeBasinaSkor = 5;
        public const float SeviyeBasinaHizArtisi = 0.4f;
        public const float MaksimumHiz = 8f;

        private readonly Random _rastgele = new();
        private readonly List<Engel> _engeller = new();

        public int Genislik { get; }
        public int Yukseklik { get; }
        public int ZeminY => Yukseklik - 70;

        public ZorlukAyari Zorluk { get; private set; } = ZorlukAyari.Normal;
        public OyunDurumu Durum { get; private set; } = OyunDurumu.Hazir;
        public Kus Kus { get; private set; } = null!;
        public IReadOnlyList<Engel> Engeller => _engeller;

        public int Skor { get; private set; }
        public int Seviye => Skor / SeviyeBasinaSkor + 1;

        /// <summary>Engellerin anlık hızı (piksel/kare). Seviye arttıkça yükselir.</summary>
        public float Hiz => Math.Min(Zorluk.BaslangicHizi + (Seviye - 1) * SeviyeBasinaHizArtisi, MaksimumHiz);

        /// <summary>Kuş bir engeli geçtiğinde tetiklenir.</summary>
        public event EventHandler? SkorArtti;

        /// <summary>Kuş bir engele veya zemine çarptığında tetiklenir.</summary>
        public event EventHandler? OyunBitti;

        public OyunMotoru(int genislik, int yukseklik)
        {
            Genislik = genislik;
            Yukseklik = yukseklik;
            YeniOyun(Zorluk);
        }

        /// <summary>Oyunu baştan kurar; skor sıfırlanır, engeller ekranın sağına yerleştirilir.</summary>
        public void YeniOyun(ZorlukAyari zorluk)
        {
            Zorluk = zorluk;
            Skor = 0;
            Kus = new Kus(Genislik / 4f, Yukseklik / 2.5f, zorluk.ZiplamaGucu);

            _engeller.Clear();
            for (int i = 0; i < EngelSayisi; i++)
                _engeller.Add(new Engel(Genislik + 60 + i * EngelAraligi, zorluk.BoslukYuksekligi, ZeminY, _rastgele));

            Durum = OyunDurumu.Hazir;
        }

        /// <summary>Zıplama tuşuna basıldığında çağrılır. Hazır durumdaysa oyunu da başlatır.</summary>
        public void Ziplat()
        {
            if (Durum == OyunDurumu.Hazir)
                Durum = OyunDurumu.Oynaniyor;

            if (Durum == OyunDurumu.Oynaniyor)
                Kus.Ziplat();
        }

        public void DuraklatDevamEt()
        {
            if (Durum == OyunDurumu.Oynaniyor)
                Durum = OyunDurumu.Duraklatildi;
            else if (Durum == OyunDurumu.Duraklatildi)
                Durum = OyunDurumu.Oynaniyor;
        }

        /// <summary>Oyun döngüsünün bir adımı: hareket, skor ve çarpışma kontrolü.</summary>
        public void Guncelle()
        {
            if (Durum != OyunDurumu.Oynaniyor)
                return;

            if (OtomatikPilot)
                OtomatikPilotUygula();

            Kus.Guncelle(Zorluk.Yercekimi);

            float hiz = Hiz;
            foreach (var engel in _engeller)
            {
                engel.Guncelle(hiz);

                // Ekrandan çıkan engel, en sağdaki engelin arkasına yeniden yerleştirilir.
                if (engel.EkranDisinda)
                    engel.YenidenKonumlandir(_engeller.Max(e => e.X) + EngelAraligi, _rastgele);

                // Kuş engelin sağ kenarını geçtiyse skor bir kez artar.
                if (!engel.Gecildi && engel.X + Engel.Genislik < Kus.X)
                {
                    engel.Gecildi = true;
                    Skor++;
                    SkorArtti?.Invoke(this, EventArgs.Empty);
                }
            }

            if (CarpismaVar())
            {
                Durum = OyunDurumu.Bitti;
                OyunBitti?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Demo modu: kuş sıradaki engelin boşluğunun altına düşerse otomatik zıplar.</summary>
        public bool OtomatikPilot { get; set; }

        private void OtomatikPilotUygula()
        {
            var siradaki = _engeller
                .Where(e => e.X + Engel.Genislik > Kus.X)
                .OrderBy(e => e.X)
                .First();
            float boslukAlt = siradaki.BoslukY + siradaki.BoslukYuksekligi;
            float hedefY = siradaki.BoslukY + siradaki.BoslukYuksekligi * 0.7f;
            float tahminiAlt = Kus.Y + Kus.Boyut + Kus.DikeyHiz * 2;          // 2 kare sonraki alt kenar
            float zirve = Kus.ZiplamaGucu * Kus.ZiplamaGucu / (2 * Zorluk.Yercekimi); // bir zıplamanın yükseltisi
            bool sutunIcinde = siradaki.X < Kus.X + Kus.Boyut;
            bool tavanaCarpar = sutunIcinde && Kus.Y - zirve < siradaki.BoslukY + 2;

            if (tahminiAlt > hedefY && (Kus.DikeyHiz > 0 || tahminiAlt > boslukAlt - 10) && !tavanaCarpar)
                Kus.Ziplat();
        }

        private bool CarpismaVar()
        {
            var sinir = Kus.Sinirlar;
            if (sinir.Bottom >= ZeminY)
                return true;
            return _engeller.Any(e => e.CarpiyorMu(sinir));
        }
    }
}
