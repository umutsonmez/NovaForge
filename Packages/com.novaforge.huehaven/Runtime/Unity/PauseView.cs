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
    public sealed class PauseView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var game = args as GameplayView;
            var card = PopupCard(root, L(HueStrings.Pause), 860f);
            if (game != null && game.Game != null)
            {
                var g = game.Game;
                Body(card, g.MoveLimit > 0 ? F(HueStrings.MovesLeft, g.MovesLeft) : F(HueStrings.Moves, g.Moves));
            }
            Spacer(card, 10);
            HueUI.Size(HueUI.Primary(card, L(HueStrings.Resume), Close, HueIcons.Play), -1, 148);
            HueUI.Size(HueUI.Secondary(card, L(HueStrings.Restart), () =>
            {
                Close();
                game?.Restart();
            }, HueIcons.Restart), -1, 132);
            HueUI.Size(HueUI.Secondary(card, L(HueStrings.Settings), () => Navigation.ShowPopupAsync(HueViews.Settings).Forget(), HueIcons.Settings), -1, 132);
            HueUI.Size(HueUI.Secondary(card, L(HueStrings.Home), () =>
            {
                Close();
                if (game != null) game.GoHome();
                else Navigation.ResetToAsync(HueViews.Main).Forget();
            }, HueIcons.Home), -1, 132);
        }
    }

    // ------------------------------------------------------------------ victory
}
