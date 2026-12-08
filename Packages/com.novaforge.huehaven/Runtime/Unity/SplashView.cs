using System;
using System.Collections;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Logo and tagline while Core starts; moves on to the main menu.</summary>
    public sealed class SplashView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var col = HueUI.Fill(HueUI.Rect(root, "Center"));
            HueUI.Column(col, 18, 0, 0, 0, TextAnchor.MiddleCenter);
            var hero = HueUI.Rect(col, "Hero");
            HueUI.Size(hero, -1, 420);
            MainMenuView.Tubes(hero, 0.9f, App.Look);
            var t = HueUI.Label(col, App != null ? L(HueStrings.AppName) : "Hue Haven", 120f, Weight.Display);
            HueUI.Size(t, -1, 160);
            var tag = HueUI.Label(col, L(HueStrings.Tagline), 44f, Weight.Body, S.Muted);
            HueUI.Size(tag, -1, 70);
            StartCoroutine(Continue());
        }

        private IEnumerator Continue()
        {
            float start = Time.unscaledTime;
            while (App == null || !App.IsReady || Time.unscaledTime - start < 1.4f) yield return null;
            Navigation.ResetToAsync(HueViews.Main).Forget();
        }

        public override bool HandleBack() => true;
    }

    // ------------------------------------------------------------------ main menu
}
