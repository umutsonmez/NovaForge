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
Arama için optimize edildi (2026-12-08). Türkçe'de bu tür oyunlar en çok "su sıralama" ve "renk sıralama" diye aranıyor;
İngilizce'de "water sort", "color sort", "liquid sort". Bu kelimeler başlıkta, kısa açıklamada ve tam açıklamada doğal
biçimde (3–5 kez) geçiyor. Google Play anahtar kelime doldurmayı, "en iyi / 1 numara" gibi ifadeleri ve başlıkta emojiyi
yasaklıyor; metinler bunlara uymaktadır.

### Türkçe (tr-TR, varsayılan)
**Uygulama adı (en fazla 30):** Renk Bahçesi: Su Sıralama

**Kısa açıklama (en fazla 80):** Su sıralama bulmacası: renkleri tüplere dök, ayır. Sakin, internetsiz zeka oyunu

**Tam açıklama:**
```
Renk Bahçesi, gözü ve zihni dinlendiren bir su sıralama bulmacası. Renkli sıvıları tüpler arasında dök, her tüpte tek bir renk kalana kadar ayır. Zaman baskısı yok, acele yok: yalnızca sen, renkler ve akıcı dökümler.

Kolay başlar, adım adım zorlaşır. Renk sıralama oyunlarını seviyorsan, kısa molalarda beynini çalıştıracak sakin bir zeka oyunu arıyorsan Renk Bahçesi tam sana göre.

NASIL OYNANIR
• Bir tüpe dokun, sonra dökmek istediğin tüpe dokun.
• Sıvı yalnızca boş tüpe ya da aynı rengin üstüne, yer varsa dökülür.
• Her tüp tek renk olunca bölüm biter.

ÖZELLİKLER
• Yolculuk modunda sınırsız bölüm. Her bölümün çözülebildiği doğrulanmıştır.
• Meydan Okuma ve Usta modlarında hamle sınırıyla gerçek bir sınav.
• Yeni mekanikler: gizli renkler, kilitli tüpler, donmuş tüpler, tek renk tüpleri ve tek yönlü vanalar.
• Her gün yeni bir günlük bulmaca, seri ödülleri, günlük ve haftalık görevler.
• Mevsimlik etkinlikler ve özel ödüller.
• Bulmaca çözdükçe pigment kazan, altı dünyayı aşama aşama canlandır.
• Koleksiyon: şişe, sıvı, palet, tema, parçacık ve dekor.
• Takıldığında ipucu ya da ek boş tüp. Dökülen geri alınmaz; her hamle önemli.
• Karanlık mod, renk körlüğü için renk sembolleri ve hareketi azaltma seçeneği.
• İnternetsiz oynanır, her yaşa uygundur.

Sıvı ayırma ve su sıralama bulmacalarını sevenler için sade, şık ve rahatlatıcı bir deneyim. Hemen başla, renkleri yerine dök!
```

### English (en-US)
**App name (max 30):** Hue Haven: Water Sort Puzzle

**Short description (max 80):** Water sort puzzle: pour and sort colors into tubes. A calm, offline brain game.

**Full description:**
```
Hue Haven is a calm water sort puzzle made to relax your eyes and your mind. Pour colorful liquids between tubes until every tube holds a single color. No timers, no rush: just you, the colors and wonderfully smooth pours.

Easy to learn, gently challenging to master. If you love color sort and liquid sort games, or want a peaceful brain game for short breaks, Hue Haven is for you.

HOW TO PLAY
• Tap a tube, then tap the tube you want to pour into.
• Liquid can only be poured onto the same color, or into an empty tube, when there is room.
• Sort every tube into one color to finish the level.

FEATURES
• Endless Journey levels, every one verified solvable.
• Challenge and Master modes with move limits for a real test.
• Fresh mechanics: hidden colors, locked tubes, frozen tubes, single-color tubes and one-way valves.
• A new daily puzzle with streak rewards, plus daily and weekly quests.
• Seasonal events with exclusive rewards.
• Earn pigment as you solve and restore six worlds stage by stage.
• Collection: bottles, liquids, palettes, themes, particles and decor.
• Hints and an extra empty tube when you are stuck. No undo: every pour counts.
• Dark mode, color-blind symbols and reduced motion.
• Plays offline and is suitable for all ages.

A clean, elegant and relaxing take on the water sort puzzle. Start pouring and bring the colors home!
```

### App Store
**Altyazı / Subtitle (en fazla 30):** TR `Sakin su sıralama bulmacası` · EN `Calm water sort puzzle`

**Anahtar kelimeler / Keywords (en fazla 100, ad ve altyazıdakileri tekrarlama):**
- TR: `renk,sıvı,ayırma,tüp,zeka,mantık,beyin,rahatlatıcı,internetsiz,şişe,dök,oyun,water,sort`
- EN: `color,liquid,tube,brain,logic,relaxing,offline,bottle,pour,zen,ball,game,match,mind,sorting`
