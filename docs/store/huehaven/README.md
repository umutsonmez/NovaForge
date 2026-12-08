# Renk Bahçesi / Hue Haven: mağaza görselleri ve metinleri

## Dosyalar
| Dosya | Nereye | Boyut |
|---|---|---|
| `icon-512.png` | Play Console ▸ Uygulama simgesi | 512 × 512, 32 bit PNG |
| `icon-1024.png` | App Store simgesi (Xcode, alfa kanalı yok) | 1024 × 1024 |
| `feature-tr-1024x500.png`, `feature-en-1024x500.png` | Play Console ▸ Öne çıkan grafik (dile göre) | 1024 × 500 |
| `android-tr/`, `android-en/` | Play Console ▸ Telefon ekran görüntüleri | 1080 × 1920 (9:16) |
| `ios-tr/`, `ios-en/` | App Store ▸ iPhone 6.9" | 1206 × 2622 |
| `ipad-tr/`, `ipad-en/` | App Store ▸ iPad 13" | 2064 × 2752 |

Ekran görüntüleri sırası: 1 oyun, 2 döküm, 3 dünya canlandırma, 4 mekanikler, 5 günlük, 6 koleksiyon, 7 karanlık mod.
Mağazaların güncel boyut kurallarına yüklemeden önce bir kez daha bakın.

## Yeniden üretme
Unity batch, grafik gerektirdiği için `-nographics` **olmadan** çalıştırılır.

- **Simge ve öne çıkan grafik:** Unity'de **NOVAFORGE ▸ Hue Haven ▸ Regenerate App Icon and Feature Graphic**
  (`HueArtBuilder.BuildIconAndFeature`). Oyunun kendi tüp shader'ı, fontları ve renkleriyle çizer.
  Simgeyi `Assets/HueHaven/Art/AppIcon.png` olarak kaydeder ve varsayılan oyuncu simgesi yapar.
- **Ekran görüntüleri:** iki adım.
  1. Geçici bir PlayMode yakalama testi oyunu açar ve ham kareleri alır: telefon için 1080 × 2340, tablet için
     2064 × 2752. Dosya adları `{dil}_{anahtar}.png` ve `{dil}_tab_{anahtar}.png` olur. Bu test repoya girmez.
  2. `NF_HUE_RAW=<ham klasör>` ortam değişkeniyle `-executeMethod NovaForge.HueHaven.Editor.HueArtBuilder.ComposeScreenshots`
     çalıştırılır. Her kareyi başlıklı mağaza çerçevesine yerleştirir. Başlıklar `HueArtBuilder.Shots` içindedir.

## Gizlilik ve uygulama içeriği
- Gizlilik politikası: https://umutsonmez.github.io/NovaForge/huehaven/privacy.html
  (kaynak `privacy.html`; değişince `gh-pages` dalındaki `huehaven/privacy.html` güncellenip push edilir).
- Destek e-postası: tiltwell.support@gmail.com.
- **Hedef kitle: çocuklar dahil herkes.** Play Console'da yaş gruplarına 13 yaş altı da seçilir, yani uygulama Families
  politikasına tabidir. Kodda tüm reklamlar çocuğa yönelik istenir (`HueApp.ChildDirected`).
  - Reklam içerir: evet. Reklam kimliği: kişiselleştirme için kullanılmaz.
  - Veri güvenliği: yalnızca AdMob'un işlediği cihaz/teknik veriler (IP, cihaz bilgisi, reklam etkileşimi). Amaç reklam
    ve dolandırıcılığı önleme; aktarımda şifreli. Giriş gerekmez, uygulama kendisi veri toplamaz.
  - AdMob hesabında uygulama için "çocuklara yönelik" ayarı da açılmalı.
- App Store: yaş derecelendirmesi 4+. Kids kategorisi seçilmez; seçilirse üçüncü taraf reklam kuralları daha sıkıdır.

## Mağaza metni

### Türkçe
**Uygulama adı (Play, en fazla 30):** Renk Bahçesi: Sıvı Ayırma

**App Store altyazısı (en fazla 30):** Sakin renk ayırma bulmacası

**Kısa açıklama (Play, en fazla 80):** Renkli sıvıları tüplere dök, her tüpü tek renk yap. Sakin, zamansız bir bulmaca.

**Uzun açıklama:**
Renk Bahçesi, gözü ve zihni dinlendiren bir sıvı ayırma bulmacası. Tüpler arasında renkleri dök, her tüpte tek bir
renk kalsın. Zaman baskısı yok, acele yok. Yalnızca sen, renkler ve tatmin edici dökümler.

- Yolculuk modunda sınırsız, her biri çözülebilir olarak doğrulanmış bölüm.
- Meydan Okuma ve Usta modlarında hamle sınırıyla gerçek bir sınav.
- Yeni mekanikler: gizli renkler, kilitli tüpler, donmuş tüpler, tek renk tüpleri ve tek yönlü vanalar.
- Her gün yeni bir bulmaca, seri ödülleri, günlük ve haftalık görevler.
- Mevsimlik etkinlikler ve özel ödüller.
- Bulmaca çözdükçe pigment kazan, altı dünyayı aşama aşama canlandır.
- Koleksiyon: şişe, sıvı, palet, tema, parçacık ve dekor.
- Takıldığında geri al, ipucu ve ek tüp.
- Karanlık mod, renk körlüğü için renk sembolleri ve hareketi azaltma seçeneği.
- İnternetsiz oynanır.

**App Store anahtar kelimeleri (en fazla 100):** sıvı,ayırma,renk,tüp,bulmaca,su,sort,rahatlatıcı,zeka,mantık,beyin,sakin

### English
**App name (Play, max 30):** Hue Haven: Water Sort Puzzle

**App Store subtitle (max 30):** A calm colour sorting puzzle

**Short description (Play, max 80):** Pour the colours until every tube holds just one. A calm, timeless puzzle.

**Full description:**
Hue Haven is a water sort puzzle made to calm your eyes and your mind. Pour colours between tubes until every tube
holds a single colour. No timers, no rush: just you, the colours and wonderfully smooth pours.

- Endless Journey levels, every one verified solvable.
- Challenge and Master modes with move limits for a real test.
- Fresh mechanics: hidden colours, locked tubes, frozen tubes, single-colour tubes and one-way valves.
- A new daily puzzle with streak rewards, plus daily and weekly quests.
- Seasonal events with exclusive rewards.
- Earn pigment as you solve and restore six worlds stage by stage.
- Collection: bottles, liquids, palettes, themes, particles and decor.
- Undo, hints and an extra tube when you are stuck.
- Dark mode, colour-blind symbols and reduced motion.
- Plays offline.

**App Store keywords (max 100):** water,sort,color,colour,tube,puzzle,liquid,relaxing,calm,brain,logic,zen,pour
