using System;
using System.IO;
using NovaForge.HueHaven.Unity;
using NovaForge.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Editor
{
    /// <summary>
    /// Store art drawn with the game's own tube shader, fonts and colours, so it always matches the game:
    /// <list type="bullet">
    /// <item><see cref="BuildIconAndFeature"/>: app icon (written into the project and set as the player icon), store icon
    /// and feature graphics (TR + EN) into <c>docs/store/huehaven/</c>.</item>
    /// <item><see cref="ComposeScreenshots"/>: wraps raw in-game captures (from a capture run, see docs/store/huehaven/README.md)
    /// in captioned store frames for Google Play, iPhone and iPad.</item>
    /// </list>
    /// </summary>
    public static class HueArtBuilder
    {
        public const string IconPath = "Assets/HueHaven/Art/AppIcon.png";

        /// <summary>Folder of the raw captures: <c>{lang}_{key}.png</c> (phone, 1080 × 2340) and <c>{lang}_tab_{key}.png</c> (tablet, 2064 × 2752).</summary>
        public const string RawDirVariable = "NF_HUE_RAW";

        private static string StoreDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../docs/store/huehaven"));

        /// <summary>Screenshot order, raw capture key and captions (title, subtitle) per language.</summary>
        public static readonly (string key, string trTitle, string trSub, string enTitle, string enSub)[] Shots =
        {
            ("game", "Renkleri ayır", "Sakin, zamansız bir bulmaca", "Sort the colours", "A calm, timeless puzzle"),
            ("pour", "Akıcı dökümler", "Her hamle ayrı bir keyif", "Silky pours", "Every move feels good"),
            ("world", "Dünyaları canlandır", "Çözdükçe bahçeler renklenir", "Restore the worlds", "Every solve brings colour back"),
            ("mechanics", "Yeni mekanikler", "Buz, kilit, vana ve gizli renkler", "Fresh mechanics", "Ice, locks, valves and hidden colours"),
            ("daily", "Her gün yeni bulmaca", "Seriler, görevler, mevsimlik etkinlikler", "A new puzzle every day", "Streaks, quests and seasonal events"),
            ("collection", "Kendi tarzın", "Şişe, sıvı, palet ve temalar", "Make it yours", "Bottles, liquids, palettes and themes"),
            ("dark", "Gözünü yormaz", "Karanlık mod ve renk sembolleri", "Easy on the eyes", "Dark mode and colour symbols"),
        };

        /// <summary>Output frame sizes: folder prefix, width, height, use tablet captures.</summary>
        private static readonly (string folder, int w, int h, bool tablet)[] Frames =
        {
            ("android", 1080, 1920, false),
            ("ios", 1206, 2622, false),
            ("ipad", 2064, 2752, true),
            // Google Play tablet screenshots: 9:16 keeps them eligible for large-screen featuring.
            ("android-tablet", 1440, 2560, true),
        };

        private static Sprite _glow;

        // ---------------------------------------------------------------- entry points

        [MenuItem("NOVAFORGE/Hue Haven/Regenerate App Icon and Feature Graphic", priority = 20)]
        public static void BuildIconAndFeature()
        {
            Prepare();
            Directory.CreateDirectory(StoreDir);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(IconPath)));

            var icon = Render(1024, 1024, BuildIcon);
            File.WriteAllBytes(Path.GetFullPath(IconPath), icon.EncodeToPNG());
            File.WriteAllBytes(Path.Combine(StoreDir, "icon-512.png"), Scale(icon, 512, 512).EncodeToPNG());
            File.WriteAllBytes(Path.Combine(StoreDir, "icon-1024.png"), ToRgb(icon).EncodeToPNG());
            File.WriteAllBytes(Path.Combine(StoreDir, "feature-tr-1024x500.png"), Render(1024, 500, r => BuildFeature(r, "Renk Bahçesi", "Dök  ·  Ayır  ·  Rahatla")).EncodeToPNG());
            File.WriteAllBytes(Path.Combine(StoreDir, "feature-en-1024x500.png"), Render(1024, 500, r => BuildFeature(r, "Hue Haven", "Pour  ·  Sort  ·  Unwind")).EncodeToPNG());

            AssetDatabase.ImportAsset(IconPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(IconPath);
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            var asset = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { asset }, IconKind.Any);
            AssetDatabase.SaveAssets();
            Debug.Log("[HueHaven] Art written: " + IconPath + " and " + StoreDir);
        }

        /// <summary>Batch entry: composes every captioned screenshot from the raw captures in <see cref="RawDirVariable"/>.</summary>
        public static void ComposeScreenshots()
        {
            string raw = Environment.GetEnvironmentVariable(RawDirVariable);
            if (string.IsNullOrEmpty(raw) || !Directory.Exists(raw)) throw new DirectoryNotFoundException(RawDirVariable + " = " + raw);
            Prepare();
            int written = 0;
            foreach (var lang in new[] { "tr", "en" })
            foreach (var (folder, w, h, tablet) in Frames)
            {
                string dir = Path.Combine(StoreDir, $"{folder}-{lang}");
                Directory.CreateDirectory(dir);
                for (int i = 0; i < Shots.Length; i++)
                {
                    var s = Shots[i];
                    string src = Path.Combine(raw, $"{lang}_{(tablet ? "tab_" : "")}{s.key}.png");
                    if (!File.Exists(src)) throw new FileNotFoundException(src);
                    var shot = new Texture2D(2, 2, TextureFormat.RGB24, false);
                    shot.LoadImage(File.ReadAllBytes(src));
                    bool tr = lang == "tr";
                    var tex = Render(w, h, r => BuildFrame(r, shot, tr ? s.trTitle : s.enTitle, tr ? s.trSub : s.enSub, tablet));
                    File.WriteAllBytes(Path.Combine(dir, $"{i + 1}_{s.key}.png"), ToRgb(tex).EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(shot);
                    written++;
                }
            }
            Debug.Log($"[HueHaven] {written} store screenshots written to {StoreDir}");
        }

        private static void Prepare()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            HueUI.A = AssetDatabase.LoadAssetAtPath<HueAssets>(HueSceneBuilder.AssetsPath) ?? HueSceneBuilder.CreateAssets();
            HueUI.S = HueStyle.Skin("theme.ivory", false);
        }

        // ---------------------------------------------------------------- compositions

        private static Color L(int i) => HueStyle.Liquid("palette.classic", i);

        private static void BuildIcon(RectTransform root)
        {
            // Warm ivory with the brand glows, three tubes: the middle one sorted (single colour, glowing), the outer ones mixed.
            Background(root, HueStyle.Hex(0xFBF7F0), HueStyle.Hex(0xF1E8DA), 1.3f);
            // Kept inside the launcher safe zone (round / squircle masks crop about 20 % at the edges).
            float w = 150f;
            Tube(root, new Vector2(-196, -24), w, new[] { L(5), L(0), L(2), L(0) }, 4, -8f, 0f);
            Tube(root, new Vector2(0, 8), w * 1.06f, new[] { L(1), L(1), L(1), L(1) }, 4, 0f, 0.55f);
            Tube(root, new Vector2(196, -24), w, new[] { L(3), L(5), L(6), L(2) }, 4, 8f, 0f);
        }

        private static void BuildFeature(RectTransform root, string title, string tagline)
        {
            Background(root, HueStyle.Hex(0xFBF7F0), HueStyle.Hex(0xF1E8DA), 0.62f);
            var logo = HueUI.Label(root, title, 86, Weight.Display, HueStyle.Charcoal, TextAlignmentOptions.Left);
            logo.textWrappingMode = TextWrappingModes.NoWrap;
            logo.overflowMode = TextOverflowModes.Overflow;
            HueUI.Place(logo.rectTransform, new Vector2(0, 0.5f), new Vector2(76, 40), new Vector2(560, 120), new Vector2(0, 0.5f));
            var tag = HueUI.Label(root, tagline, 34, Weight.Bold, HueStyle.Hex(0x6E6C67), TextAlignmentOptions.Left);
            tag.textWrappingMode = TextWrappingModes.NoWrap;
            tag.overflowMode = TextOverflowModes.Overflow;
            HueUI.Place(tag.rectTransform, new Vector2(0, 0.5f), new Vector2(80, -48), new Vector2(560, 60), new Vector2(0, 0.5f));

            float w = 66f;
            var cols = new[]
            {
                new[] { L(0), L(5), L(2), L(5) },
                new[] { L(3), L(3), L(3), L(3) },
                new[] { L(6), L(1), L(0), L(4) },
                new[] { L(1), L(4), L(6), L(1) },
            };
            for (int i = 0; i < cols.Length; i++)
                Tube(root, new Vector2(175 + i * 92, i % 2 == 0 ? -10 : 8), w, cols[i], 4, 0f, i == 1 ? 0.5f : 0f);
        }

        private static void BuildFrame(RectTransform root, Texture2D shot, string title, string subtitle, bool tablet)
        {
            var size = root.rect.size;
            Background(root, HueStyle.Hex(0xFBF7F0), HueStyle.Hex(0xEFE6D7), size.x / 1080f * 1.1f);
            float unit = Mathf.Min(size.x / 1080f, size.y / 1920f) * (tablet ? 0.95f : 1f);

            float top = size.y * (tablet ? 0.045f : 0.05f);
            var t = HueUI.Label(root, title, 92 * unit, Weight.Display, HueStyle.Charcoal);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            HueUI.Place(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -top), new Vector2(size.x * 0.9f, 130 * unit), new Vector2(0.5f, 1f));
            var s = HueUI.Label(root, subtitle, 42 * unit, Weight.Body, HueStyle.Hex(0x6E6C67));
            s.textWrappingMode = TextWrappingModes.NoWrap;
            s.overflowMode = TextOverflowModes.Overflow;
            HueUI.Place(s.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -top - 128 * unit), new Vector2(size.x * 0.9f, 64 * unit), new Vector2(0.5f, 1f));

            // Screenshot card below the caption, as large as fits.
            float captionBottom = top + 230 * unit;
            float aspect = shot.width / (float)shot.height;
            float maxH = size.y - captionBottom - size.y * 0.035f;
            float maxW = size.x * (tablet ? 0.84f : 0.8f);
            float h = Mathf.Min(maxH, maxW / aspect), w = h * aspect;
            float radius = w * (tablet ? 0.035f : 0.075f);
            // Centred in the space left under the caption (tall frames with a tablet capture leave room).
            var pos = new Vector2(0, -captionBottom - (maxH - h) * 0.5f);

            var shadow = HueUI.Rect(root, "Shadow").gameObject.AddComponent<Image>();
            shadow.sprite = HueUI.A.softShadow;
            shadow.type = Image.Type.Sliced;
            shadow.color = new Color(0.16f, 0.12f, 0.08f, 0.16f);
            HueUI.Place(shadow.rectTransform, new Vector2(0.5f, 1f), pos + new Vector2(0, 20 * unit) /* 40 larger on each side, dropped by 20 */, new Vector2(w + 80 * unit, h + 80 * unit), new Vector2(0.5f, 1f));

            var frame = HueUI.Box(root, "Frame", HueStyle.Hex(0x292B2D, 0.10f), radius + 6 * unit);
            HueUI.Place(frame.rectTransform, new Vector2(0.5f, 1f), pos + new Vector2(0, 6 * unit), new Vector2(w + 12 * unit, h + 12 * unit), new Vector2(0.5f, 1f));
            var mask = HueUI.Box(root, "Screen", Color.white, radius);
            HueUI.Place(mask.rectTransform, new Vector2(0.5f, 1f), pos, new Vector2(w, h), new Vector2(0.5f, 1f));
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var img = HueUI.Rect(mask.transform, "Shot").gameObject.AddComponent<RawImage>();
            img.texture = shot;
            img.raycastTarget = false;
            HueUI.Fill(img.rectTransform);
        }

        // ---------------------------------------------------------------- pieces

        private static void Background(RectTransform root, Color top, Color bottom, float glowScale)
        {
            var bg = HueUI.Rect(root, "Background").gameObject.AddComponent<Image>();
            bg.color = Color.white;
            bg.raycastTarget = false;
            HueUI.Fill(bg.rectTransform);
            bg.gameObject.AddComponent<UIGradient>().Set(top, bottom);
            Glow(root, new Vector2(0.08f, 0.92f), 900f * glowScale, HueStyle.Hex(0xF7B58A, 0.55f));
            Glow(root, new Vector2(0.98f, 0.5f), 820f * glowScale, HueStyle.Hex(0x9CC2F7, 0.5f));
            Glow(root, new Vector2(0.18f, 0.06f), 860f * glowScale, HueStyle.Hex(0xF2A3C4, 0.42f));
        }

        private static void Glow(RectTransform root, Vector2 anchor, float size, Color color)
        {
            var img = HueUI.Rect(root, "Glow").gameObject.AddComponent<Image>();
            img.sprite = GlowSprite();
            img.color = color;
            img.raycastTarget = false;
            HueUI.Place(img.rectTransform, anchor, Vector2.zero, new Vector2(size, size), new Vector2(0.5f, 0.5f));
        }

        private static void Tube(RectTransform root, Vector2 pos, float width, Color[] layers, int capacity, float angle, float glow)
        {
            var go = new GameObject("Tube", typeof(RectTransform), typeof(CanvasRenderer), typeof(TubeView));
            go.transform.SetParent(root, false);
            var v = go.GetComponent<TubeView>();
            v.Init(width, capacity, "bottle.classic", "liquid.classic", false);
            v.rectTransform.anchoredPosition = pos;
            v.SetLayers(layers, layers.Length, 0);
            v.SetAngle(angle);
            v.SetGlow(glow);
        }

        private static Sprite GlowSprite()
        {
            if (_glow != null) return _glow;
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                px[y * n + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Pow(1f - d, 2.2f) * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply();
            _glow = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            _glow.hideFlags = HideFlags.DontSave;
            return _glow;
        }

        // ---------------------------------------------------------------- rendering

        private static Texture2D Render(int w, int h, Action<RectTransform> build)
        {
            var camGo = new GameObject("ArtCamera", typeof(Camera));
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.white;
            cam.orthographic = true;
            var canvasGo = new GameObject("ArtCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasGo.GetComponent<Canvas>();
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 };
            cam.targetTexture = rt;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5f;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            var root = (RectTransform)canvasGo.transform;
            Canvas.ForceUpdateCanvases();
            build(root);
            foreach (var t in canvasGo.GetComponentsInChildren<TMP_Text>(true)) t.ForceMeshUpdate(true, true);
            Canvas.ForceUpdateCanvases();
            cam.Render();

            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(canvasGo);
            UnityEngine.Object.DestroyImmediate(camGo);
            rt.Release();
            return tex;
        }

        private static Texture2D Scale(Texture2D src, int w, int h)
        {
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(src, rt);
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>App Store screenshots must not have an alpha channel.</summary>
        private static Texture2D ToRgb(Texture2D src)
        {
            var tex = new Texture2D(src.width, src.height, TextureFormat.RGB24, false);
            tex.SetPixels32(src.GetPixels32());
            tex.Apply();
            return tex;
        }
    }
}
