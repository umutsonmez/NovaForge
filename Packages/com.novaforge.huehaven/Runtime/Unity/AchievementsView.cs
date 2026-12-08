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
    public sealed class AchievementsView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var body = Header(root, L(HueStrings.Achievements));
            var content = HueUI.Scroll(body, 24);
            var ach = Core.Achievements;
            int unlocked = ach.All.Count(a => ach.IsUnlocked(a.Id));
            var summary = Body(content, F(HueStrings.Progress, unlocked, ach.All.Count), 40f);
            HueUI.Size(summary, -1, 70);
            foreach (var a in ach.All.OrderByDescending(x => ach.IsUnlocked(x.Id)))
            {
                bool on = ach.IsUnlocked(a.Id);
                float progress = ach.GetProgress(a.Id);
                var col = Rows.Make(content, on ? HueIcons.Trophy : HueIcons.Lock, on ? S.Gold : S.Muted,
                    L(HueStrings.AchievementName(a.Id)), L(HueStrings.AchievementDesc(a.Id)), out var right, 220f);
                if (!on)
                {
                    var bar = HueUI.Bar(col, progress, S.Accent, 10f);
                    HueUI.Size(bar, -1, 10);
                }
                var grants = HueCosmetics.GrantedBy(a.Id).FirstOrDefault();
                if (grants != null) Rows.Status(right, L(HueStrings.CosmeticName(grants.Id)), HueStyle.Rarity(grants.Rarity));
                else if (a.Reward != null && a.Reward.Items.Count > 0) Rows.Status(right, "+" + a.Reward.Items[0].Amount + " " + L(RewardsView.ResourceKey(a.Reward.Items[0].ResourceId)), on ? S.Muted : S.Text);
            }
        }
    }

    // ------------------------------------------------------------------ shop
}
