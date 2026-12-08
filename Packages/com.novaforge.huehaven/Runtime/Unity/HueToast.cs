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
    /// <summary>Short message at the bottom of the screen (no buttons, fades by itself).</summary>
    public sealed class HueToast : MonoBehaviour
    {
        private static HueToast _instance;
        private CanvasGroup _group;
        private TMP_Text _label;
        private float _until;

        public static void Show(string message, float seconds = 2.4f)
        {
            if (UIManager.Instance == null || string.IsNullOrEmpty(message)) return;
            if (_instance == null)
            {
                var root = (RectTransform)UIManager.Instance.transform;
                var rt = HueUI.Rect(root, "Toast");
                HueUI.Band(rt, 0f, 330f, 0f, 90f);
                var fit = rt.gameObject.AddComponent<ContentSizeFitter>();
                fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                var img = rt.gameObject.AddComponent<Image>();
                HueUI.Rounded(img, HueStyle.Charcoal, 40f);
                img.raycastTarget = false;
                HueUI.Column(rt, 0, 48, 30, 30, TextAnchor.MiddleCenter);
                _instance = rt.gameObject.AddComponent<HueToast>();
                _instance._group = rt.gameObject.AddComponent<CanvasGroup>();
                _instance._group.blocksRaycasts = false;
                _instance._label = HueUI.Label(rt, "", 40f, Weight.Bold, HueStyle.Ivory);
                _instance._label.overflowMode = TextOverflowModes.Overflow;
            }
            _instance.transform.SetAsLastSibling();
            _instance._label.text = message;
            _instance._until = Time.unscaledTime + seconds;
            _instance._group.alpha = 0f;
            _instance.enabled = true;
        }

        private void Update()
        {
            float target = Time.unscaledTime < _until ? 1f : 0f;
            _group.alpha = Mathf.MoveTowards(_group.alpha, target, Time.unscaledDeltaTime * 5f);
            if (target == 0f && _group.alpha <= 0f) enabled = false;
        }
    }
}
