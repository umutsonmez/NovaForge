using System;
using System.Linq;
using NovaForge.Core.Economy;
using NovaForge.Core.Meta;
using NovaForge.Core.Progression;
using NovaForge.Core.Shop;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Common row: icon bubble, title + subtitle, right-hand control.</summary>
    internal static class Rows
    {
        public static RectTransform Make(Transform parent, string glyph, Color glyphColor, string title, string subtitle, out RectTransform right, float height = 200f)
        {
            var S = HueUI.S;
            var card = HueUI.Card(parent, "Row", 40f);
            HueUI.Size(card, -1, height);
            var row = HueUI.Fill(HueUI.Rect(card, "Inner"), 36, 0, 32, 0);
            HueUI.Row(row, 30, 0, TextAnchor.MiddleLeft);
            if (glyph != null)
            {
                Color.RGBToHSV(glyphColor, out _, out var sat, out _);
                var bubble = HueUI.Circle(row, "Bubble", sat > 0.25f ? HueStyle.Tint(glyphColor, S.Dark) : S.SurfaceAlt, 116f);
                HueUI.Size(bubble, 116, 116);
                var ic = HueUI.Icon(bubble.transform, glyph, 58f, glyphColor);
                HueUI.Fill(ic.rectTransform);
            }
            var col = HueUI.Rect(row, "Text");
            HueUI.Size(col, -1, height - 40, 1);
            HueUI.Column(col, 4, 0, 0, 0, TextAnchor.MiddleLeft);
            var t = HueUI.Fit(HueUI.Label(col, title, 42f, Weight.Bold, S.Text, TextAlignmentOptions.MidlineLeft), 0.7f);
            HueUI.Size(t, -1, 60);
            if (!string.IsNullOrEmpty(subtitle))
            {
                var d = HueUI.Label(col, subtitle, 32f, Weight.Body, S.Muted, TextAlignmentOptions.TopLeft);
                HueUI.Size(d, -1, 50);
            }
            right = HueUI.Rect(row, "Right");
            HueUI.Size(right, 270, 120);
            return col;
        }

        public static Button SmallButton(RectTransform right, string text, Action click, bool primary)
        {
            var b = primary ? HueUI.Primary(right, text, click, null, 104f) : HueUI.Secondary(right, text, click, null, 104f);
            HueUI.Fill((RectTransform)b.transform, 0, 8, 0, 8);
            return b;
        }

        public static void Status(RectTransform right, string text, Color color)
        {
            var t = HueUI.Fit(HueUI.Label(right, text, 34f, Weight.Bold, color, TextAlignmentOptions.MidlineRight));
            HueUI.Fill(t.rectTransform);
        }
    }

    // ------------------------------------------------------------------ daily
}
