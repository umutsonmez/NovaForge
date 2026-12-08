using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Short particle burst from a completed tube (style from the particles cosmetic).</summary>
    public sealed class HueBurst : MonoBehaviour
    {
        private struct P { public RectTransform Rt; public Vector2 V; public float Spin; public Graphic G; }

        private readonly List<P> _parts = new List<P>();
        private float _t;
        private const float Life = 0.9f;

        public void Play(string style, Color color, float scale)
        {
            int n = 14;
            for (int i = 0; i < n; i++)
            {
                float a = (i / (float)n) * Mathf.PI * 2f + UnityEngine.Random.Range(-0.2f, 0.2f);
                float speed = UnityEngine.Random.Range(260f, 520f);
                var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.8f + 0.6f) * speed;
                Graphic g;
                float size = scale * UnityEngine.Random.Range(0.14f, 0.24f);
                Color c = i % 3 == 0 ? Color.white : color;
                switch (style)
                {
                    case "particles.petals":
                        g = HueUI.Icon(transform, HueIcons.Flower, size * 1.6f, c);
                        break;
                    case "particles.stars":
                        g = HueUI.Icon(transform, HueIcons.Star, size * 1.5f, i % 2 == 0 ? HueStyle.Hex(0xE8C66A) : c);
                        break;
                    case "particles.bubbles":
                    {
                        var ring = HueUI.Circle(transform, "B", new Color(c.r, c.g, c.b, 0.55f), size * 1.2f);
                        g = ring;
                        break;
                    }
                    default:
                        g = HueUI.Icon(transform, HueIcons.Sparkle, size * 1.4f, c);
                        break;
                }
                g.rectTransform.anchoredPosition = Vector2.zero;
                _parts.Add(new P { Rt = g.rectTransform, V = v, Spin = UnityEngine.Random.Range(-200f, 200f), G = g });
            }
        }

        private void Update()
        {
            _t += Time.deltaTime;
            float k = _t / Life;
            foreach (var p in _parts)
            {
                p.Rt.anchoredPosition += p.V * Time.deltaTime * (1f - k);
                p.Rt.localRotation = Quaternion.Euler(0, 0, p.Spin * _t);
                var c = p.G.color;
                c.a = Mathf.Clamp01(1f - k * k);
                p.G.color = c;
                p.Rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, k);
            }
            if (_t >= Life) Destroy(gameObject);
        }
    }
}
