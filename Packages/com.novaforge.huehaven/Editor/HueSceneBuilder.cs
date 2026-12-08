using System.IO;
using NovaForge.Core.UI;
using NovaForge.Editor;
using NovaForge.HueHaven.Unity;
using NovaForge.UI;
using NovaForge.Unity.Audio;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Editor
{
    /// <summary>
    /// NOVAFORGE ▸ Hue Haven ▸ Build Game Scene: creates the font assets, tube material and HueAssets, then generates
    /// the whole scene (camera, app, UI root, every view) and makes it the only build scene. Views build their content
    /// at runtime, so the scene only holds empty view objects with their ids.
    /// </summary>
    public static class HueSceneBuilder
    {
        public const string ScenePath = "Assets/HueHaven/HueHaven.unity";
        public const string PackageRoot = "Packages/com.novaforge.huehaven/Runtime";
        public const string AssetsPath = PackageRoot + "/HueAssets.asset";
        public const string MaterialPath = PackageRoot + "/Shaders/HueTube.mat";
        public const string AdMobSettingsPath = "Assets/HueHaven/AdMobSettings.asset";
        public const string BundleId = "com.umutsonmez.huehaven";
        /// <summary>Planned public URL of the privacy policy (source: docs/store/huehaven/privacy.html, published on the gh-pages branch).</summary>
        public const string PrivacyPolicyUrl = "https://umutsonmez.github.io/NovaForge/huehaven/privacy.html";
        public const string SupportEmail = "tiltwell.support@gmail.com";

        private const string Latin = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~·–—…’“”çÇğĞıİöÖşŞüÜâÂîÎûÛéÉ";

        [MenuItem("NOVAFORGE/Hue Haven/Build Game Scene", priority = 0)]
        public static void BuildScene()
        {
            if (HueSoundBuilder.LoadLibrary() == null) HueSoundBuilder.Build();
            CreateAssets();
            Build();
        }

        public static HueAssets CreateAssets()
        {
            var assets = AssetDatabase.LoadAssetAtPath<HueAssets>(AssetsPath);
            if (assets == null)
            {
                assets = ScriptableObject.CreateInstance<HueAssets>();
                AssetDatabase.CreateAsset(assets, AssetsPath);
            }
            assets.body = Font("Manrope-Medium", Latin);
            assets.bold = Font("Manrope-Bold", Latin);
            assets.display = Font("Fraunces-SemiBold", Latin);
            assets.icons = Font("MaterialIconsOutlined-Regular", null, ".otf");
            var theme = ThemeAssets.LoadDefault() ?? throw new FileNotFoundException(ThemeAssets.DefaultThemePath);
            assets.rounded = theme.rounded;
            assets.circle = theme.circle;
            assets.softShadow = theme.softShadow;

            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(PackageRoot + "/Shaders/HueTube.shader") ?? throw new FileNotFoundException("HueTube.shader");
            if (mat == null)
            {
                mat = new Material(shader) { name = "HueTube" };
                AssetDatabase.CreateAsset(mat, MaterialPath);
            }
            mat.shader = shader;
            assets.tube = mat;
            EditorUtility.SetDirty(assets);
            AssetDatabase.SaveAssets();
            return assets;
        }

        private static TMP_FontAsset Font(string file, string prefill, string ext = ".ttf")
        {
            string path = $"{PackageRoot}/Fonts/{file} SDF.asset";
            var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (fa != null) return fa;
            var font = AssetDatabase.LoadAssetAtPath<Font>($"{PackageRoot}/Fonts/{file}{ext}") ?? throw new FileNotFoundException(file + ext);
            fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            fa.name = file + " SDF";
            AssetDatabase.CreateAsset(fa, path);
            fa.atlasTextures[0].name = fa.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            if (prefill != null) fa.TryAddCharacters(prefill, out _);
            EditorUtility.SetDirty(fa);
            AssetDatabase.SaveAssets();
            return fa;
        }

        private static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Load after NewScene: opening a scene unloads unused assets, which kills earlier in-memory references.
            var assets = AssetDatabase.LoadAssetAtPath<HueAssets>(AssetsPath);
            var skin = HueStyle.Skin("theme.ivory", false);

            var cam = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = skin.Background;
            cam.orthographic = true;
            cam.tag = "MainCamera";
            cam.gameObject.AddComponent<AudioListener>();

            var root = UIMenu.CreateUIRoot();
            root.name = "Hue UI";
            root.AddComponent<HueCanvasFit>();
            var manager = root.GetComponent<UIManager>();
            var mso = new SerializedObject(manager);
            var dim = (Image)mso.FindProperty("popupDim").objectReferenceValue;
            dim.color = skin.Dim;
            mso.FindProperty("initialScreen").stringValue = HueViews.Splash;
            mso.ApplyModifiedPropertiesWithoutUndo();

            var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(root.transform, false);
            UIMenu.Stretch(bgGo, root.transform);
            bgGo.transform.SetAsFirstSibling();
            var bg = bgGo.GetComponent<Image>();
            bg.color = skin.Background;
            bg.raycastTarget = false;
            bgGo.AddComponent<HueBackground>();

            var appGo = new GameObject("HueHaven");
            appGo.SetActive(false); // fields before Awake
            var app = appGo.AddComponent<HueApp>();
            var so = new SerializedObject(app);
            so.FindProperty("assets").objectReferenceValue = assets;
            so.FindProperty("privacyPolicyUrl").stringValue = PrivacyPolicyUrl;
            so.FindProperty("supportEmail").stringValue = SupportEmail;
            so.FindProperty("adMobSettings").objectReferenceValue = AdMobSettingsAsset();
            so.FindProperty("background").objectReferenceValue = bg;
            so.FindProperty("popupDim").objectReferenceValue = dim;
            so.ApplyModifiedPropertiesWithoutUndo();
            var audio = appGo.AddComponent<AudioService>();
            var library = HueSoundBuilder.LoadLibrary();
            var aso = new SerializedObject(audio);
            aso.FindProperty("library").objectReferenceValue = library;
            aso.ApplyModifiedPropertiesWithoutUndo();
            appGo.SetActive(true);
            if (assets == null || assets.tube == null || assets.body == null) throw new System.InvalidOperationException("HueAssets not wired: " + AssetsPath);

            Screen<SplashView>("Splash", HueViews.Splash);
            Screen<MainMenuView>("MainMenu", HueViews.Main);
            Screen<GameplayView>("Gameplay", HueViews.Gameplay);
            Screen<ModeSelectView>("Modes", HueViews.Modes);
            Screen<LevelSelectView>("LevelSelect", HueViews.Levels);
            Screen<WorldMapView>("WorldMap", HueViews.WorldMap);
            Screen<WorldView>("World", HueViews.World);
            Screen<DailyView>("Daily", HueViews.Daily);
            Screen<CollectionView>("Collection", HueViews.Collection);
            Screen<RewardsView>("Rewards", HueViews.Rewards);
            Screen<AchievementsView>("Achievements", HueViews.Achievements);
            Screen<HueShopView>("Shop", HueViews.Shop);
            Screen<StatisticsView>("Statistics", HueViews.Stats);
            Popup<PauseView>("Pause", HueViews.Pause);
            Popup<VictoryView>("Victory", HueViews.Victory);
            Popup<GameOverView>("GameOver", HueViews.GameOver);
            Popup<StuckView>("Stuck", HueViews.Stuck);
            Popup<HueSettingsView>("Settings", HueViews.Settings);
            Popup<LanguageView>("Language", HueViews.Language);
            Popup<HueConfirm>("Confirm", HueViews.Confirm);
            Popup<TutorialView>("Tutorial", HueViews.Tutorial);

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.productName = "Renk Bahçesi";
            PlayerSettings.companyName = "Umut Sönmez";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, BundleId);
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, BundleId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.backgroundColor = skin.Background;
            Debug.Log($"[HueHaven] Scene built: {ScenePath}");
        }

        private static void Screen<T>(string name, string id) where T : HueView
        {
            var v = UIMenu.CreateView<T>(name, UIViewKind.Screen, id);
            var so = new SerializedObject(v);
            so.FindProperty("transition").enumValueIndex = (int)UITransition.Fade;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Popup<T>(string name, string id) where T : HueView
        {
            var v = UIMenu.CreateView<T>(name, UIViewKind.Popup, id);
            var so = new SerializedObject(v);
            so.FindProperty("transition").enumValueIndex = (int)UITransition.FadeScale;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Game-side AdMob ad unit ids (empty until the AdMob account exists: development builds use test ads).</summary>
        private static ScriptableObject AdMobSettingsAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AdMobSettingsPath);
            if (existing != null) return existing;
            var type = System.Type.GetType("NovaForge.Ads.AdMob.AdMobSettings, NovaForge.Ads.AdMob");
            if (type == null) return null;
            Directory.CreateDirectory(Path.GetDirectoryName(AdMobSettingsPath));
            var so = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(so, AdMobSettingsPath);
            AssetDatabase.SaveAssets();
            return so;
        }
    }
}
