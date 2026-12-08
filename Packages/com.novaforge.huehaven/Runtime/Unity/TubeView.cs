using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>
    /// One glass tube: a UI quad drawn by the HueHaven/Tube shader (glass, layered liquid, glow, frost) plus small
    /// overlays for special tubes and colour-blind symbols. Pure view: the board tells it what to show.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TubeView : MaskableGraphic
    {
        private static readonly int ColorsId = Shader.PropertyToID("_Colors"), FillId = Shader.PropertyToID("_Fill"),
            AngleId = Shader.PropertyToID("_Angle"), GlowId = Shader.PropertyToID("_Glow"), FrostId = Shader.PropertyToID("_Frost"),
            DimId = Shader.PropertyToID("_Dim"), HiddenId = Shader.PropertyToID("_HiddenMask"), BodyId = Shader.PropertyToID("_Body"),
            CapacityId = Shader.PropertyToID("_Capacity"), WaveId = Shader.PropertyToID("_Wave"), DarkId = Shader.PropertyToID("_Dark"),
            ShapeId = Shader.PropertyToID("_Shape"), EffectId = Shader.PropertyToID("_Effect"), RimId = Shader.PropertyToID("_RimColor"),
            GlassId = Shader.PropertyToID("_GlassColor"), GlowColorId = Shader.PropertyToID("_GlowColor");

        public const float Headroom = 0.45f;
        public const float Margin = 26f;

        private Material _mat;
        private readonly Vector4[] _colors = new Vector4[8];
        private TMP_Text[] _symbols = new TMP_Text[0];
        private RectTransform _badge;
        private TMP_Text _badgeIcon, _badgeText;
        private Image _ring;
        private TMP_Text _valve;
        private TMP_Text _check;

        public int Index { get; set; }
        public int Capacity { get; private set; } = 4;
        public float TubeWidth { get; private set; }
        public float TubeHeight { get; private set; }
        public float Fill { get; private set; }
        public float Angle { get; private set; }
        public Vector2 Home { get; set; }
        public bool Lifted { get; set; }

        public override Material material
        {
            get => _mat != null ? _mat : base.material;
            set => base.material = value;
        }

        public static float HeightFor(float width, int capacity) => width * (capacity >= 5 ? 4.55f : 3.75f);

        public void Init(float width, int capacity, string bottle, string liquid, bool dark)
        {
            Capacity = capacity;
            var shape = HueStyle.Bottle(bottle);
            TubeWidth = width;
            TubeHeight = HeightFor(width, capacity);
            if (_mat == null)
            {
                _mat = new Material(HueUI.A.tube) { name = "Tube (instance)" };
                _mat.hideFlags = HideFlags.DontSave;
            }
            float w = width * shape.x;
            _mat.SetVector(BodyId, new Vector4(w * 0.5f, TubeHeight * 0.5f, Mathf.Max(3f, w * 0.055f), Mathf.Max(10f, w * 0.15f)));
            _mat.SetFloat(CapacityId, capacity);
            _mat.SetVector(ShapeId, new Vector4(1f, shape.y, shape.z, shape.w));
            _mat.SetVector(EffectId, HueStyle.LiquidEffect(liquid));
            _mat.SetFloat(DarkId, dark ? 1f : 0f);
            _mat.SetColor(RimId, bottle == "bottle.royal" ? HueStyle.Hex(0xC9A24B, 0.85f) : dark ? new Color(0.85f, 0.86f, 0.9f, 0.3f) : HueStyle.Hex(0x292B2D, 0.26f));
            _mat.SetColor(GlassId, dark ? new Color(1f, 1f, 1f, 0.06f) : new Color(1f, 1f, 1f, 0.55f));
            _mat.SetColor(GlowColorId, dark ? HueStyle.Cream : HueStyle.Charcoal);
            rectTransform.sizeDelta = new Vector2(width + Margin * 2f, TubeHeight + Margin * 2f);
            raycastTarget = false;
            SetMaterialDirty();
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = GetPixelAdjustedRect();
            var c = r.center;
            var col = (Color32)color;
            vh.AddVert(new Vector3(r.xMin, r.yMin), col, new Vector4(r.xMin - c.x, r.yMin - c.y));
            vh.AddVert(new Vector3(r.xMin, r.yMax), col, new Vector4(r.xMin - c.x, r.yMax - c.y));
            vh.AddVert(new Vector3(r.xMax, r.yMax), col, new Vector4(r.xMax - c.x, r.yMax - c.y));
            vh.AddVert(new Vector3(r.xMax, r.yMin), col, new Vector4(r.xMax - c.x, r.yMin - c.y));
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
        }

        /// <summary>Shows <paramref name="count"/> layers of the given colours (bottom first).</summary>
        public void SetLayers(Color[] colors, int count, int hiddenMask)
        {
            bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            for (int i = 0; i < _colors.Length; i++)
            {
                var c = i < colors.Length ? colors[i] : Color.clear;
                _colors[i] = linear ? (Vector4)c.linear : (Vector4)c;
            }
            _mat.SetVectorArray(ColorsId, _colors);
            _mat.SetFloat(HiddenId, hiddenMask);
            SetFill(count);
        }

        public void SetFill(float layers)
        {
            Fill = layers;
            _mat.SetFloat(FillId, layers);
        }

        public void SetAngle(float degrees)
        {
            Angle = degrees;
            rectTransform.localRotation = Quaternion.Euler(0, 0, degrees);
            _mat.SetFloat(AngleId, degrees * Mathf.Deg2Rad);
        }

        public void SetGlow(float v) => _mat.SetFloat(GlowId, v);
        public void SetFrost(float v) => _mat.SetFloat(FrostId, v);
        public void SetDim(float v) => _mat.SetFloat(DimId, v);
        public void SetWave(float v) => _mat.SetFloat(WaveId, v);

        /// <summary>Local position (tube space, px) of the centre of layer <paramref name="i"/>.</summary>
        public float LayerY(float i)
        {
            float wall = _mat.GetVector(BodyId).z;
            float usable = TubeHeight - wall;
            return -TubeHeight * 0.5f + (i + 0.5f) / (Capacity + Headroom) * usable;
        }

        /// <summary>Local y of the liquid surface for a fill of <paramref name="layers"/>.</summary>
        public float SurfaceY(float layers)
        {
            float wall = _mat.GetVector(BodyId).z;
            return -TubeHeight * 0.5f + layers / (Capacity + Headroom) * (TubeHeight - wall);
        }

        public float MouthY => TubeHeight * 0.5f;

        // ---------------------------------------------------------------- overlays

        public void SetSymbols(int[] colorIndices, int count, bool[] hidden, bool show, Color onColor)
        {
            if (_symbols.Length != Capacity)
            {
                foreach (var s in _symbols) if (s != null) Destroy(s.gameObject);
                _symbols = new TMP_Text[Capacity];
                for (int i = 0; i < Capacity; i++)
                {
                    var t = HueUI.Icon(transform, "", TubeWidth * 0.36f, Color.white, "Symbol" + i);
                    t.rectTransform.anchoredPosition = new Vector2(0, LayerY(i));
                    _symbols[i] = t;
                }
            }
            for (int i = 0; i < Capacity; i++)
            {
                bool on = show && i < count && !hidden[i];
                _symbols[i].gameObject.SetActive(on);
                if (!on) continue;
                _symbols[i].text = HueIcons.Symbols[Mathf.Clamp(colorIndices[i], 0, HueIcons.Symbols.Length - 1)];
                _symbols[i].color = onColor;
            }
        }

        public void HideSymbols()
        {
            foreach (var s in _symbols) if (s != null) s.gameObject.SetActive(false);
        }

        /// <summary>Badge above the mouth: lock (with key colour), frost counter, or nothing.</summary>
        public void SetBadge(string glyph, Color iconColor, string text, Color background)
        {
            if (glyph == null)
            {
                if (_badge != null) _badge.gameObject.SetActive(false);
                return;
            }
            if (_badge == null)
            {
                float size = Mathf.Clamp(TubeWidth * 0.82f, 64f, 96f);
                var bg = HueUI.Circle(transform, "Badge", background, size);
                _badge = bg.rectTransform;
                _badge.anchoredPosition = new Vector2(0, MouthY + size * 0.75f);
                _badgeIcon = HueUI.Icon(_badge, glyph, size * 0.52f, iconColor);
                HueUI.Fill(_badgeIcon.rectTransform);
                // Counter: small dark disc (behind) with the number, at the badge's top-right corner.
                var counter = HueUI.Rect(_badge, "Counter");
                HueUI.Place(counter, new Vector2(1, 1), new Vector2(size * 0.18f, size * 0.18f), new Vector2(size * 0.5f, size * 0.5f), new Vector2(0.5f, 0.5f));
                var disc = HueUI.Circle(counter, "Disc", HueStyle.Charcoal, size * 0.5f);
                HueUI.Fill(disc.rectTransform);
                _badgeText = HueUI.Label(counter, "", size * 0.3f, Weight.Bold, Color.white);
                HueUI.Fill(_badgeText.rectTransform);
            }
            _badge.gameObject.SetActive(true);
            _badge.GetComponent<Image>().color = background;
            _badgeIcon.text = glyph;
            _badgeIcon.color = iconColor;
            _badgeText.text = text ?? "";
            _badgeText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        /// <summary>Coloured ring at the base: this tube only accepts that colour.</summary>
        public void SetRing(Color? color)
        {
            if (color == null)
            {
                if (_ring != null) _ring.gameObject.SetActive(false);
                return;
            }
            if (_ring == null)
            {
                _ring = HueUI.Box(transform, "Ring", Color.white, 8f);
                _ring.rectTransform.sizeDelta = new Vector2(TubeWidth * 0.98f, 14f);
                _ring.rectTransform.anchoredPosition = new Vector2(0, -TubeHeight * 0.5f - 22f);
            }
            _ring.gameObject.SetActive(true);
            _ring.color = color.Value;
        }

        public void SetValve(string glyph, Color color)
        {
            if (glyph == null)
            {
                if (_valve != null) _valve.gameObject.SetActive(false);
                return;
            }
            if (_valve == null)
            {
                _valve = HueUI.Icon(transform, glyph, Mathf.Clamp(TubeWidth * 0.7f, 52f, 84f), color, "Valve");
                _valve.rectTransform.anchoredPosition = new Vector2(0, MouthY + 56f);
            }
            _valve.gameObject.SetActive(true);
            _valve.text = glyph;
            _valve.color = color;
        }

        public void SetComplete(bool complete, Color color)
        {
            if (!complete)
            {
                if (_check != null) _check.gameObject.SetActive(false);
                return;
            }
            if (_check == null)
            {
                _check = HueUI.Icon(transform, HueIcons.Check, Mathf.Clamp(TubeWidth * 0.5f, 40f, 64f), color, "Done");
                _check.rectTransform.anchoredPosition = new Vector2(0, MouthY + 44f);
            }
            _check.gameObject.SetActive(true);
            _check.color = color;
        }

        protected override void OnDestroy()
        {
            // Edit mode too: the editor art builder renders tubes outside play mode.
            if (_mat != null)
            {
                if (Application.isPlaying) Destroy(_mat);
                else DestroyImmediate(_mat);
            }
            base.OnDestroy();
        }
    }
}
