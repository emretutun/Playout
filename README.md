# Playout

Viz Engine üzerinden video yayın akışı oynatan Windows uygulaması (C#, .NET 8, WinForms).

Uygulama hangi videonun ne zaman gireceğine karar verir ve Viz'e komut yollar. Görüntüyü Viz üretir.
Playout yalnızca video verir; KJ, logo, ticker gibi grafikler anakumanda ve reji uygulamalarından gelir.

> **Durum:** Test sürümü. Ses ve HD yok, gerçek yayına hazır değil. Yalnızca aynı bilgisayardaki Viz'e (127.0.0.1:6100) bağlanır.
> Yayındaki bir Viz'de deneme yapmayın.

## Gerekenler

- Windows ve .NET 8 SDK (Visual Studio ile derlemek için)
- Viz Artist/Engine 3.14, Graphic Hub'a bağlı (3.14.4 ile denendi)
- `ffmpeg` (PATH'te olmalı): videoları dönüştürür, önizleme karesini çıkarır

## Çalıştırma

1. Viz'i aç.
2. `Playout.sln` dosyasını Visual Studio'da açıp **F5**'e bas.
3. İlk kurulumda menüden **Viz → Video sahnesini kur (yoksa)** seç. Graphic Hub'da `/000_WORK/PLAYOUT_VIDEO` sahnesini kurar, varsa dokunmaz.
4. **+ Program**, **+ Reklam** ya da **+ Tanıtım** ile video ekle, satırı seçip **BAŞLAT**'a bas.

## Özellikler

| Özellik | Nasıl çalışır |
|---|---|
| Kesintisiz geçiş | Sıradaki video arkada hazırlanır, süresi gelince öne alınır |
| Sabit saat | Satıra `20:00` yazılır, saati gelince kendiliğinden başlar |
| Yedek video | Boşlukta ve liste bitince döner |
| Reklam kuşağı | Birkaç reklam tek blok olarak eklenir, taşınır, kopyalanır |
| Canlı satır | Operatör bitirene kadar ya da istenirse planlanan süre kadar sürer |
| Günlük akış | Her günün ayrı akışı vardır, yayın sürüyorsa ertesi güne kendiliğinden geçilir |
| Toparlanma | Viz kapanıp açılırsa yayın sürdürülür |
| Yayın kaydı | Neyin saat kaçta, kaç saniye oynadığı günlük CSV dosyasına yazılır |

### Bilinmesi gerekenler

- Sabit saat geldiğinde önceki video sürüyorsa önce o biter. Tam saatinde geçmek için **Sabit saat gelince öncekini kes** açılır.
- **DURDUR** yayını durdurur, ama sonraki sabit saatli satırlar yine saatinde başlar. İstenmiyorsa **Saati gelince kendiliğinden başlat** kapatılır.
- **Liste bitince başa dön** açıksa günün akışı gece yarısına kadar döner.
- Akış kendiliğinden kaydedilir, geri al yoktur.
- Canlı satırda gerçek kamera görüntüsü henüz yok, yerine "CANLI YAYIN" yazılı temsili görüntü döner.

### Kısayollar

| Tuş | İşlev |
|---|---|
| F5 | Seçili satırı başlat |
| F6 | Sonraki satır / canlıyı bitir |
| F7 | Saatli başlat: saate kadar yedek video döner |
| F8 | Durdur |
| F9 | Akışı kontrol et |
| Alt + ↑ / ↓ | Satırı taşı |
| Alt + Shift + ↑ / ↓ | Kuşağı taşı |
| Ctrl + D | Satırı kopyala |
| Delete | Satırı sil |
| Ctrl + S | Şimdi kaydet |

Kısayollar uygulamanın içinde geçerlidir.

## Viz katmanları

| Katman | Kullanan |
|---|---|
| Ön | Playout kullanmaz |
| Orta | Anakumanda ya da reji |
| Arka | Playout videosu (`PLAYOUT_VIDEO`) |

Arka katmana kelebek ya da sponsor gibi başka bir sahne girerse Playout onu atmaz, panelde **VİDEO ALTTA** yazar. Katman boşalınca video geri gelir.
Video o sırada duraklar, akış saati işler; bu yüzden videonun sonu kesilebilir. **BAŞLAT** ve otomatik başlatma arka katmanı Playout'a alır.

## Dosyalar nerede

| Ne | Yer |
|---|---|
| Günlük akışlar | `Belgeler\Playout\Akislar\2026-12-22.json` |
| Dönüştürülen videolar | `C:\ProgramData\vizrt\Viz3\clip\PLAYOUT_TEST` |
| Yayın kayıtları | Uygulamanın çalıştığı klasörde `kayit` (menü: **Akış → Yayın kayıtları klasörü**) |
| Ayarlar | Uygulamanın çalıştığı klasörde `ayar.json` |

Son ikisi Debug ve Release sürümlerinde ayrıdır; `bin` klasörü silinirse onlar da silinir.

## Kod yapısı

| Dosya | Görevi |
|---|---|
| `Yayin.cs` | Yayın motoru: zamanlama, geçiş, yedek, canlı, toparlanma. Okumaya `Tik()` ve `Ilerle()` ile başlayın |
| `VizBaglanti.cs` | Viz'e TCP ile komut yollar, cevabı okur |
| `Planlayici.cs` | Saat hesapları ve tahmini giriş saatleri |
| `Kusaklar.cs` | Reklam kuşağı kuralları |
| `AkisDeposu.cs` | Günlük akış dosyaları |
| `Akis.cs` | Akış satırı, video dönüştürme, liste dosyası, ayarlar |
| `YayinKaydi.cs` | Günlük CSV kaydı |
| `SahneKurucu.cs` | Viz video sahnesini kurar |
| `AnaForm.cs` / `AnaForm.Designer.cs` | Panelin davranışı / görünümü |

### Viz ile ilgili notlar

- Videolar Viz'in **SoftClip** eklentisiyle oynar. DV, I420 ve YUY2 AVI çalışır; MJPEG çalışmaz. Eklenti ses vermez.
- **`live_play_mode` 0 iken `clipFile` vermek Viz'i çökertir.** Kodda hep 1 kalır, değiştirmeyin.
- Gizlenen oynatıcı yeniden açılınca bir siyah kare verir. Bu yüzden geçiş gizleyerek değil, iki kutunun derinliği (Z) değiştirilerek yapılır.

## Yol haritası

- [x] Akış: reklam kuşağı, canlı satır, günlük akış
- [ ] Güvenilirlik: uygulama kapanınca kaldığı yerden devam, alarm
- [ ] Arşiv: video kütüphanesi, kırpma
- [ ] Gerçek yayın çıkışı: Clip Channel ile HD ve ses (video kartı ve lisans gerekir)
- [ ] Bağlantılar: reklamda grafikleri otomatik alma, reklam listesi, rapor
- [ ] Yedek bilgisayar
