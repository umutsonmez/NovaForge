# App Store yayın rehberi (Tiltwell, Mac olmadan)

Mac yok, bu yüzden derleme, imzalama ve yükleme GitHub Actions'taki ücretsiz macOS makinesinde yapılıyor. Repo açık olduğu için bu makine ücretsiz.

Süreç şöyle işliyor: Unity Xcode projesini üretiyor, Xcode arşivliyor ve imzalıyor, sonra build App Store Connect'e (TestFlight) yükleniyor. İmza sertifikası ve profil App Store Connect API anahtarıyla otomatik oluşturuluyor, elle sertifika üretmek gerekmiyor.

## 1. Apple Developer üyeliği (bir kez, yılda 99 $)
1. https://developer.apple.com/programs/enroll adresine git. Apple ID'de iki adımlı doğrulama açık olmalı.
2. **Individual / Sole Proprietor** seç. Mağazada satıcı adı olarak kendi adın görünür.
3. Ödemeyi yap. Onay genelde 24–48 saat sürüyor.
4. Onay gelince developer.apple.com ▸ Account ▸ **Membership details** sayfasından **Team ID**'yi (10 karakter) al.

## 2. AdMob'da iOS uygulaması
1. AdMob ▸ Uygulamalar ▸ **Uygulama ekle** ▸ iOS. "Desteklenen bir mağazada yayında mı?" sorusuna **Hayır** de. Ad: Tiltwell.
2. Uygulama kimliğini (`ca-app-pub-…~…`) not al.
3. Aynı uygulamada iki reklam birimi aç: **Ödüllü** (rewarded) ve **Geçiş** (interstitial). Kimlikleri (`…/…`) not al.
4. Privacy & messaging bölümünde:
   - Mevcut GDPR mesajına iOS uygulamasını da ekle.
   - **IDFA açıklama mesajı** (iOS) oluştur ve yayınla. Bu mesaj Apple'ın izin penceresinden (ATT) önce gösteriliyor.
5. Uygulama mağazada yayınlandıktan sonra AdMob'dan **mağazaya bağla** yap.

Kimlikleri projeye girmek:
- App ID: `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset` dosyasında `adMobIOSAppId`.
- Reklam birimleri: `Assets/Tiltwell/AdMobSettings.asset` dosyasında `iosRewarded` ve `iosInterstitial`.

Bu kimlikler eksikse iOS derlemesi bilerek hata veriyor.

## 3. App Store Connect'te uygulama kaydı
1. developer.apple.com ▸ Certificates, Identifiers & Profiles ▸ **Identifiers** ▸ **+** ▸ App IDs ▸ App. Değerler:
   - Explicit Bundle ID: `com.umutsonmez.tiltwell`
   - Açıklama: Tiltwell
   - Ek bir yetenek (capability) seçme.
2. appstoreconnect.apple.com ▸ Apps ▸ **+ New App**. Değerler:
   - Platform: iOS
   - Ad: Tiltwell (isim alınmışsa "Tiltwell: Color Drop" gibi bir ek koy)
   - Birincil dil: Türkçe
   - Bundle ID: yukarıdaki
   - SKU: `tiltwell-ios`
   - Erişim: Full Access
3. Users and Access ▸ **Integrations** ▸ App Store Connect API ▸ Team Keys ▸ **Generate API Key**. Rol **Admin** olmalı, çünkü otomatik imzalama sertifika oluşturuyor.
   - `.p8` dosyası **yalnızca bir kez** indirilebiliyor, güvenli bir yerde sakla.
   - **Key ID** ve **Issuer ID** değerlerini not al.

## 4. GitHub secrets (bir kez)
github.com/umutsonmez/NovaForge ▸ Settings ▸ Secrets and variables ▸ Actions ▸ **New repository secret** ile şunları ekle:

| Ad | Değer |
|---|---|
| `UNITY_EMAIL` | Unity hesabının e-postası |
| `UNITY_PASSWORD` | Unity hesabının şifresi. Google ile giriş yapıyorsan önce id.unity.com'dan bir şifre belirle. |
| `APPLE_TEAM_ID` | 1. adımdaki Team ID |
| `ASC_KEY_ID` | API Key ID |
| `ASC_ISSUER_ID` | Issuer ID |
| `ASC_KEY_P8` | `.p8` dosyasının tüm içeriği, `-----BEGIN PRIVATE KEY-----` satırları dahil |

Secret'lar şifreli saklanıyor ve loglarda görünmüyor. Repo açık olsa da kimse okuyamıyor.

## 5. Derleme ve TestFlight
1. GitHub ▸ **Actions** ▸ **Tiltwell iOS** ▸ **Run workflow** ▸ sürüm `1.0`.
2. İlk çalıştırma yaklaşık 40–60 dakika sürüyor (Unity kurulumu dahil). Sonraki çalıştırmalar daha kısa.
3. Build numarası otomatik olarak çalıştırma numarası oluyor. Her yükleme farklı olmak zorunda, bu yüzden bunu elle değiştirme.
4. Build, App Store Connect ▸ TestFlight'ta 15–30 dakika içinde "işleniyor"dan "hazır"a geçiyor.
5. iPhone'u olan bir arkadaşı App Store Connect'e kullanıcı olarak ekle (Users and Access). Böylece dahili test için TestFlight'tan yükleyebilir. Reklamları ve ATT penceresini ilk kez gerçek cihazda görmenin tek yolu bu.

Unity tarafı Windows'ta da denenebilir: **NOVAFORGE ▸ Tiltwell ▸ Build Release Xcode Project (iOS)**. Bu yalnızca Xcode projesini üretiyor, imzalama ve yükleme Mac gerektiriyor.

## 6. Mağaza sayfası
- **Ekran görüntüleri:** Uygulama yalnızca iPhone için ayarlı, iPad görüntüsü gerekmiyor. 6.9" boyutunda (1320×2868), 3 ile 10 arası görüntü gerekiyor.
- **Metinler:** `docs/store/` içindeki metinler kullanılabilir. Alt başlık en fazla 30, anahtar kelimeler en fazla 100 karakter.
- **URL'ler:**
  - Gizlilik politikası: https://umutsonmez.github.io/NovaForge/tiltwell/privacy.html
  - Destek ve pazarlama URL'si: `umutsonmez.github.io` alan adında bir sayfa olmalı, yoksa AdMob `app-ads.txt` doğrulamasını yapamıyor.
- **Kategori:** Games ▸ Puzzle. **Fiyat:** Ücretsiz.
- **Yaş derecelendirmesi anketi:** Şiddet yok. Reklam var (anketin yeni sürümünde soruluyor).
- **App Privacy (veri etiketleri):** AdMob için şunlar işaretlenmeli:
  - Identifiers ▸ Device ID: Third-Party Advertising, tracking için evet
  - Usage Data ▸ Product Interaction, Advertising Data: Third-Party Advertising ve Analytics
  - Diagnostics ▸ Crash Data, Performance Data
  - Location ▸ Coarse Location (IP'den): Third-Party Advertising

  Bunların hiçbiri kullanıcı kimliğine bağlı değil. Tracking "evet" olduğu için ATT izni zorunlu; bu izni UMP'nin IDFA mesajı istiyor.
- **Export compliance:** Info.plist'e `ITSAppUsesNonExemptEncryption = false` otomatik yazılıyor (`IosInfoPlistPostprocess`), bu yüzden soru çıkmıyor.

## 7. İncelemeye gönderme
1. App Store sekmesinde **1.0** sürümünü aç.
2. Build olarak TestFlight'taki build'i seç.
3. Review notes alanına "Giriş gerekmez. Reklamlar AdMob üzerinden." yaz.
4. **Submit for Review**. İnceleme genelde 1–3 gün sürüyor.

## Notlar
- Apple, Nisan 2026'dan beri iOS 26 SDK ile derleme istiyor. Bu yüzden workflow `macos-26` makinesinde en güncel kararlı Xcode'u kullanıyor.
- Unity Personal lisansı her çalıştırmada etkinleştiriliyor ve iş bitince geri bırakılıyor.
- **Kendi reklamına tıklama.** Arkadaşının iPhone'unu AdMob'a test cihazı olarak ekle.
