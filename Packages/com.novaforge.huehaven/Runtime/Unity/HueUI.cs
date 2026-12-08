using System;
using NovaForge.UI;
using NovaForge.Unity.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    public enum Weight { Body, Bold, Display }

    /// <summary>
    /// Small runtime UI kit: every Hue Haven screen is built from code with these helpers so the look stays consistent
    /// (flat surfaces, generous spacing, one accent) and light/dark themes are a rebuild away.
    /// </summary>
    public static class HueUI
    {
        public static HueAssets A;
        public static HueSkin S = HueStyle.Skin("theme.ivory", false);
        public const float Gap = 32f;
        /// <summary>Minimum touch target (canvas units, about 9 mm on a phone).</summary>
        public const float Touch = 120f;

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.layer = parent != null ? parent.gameObject.layer : 5;
            return (RectTransform)go.transform;
        }

        public static RectTransform Fill(RectTransform rt, float left = 0, float top = 0, float right = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>Horizontal band: stretched across the parent width, at <paramref name="anchorY"/>.</summary>
        public static RectTransform Band(RectTransform rt, float anchorY, float y, float height, float inset = 0f)
        {
            rt.anchorMin = new Vector2(0, anchorY);
            rt.anchorMax = new Vector2(1, anchorY);
            rt.pivot = new Vector2(0.5f, anchorY);
            rt.anchoredPosition = new Vector2(0, y);
            rt.sizeDelta = new Vector2(-inset * 2f, height);
            return rt;
        }

        public static Image Box(Transform parent, string name, Color color, float radius)
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            Rounded(img, color, radius);
            img.raycastTarget = false;
            return img;
        }

        public static void Rounded(Image img, Color color, float radius)
        {
            img.color = color;
            if (radius <= 0f)
            {
                img.sprite = null;
                return;
            }
            img.sprite = A.rounded;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 48f / Mathf.Max(1f, radius);
        }

        public static Image Circle(Transform parent, string name, Color color, float size)
        {
            var rt = Rect(parent, name);
            rt.sizeDelta = new Vector2(size, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = A.circle;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Soft shadow under a card (very light: premium, not puffy).</summary>
        public static Image Shadow(RectTransform card, float spread = 26f, float alpha = 0.07f, float drop = 12f)
        {
            var parent = card.parent;
            var sh = Rect(parent, card.name + "Shadow");
            sh.SetSiblingIndex(card.GetSiblingIndex());
            sh.anchorMin = card.anchorMin;
            sh.anchorMax = card.anchorMax;
            sh.pivot = card.pivot;
            sh.anchoredPosition = card.anchoredPosition + new Vector2(0, -drop);
            sh.sizeDelta = card.sizeDelta + new Vector2(spread * 2, spread * 2);
            var img = sh.gameObject.AddComponent<Image>();
            img.sprite = A.softShadow;
            img.type = Image.Type.Sliced;
            img.color = new Color(0, 0, 0, S.Dark ? alpha * 2.2f : alpha);
            img.raycastTarget = false;
            var le = sh.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            return img;
        }

        public static TMP_Text Label(Transform parent, string text, float size, Weight weight = Weight.Body, Color? color = null,
            TextAlignmentOptions align = TextAlignmentOptions.Center, string name = "Label")
        {
            var rt = Rect(parent, name);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = weight switch { Weight.Bold => A.bold, Weight.Display => A.display, _ => A.body };
            t.fontSize = size;
            t.color = color ?? S.Text;
            t.alignment = align;
            t.text = text;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Ellipsis;
            t.characterSpacing = weight == Weight.Display ? -1f : 0f;
            return t;
        }

        /// <summary>Single-line label that shrinks to fit (titles, buttons in any language).</summary>
        public static TMP_Text Fit(TMP_Text t, float min = 0.6f)
        {
            t.enableAutoSizing = true;
            t.fontSizeMax = t.fontSize;
            t.fontSizeMin = t.fontSize * min;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        public static TMP_Text Icon(Transform parent, string glyph, float size, Color? color = null, string name = "Icon")
        {
            var rt = Rect(parent, name);
            rt.sizeDelta = new Vector2(size, size);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = A.icons;
            t.fontSize = size;
            t.text = glyph;
            t.color = color ?? S.Text;
            t.alignment = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            return t;
        }

        /// <summary>Invisible-or-coloured clickable rect with press feedback, sound and haptic.</summary>
        public static Button Clickable(RectTransform rt, Action onClick, Color? color = null, float radius = 0f)
        {
            var img = (rt.TryGetComponent<Image>(out var existing) ? existing : rt.gameObject.AddComponent<Image>());
            if (color.HasValue) Rounded(img, color.Value, radius);
            else img.color = new Color(0, 0, 0, 0);
            img.raycastTarget = true;
            var b = rt.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            // Adding the Button while the view is still non-interactable (mid transition) applies the default
            // "disabled" tint instantly; with Transition.None nothing would ever undo it.
            img.canvasRenderer.SetColor(Color.white);
            if (onClick != null) b.onClick.AddListener(() => onClick());
            rt.gameObject.AddComponent<HuePress>();
            return b;
        }

        /// <summary>Main call to action: charcoal pill (cream in dark mode) with optional leading icon.</summary>
        public static Button Primary(Transform parent, string text, Action onClick, string icon = null, float height = 148f)
        {
            var rt = Rect(parent, "Primary");
            rt.sizeDelta = new Vector2(640, height);
            var b = Clickable(rt, onClick, S.Primary, height / 2f);
            Content(rt, text, icon, S.OnPrimary, height * 0.29f);
            return b;
        }

        /// <summary>Secondary action: surface pill with a hairline.</summary>
        public static Button Secondary(Transform parent, string text, Action onClick, string icon = null, float height = 132f)
        {
            var rt = Rect(parent, "Secondary");
            rt.sizeDelta = new Vector2(560, height);
            var b = Clickable(rt, onClick, S.Surface, height / 2f);
            Outline(rt, height / 2f);
            Content(rt, text, icon, S.Text, height * 0.27f);
            return b;
        }

        /// <summary>Accent pill (rewarded video, restore): the only coloured button in the UI.</summary>
        public static Button Accent(Transform parent, string text, Action onClick, string icon = null, float height = 132f)
        {
            var rt = Rect(parent, "Accent");
            rt.sizeDelta = new Vector2(560, height);
            var b = Clickable(rt, onClick, S.Accent, height / 2f);
            Content(rt, text, icon, Color.white, height * 0.27f);
            return b;
        }

        private static void Content(RectTransform rt, string text, string icon, Color color, float size)
        {
            var row = Fill(Rect(rt, "Content"), 28, 0, 28, 0);
            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleCenter;
            h.spacing = size * 0.45f;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;
            if (icon != null)
            {
                var ic = Icon(row, icon, size * 1.25f, color);
                var le = ic.gameObject.AddComponent<LayoutElement>();
                le.preferredWidth = le.preferredHeight = size * 1.25f;
            }
            if (!string.IsNullOrEmpty(text))
            {
                var l = Fit(Label(row, text, size, Weight.Bold, color));
                var le = l.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = size * 1.6f;
                le.flexibleWidth = 0;
            }
        }

        public static Image Outline(RectTransform rt, float radius, Color? color = null)
        {
            var o = Box(rt, "Outline", color ?? S.Line, radius);
            Fill(o.rectTransform);
            o.transform.SetAsFirstSibling();
            // Draw as a hairline ring: an inner box in the face colour covers the middle.
            var face = rt.GetComponent<Image>();
            if (face != null)
            {
                var inner = Box(o.transform, "Inner", face.color, Mathf.Max(0f, radius - 3f));
                Fill(inner.rectTransform, 3, 3, 3, 3);
                face.color = new Color(0, 0, 0, 0);
                face.raycastTarget = true;
            }
            return o;
        }

        /// <summary>Round icon button (toolbar, header). Filled surface circle, icon in text colour.</summary>
        /// <summary>Recolours the leading icon of a Primary / Secondary / Accent button.</summary>
        public static Button IconColor(Button b, Color color)
        {
            foreach (var t in b.GetComponentsInChildren<TMPro.TMP_Text>(true))
                if (t.font == A.icons) t.color = color;
            return b;
        }

        public static Button IconButton(Transform parent, string glyph, Action onClick, float size = 120f, bool filled = true, Color? iconColor = null)
        {
            var rt = Rect(parent, "IconButton");
            rt.sizeDelta = new Vector2(size, size);
            var b = Clickable(rt, onClick, filled ? S.Surface : new Color(0, 0, 0, 0), size / 2f);
            var ic = Icon(rt, glyph, size * 0.44f, iconColor ?? S.Text);
            Fill(ic.rectTransform);
            return b;
        }

        /// <summary>Card: rounded surface with a soft shadow. Returns the card rect (content goes inside).</summary>
        public static RectTransform Card(Transform parent, string name, float radius = 44f, Color? color = null, bool shadow = true)
        {
            var img = Box(parent, name, color ?? S.Surface, radius);
            img.raycastTarget = true;
            if (shadow) img.gameObject.AddComponent<HueCardShadow>();
            return img.rectTransform;
        }

        public static VerticalLayoutGroup Column(RectTransform rt, float spacing, int padH = 0, int padTop = 0, int padBottom = 0, TextAnchor align = TextAnchor.UpperCenter)
        {
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(padH, padH, padTop, padBottom);
            v.childAlignment = align;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup Row(RectTransform rt, float spacing, int pad = 0, TextAnchor align = TextAnchor.MiddleCenter, bool expand = false)
        {
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.padding = new RectOffset(pad, pad, 0, 0);
            h.childAlignment = align;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = expand;
            h.childForceExpandHeight = false;
            return h;
        }

        public static LayoutElement Size(Component c, float width = -1, float height = -1, float flexW = -1)
        {
            var le = (c.TryGetComponent<LayoutElement>(out var existing) ? existing : c.gameObject.AddComponent<LayoutElement>());
            if (width >= 0) le.preferredWidth = width;
            if (height >= 0) { le.preferredHeight = height; le.minHeight = height; }
            if (flexW >= 0) le.flexibleWidth = flexW;
            return le;
        }

        /// <summary>Vertical scroll list filling <paramref name="area"/>; returns the content (has a VerticalLayoutGroup).</summary>
        public static RectTransform Scroll(RectTransform area, float spacing, int padH = 56, int padTop = 24, int padBottom = 80)
        {
            var viewport = Fill(Rect(area, "Viewport"));
            viewport.gameObject.AddComponent<RectMask2D>();
            var vimg = viewport.gameObject.AddComponent<Image>();
            vimg.color = new Color(0, 0, 0, 0);
            var content = Rect(viewport, "Content");
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            Column(content, spacing, padH, padTop, padBottom);
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var sr = area.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.viewport = viewport;
            sr.content = content;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.scrollSensitivity = 40f;
            return content;
        }

        /// <summary>Thin progress bar (track + fill), value 0..1.</summary>
        public static Image Bar(Transform parent, float value, Color fill, float height = 14f)
        {
            var track = Box(parent, "Bar", S.Dark ? new Color(1, 1, 1, 0.08f) : new Color(0, 0, 0, 0.06f), height / 2f);
            track.rectTransform.sizeDelta = new Vector2(400, height);
            var f = Box(track.transform, "Fill", fill, height / 2f);
            f.rectTransform.anchorMin = Vector2.zero;
            f.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(value), 1);
            f.rectTransform.offsetMin = f.rectTransform.offsetMax = Vector2.zero;
            f.gameObject.SetActive(value > 0.001f);
            return track;
        }

        /// <summary>Currency pill: icon + amount.</summary>
        public static TMP_Text Pill(Transform parent, string glyph, Color iconColor, string value, float height = 96f)
        {
            var rt = Rect(parent, "Pill");
            rt.sizeDelta = new Vector2(220, height);
            var img = rt.gameObject.AddComponent<Image>();
            Rounded(img, S.Surface, height / 2f);
            img.raycastTarget = false;
            rt.gameObject.AddComponent<HueCardShadow>();
            Row(rt, 12, 26, TextAnchor.MiddleCenter);
            var ic = Icon(rt, glyph, height * 0.42f, iconColor);
            Size(ic, height * 0.42f, height * 0.42f);
            var t = Label(rt, value, height * 0.36f, Weight.Bold);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            var fit = rt.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            return t;
        }

        /// <summary>Settings-style switch.</summary>
        public static Button Switch(Transform parent, bool on, Action<bool> changed)
        {
            var rt = Rect(parent, "Switch");
            rt.sizeDelta = new Vector2(128, 72);
            var track = rt.gameObject.AddComponent<Image>();
            Rounded(track, on ? S.Primary : (S.Dark ? new Color(1, 1, 1, 0.16f) : new Color(0, 0, 0, 0.12f)), 36);
            var knob = Circle(rt, "Knob", on ? S.OnPrimary : Color.white, 56);
            Place(knob.rectTransform, new Vector2(on ? 1 : 0, 0.5f), new Vector2(on ? -8 : 8, 0), new Vector2(56, 56));
            var state = on;
            var b = rt.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            track.canvasRenderer.SetColor(Color.white);
            b.onClick.AddListener(() =>
            {
                state = !state;
                track.color = state ? S.Primary : (S.Dark ? new Color(1, 1, 1, 0.16f) : new Color(0, 0, 0, 0.12f));
                knob.color = state ? S.OnPrimary : Color.white;
                Place(knob.rectTransform, new Vector2(state ? 1 : 0, 0.5f), new Vector2(state ? -8 : 8, 0), new Vector2(56, 56));
                HuePress.Click();
                changed?.Invoke(state);
            });
            Size(rt, 128, 72);
            return b;
        }

        public static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var c = t.GetChild(i).gameObject;
                c.SetActive(false);
                UnityEngine.Object.Destroy(c);
            }
        }

        public static string Time(int seconds, Func<string, object[], string> format)
        {
            if (seconds <= 0) return "-";
            return seconds < 60 ? format(HueStrings.Seconds, new object[] { seconds }) : $"{seconds / 60}:{seconds % 60:00}";
        }
    }
}
