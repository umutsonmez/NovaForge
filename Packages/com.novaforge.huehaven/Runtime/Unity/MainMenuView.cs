using System;
using System.Collections;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    public sealed class MainMenuView : HueView
    {
        private static bool _giftShown;
        /// <summary>Open the rewards screen by itself once per session when a gift is waiting (off in automated tests).</summary>
        public static bool AutoOpenGift = true;

        protected override void Build(RectTransform root, object args)
        {
            var p = App.Profile;
            // Top: balances left, settings right.
            var top = HueUI.Band(HueUI.Rect(root, "Top"), 1f, -24f, 130f, 40f);
            var bal = HueUI.Rect(top, "Balances");
            HueUI.Place(bal, new Vector2(0, 0.5f), Vector2.zero, new Vector2(700, 110));
            HueUI.Row(bal, 16, 0, TextAnchor.MiddleLeft);
            Balance(bal, HueIds.Coin);
            Balance(bal, HueIds.Pigment);
            var settings = HueUI.IconButton(top, HueIcons.Settings, () => Navigation.ShowPopupAsync(HueViews.Settings).Forget(), 120f);
            HueUI.Place((RectTransform)settings.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(120, 120));

            // Title block.
            var title = HueUI.Fit(HueUI.Label(root, L(HueStrings.AppName), 128f, Weight.Display));
            HueUI.Band(title.rectTransform, 1f, -250f, 170f, 60f);
            var tag = HueUI.Fit(HueUI.Label(root, L(HueStrings.Tagline), 42f, Weight.Body, S.Muted));
            HueUI.Band(tag.rectTransform, 1f, -420f, 64f, 60f);

            // Hero tubes, centred in the free space.
            var hero = HueUI.Rect(root, "Hero");
            hero.anchorMin = new Vector2(0, 0.5f);
            hero.anchorMax = new Vector2(1, 0.5f);
            hero.sizeDelta = new Vector2(0, 520);
            hero.anchoredPosition = new Vector2(0, 170);
            Tubes(hero, 1f, App.Look);

            // Actions.
            var actions = HueUI.Rect(root, "Actions");
            HueUI.Band(actions, 0f, 330f, 520f, 90f);
            HueUI.Column(actions, 26, 0, 0, 0, TextAnchor.LowerCenter);
            int next = App.NextNumber(GameMode.Relax);
            var play = HueUI.Primary(actions, p.RelaxReached == 0 ? L(HueStrings.Play) : F(HueStrings.Continue, next),
                () => App.Play(GameMode.Relax, next), HueIcons.Play, 168f);
            HueUI.Size(play, -1, 168);
            var row = HueUI.Rect(actions, "Row");
            HueUI.Size(row, -1, 140);
            HueUI.Row(row, 24, 0, TextAnchor.MiddleCenter, true);
            HueUI.IconColor(HueUI.Secondary(row, L(HueStrings.ModeSelect), () => Navigation.PushScreenAsync(HueViews.Modes).Forget(), HueIcons.Grid, 140f), HueStyle.Blue);
            var daily = HueUI.IconColor(HueUI.Secondary(row, L(HueStrings.Daily), () => Navigation.PushScreenAsync(HueViews.Daily).Forget(), HueIcons.Calendar, 140f), HueStyle.Coral);
            if (!p.IsDailyDone(App.Today)) Dot((RectTransform)daily.transform);
            var world = HueWorlds.Current(p);
            var worldBtn = HueUI.IconColor(HueUI.Secondary(actions, L(HueStrings.WorldName(world.Id)), () => Navigation.PushScreenAsync(HueViews.WorldMap).Forget(), HueIcons.Park, 140f), HueStyle.Teal);
            HueUI.Size(worldBtn, -1, 140);
            if (HueWorlds.NextCost(p, world) > 0 && App.Balance(HueIds.Pigment) >= HueWorlds.NextCost(p, world)) Dot((RectTransform)worldBtn.transform);

            // Bottom navigation.
            var nav = HueUI.Rect(root, "Nav");
            HueUI.Band(nav, 0f, 40f, 200f, 40f);
            HueUI.Row(nav, 0, 0, TextAnchor.MiddleCenter, true);
            NavItem(nav, HueIcons.Collections, L(HueStrings.Collection), HueViews.Collection, false);
            NavItem(nav, HueIcons.Gift, L(HueStrings.Rewards), HueViews.Rewards, HasRewards());
            NavItem(nav, HueIcons.Trophy, L(HueStrings.Achievements), HueViews.Achievements, false);
            NavItem(nav, HueIcons.Bag, L(HueStrings.Shop), HueViews.Shop, false);
            NavItem(nav, HueIcons.Stats, L(HueStrings.Statistics), HueViews.Stats, false);

            if (AutoOpenGift && !_giftShown && Core.DailyRewards.CanClaim)
            {
                _giftShown = true;
                Navigation.PushScreenAsync(HueViews.Rewards).Forget();
            }
        }

        private bool HasRewards()
        {
            if (Core.DailyRewards.CanClaim) return true;
            foreach (var m in Core.Missions.GetAll()) if (m.IsComplete && !m.Claimed) return true;
            return false;
        }

        private void NavItem(Transform parent, string glyph, string label, string view, bool dot)
        {
            var hue = view switch
            {
                HueViews.Collection => HueStyle.Pink,
                HueViews.Rewards => HueStyle.Amber,
                HueViews.Achievements => HueStyle.Violet,
                HueViews.Shop => HueStyle.Teal,
                _ => HueStyle.Blue,
            };
            var item = HueUI.Rect(parent, view);
            HueUI.Column(item, 6, 0, 0, 0, TextAnchor.MiddleCenter);
            var holder = HueUI.Rect(item, "Holder");
            HueUI.Size(holder, 120, 120);
            var bubble = HueUI.Circle(holder, "Bubble", HueStyle.Tint(hue, S.Dark), 112f);
            HueUI.Place(bubble.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(112, 112));
            var b = HueUI.IconButton(holder, glyph, () => Navigation.PushScreenAsync(view).Forget(), 120f, false, hue);
            HueUI.Fill((RectTransform)b.transform);
            if (dot) Dot(holder);
            var t = HueUI.Fit(HueUI.Label(item, label, 28f, Weight.Bold, S.Muted), 0.5f);
            HueUI.Size(t, -1, 40);
        }

        public static void Dot(RectTransform parent)
        {
            var d = HueUI.Circle(parent, "Dot", HueUI.S.Danger, 26f);
            HueUI.Place(d.rectTransform, new Vector2(1, 1), new Vector2(-12, -12), new Vector2(26, 26), new Vector2(0.5f, 0.5f));
            var le = d.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
        }

        /// <summary>Decorative fan of five glass tubes with the equipped palette and bottle.</summary>
        public static void Tubes(RectTransform parent, float scale, BoardLook look)
        {
            int[][] layers =
            {
                new[] { 0, 0, 0, 0 }, new[] { 5, 2, 5, 2 }, new[] { 6, 6, 6, 6 }, new[] { 3, 1, 1, 3 }, new[] { 8, 8, 8 },
            };
            float w = 96f * scale;
            for (int i = 0; i < layers.Length; i++)
            {
                var go = new GameObject("HeroTube" + i, typeof(RectTransform), typeof(CanvasRenderer));
                go.transform.SetParent(parent, false);
                var v = go.AddComponent<TubeView>();
                v.rectTransform.anchorMin = v.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                v.Init(w, 4, look.Bottle, look.Liquid, look.Dark);
                var colors = new Color[4];
                for (int k = 0; k < layers[i].Length; k++) colors[k] = HueStyle.Liquid(look.Palette, layers[i][k]);
                v.SetLayers(colors, layers[i].Length, 0);
                float x = (i - 2) * w * 1.75f;
                float y = -Mathf.Abs(i - 2) * 26f * scale;
                v.rectTransform.anchoredPosition = new Vector2(x, y);
                v.SetAngle((2 - i) * 4f);
                if (!look.ReduceMotion)
                {
                    var f = go.AddComponent<UIFloat>();
                    f.enabled = true;
                }
            }
        }
    }

    // ------------------------------------------------------------------ modes
}
