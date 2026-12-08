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
    public sealed class VictoryView : HueView
    {
        private WinSummary _s;
        private bool _doubled;

        protected override void OnShowing(object args)
        {
            if (args is WinSummary s && s != _s)
            {
                _s = s;
                _doubled = false;
            }
            base.OnShowing(args);
        }

        public override bool HandleBack()
        {
            Next();
            return true;
        }

        protected override void Build(RectTransform root, object args)
        {
            var s = _s;
            var card = PopupCard(root, null, 900f, false);
            var stars = HueUI.Rect(card, "Stars");
            HueUI.Size(stars, -1, 150);
            HueUI.Row(stars, 18, 0, TextAnchor.MiddleCenter);
            for (int i = 0; i < 3; i++)
            {
                bool on = i < s.Stars;
                var st = HueUI.Icon(stars, on ? HueIcons.Star : HueIcons.StarOutline, i == 1 ? 140f : 110f, on ? S.Gold : S.Line);
                HueUI.Size(st, i == 1 ? 140 : 110, i == 1 ? 140 : 110);
                if (on && !App.Profile.ReduceMotion) st.gameObject.AddComponent<UIPopIn>();
            }
            var title = HueUI.Label(card, L(HueStrings.Victory), 66f, Weight.Display);
            HueUI.Size(title, -1, 96);
            Body(card, F(HueStrings.VictoryLines, s.Moves, HueUI.Time(s.Seconds, (k, a) => F(k, a))));
            if (s.NewBest) Body(card, L(HueStrings.NewBest), 36f, S.Accent);
            if (s.DailyDone) Body(card, F(HueStrings.DailyStreak, s.Streak), 36f, S.Accent);

            // Rewards row.
            var rewards = HueUI.Rect(card, "Rewards");
            HueUI.Size(rewards, -1, 120);
            HueUI.Row(rewards, 24, 0, TextAnchor.MiddleCenter);
            Reward(rewards, HueIds.Coin, s.Coins * (_doubled ? 2 : 1));
            Reward(rewards, HueIds.Pigment, s.Pigment);
            Spacer(card, 6);

            bool hasNext = s.Level.Mode != GameMode.Daily && !(s.Level.Mode == GameMode.Event && IsEventDone());
            HueUI.Size(HueUI.Primary(card, hasNext ? L(HueStrings.Next) : L(HueStrings.Home), Next, hasNext ? HueIcons.ChevronRight : HueIcons.Home), -1, 148);
            if (!_doubled && s.Coins > 0)
                HueUI.Size(HueUI.Accent(card, L(HueStrings.DoubleReward), () => Double().Forget(), HueIcons.Video), -1, 132);
            var row = HueUI.Rect(card, "Row");
            HueUI.Size(row, -1, 132);
            HueUI.Row(row, 24, 0, TextAnchor.MiddleCenter, true);
            HueUI.Secondary(row, L(HueStrings.Replay), Replay, HueIcons.Restart);
            HueUI.Secondary(row, L(HueStrings.Home), Home, HueIcons.Home);
        }

        private bool IsEventDone()
        {
            var ev = HueEvents.Active(App.Now);
            return ev == null || (App.Profile.EventProgress.TryGetValue(ev.Key(App.Now), out var n) && n >= ev.Levels);
        }

        private void Reward(Transform parent, string id, int amount)
        {
            var (glyph, color) = BalanceIcon(id);
            HueUI.Pill(parent, glyph, color, "+" + amount, 100f);
        }

        private async Task Double()
        {
            if (!await App.RewardedAsync(HueApp.DoublePlacement) || this == null) return;
            App.GrantDouble(_s);
            _doubled = true;
            Rebuild();
        }

        private async void Next()
        {
            var s = _s;
            Close();
            var game = GameplayView.Current;
            if (s.Level.Mode == GameMode.Daily || (s.Level.Mode == GameMode.Event && IsEventDone()))
            {
                Navigation.ResetToAsync(HueViews.Main).Forget();
                return;
            }
            await App.ShowBreakAdAsync();
            int next = s.Level.Mode == GameMode.Event ? s.Level.Number + 1 : s.Level.Number + 1;
            if (s.Level.Mode != GameMode.Event && next > HueLevels.CountOf(s.Level.Mode))
            {
                Navigation.ResetToAsync(HueViews.Main).Forget();
                return;
            }
            if (game != null) game.Load(new PlayArgs(s.Level.Mode, next));
        }

        private void Replay()
        {
            var s = _s;
            Close();
            GameplayView.Current?.Load(new PlayArgs(s.Level.Mode, s.Level.Number));
        }

        private void Home()
        {
            Close();
            Navigation.ResetToAsync(HueViews.Main).Forget();
        }
    }

    // ------------------------------------------------------------------ game over
}
