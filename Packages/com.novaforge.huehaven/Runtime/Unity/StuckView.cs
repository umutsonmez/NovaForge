using System.Threading.Tasks;
using NovaForge.Core.Localization;
using NovaForge.Core.UI;
using NovaForge.UI;
using UnityEngine;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>What <see cref="StuckView"/> was opened for.</summary>
    public sealed class StuckArgs
    {
        public GameplayView Game;
        /// <summary>True: no pour is possible at all. False: pours remain but the solver found no way to win.</summary>
        public bool NoMoves;
    }

    /// <summary>
    /// Shown when the board is stuck. There is no undo or restart button during play, so this is the way out:
    /// an empty tube (from the player's tubes, or for a rewarded video) or starting the level over.
    /// </summary>
    public sealed class StuckView : HueView
    {
        private StuckArgs _args;

        public override bool HandleBack()
        {
            if (_args != null && !_args.NoMoves) Close();
            else Retry();
            return true;
        }

        protected override void Build(RectTransform root, object args)
        {
            _args = args as StuckArgs ?? new StuckArgs { NoMoves = true };
            var game = _args.Game != null ? _args.Game.Game : null;
            bool canTube = game != null && game.CanAddTube;
            var card = PopupCard(root, L(HueStrings.Stuck), 880f, false);
            Body(card, L(!canTube ? HueStrings.StuckLastTube : _args.NoMoves ? HueStrings.StuckText : HueStrings.DeadEndText));
            Spacer(card, 8);
            if (canTube)
            {
                long owned = App.Balance(HueIds.Tube);
                if (owned > 0)
                    HueUI.Size(HueUI.Accent(card, F(HueStrings.UseTube, owned), () => AddTube().Forget(), HueIcons.Add), -1, 140);
                else
                    HueUI.Size(HueUI.Accent(card, L(HueStrings.WatchAdTube), () => AddTube().Forget(), HueIcons.Video), -1, 140);
            }
            HueUI.Size(HueUI.Primary(card, L(HueStrings.TryAgain), Retry, HueIcons.Restart), -1, 148);
            // The solver can miss a solution on a big board, so a "dead end" verdict lets the player keep pouring.
            if (!_args.NoMoves)
                HueUI.Size(HueUI.Secondary(card, L(HueStrings.KeepTrying), Close, HueIcons.Play), -1, 132);
            HueUI.Size(HueUI.Secondary(card, L(HueStrings.Home), () =>
            {
                Close();
                Navigation.ResetToAsync(HueViews.Main).Forget();
            }, HueIcons.Home), -1, 132);
        }

        private async Task AddTube()
        {
            var view = _args?.Game;
            if (view == null) return;
            if (!await view.AddTubeAsync() || this == null) return;
            Close();
        }

        private void Retry()
        {
            Close();
            GameplayView.Current?.Restart();
        }
    }
}
