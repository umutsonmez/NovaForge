# Renk Bahçesi / Hue Haven: Geliştirme Durumu

_Son güncelleme: 2026-12-08_. Mimari ve komutlar: [docs/HUEHAVEN.md](docs/HUEHAVEN.md).

Kural: burada "tamam" yazan her şey çalıştırılarak doğrulandı. Doğrulanmamış ya da eksik olan açıkça yazılır.

## Doğrulama
| Kontrol | Sonuç |
|---|---|
| `dotnet test tools/dotnet/HueHavenTests` (kurallar, çözücü, bölüm üretimi, meta) | 25/25 geçti |
| Unity PlayMode (`NovaForge.HueHaven.PlayTests`) | 6/6 geçti: dökümde hedef tüpte yükselen katman doğru renkte; 1. bölüm çözümle oynanıp kazanılıyor + ödül; animasyon beklemeden art arda dokunulan tüm hamleler kuyrukla uygulanıp bölüm kazanılıyor; geri al / baştan / ek tüp; tüm ekran ve popup'lar açılıyor; canlandırma pigment harcıyor + tema değişimi |
| Ekran görüntüsü taraması (1080×2340, TR) | 28 kare: tüm ekranlar, 7 farklı bölüm, döküm anı, zafer, eğitim, duraklat, hamle bitti, karanlık mod, renk sembolleri |
| Mağaza görselleri | `HueArtBuilder` ile üretildi ve gözle kontrol edildi: ikon, öne çıkan grafik (TR/EN), 42 başlıklı ekran görüntüsü (TR/EN × Play/iPhone/iPad) |
| Gerçek cihaz (Android APK) | Galaxy S22'ye kuruldu, açılıyor, açılışta Unity/Android hata günlüğü temiz. Kullanıcı oynadı: geri bildirimle canlı renkler, döküm kuyruğu ve tek ton katmanlar eklendi |

## Tamamlandı
- Akıcı giriş: döküm sürerken dokunuşlar kuyruğa alınır; bağımsız tüplerde dökümler aynı anda oynar.
- Çekirdek oyun: dökme kuralları, geri al (sınırsız), baştan, ipucu (çözücüden), ek tüp (en çok 2), hamle sınırı, yıldız (par bazlı).
- Her bölümün doğrulanmış çözümü; deterministik üretim; zorluk eğrisi; her 10 bölümde "zor" bölüm.
- Modlar: Yolculuk, Meydan Okuma (12+), Usta (30+), Günlük (seri + seri bonusu), Mevsimlik etkinlik (4 mevsim, 10 bulmaca, kozmetik ödül).
- Mekanikler + eğitimleri: gizli katman, kilitli tüp, donmuş tüp, renk sınırlı tüp, tek yönlü vana.
- 6 dünya × 6 aşama canlandırma (pigment ekonomisi, açılma animasyonu).
- Koleksiyon: 29 kozmetik, 6 yuva, 4 nadirlik; altın / başarım / etkinlik ile açılma; giyme.
- Günlük hediye takvimi, 4 günlük + 4 haftalık görev, 12 başarım, istatistikler + kişisel rekorlar.
- 20 görünüm (13 ekran + 7 popup); tüm butonlar bağlı (PlayMode testi her ekranı açıyor).
- TR + EN yerelleştirme (tüm metinler `HueStrings`), dil değişimi anında yeniden kuruluyor.
- Açık / karanlık mod, renk sembolleri, hareketi azalt; tablet en-boy oranı uyumu (`HueCanvasFit`).
- Kodla sentezlenen sesler + ortam müziği (lisans sorunu yok).
- Reklam: ödüllü (2× ödül, +5 hamle, ipucu/tüp, mağazada altın) ve bölüm arası geçiş reklamı; Core reklam politikası + UMP onayı. Şu an **test kimlikleri**.
- Kayıt: sürümlü profil (`Version = 1`), çevrimdışı çalışır.
- Uygulama ikonu, öne çıkan grafik, başlıklı mağaza ekran görüntüleri ve TR/EN mağaza metinleri: `docs/store/huehaven/`.
- Düzeltme: boş ya da yarı dolu tüpe dökerken yükselen sıvı bir an siyah görünüyordu (hedefin renkleri dökümden önce atanmıyordu).
- Gizlilik politikası yayında: https://umutsonmez.github.io/NovaForge/huehaven/privacy.html (kaynak `docs/store/huehaven/privacy.html`, `gh-pages` dalı). Ayarlar'da gizlilik ve destek (tiltwell.support@gmail.com) bağlantıları.
- Hedef kitle çocuklar dahil herkes (Google Play Families): `HueApp.ChildDirected`. Tüm reklam istekleri çocuğa yönelik işaretli (TFCD, en fazla G derecelendirme), UMP'de onay yaşı altı, kişiselleştirilmiş reklam yok, iOS'ta takip izni istenmez.
- AdMob gerçek kimlikleri girildi (2026-12-08): Android uygulama `~1411835657`, iOS uygulama `~8181645176`, her platformda ödüllü + geçiş birimi. `HueReleaseBuild.VerifyAds` ile doğrulandı. Geliştirme build'leri yine test reklamı gösterir. iOS'ta takip izni açıklaması boş (ATT yok).
- AdMob hesap ayarları (tüm oyunlar): en fazla G derecelendirme; flört, cinsellik, kumar, alkol, kilo verme, sansasyon, kozmetik prosedür, ilaç/takviye, siyaset kategorileri engelli. GDPR mesajına Hue Haven eklendi, gizlilik URL'si girildi.
- Google Play (2026-12-08): uygulama `com.umutsonmez.huehaven` oluşturuldu; mağaza girişi varsayılan en-US + tr-TR (ASO metinleri), kategori Bulmaca, 5 etiket; tüm uygulama içeriği beyanları (hedef kitle 6+ dahil tüm yaşlar, Families, Öğretmen Onaylı başvurusu, IARC: PEGI 3 / ESRB Everyone, veri güvenliği, reklam kimliği yok). AAB 1.0 (1), yeni yükleme anahtarı `~/keys/huehaven-upload.jks` (repo dışında) ile imzalandı, kapalı test (Alpha) incelemesine gönderildi. Sonraki: 12+ testçi × 14 gün, sonra üretime erişim başvurusu. Oynanış (2026-12-08): geri al / baştan düğmeleri kaldırıldı; takılınca "Takıldın" penceresi (+1 tüp: eldeki tüp ya da ödüllü reklam, tekrar dene, ana menü). Play'e 1.0 (2) olarak gidecek.
- App Store (2026-12-08): bundle id kaydı, uygulama (en-US + tr), uygulama bilgileri, yaş 4+, App Privacy (izleme yok, kullanıcıya bağlı değil), metinler, ekran görüntüleri (geri almasız arayüzle yeniden üretildi). Xcode projesi `Projects/HueHaven/Builds/HueHaven-iOS-1.0-1.zip` (Windows'ta dışa aktarıldı, Mac araçlarının çalıştırma izinleri zip'te korunuyor, içinde OKU-BENI.txt) Mac'i olan bir arkadaşa gönderilip arşivlenecek ve yüklenecek.
- Release betikleri: test APK, imzalı AAB, iOS Xcode projesi (gerçek reklam kimliği yoksa reddeder).

## Eksik / bekleyen (dürüst liste)
- **Uygulama içi satın alma yok.** Core'da Unity IAP adaptörü yok; "Reklamları kaldır" satırı "Henüz yok" gösterir, sahte satın alma yok.
- **Çift bölmeli tüp** mekaniği yapılmadı.
- İpucu hedef vurgusu (kaynak seçildikten sonra) otomatik testle doğrulanmadı.
