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
    public sealed class TutorialView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var a = args as TutorialArgs ?? new TutorialArgs { TitleKey = HueStrings.TutBasicTitle, TextKey = HueStrings.TutBasic2, Icon = HueIcons.Drop };
            var card = PopupCard(root, null, 860f, false);
            var bubble = HueUI.Circle(card, "Icon", HueStyle.Tint(HueStyle.Amber, S.Dark), 150f);
            HueUI.Size(bubble, 150, 150);
            bubble.gameObject.GetComponent<LayoutElement>().preferredWidth = 150;
            var wrap = HueUI.Rect(card, "IconWrap");
            HueUI.Size(wrap, -1, 160);
            bubble.transform.SetParent(wrap, false);
            HueUI.Place(bubble.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150), new Vector2(0.5f, 0.5f));
            var ic = HueUI.Icon(bubble.transform, a.Icon ?? HueIcons.Info, 76f, HueStyle.Amber);
            HueUI.Fill(ic.rectTransform);
            var t = HueUI.Label(card, L(a.TitleKey), 60f, Weight.Display);
            HueUI.Size(t, -1, 90);
            Body(card, L(a.TextKey), 42f);
            Spacer(card, 8);
            HueUI.Size(HueUI.Primary(card, L(HueStrings.GotIt), Close), -1, 148);
        }
    }

    // ------------------------------------------------------------------ settings
}
