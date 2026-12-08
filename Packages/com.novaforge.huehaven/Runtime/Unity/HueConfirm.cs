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
    /// <summary>Yes / no question in the Hue Haven style.</summary>
    public sealed class HueConfirm : HueView
    {
        private ConfirmArgs _a;

        public static Task<bool> AskAsync(string title, string message, string yes = null, string no = null)
        {
            var a = new ConfirmArgs { Title = title, Message = message, Yes = yes, No = no };
            UIManager.Instance.Navigation.ShowPopupAsync(HueViews.Confirm, a).Forget();
            return a.Result.Task;
        }

        protected override void Build(RectTransform root, object args)
        {
            _a = args as ConfirmArgs ?? new ConfirmArgs();
            var card = PopupCard(root, _a.Title, 840f);
            if (!string.IsNullOrEmpty(_a.Message)) Body(card, _a.Message);
            Spacer(card, 8);
            var row = HueUI.Rect(card, "Row");
            HueUI.Size(row, -1, 140);
            HueUI.Row(row, 24, 0, TextAnchor.MiddleCenter, true);
            HueUI.Secondary(row, _a.No ?? L(HueStrings.No), () => Answer(false));
            HueUI.Primary(row, _a.Yes ?? L(HueStrings.Yes), () => Answer(true), null, 132f);
        }

        private void Answer(bool yes)
        {
            _a?.Result.TrySetResult(yes);
            Close();
        }

        protected override void OnHidden()
        {
            base.OnHidden();
            _a?.Result.TrySetResult(false);
        }
    }

    // ------------------------------------------------------------------ tutorial
}
