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
    public sealed class StatisticsView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var body = Header(root, L(HueStrings.Statistics));
            var content = HueUI.Scroll(body, 24);
            var st = Core.Statistics;
            var p = App.Profile;
            Section(content, L(HueStrings.Overview));
            var grid = HueUI.Rect(content, "Grid");
            var g = grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(470, 220);
            g.spacing = new Vector2(28, 28);
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = 2;
            g.childAlignment = TextAnchor.UpperCenter;
            var items = new (string glyph, string key, string value)[]
            {
                (HueIcons.Check, HueStrings.StatSolved, st.Get(HueIds.StatSolved).ToString("N0")),
                (HueIcons.Star, HueStrings.StatStars, st.Get(HueIds.StatStars).ToString("N0")),
                (HueIcons.Premium, HueStrings.StatPerfect, st.Get(HueIds.StatPerfect).ToString("N0")),
                (HueIcons.Science, HueStrings.StatTubes, st.Get(HueIds.StatTubes).ToString("N0")),
                (HueIcons.Drop, HueStrings.StatMoves, st.Get(HueIds.StatMoves).ToString("N0")),
                (HueIcons.Timer, HueStrings.StatTime, F(HueStrings.Minutes, st.Get(HueIds.StatSeconds) / 60)),
                (HueIcons.Brush, HueStrings.StatStages, HueWorlds.TotalRestored(p).ToString()),
                (HueIcons.Palette, HueStrings.StatCosmetics, p.Owned.Count + " / " + HueCosmetics.All.Length),
                (HueIcons.Timer, HueStrings.StatChallenge, st.Get(HueIds.StatChallenge).ToString("N0")),
                (HueIcons.Premium, HueStrings.StatMaster, st.Get(HueIds.StatMaster).ToString("N0")),
            };
            Color[] hues = { HueStyle.Teal, HueStyle.Amber, HueStyle.Violet, HueStyle.Blue, HueStyle.Coral, HueStyle.Pink };
            for (int i = 0; i < items.Length; i++) Tile(grid, items[i].Item1, L(items[i].Item2), items[i].Item3, hues[i % hues.Length]);
            int rows = Mathf.CeilToInt(items.Length / 2f);
            HueUI.Size(grid, -1, rows * 220 + (rows - 1) * 28);

            Section(content, L(HueStrings.PersonalBests));
            Rows.Make(content, HueIcons.Timer, HueStyle.Coral, L(HueStrings.StatFastest), null, out var r1, 170f);
            Rows.Status(r1, HueUI.Time(p.FastestSeconds, (k, a) => F(k, a)), S.Text);
            Rows.Make(content, HueIcons.Calendar, HueStyle.Blue, L(HueStrings.StatDailyBest), null, out var r2, 170f);
            Rows.Status(r2, p.DailyBestStreak.ToString(), S.Text);
            Rows.Make(content, HueIcons.Infinite, HueStyle.Teal, L(HueStrings.ModeRelax), null, out var r3, 170f);
            Rows.Status(r3, F(HueStrings.Progress, p.RelaxReached, HueLevels.JourneyCount), S.Text);
        }

        private static void Tile(Transform parent, string glyph, string label, string value, Color hue)
        {
            var card = HueUI.Card(parent, "Tile", 40f);
            HueUI.Column(card, 4, 36, 30, 26, TextAnchor.MiddleLeft);
            var ic = HueUI.Icon(card, glyph, 44f, hue);
            ic.alignment = TextAlignmentOptions.MidlineLeft;
            HueUI.Size(ic, -1, 52);
            var v = HueUI.Fit(HueUI.Label(card, value, 58f, Weight.Display, HueUI.S.Text, TextAlignmentOptions.MidlineLeft));
            HueUI.Size(v, -1, 76);
            var l = HueUI.Fit(HueUI.Label(card, label, 30f, Weight.Body, HueUI.S.Muted, TextAlignmentOptions.MidlineLeft), 0.7f);
            HueUI.Size(l, -1, 42);
        }
    }
}
