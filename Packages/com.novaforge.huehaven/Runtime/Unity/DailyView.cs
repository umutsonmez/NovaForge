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
    /// <summary>Daily puzzle (same for everyone today), streak, and the seasonal event when one is running.</summary>
    public sealed class DailyView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var p = App.Profile;
            int today = App.Today;
            var body = Header(root, L(HueStrings.Daily));
            var content = HueUI.Scroll(body, 32);

            var card = HueUI.Card(content, "Daily", 52f);
            HueUI.Column(card, 18, 56, 56, 56, TextAnchor.UpperCenter);
            HueUI.Size(card, -1, 640);
            var date = App.Now.ToString("d MMMM", Core.Localization.Language == "tr" ? new System.Globalization.CultureInfo("tr-TR") : new System.Globalization.CultureInfo("en-GB"));
            var dl = HueUI.Label(card, date.ToUpperInvariant(), 32f, Weight.Bold, S.Muted);
            dl.characterSpacing = 6f;
            HueUI.Size(dl, -1, 50);
            var t = HueUI.Label(card, L(HueStrings.DailyPuzzle), 72f, Weight.Display);
            HueUI.Size(t, -1, 100);
            Body(card, p.IsDailyDone(today) ? L(HueStrings.DailyDone) : L(HueStrings.DailyDesc));
            int streak = p.CurrentStreak(today);
            var flame = HueUI.Rect(card, "Streak");
            HueUI.Size(flame, -1, 90);
            HueUI.Row(flame, 12, 0, TextAnchor.MiddleCenter);
            var fi = HueUI.Icon(flame, HueIcons.Calendar, 52f, S.Accent);
            HueUI.Size(fi, 56, 56);
            var fl = HueUI.Label(flame, F(HueStrings.DailyStreak, streak), 40f, Weight.Bold, S.Text);
            HueUI.Size(fl, 520, 70);
            // Last 7 days.
            var week = HueUI.Rect(card, "Week");
            HueUI.Size(week, -1, 90);
            HueUI.Row(week, 18, 0, TextAnchor.MiddleCenter);
            for (int i = 6; i >= 0; i--)
            {
                int day = HueLevels.DailyNumber(App.Now.Date.AddDays(-i));
                bool done = p.IsDailyDone(day);
                var c = HueUI.Circle(week, "D", done ? S.Accent : i == 0 ? S.Surface : S.SurfaceAlt, 74f);
                HueUI.Size(c, 74, 74);
                if (i == 0 && !done)
                {
                    var ring = HueUI.Outline(c.rectTransform, 37f, S.Accent);
                    ring.sprite = HueUI.A.circle;
                    ring.type = Image.Type.Simple;
                }
                if (done)
                {
                    var ck = HueUI.Icon(c.transform, HueIcons.Check, 40f, Color.white);
                    HueUI.Fill(ck.rectTransform);
                }
            }
            Spacer(card, 10);
            if (!p.IsDailyDone(today))
                HueUI.Size(HueUI.Primary(card, L(HueStrings.Play), () => App.Play(GameMode.Daily, today), HueIcons.Play), -1, 150);
            else
                HueUI.Size(HueUI.Secondary(card, L(HueStrings.Replay), () => App.Play(GameMode.Daily, today), HueIcons.Restart), -1, 132);

            // Seasonal event.
            Section(content, L(HueStrings.Event));
            var ev = HueEvents.Active(App.Now);
            if (ev == null)
            {
                var none = HueUI.Card(content, "NoEvent", 44f);
                HueUI.Size(none, -1, 180);
                HueUI.Column(none, 0, 40, 30, 30, TextAnchor.MiddleCenter);
                Body(none, L(HueStrings.EventNone), 36f);
                return;
            }
            p.EventProgress.TryGetValue(ev.Key(App.Now), out var progress);
            var ec = HueUI.Card(content, "Event", 52f);
            HueUI.Column(ec, 16, 56, 48, 52, TextAnchor.UpperCenter);
            HueUI.Size(ec, -1, 520);
            var et = HueUI.Label(ec, L(HueStrings.EventName(ev.Id)), 62f, Weight.Display);
            HueUI.Size(et, -1, 90);
            var reward = HueCosmetics.Find(ev.Reward);
            Body(ec, F(HueStrings.EventReward, L(HueStrings.CosmeticName(reward.Id)) + " · " + L(HueStrings.RarityName(reward.Rarity))));
            var bar = HueUI.Bar(ec, progress / (float)ev.Levels, S.Accent, 14f);
            HueUI.Size(bar, -1, 14);
            var pl = HueUI.Label(ec, progress >= ev.Levels ? L(HueStrings.EventDone) : F(HueStrings.EventProgress, progress, ev.Levels), 34f, Weight.Bold, S.Muted);
            HueUI.Size(pl, -1, 50);
            if (progress < ev.Levels)
            {
                int number = HueEvents.LevelNumber(ev, App.Now, progress);
                HueUI.Size(HueUI.Primary(ec, L(HueStrings.Play), () => App.Play(GameMode.Event, number), HueIcons.Event), -1, 148);
            }
        }
    }

    // ------------------------------------------------------------------ collection
}
