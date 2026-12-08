using System;
using System.Collections;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    public sealed class ModeSelectView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var body = Header(root, L(HueStrings.ModeSelect));
            var content = HueUI.Scroll(body, 32);
            Mode(content, GameMode.Relax, HueIcons.Infinite, HueStrings.ModeRelax, HueStrings.ModeRelaxDesc, 0);
            Mode(content, GameMode.Challenge, HueIcons.Timer, HueStrings.ModeChallenge, HueStrings.ModeChallengeDesc, HueApp.ChallengeUnlock);
            Mode(content, GameMode.Master, HueIcons.Premium, HueStrings.ModeMaster, HueStrings.ModeMasterDesc, HueApp.MasterUnlock);
        }

        private void Mode(Transform parent, GameMode mode, string glyph, string name, string desc, int unlock)
        {
            bool open = App.IsModeOpen(mode);
            var card = HueUI.Card(parent, mode.ToString(), 48f);
            HueUI.Size(card, -1, 300);
            HueUI.Clickable(card, () =>
            {
                if (open) Navigation.PushScreenAsync(HueViews.Levels, mode).Forget();
                else HueToast.Show(F(mode == GameMode.Master ? HueStrings.ModeLockedMaster : HueStrings.ModeLockedChallenge, unlock));
            }, S.Surface, 48f);
            var row = HueUI.Fill(HueUI.Rect(card, "Row"), 48, 0, 40, 0);
            HueUI.Row(row, 36, 0, TextAnchor.MiddleLeft);
            var hue = mode switch { GameMode.Challenge => HueStyle.Coral, GameMode.Master => HueStyle.Violet, _ => HueStyle.Teal };
            var bubble = HueUI.Circle(row, "Bubble", open ? hue : S.SurfaceAlt, 150f);
            HueUI.Size(bubble, 150, 150);
            var ic = HueUI.Icon(bubble.transform, open ? glyph : HueIcons.Lock, 72f, open ? Color.white : S.Muted);
            HueUI.Fill(ic.rectTransform);
            var col = HueUI.Rect(row, "Text");
            HueUI.Size(col, -1, 220, 1);
            HueUI.Column(col, 8, 0, 0, 0, TextAnchor.MiddleLeft);
            var t = HueUI.Fit(HueUI.Label(col, L(name), 58f, Weight.Display, S.Text, TextAlignmentOptions.MidlineLeft));
            HueUI.Size(t, -1, 78);
            var d = HueUI.Label(col, open ? L(desc) : F(mode == GameMode.Master ? HueStrings.ModeLockedMaster : HueStrings.ModeLockedChallenge, unlock),
                36f, Weight.Body, S.Muted, TextAlignmentOptions.TopLeft);
            HueUI.Size(d, -1, 96);
            if (open)
            {
                int reached = App.Profile.Reached(mode);
                var prog = HueUI.Label(col, F(HueStrings.Progress, reached, HueLevels.CountOf(mode)), 30f, Weight.Bold, hue, TextAlignmentOptions.MidlineLeft);
                HueUI.Size(prog, -1, 40);
            }
        }
    }

    // ------------------------------------------------------------------ level select
}
