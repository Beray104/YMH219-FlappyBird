namespace FlappyGame.Oyun
{
    /// <summary>Bir zorluk seviyesinin oyun parametreleri.</summary>
    public record ZorlukAyari(string Ad, float BaslangicHizi, float BoslukYuksekligi, float Yercekimi, float ZiplamaGucu)
    {
        public static readonly ZorlukAyari Kolay = new("Kolay", 2.5f, 190, 0.40f, 7.0f);
        public static readonly ZorlukAyari Normal = new("Normal", 3.0f, 165, 0.45f, 7.5f);
        public static readonly ZorlukAyari Zor = new("Zor", 3.8f, 140, 0.55f, 8.2f);

        public static IReadOnlyList<ZorlukAyari> Tumu { get; } = new[] { Kolay, Normal, Zor };

        public override string ToString() => Ad;
    }
}
