# Flappy Bird

Zamanlayıcı ve klavye olaylarını kullanan, Flappy Bird benzeri bir Windows Forms oyunu. Amaç, engellere ve zemine çarpmadan skor toplamaktır.

## Kullanılan Teknolojiler / NuGet Paketleri
- C#, .NET 8, Windows Forms
- GDI+ (System.Drawing)
- Ek NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma
1. Windows üzerinde Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) ve .NET 8 SDK kurulu olmalıdır.
2. Depoyu klonlayın.
3. `.csproj` dosyasını Visual Studio ile açın.
4. `F5` ile derleyip çalıştırın. (Terminalden: proje klasöründe `dotnet run`)

**Kontroller:** `Boşluk` / `Yukarı Ok`: zıpla, `F2`: yeni oyun

## Temel Özellikler
- Yer çekimi ve klavye ile zıplama
- Kodla çizilen piksel tarzı arka plan, bambu sütunlar ve zemin (`SceneRenderer`)
- Sağdan sola hareket eden, ekrandan çıkınca yeniden konumlanan 3 engel
- Engel ve zemin çarpışma kontrolü, Game Over ekranı
- Skor sayacı ve yeniden başlatma
- `Bird`, `Pipe`, `GameState`, `GameEngine` sınıflarıyla nesne tabanlı yapı

## Ekran Görüntüleri
c:\Users\Selim\OneDrive\Resimler\Screenshots\Ekran görüntüsü 2026-11-27 011252.png

c:\Users\Selim\OneDrive\Resimler\Screenshots\Ekran görüntüsü 2026-11-27 011252.png

## Bilinen Sınırlamalar / Geliştirme Notları
- Oyun alanı sabit boyutludur.
- En yüksek skor saklanmaz.
- Hız sabittir.

## Öğrenci Bilgileri
- Ad Soyad: Selim Yağbasan
- Öğrenci Numarası: 250541111
- Ders: Nesne Tabanlı Programlama (YMH 219)
