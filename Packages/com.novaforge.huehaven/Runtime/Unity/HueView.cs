using System;
using System.Collections.Generic;
using NovaForge.Core.Economy;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>
    /// Base of every Hue Haven screen and popup. Content is built in code each time the view opens (and again when the
    /// theme, dark mode or language changes), so there is no scene wiring to drift out of date.
    /// </summary>
    public abstract class HueView : UIView
    {
        private object _args;
        private IDisposable _lookSub, _balanceSub;
        private readonly List<(TMP_Text label, string id)> _balances = new List<(TMP_Text, string)>();

        protected RectTransform Root => (RectTransform)transform;
        protected static HueApp App => HueApp.Instance;
        protected static HueSkin S => HueUI.S;
        protected bool IsPopup => Kind == UIViewKind.Popup;

        protected static string L(string key) => Core.Localization.Get(key);
        protected static string F(string key, params object[] args) => Core.Localization.Format(key, args);

        protected override void OnShowing(object args)
        {
            _args = args;
            _lookSub?.Dispose();
            _lookSub = Core.Events.Subscribe<LookChanged>(_ => { if (IsVisible || gameObject.activeInHierarchy) Rebuild(); });
            _balanceSub?.Dispose();
            _balanceSub = Core.Events.Subscribe<BalanceChanged>(_ => RefreshBalances());
            Rebuild();
        }

        protected override void OnHidden()
        {
            _lookSub?.Dispose();
            _lookSub = null;
            _balanceSub?.Dispose();
            _balanceSub = null;
        }

        public void Rebuild()
        {
            _balances.Clear();
            HueUI.Clear(Root);
            Build(Root, _args);
            RefreshBalances();
        }

        protected abstract void Build(RectTransform root, object args);

        // ---------------------------------------------------------------- shared pieces

        /// <summary>Top bar: back button, title, optional balances on the right. Returns the area below it.</summary>
        protected RectTransform Header(RectTransform root, string title, Action back = null, params string[] balances)
        {
            var bar = HueUI.Band(HueUI.Rect(root, "Header"), 1f, -24f, 140f, 40f);
            var b = HueUI.IconButton(bar, HueIcons.Back, back ?? GoBack, 120f);
            HueUI.Place((RectTransform)b.transform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(120, 120));
            var t = HueUI.Fit(HueUI.Label(bar, title, 60f, Weight.Display, S.Text));
            HueUI.Fill(t.rectTransform, 140, 0, balances.Length > 0 ? 20 + balances.Length * 230 : 140, 0);
            t.alignment = balances.Length > 0 ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
            if (balances.Length > 0)
            {
                var right = HueUI.Rect(bar, "Balances");
                HueUI.Place(right, new Vector2(1, 0.5f), Vector2.zero, new Vector2(balances.Length * 240, 110));
                HueUI.Row(right, 16, 0, TextAnchor.MiddleRight);
                foreach (var id in balances) Balance(right, id);
            }
            var below = HueUI.Fill(HueUI.Rect(root, "Body"), 0, 190, 0, 0);
            return below;
        }

        protected TMP_Text Balance(Transform parent, string id, float height = 96f)
        {
            var (glyph, color) = BalanceIcon(id);
            var t = HueUI.Pill(parent, glyph, color, App.Balance(id).ToString("N0"), height);
            _balances.Add((t, id));
            return t;
        }

        public static (string glyph, Color color) BalanceIcon(string id) => id switch
        {
            HueIds.Pigment => (HueIcons.Drop, HueStyle.Hex(0x6FA8C9)),
            HueIds.Hint => (HueIcons.Hint, HueStyle.Hex(0xD6A84A)),
            HueIds.Tube => (HueIcons.Science, HueStyle.Hex(0x7B8FA6)),
            _ => (HueIcons.Coin, HueStyle.Hex(0xC9A24B)),
        };

        private void RefreshBalances()
        {
            foreach (var (label, id) in _balances)
                if (label != null) label.text = App.Balance(id).ToString("N0");
        }

        protected void GoBack()
        {
            if (IsPopup)
            {
                Close();
                return;
            }
            var nav = Navigation;
            if (nav.ScreenHistory.Count > 1) nav.PopScreenAsync().Forget();
            else nav.ResetToAsync(HueViews.Main).Forget();
        }

        public override bool HandleBack()
        {
            GoBack();
            return true;
        }

        /// <summary>Centred popup card with a title; returns the content column inside.</summary>
        protected RectTransform PopupCard(RectTransform root, string title, float width = 900f, bool closeButton = true)
        {
            var catcher = HueUI.Fill(HueUI.Rect(root, "Outside"));
            HueUI.Clickable(catcher, closeButton ? Close : (Action)null);
            catcher.GetComponent<HuePress>().enabled = false;
            Destroy(catcher.GetComponent<HuePress>());
            var card = HueUI.Card(root, "Card", 56f);
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(width, 0);
            HueUI.Column(card, 28, 64, 72, 64);
            var fit = card.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            if (!string.IsNullOrEmpty(title))
            {
                var t = HueUI.Label(card, title, 64f, Weight.Display);
                HueUI.Size(t, -1, 90);
            }
            if (closeButton)
            {
                var x = HueUI.IconButton(card, HueIcons.Close, Close, 96f, false, S.Muted);
                var rt = (RectTransform)x.transform;
                rt.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                HueUI.Place(rt, new Vector2(1, 1), new Vector2(-24, -24), new Vector2(96, 96));
            }
            return card;
        }

        protected static TMP_Text Body(Transform parent, string text, float size = 40f, Color? color = null)
        {
            var t = HueUI.Label(parent, text, size, Weight.Body, color ?? S.Muted);
            t.overflowMode = TextOverflowModes.Overflow;
            return t;
        }

        protected static void Spacer(Transform parent, float h)
        {
            var s = HueUI.Rect(parent, "Spacer");
            HueUI.Size(s, -1, h);
        }

        /// <summary>Section title in a scroll list.</summary>
        protected static TMP_Text Section(Transform parent, string text)
        {
            var t = HueUI.Label(parent, text.ToUpperInvariant(), 32f, Weight.Bold, S.Muted, TextAlignmentOptions.BottomLeft);
            t.characterSpacing = 6f;
            HueUI.Size(t, -1, 80);
            return t;
        }
    }
}
