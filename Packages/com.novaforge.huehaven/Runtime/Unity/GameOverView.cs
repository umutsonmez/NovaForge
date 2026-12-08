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
    public sealed class GameOverView : HueView
    {
        public override bool HandleBack()
        {
            Retry();
            return true;
        }

        protected override void Build(RectTransform root, object args)
        {
            var card = PopupCard(root, L(HueStrings.GameOver), 880f, false);
            Body(card, L(HueStrings.GameOverText));
            Spacer(card, 8);
            HueUI.Size(HueUI.Accent(card, F(HueStrings.ExtraMoves, HueApp.ExtraMoves), () => Continue().Forget(), HueIcons.Video), -1, 140);
            HueUI.Size(HueUI.Primary(card, L(HueStrings.TryAgain), Retry, HueIcons.Restart), -1, 148);
            HueUI.Size(HueUI.Secondary(card, L(HueStrings.Home), () =>
            {
                Close();
                Navigation.ResetToAsync(HueViews.Main).Forget();
            }, HueIcons.Home), -1, 132);
        }

        private async Task Continue()
        {
            if (!await App.RewardedAsync(HueApp.ExtraMovesPlacement) || this == null) return;
            Close();
            GameplayView.Current?.AddMoves();
        }

        private void Retry()
        {
            Close();
            GameplayView.Current?.Restart();
        }
    }

    // ------------------------------------------------------------------ confirm
}
