# YMH219-FlappyBird — Kanatlı Kaçış

Windows Forms ile geliştirilmiş, Flappy Bird benzeri bir masaüstü oyunu. Kuş klavye/fare ile
yukarı zıplar, yer çekimiyle aşağı düşer; sağdan sola kayan sütunların arasındaki boşluklardan
geçtikçe skor artar. Sütuna veya zemine çarpınca oyun biter (**Game Over**).

Oyun **uzay temalıdır**: parıldayan yıldızlar, bulutsu, halkalı bir gezegen ve ay yüzeyi üzerinde
**pembe / toz pembe** bir kuş uçar. Tüm görseller kodla (GDI+) çizilmiştir, dışarıdan resim kullanılmamıştır.

> YMH 219 — Nesne Tabanlı Programlama · Ek Uygulama Ödevi

**Öğrenci:** Beray Akar — **Öğrenci No:** 250541019

## Kullanılan Teknolojiler

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili |
| Windows Forms | Form, Button, ComboBox, StatusStrip, özel çizim kontrolü |
| `System.Windows.Forms.Timer` | ~60 FPS oyun döngüsü |
| GDI+ (`System.Drawing`) | Kuş, sütun, zemin ve mesaj kutularının çizimi |
| `System.Text.Json` + `System.IO` | En yüksek skorların dosyada saklanması |

Harici **NuGet paketi kullanılmamıştır**.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download), (isteğe bağlı) Visual Studio 2026.

**Visual Studio ile:** `FlappyGame.sln` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırı ile:**
```powershell
dotnet run --project FlappyGame
```

## Kontroller

| Tuş | İşlem |
|---|---|
| **Boşluk** / **↑** / **W** / sol tık | Zıpla (hazır durumdaysa oyunu başlatır) |
| **P** / **Esc** | Duraklat / Devam et |
| **F2** | Yeni oyun |
| **Enter** | Game Over ekranında yeniden başlat |
| **D** | Demo modu (otomatik oynama) aç/kapat |

## Temel Özellikler

- **Uzay teması:** parıldayan ve engellerden yavaş kayan yıldızlar (derinlik hissi), bulutsu, gezegen, kraterli ay yüzeyi
- **Pembe kuş:** pembe gövde, toz pembe karın ve kanat; zıplarken kanat çırpar
- Yer çekimi ve zıplama fiziği (kuş hızına göre hafifçe döner)
- **3 engel** sağdan sola hareket eder; ekran dışına çıkan engel en sağdakinin arkasına rastgele
  boşluk yüksekliğiyle **yeniden konumlandırılır**
- Engel veya zemin ile **çarpışma kontrolü** → oyun durur, **Game Over** ekranı gösterilir
- Her engel geçildiğinde **skor artar**
- **Yeni Oyun / Yeniden Başlat** (buton, F2, Enter) ve **Duraklat**
- **Seviye sistemi:** her 5 puanda seviye artar ve oyun **hızlanır** (en fazla 8 px/kare)
- **Zorluk seviyeleri:** Kolay / Normal / Zor (hız, boşluk yüksekliği, yer çekimi farklı)
- **En yüksek skor** her zorluk için ayrı olarak dosyada saklanır
  (`%AppData%\YMH219-FlappyBird\skorlar.json`), yeni rekorda ★ gösterilir
- Durum çubuğunda skor, en yüksek skor, seviye, hız ve oyun durumu
- Game Over anında sistem sesi çalar

## Ekran Görüntüleri

| Oyun sırasında | Game Over |
|---|---|
| ![Oynanış](screenshots/oynanis.png) | ![Game Over](screenshots/game-over.png) |

![Başlangıç ekranı](screenshots/hazir.png)

## Sınıf Tasarımı

```
FlappyGame/
├── Oyun/
│   ├── Kus.cs                 # Konum, dikey hız, zıplama, yer çekimi, çizim
│   ├── Engel.cs               # Üst/alt sütun, hareket, yeniden konumlanma, çarpışma
│   ├── Zorluk.cs              # ZorlukAyari record'u (Kolay/Normal/Zor)
│   ├── OyunMotoru.cs          # Oyun durumu (enum), skor, seviye, hız, döngü, olaylar
│   └── EnYuksekSkorDeposu.cs  # Rekorların JSON dosyasında saklanması
├── OyunPaneli.cs              # Çift tamponlu çizim kontrolü
├── OyunForm.cs                # Klavye/fare olayları, Timer, arayüz güncelleme
└── Program.cs
```

- `OyunMotoru` oyunun tüm kurallarını bilir, arayüzden bağımsızdır. `SkorArtti` ve `OyunBitti`
  **olayları (event)** ile formu bilgilendirir.
- Oyun durumu `OyunDurumu` enum'u ile yönetilir: `Hazir → Oynaniyor ⇄ Duraklatildi → Bitti`.
- Hız, skor, seviye gibi değerler `OyunMotoru` özellikleri (property) olarak tutulur; `Hiz` ve
  `Seviye` skordan hesaplanan salt-okunur özelliklerdir.

## Bilinen Sınırlamalar / Geliştirme Notları

- Oyun alanı sabit boyutludur (pencere yeniden boyutlandırılamaz).
- `Windows.Forms.Timer` hassasiyeti ~15 ms olduğundan yoğun sistemlerde kare hızı dalgalanabilir.
- Ses efekti olarak yalnızca Windows sistem sesi kullanılır.
- Olası geliştirmeler: hareketli engeller, skor tablosu (isimli), görsel temalar.
