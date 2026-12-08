using System;
using System.Collections.Generic;
using NovaForge.Core.Economy;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>
    /// Full-screen background: theme colour, three large soft colour glows (gives the screens warmth and life without
    /// clutter), plus the optional decoration cosmetic (very subtle line art).
    /// </summary>
    public sealed class HueBackground : MonoBehaviour
    {
        private RectTransform _decor;
        private static Sprite _glow;

        public void Apply(string decorId)
        {
            if (_decor != null) Destroy(_decor.gameObject);
            _decor = HueUI.Fill(HueUI.Rect(transform, "Decor"));
            var S = HueUI.S;
            Glow(new Vector2(0.05f, 0.93f), 1500f, S.Glow1);
            Glow(new Vector2(1.0f, 0.55f), 1300f, S.Glow2);
            Glow(new Vector2(0.15f, 0.08f), 1400f, S.Glow3);
            string glyph = decorId switch
            {
                "decor.leaves" => HueIcons.Leaf,
                "decor.waves" => HueIcons.Drop,
                "decor.blossom" => HueIcons.Flower,
                "decor.constellation" => HueIcons.Sparkle,
                _ => null,
            };
            if (glyph == null) return;
            var rnd = new System.Random(7);
            var color = HueUI.S.Dark ? new Color(1, 1, 1, 0.035f) : new Color(0, 0, 0, 0.035f);
            for (int i = 0; i < 16; i++)
            {
                var ic = HueUI.Icon(_decor, glyph, 120f + (float)rnd.NextDouble() * 220f, color);
                ic.rectTransform.anchorMin = ic.rectTransform.anchorMax = new Vector2((float)rnd.NextDouble(), (float)rnd.NextDouble());
                ic.rectTransform.localRotation = Quaternion.Euler(0, 0, (float)rnd.NextDouble() * 360f);
            }
        }

        private void Glow(Vector2 anchor, float size, Color color)
        {
            var img = HueUI.Rect(_decor, "Glow").gameObject.AddComponent<Image>();
            img.sprite = GlowSprite();
            img.color = color;
            img.raycastTarget = false;
            HueUI.Place(img.rectTransform, anchor, Vector2.zero, new Vector2(size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>Radial falloff generated once (smooth, no banding at this size thanks to bilinear filtering).</summary>
        private static Sprite GlowSprite()
        {
            if (_glow != null) return _glow;
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                float a = Mathf.Pow(1f - d, 2.2f);
                px[y * n + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply();
            _glow = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return _glow;
        }
    }
}
