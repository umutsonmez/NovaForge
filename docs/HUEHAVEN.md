# Renk Bahçesi / Hue Haven

Premium, minimal water sort bulmacası. Hedef: sakin, olgun, "çocuksu olmayan" bir görünüm; global (TR + EN) yayın.
Güncel durum ve eksikler: [DEVELOPMENT_STATUS.md](../DEVELOPMENT_STATUS.md).

## Yerleşim
| Yer | İçerik |
|---|---|
| `Packages/com.novaforge.huehaven/Runtime/Logic` | Motor-bağımsız oyun mantığı (kurallar, çözücü, bölüm üretici, profil/meta, metinler). `noEngineReferences`. |
| `Packages/com.novaforge.huehaven/Runtime/Unity` | Görünümler (her MonoBehaviour kendi dosyasında), `HueApp` (composition root), `TubeView` + `HueTube.shader`, UI kiti `HueUI`. |
| `Packages/com.novaforge.huehaven/Editor` | `HueSceneBuilder` (font/malzeme/sahne), `HueSoundBuilder` (sentez ses + müzik), `HueReleaseBuild` (APK/AAB/iOS), `HueArtBuilder` (ikon, öne çıkan grafik, mağaza ekran görüntüsü çerçeveleri; bkz. [docs/store/huehaven](store/huehaven/README.md)). |
| `Packages/com.novaforge.huehaven/Tests` | Editor (mantık) + PlayMode (uçtan uca) testleri. |
| `Projects/HueHaven` | Oyunun Unity projesi (paketi `file:` ile kullanır). |
| `tools/dotnet/HueHaven*` | Unity'siz `dotnet test` doğrulaması. |

## Mimari kararlar
- **Mantık motordan ayrı.** `HueRules`/`HueGame`/`HueSolver`/`HueLevels` saf C#; Unity yalnızca çizer ve girdi verir.
- **Her bölüm doğrulanmış çözümle gelir.** Üretici (`HueLevels.Generate`) DFS çözücüyle çözülemeyen veya hazır çözülmüş
  dağılımları reddeder; `LevelDef.Solution` saklanır. İpucu da aynı çözücüden gelir (arka plan iş parçacığında).
- **Deterministik.** Bölüm id + tohum aynı dağılımı verir (`HueRandom`, xorshift). Günlük bulmaca `d` + yyyymmdd.
- **UI kodla kurulur.** Her ekran `HueView`; açılışta ve tema/dil değişince (`LookChanged`) yeniden kurulur. Sahne yalnızca
  boş görünüm nesneleri + id taşır, bağlantı kayması olmaz. Sahne `HueSceneBuilder` ile üretilir (elle düzenlenmez).
- **Tüp tek quad + SDF shader.** Cam, sıvı katmanları, eğikken düz kalan yüzey, menisküs, buz, parıltı tek malzemede.
- **Kayıt:** `SaveSlot<HueProfile>` ("hue_profile", `Version = 1`, `Normalize()` ile ileri uyum). Ekonomi/istatistik/görev/başarım
  Core servislerinde.
- **Pay-to-win yok.** Kozmetikler yalnızca görünüş; yardımcılar (ipucu, tüp) oyunla ve ödüllü reklamla da kazanılır.

## Oyun
- Kurallar: üstteki aynı renk blok, boş tüpe ya da aynı renkli üste ve yer varsa dökülür. Geri al, baştan, ipucu, ek tüp (en çok 2).
- Modlar: **Yolculuk** (Relax, sınırsız), **Meydan Okuma** (hamle sınırı, 12. bölümde açılır), **Usta** (30. bölümde açılır),
  **Günlük** (seri ödüllü), **Etkinlik** (mevsimlik, 10 bulmaca, ödül kozmetik).
- Mekanikler (her biri ilk görüldüğünde eğitim popup'ı ile): gizli katman (21+), kilitli tüp (41+), donmuş tüp (61+),
  renk sınırlı tüp (81+), tek yönlü vana (101+).
- 6 dünya × 6 aşama; bulmacalar pigment kazandırır, pigmentle aşamalar canlandırılır.
- Koleksiyon: şişe, sıvı, palet, tema, parçacık, dekor; nadirlik kademeli; altın, başarım veya etkinlikle açılır.
- Erişilebilirlik: karanlık mod, renk sembolleri (renk körlüğü), hareketi azalt.

## Komutlar
```bash
# Mantık testleri (Unity'siz)
dotnet test tools/dotnet/HueHavenTests
# Sahneyi yeniden üret
Unity.exe -batchmode -nographics -projectPath Projects/HueHaven -executeMethod NovaForge.HueHaven.Editor.HueSceneBuilder.BuildScene -quit
# PlayMode testleri
Unity.exe -batchmode -projectPath Projects/HueHaven -runTests -testPlatform PlayMode -testFilter NovaForge.HueHaven.PlayTests
# Geliştirme APK'sı (test reklamları)
Unity.exe -batchmode -nographics -projectPath Projects/HueHaven -buildTarget Android -executeMethod NovaForge.HueHaven.Editor.HueReleaseBuild.BuildTestApk
```
Release (`BuildAab`, `BuildIos`), gerçek AdMob kimlikleri girilmeden çalışmayı reddeder; imza bilgisi Tiltwell'deki gibi
ortam değişkenlerinden gelir (`NF_KEYSTORE`, `NF_KEYSTORE_PASS`, `NF_KEY_ALIAS`, `NF_KEY_PASS`).
