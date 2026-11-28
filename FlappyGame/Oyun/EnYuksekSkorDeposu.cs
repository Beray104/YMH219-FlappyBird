using System.Text.Json;

namespace FlappyGame.Oyun
{
    /// <summary>
    /// Her zorluk seviyesi için en yüksek skoru JSON dosyasında saklar.
    /// Dosya okunamazsa oyun çökmez, skorlar sıfırdan başlar.
    /// </summary>
    public class EnYuksekSkorDeposu
    {
        private readonly string _dosyaYolu;
        private Dictionary<string, int> _skorlar = new();

        public EnYuksekSkorDeposu(string? dosyaYolu = null)
        {
            _dosyaYolu = dosyaYolu ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-FlappyBird", "skorlar.json");
        }

        /// <summary>Dosyadan okur. Hata olursa false döner ve skorlar boş kalır.</summary>
        public bool Yukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                    return true;
                string json = File.ReadAllText(_dosyaYolu);
                _skorlar = JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new();
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                _skorlar = new();
                return false;
            }
        }

        public int EnYuksek(ZorlukAyari zorluk) =>
            _skorlar.TryGetValue(zorluk.Ad, out int skor) ? skor : 0;

        /// <summary>Skor rekor ise kaydeder ve true döner.</summary>
        public bool RekorKontrolEt(ZorlukAyari zorluk, int skor)
        {
            if (skor <= EnYuksek(zorluk))
                return false;

            _skorlar[zorluk.Ad] = skor;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_dosyaYolu)!);
                File.WriteAllText(_dosyaYolu, JsonSerializer.Serialize(_skorlar, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Rekor bellekte tutulur; dosyaya yazılamaması oyunu durdurmamalı.
            }
            return true;
        }
    }
}
