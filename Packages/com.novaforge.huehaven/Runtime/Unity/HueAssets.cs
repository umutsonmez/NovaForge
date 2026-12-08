using TMPro;
using UnityEngine;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Fonts, sprites and the tube material Hue Haven builds its UI from (created by the editor builder).</summary>
    [CreateAssetMenu(menuName = "NovaForge/Hue Haven Assets", fileName = "HueAssets")]
    public sealed class HueAssets : ScriptableObject
    {
        public TMP_FontAsset body;
        public TMP_FontAsset bold;
        public TMP_FontAsset display;
        public TMP_FontAsset icons;
        public Sprite rounded;
        public Sprite circle;
        public Sprite softShadow;
        public Material tube;
    }
}
