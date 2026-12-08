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
    /// <summary>Picks the canvas scale per aspect ratio: width-fit on phones, height-fit on tablets (no overlap).</summary>
    [RequireComponent(typeof(CanvasScaler))]
    public sealed class HueCanvasFit : MonoBehaviour
    {
        private CanvasScaler _scaler;
        private Canvas _canvas;
        private Vector2Int _last;

        private void Awake()
        {
            _scaler = GetComponent<CanvasScaler>();
            _canvas = GetComponent<Canvas>();
        }

        private void Update()
        {
            var size = _canvas != null ? _canvas.renderingDisplaySize : new Vector2(Screen.width, Screen.height);
            var now = new Vector2Int(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.y));
            if (now == _last) return;
            _last = now;
            float aspect = now.y > 0 ? now.x / (float)now.y : 0.5f;
            // 1080x1920 reference. Phones (narrower than 9:16) match width; wider screens (tablets) lean on height.
            _scaler.matchWidthOrHeight = aspect <= 0.5625f ? 0f : Mathf.Clamp01((aspect - 0.5625f) / 0.2f);
        }
    }
}
