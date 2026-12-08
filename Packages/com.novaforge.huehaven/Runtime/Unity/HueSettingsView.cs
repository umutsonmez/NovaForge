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
    public sealed class HueSettingsView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var card = PopupCard(root, L(HueStrings.Settings), 940f);
            var ps = Core.PlayerSettings;
            Section(card, L(HueStrings.Audio));
            ToggleRow(card, HueIcons.Music, L(HueStrings.Music), !ps.MusicMuted, on => ps.SetMusicMuted(!on));
            ToggleRow(card, HueIcons.Volume, L(HueStrings.Sound), !ps.SfxMuted, on => ps.SetSfxMuted(!on));
            ToggleRow(card, HueIcons.Vibration, L(HueStrings.Haptics), ps.Haptics, ps.SetHaptics);
            Section(card, L(HueStrings.Display));
            ToggleRow(card, HueIcons.Dark, L(HueStrings.DarkMode), App.Profile.Dark, App.SetDark);
            ToggleRow(card, HueIcons.Visibility, L(HueStrings.ColorBlind), App.Profile.ColorBlind, App.SetColorBlind);
            ToggleRow(card, HueIcons.Motion, L(HueStrings.ReduceMotion), App.Profile.ReduceMotion, App.SetReduceMotion);
            LinkRow(card, HueIcons.Language, L(HueStrings.Language), Core.Localization.Language == "tr" ? "Türkçe" : "English",
                () => Navigation.ShowPopupAsync(HueViews.Language).Forget());
            Section(card, L(HueStrings.About));
            if (Core.PrivacyOptions != null && Core.PrivacyOptions.IsPrivacyOptionsRequired)
                LinkRow(card, HueIcons.Privacy, L(HueStrings.PrivacyOptions), null, () => Core.PrivacyOptions.ShowPrivacyOptionsAsync().Forget());
            if (!string.IsNullOrEmpty(App.PrivacyUrl)) LinkRow(card, HueIcons.Privacy, L(HueStrings.Privacy), null, () => Application.OpenURL(App.PrivacyUrl));
            if (!string.IsNullOrEmpty(App.SupportEmail)) LinkRow(card, HueIcons.Mail, L(HueStrings.Support), null, () => Application.OpenURL("mailto:" + App.SupportEmail));
            var v = Body(card, F(HueStrings.Version, Application.version), 30f);
            HueUI.Size(v, -1, 60);
        }

        private static RectTransform RowBase(Transform parent, string icon, string label)
        {
            var row = HueUI.Rect(parent, "Row");
            HueUI.Size(row, -1, 116);
            HueUI.Row(row, 26, 0, TextAnchor.MiddleLeft);
            var ic = HueUI.Icon(row, icon, 56f, S.Muted);
            HueUI.Size(ic, 64, 64);
            var t = HueUI.Fit(HueUI.Label(row, label, 42f, Weight.Body, S.Text, TextAlignmentOptions.MidlineLeft));
            HueUI.Size(t, -1, 80, 1);
            return row;
        }

        private static void ToggleRow(Transform parent, string icon, string label, bool on, Action<bool> changed)
        {
            var row = RowBase(parent, icon, label);
            HueUI.Switch(row, on, changed);
        }

        private static void LinkRow(Transform parent, string icon, string label, string value, Action click)
        {
            var row = RowBase(parent, icon, label);
            if (value != null)
            {
                var v = HueUI.Label(row, value, 38f, Weight.Bold, S.Muted, TextAlignmentOptions.MidlineRight);
                HueUI.Size(v, 260, 80);
            }
            var ch = HueUI.Icon(row, HueIcons.ChevronRight, 52f, S.Muted);
            HueUI.Size(ch, 56, 56);
            HueUI.Clickable(row, click);
        }
    }
}
