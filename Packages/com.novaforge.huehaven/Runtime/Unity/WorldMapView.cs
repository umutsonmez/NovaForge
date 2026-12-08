using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    public sealed class WorldMapView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var body = Header(root, L(HueStrings.Worlds), null, HueIds.Pigment);
            var content = HueUI.Scroll(body, 36);
            var tip = Body(content, L(HueStrings.RestoreHint), 36f);
            HueUI.Size(tip, -1, 60);
            foreach (var w in HueWorlds.All) WorldCard(content, w);
        }

        private void WorldCard(Transform parent, WorldDef w)
        {
            var p = App.Profile;
            bool open = HueWorlds.IsUnlocked(p, w);
            int done = HueWorlds.Restored(p, w);
            var card = HueUI.Card(parent, w.Id, 48f);
            HueUI.Size(card, -1, 360);
            HueUI.Clickable(card, () =>
            {
                if (open) Navigation.PushScreenAsync(HueViews.World, w.Id).Forget();
                else HueToast.Show(L(HueStrings.WorldLocked));
            }, S.Surface, 48f);
            // Thumbnail.
            var thumb = HueUI.Box(card, "Thumb", S.SurfaceAlt, 36f);
            HueUI.Place(thumb.rectTransform, new Vector2(0, 0.5f), new Vector2(28, 0), new Vector2(300, 300));
            thumb.gameObject.AddComponent<RectMask2D>();
            WorldArt.Draw(thumb.rectTransform, w.Id, done, 300f);
            if (!open)
            {
                var veil = HueUI.Box(thumb.transform, "Veil", new Color(S.Surface.r, S.Surface.g, S.Surface.b, 0.55f), 36f);
                HueUI.Fill(veil.rectTransform);
                var lk = HueUI.Icon(thumb.transform, HueIcons.Lock, 80f, S.Muted);
                HueUI.Fill(lk.rectTransform);
            }
            var col = HueUI.Rect(card, "Text");
            HueUI.Fill(col, 360, 40, 40, 40);
            HueUI.Column(col, 10, 0, 0, 0, TextAnchor.MiddleLeft);
            var t = HueUI.Fit(HueUI.Label(col, L(HueStrings.WorldName(w.Id)), 52f, Weight.Display, S.Text, TextAlignmentOptions.MidlineLeft));
            HueUI.Size(t, -1, 72);
            var d = HueUI.Label(col, open ? L(HueStrings.WorldDesc(w.Id)) : L(HueStrings.WorldLocked), 32f, Weight.Body, S.Muted, TextAlignmentOptions.TopLeft);
            HueUI.Size(d, -1, 90);
            var bar = HueUI.Bar(col, done / (float)w.Stages.Length, S.Accent, 12f);
            HueUI.Size(bar, -1, 12);
            var prog = HueUI.Label(col, done >= w.Stages.Length ? L(HueStrings.WorldComplete) : F(HueStrings.StageN, done, w.Stages.Length),
                30f, Weight.Bold, S.Muted, TextAlignmentOptions.MidlineLeft);
            HueUI.Size(prog, -1, 44);
        }
    }

    // ------------------------------------------------------------------ world restoration
}
