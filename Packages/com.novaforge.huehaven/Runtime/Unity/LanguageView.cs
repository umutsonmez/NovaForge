using System;
using System.Threading.Tasks;
using NovaForge.Core.Localization;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    public sealed class LanguageView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var card = PopupCard(root, L(HueStrings.Language), 820f);
            Option(card, "tr", "Türkçe");
            Option(card, "en", "English");
        }

        private void Option(Transform parent, string code, string name)
        {
            bool on = Core.Localization.Language == code;
            var row = HueUI.Rect(parent, code);
            HueUI.Size(row, -1, 130);
            HueUI.Clickable(row, () =>
            {
                Core.PlayerSettings.SetLanguage(code);
                Core.Localization.SetLanguage(code);
                Close();
            }, on ? S.SurfaceAlt : S.Surface, 36f);
            HueUI.Row(row, 20, 40, TextAnchor.MiddleLeft);
            var t = HueUI.Label(row, name, 46f, on ? Weight.Bold : Weight.Body, S.Text, TextAlignmentOptions.MidlineLeft);
            HueUI.Size(t, -1, 80, 1);
            if (on)
            {
                var ic = HueUI.Icon(row, HueIcons.Check, 56f, S.Text);
                HueUI.Size(ic, 60, 60);
            }
        }
    }
}
