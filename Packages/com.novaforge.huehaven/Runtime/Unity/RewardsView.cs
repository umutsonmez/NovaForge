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
    /// <summary>Daily gifts (login calendar), daily missions and weekly challenges.</summary>
    public sealed class RewardsView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var body = Header(root, L(HueStrings.Rewards), null, HueIds.Coin, HueIds.Pigment);
            var content = HueUI.Scroll(body, 24);
            Section(content, L(HueStrings.LoginRewards));
            Calendar(content);
            var missions = Core.Missions.GetAll();
            Section(content, L(HueStrings.DailyMissions));
            foreach (var m in missions.Where(x => x.Mission.Period == MissionPeriod.Daily)) Mission(content, m);
            Section(content, L(HueStrings.WeeklyChallenges));
            foreach (var m in missions.Where(x => x.Mission.Period == MissionPeriod.Weekly)) Mission(content, m);
        }

        private void Calendar(Transform parent)
        {
            var dr = Core.DailyRewards;
            var schedule = dr.Schedule;
            int current = dr.CurrentDayIndex;
            bool can = dr.CanClaim;
            var card = HueUI.Card(parent, "Calendar", 48f);
            HueUI.Size(card, -1, 470);
            HueUI.Column(card, 24, 30, 36, 36, TextAnchor.UpperCenter);
            var grid = HueUI.Rect(card, "Days");
            HueUI.Size(grid, -1, 230);
            HueUI.Row(grid, 12, 0, TextAnchor.MiddleCenter, true);
            for (int i = 0; i < schedule.Count; i++)
            {
                bool claimed = i < current || (i == current && !can);
                bool today = i == current && can;
                var cell = HueUI.Box(grid, "Day" + i, today ? S.Primary : claimed ? S.SurfaceAlt : S.Background, 28f);
                HueUI.Size(cell, -1, 220);
                HueUI.Column((RectTransform)cell.transform, 4, 0, 16, 16, TextAnchor.MiddleCenter);
                var dn = HueUI.Fit(HueUI.Label(cell.transform, F(HueStrings.DayN, i + 1), 26f, Weight.Bold, today ? S.OnPrimary : S.Muted));
                HueUI.Size(dn, -1, 36);
                var first = schedule[i].Items.Count > 0 ? schedule[i].Items[0] : default;
                var (glyph, color) = BalanceIcon(first.ResourceId ?? HueIds.Coin);
                var ic = HueUI.Icon(cell.transform, claimed ? HueIcons.Check : glyph, 56f, claimed ? S.Success : color);
                HueUI.Size(ic, -1, 70);
                var amount = HueUI.Fit(HueUI.Label(cell.transform, first.Amount.ToString() + (schedule[i].Items.Count > 1 ? "+" : ""), 32f, Weight.Bold, today ? S.OnPrimary : S.Text));
                HueUI.Size(amount, -1, 44);
            }
            if (can)
                HueUI.Size(HueUI.Primary(card, L(HueStrings.Claim), () =>
                {
                    if (Core.DailyRewards.Claim() == DailyClaimStatus.Claimed)
                    {
                        Core.Statistics.Increment(CoreStats.DailyRewardsClaimed);
                        HueApp.Sfx(NovaForge.Unity.Audio.SoundIds.RewardCollect);
                    }
                    Rebuild();
                }, HueIcons.Gift), -1, 132);
            else
            {
                var t = dr.TimeUntilNextClaim;
                Body(card, L(HueStrings.Claimed) + " · " + $"{(int)t.TotalHours:0}:{t.Minutes:00}", 36f);
            }
        }

        private void Mission(Transform parent, MissionProgress m)
        {
            string title = F(m.Mission.TitleKey, m.Mission.Target);
            var item = m.Mission.Reward.Items[0];
            var (glyph, color) = BalanceIcon(item.ResourceId);
            var col = Rows.Make(parent, glyph, color, title, "+" + item.Amount + " " + L(ResourceKey(item.ResourceId)), out var right, 210f);
            var bar = HueUI.Bar(col, Mathf.Clamp01(m.Current / (float)m.Mission.Target), S.Accent, 12f);
            HueUI.Size(bar, -1, 12);
            if (m.Claimed) Rows.Status(right, L(HueStrings.Claimed), S.Muted);
            else if (m.IsComplete)
                Rows.SmallButton(right, L(HueStrings.Claim), () =>
                {
                    if (Core.Missions.Claim(m.Mission.Id) == MissionClaimStatus.Claimed) HueApp.Sfx(NovaForge.Unity.Audio.SoundIds.RewardCollect);
                    Rebuild();
                }, true);
            else Rows.Status(right, $"{Math.Min(m.Current, m.Mission.Target)} / {m.Mission.Target}", S.Muted);
        }

        public static string ResourceKey(string id) => id switch
        {
            HueIds.Pigment => HueStrings.PigmentName,
            HueIds.Hint => HueStrings.Hints,
            HueIds.Tube => HueStrings.Tubes,
            _ => HueStrings.Coins,
        };
    }

    // ------------------------------------------------------------------ achievements
}
