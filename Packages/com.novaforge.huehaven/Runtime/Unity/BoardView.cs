using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Visual settings the board reads from the player's profile.</summary>
    public struct BoardLook
    {
        public string Palette, Bottle, Liquid, Particles;
        public bool Dark, ColorBlind, ReduceMotion;
    }

    /// <summary>
    /// Lays out the tubes of a <see cref="HueGame"/>, turns taps into pours and animates them: lift, travel, tilt with a
    /// level liquid surface, a pouring stream, and the way back. The game state changes immediately; the view catches
    /// up, and taps wait until the current pour has finished.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        public event Action<PourResult> Poured;
        public event Action<int> Rejected;
        public event Action<int> Selected;

        private readonly List<TubeView> _tubes = new List<TubeView>();
        private readonly List<RectTransform> _hits = new List<RectTransform>();
        private HueGame _game;
        private BoardLook _look;
        private RectTransform _rt;
        private readonly List<Image> _streams = new List<Image>();
        private TubeView _hintFrom, _hintTo;
        private RectTransform _hintArrow;
        private int _selected = -1;
        private int _busy;
        private readonly HashSet<int> _animating = new HashSet<int>();
        private readonly List<(int from, int to)> _pending = new List<(int, int)>();
        private float _tubeWidth;

        public bool IsAnimating => _busy > 0 || _pending.Count > 0;
        public int SelectedTube => _selected;
        public IReadOnlyList<TubeView> Tubes => _tubes;

        private float Speed => _look.ReduceMotion ? 3f : 1f;

        public void Build(HueGame game, BoardLook look)
        {
            _game = game;
            _look = look;
            _rt = (RectTransform)transform;
            StopAllCoroutines();
            _busy = 0;
            _animating.Clear();
            _pending.Clear();
            _selected = -1;
            foreach (Transform c in transform) Destroy(c.gameObject);
            _tubes.Clear();
            _hits.Clear();
            _streams.Clear();
            _hintArrow = null;
            _hintFrom = _hintTo = null;
            Layout(true);
        }

        /// <summary>Re-reads the whole game state (after undo, restart or adding a tube).</summary>
        public void Sync()
        {
            if (_game == null) return;
            StopAllCoroutines();
            _busy = 0;
            _animating.Clear();
            _pending.Clear();
            if (_tubes.Count != _game.TubeCount) Layout(true);
            ClearHint();
            Deselect();
            for (int t = 0; t < _tubes.Count; t++)
            {
                var v = _tubes[t];
                v.SetAngle(0);
                v.rectTransform.anchoredPosition = v.Home;
                Refresh(t);
            }
            foreach (var st in _streams) if (st != null) st.gameObject.SetActive(false);
        }

        private void Layout(bool rebuild)
        {
            var area = _rt.rect;
            int n = _game.TubeCount;
            int cap = _game.Capacity;
            float bestW = 0f;
            int bestRows = 1;
            for (int rows = 1; rows <= 3; rows++)
            {
                int cols = Mathf.CeilToInt(n / (float)rows);
                float wByWidth = area.width / cols * 0.6f;
                float rowH = area.height / rows;
                float wByHeight = (rowH - 170f) / (TubeView.HeightFor(1f, cap));
                float w = Mathf.Min(wByWidth, wByHeight, 132f);
                if (w > bestW + 4f)
                {
                    bestW = w;
                    bestRows = rows;
                }
            }
            _tubeWidth = Mathf.Max(52f, bestW);
            int perRow = Mathf.CeilToInt(n / (float)bestRows);
            float h = TubeView.HeightFor(_tubeWidth, cap);
            float rowStep = Mathf.Min(area.height / bestRows, h + 230f);
            float top = rowStep * (bestRows - 1) * 0.5f;

            if (rebuild)
            {
                foreach (Transform c in transform) Destroy(c.gameObject);
                _tubes.Clear();
                _hits.Clear();
                _streams.Clear();
                _hintArrow = null;
            }
            for (int t = 0; t < n; t++)
            {
                int row = t / perRow;
                int inRow = Mathf.Min(perRow, n - row * perRow);
                int col = t - row * perRow;
                float spacing = Mathf.Min(area.width / perRow, _tubeWidth * 2.1f);
                float x = (col - (inRow - 1) * 0.5f) * spacing;
                float y = top - row * rowStep - 20f;
                if (rebuild || t >= _tubes.Count) CreateTube(t, spacing, h);
                var v = _tubes[t];
                v.Home = new Vector2(x, y);
                v.rectTransform.anchoredPosition = v.Home;
                _hits[t].anchoredPosition = new Vector2(x, y);
                _hits[t].sizeDelta = new Vector2(Mathf.Max(spacing - 6f, HueUI.Touch), h + 150f);
            }
            for (int t = 0; t < n; t++) Refresh(t);
        }

        private void CreateTube(int t, float spacing, float h)
        {
            var hit = HueUI.Rect(transform, "Hit" + t);
            hit.anchorMin = hit.anchorMax = new Vector2(0.5f, 0.5f);
            var img = hit.gameObject.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0);
            var b = hit.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            int index = t;
            b.onClick.AddListener(() => Tap(index));
            _hits.Add(hit);

            var go = new GameObject("Tube" + t, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(transform, false);
            var v = go.AddComponent<TubeView>();
            v.rectTransform.anchorMin = v.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            v.Index = t;
            v.Init(_tubeWidth, _game.Capacity, _look.Bottle, _look.Liquid, _look.Dark);
            _tubes.Add(v);
        }

        public Color LiquidColor(int colorIndex) => HueStyle.Liquid(_look.Palette, colorIndex);

        /// <summary>Updates one tube from the game state (layers, badges, dim state).</summary>
        public void Refresh(int t)
        {
            var v = _tubes[t];
            int cap = _game.Capacity;
            int count = _game.Count(t);
            var colors = new Color[cap];
            var indices = new int[cap];
            var hidden = new bool[cap];
            int mask = 0;
            for (int i = 0; i < count; i++)
            {
                indices[i] = _game.ColorAt(t, i);
                colors[i] = LiquidColor(indices[i]);
                hidden[i] = _game.IsHidden(t, i);
                if (hidden[i]) mask |= 1 << i;
            }
            v.SetLayers(colors, count, mask);
            v.SetSymbols(indices, count, hidden, _look.ColorBlind, new Color(1f, 1f, 1f, 0.92f));
            bool active = _game.IsActive(t);
            var kind = _game.Kind(t);
            v.SetFrost(kind == TubeKind.Frozen && !active ? 1f : 0f);
            v.SetDim(kind == TubeKind.Locked && !active ? 0.35f : 0f);
            var s = HueUI.S;
            switch (kind)
            {
                case TubeKind.Locked when !active:
                    v.SetBadge(HueIcons.Lock, Color.white, null, LiquidColor(_game.Param(t)));
                    break;
                case TubeKind.Frozen when !active:
                    v.SetBadge(HueIcons.Snow, HueStyle.Hex(0x4F86B8), _game.FrozenLeft(t).ToString(), HueStyle.Hex(0xE6F1FA));
                    break;
                default:
                    v.SetBadge(null, Color.clear, null, Color.clear);
                    break;
            }
            v.SetRing(kind == TubeKind.Restricted ? LiquidColor(_game.Param(t)) : (Color?)null);
            v.SetValve(kind == TubeKind.InOnly ? HueIcons.ArrowDown : kind == TubeKind.OutOnly ? HueIcons.ArrowUp : null, s.Muted);
            v.SetComplete(_game.IsComplete(t), s.Success);
            v.SetGlow(t == _selected ? 1f : 0f);
        }

        private void RefreshAll()
        {
            for (int t = 0; t < _tubes.Count; t++) Refresh(t);
        }

        // ---------------------------------------------------------------- input

        public void Tap(int t)
        {
            if (_game == null || _game.Status != HueStatus.Playing) return;
            // Following the hint: once its source is picked up, keep pointing at the target.
            var hintTarget = _hintFrom != null && _hintFrom.Index == t && _selected < 0 ? _hintTo : null;
            ClearHint();
            if (_selected < 0)
            {
                // A tube still animating can be picked as the next source; it is validated when its turn comes.
                if (!IsInFlight(t) && !CanBeSource(t))
                {
                    Reject(t);
                    return;
                }
                Select(t);
                if (hintTarget != null) ShowTarget(hintTarget);
                return;
            }
            if (t == _selected)
            {
                Deselect();
                return;
            }
            int from = _selected;
            if (!IsInFlight(from) && !IsInFlight(t) && !_game.CanPour(from, t))
            {
                // Not pourable there: pick the new tube instead when it could be a source, else shake it.
                Deselect();
                if (CanBeSource(t)) Select(t);
                else Reject(t);
                return;
            }
            // Queue the pour: it starts now if both tubes are free, otherwise as soon as they are.
            _selected = -1;
            _tubes[from].SetGlow(0f);
            _pending.Add((from, t));
            Pump();
        }

        private bool CanBeSource(int t) =>
            _game.Count(t) > 0 && _game.IsActive(t) && !_game.IsComplete(t) && _game.Kind(t) != TubeKind.InOnly;

        private bool IsBusyTube(int t) => _animating.Contains(t);

        /// <summary>Animating or waiting in the queue: its final contents are not known yet, so taps on it are validated later.</summary>
        private bool IsInFlight(int t)
        {
            if (_animating.Contains(t)) return true;
            foreach (var (from, to) in _pending) if (from == t || to == t) return true;
            return false;
        }

        private void Reject(int t)
        {
            if (!IsBusyTube(t)) StartCoroutine(Shake(_tubes[t]));
            Rejected?.Invoke(t);
        }

        /// <summary>Starts every queued pour whose tubes are free, in tap order (a blocked pour also holds back later ones on its tubes).</summary>
        private void Pump()
        {
            var blocked = new HashSet<int>();
            for (int i = 0; i < _pending.Count; i++)
            {
                var (from, to) = _pending[i];
                if (IsBusyTube(from) || IsBusyTube(to) || blocked.Contains(from) || blocked.Contains(to))
                {
                    blocked.Add(from);
                    blocked.Add(to);
                    continue;
                }
                _pending.RemoveAt(i--);
                if (_game.Status != HueStatus.Playing) continue;
                if (!_game.CanPour(from, to))
                {
                    if (from != _selected) StartCoroutine(Move(_tubes[from], _tubes[from].Home, 0.12f));
                    Reject(to);
                    continue;
                }
                var oldColors = Snapshot(from);
                int oldFrom = _game.Count(from), oldTo = _game.Count(to);
                if (!_game.Pour(from, to, out var result)) continue;
                _animating.Add(from);
                _animating.Add(to);
                StartCoroutine(PourRoutine(result, oldColors, oldFrom, oldTo));
            }
        }

        private void Select(int t)
        {
            _selected = t;
            var v = _tubes[t];
            v.SetGlow(1f);
            if (!IsBusyTube(t)) StartCoroutine(Move(v, v.Home + new Vector2(0, 46f), 0.12f));
            Selected?.Invoke(t);
        }

        public void Deselect()
        {
            if (_selected < 0) return;
            var v = _tubes[_selected];
            v.SetGlow(0f);
            if (!IsBusyTube(_selected)) StartCoroutine(Move(v, v.Home, 0.12f));
            _selected = -1;
        }

        private Color[] Snapshot(int t)
        {
            var colors = new Color[_game.Capacity];
            for (int i = 0; i < _game.Count(t); i++) colors[i] = LiquidColor(_game.ColorAt(t, i));
            return colors;
        }

        // ---------------------------------------------------------------- animation

        private IEnumerator PourRoutine(PourResult r, Color[] sourceColors, int oldFrom, int oldTo)
        {
            _busy++;
            var src = _tubes[r.From];
            var dst = _tubes[r.To];
            src.SetGlow(0f);
            src.HideSymbols();
            src.transform.SetAsLastSibling();
            int mask = 0;
            src.SetLayers(sourceColors, oldFrom, mask);
            // The destination's rising fill needs the incoming colours already (else the new layers draw as clear/black).
            int dstMask = 0;
            for (int i = 0; i < _game.Count(r.To); i++) if (_game.IsHidden(r.To, i)) dstMask |= 1 << i;
            dst.SetLayers(Snapshot(r.To), oldTo, dstMask);

            float dir = dst.Home.x >= src.Home.x ? 1f : -1f;
            // Tilt depends on how much liquid stays in the source: the emptier, the steeper.
            float remaining = (oldFrom - r.Amount) / (float)_game.Capacity;
            float startAngle = -dir * Mathf.Lerp(48f, 64f, 1f - oldFrom / (float)_game.Capacity);
            float endAngle = -dir * Mathf.Lerp(70f, 96f, 1f - remaining);
            Vector2 dstMouth = dst.Home + new Vector2(0, dst.MouthY);
            Vector2 MouthOffset(float angle) => (Vector2)(Quaternion.Euler(0, 0, angle) * new Vector3(-dir * src.TubeWidth * 0.42f, src.MouthY));
            Vector2 PosFor(float angle) => dstMouth + new Vector2(0, 38f) - MouthOffset(angle);

            // Travel and tilt.
            float travel = 0.24f / Speed;
            Vector2 p0 = src.rectTransform.anchoredPosition;
            for (float t = 0; t < travel; t += Time.deltaTime)
            {
                float k = Ease(t / travel);
                float a = Mathf.Lerp(0f, startAngle, k);
                src.SetAngle(a);
                src.rectTransform.anchoredPosition = Vector2.Lerp(p0, PosFor(startAngle), k);
                yield return null;
            }
            src.SetAngle(startAngle);
            src.rectTransform.anchoredPosition = PosFor(startAngle);

            // Pour: fills move together, the stream connects lip and surface.
            var stream = Stream();
            stream.color = LiquidColor(r.Color);
            stream.gameObject.SetActive(true);
            dst.SetWave(0.06f);
            float pour = Mathf.Lerp(0.28f, 0.5f, r.Amount / 4f) / Speed;
            for (float t = 0; t < pour; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / pour);
                float a = Mathf.Lerp(startAngle, endAngle, k);
                src.SetAngle(a);
                src.rectTransform.anchoredPosition = PosFor(a);
                src.SetFill(Mathf.Lerp(oldFrom, oldFrom - r.Amount, k));
                dst.SetFill(Mathf.Lerp(oldTo, oldTo + r.Amount, k));
                Vector2 lip = src.rectTransform.anchoredPosition + MouthOffset(a);
                float surface = dst.Home.y + dst.SurfaceY(Mathf.Lerp(oldTo, oldTo + r.Amount, k));
                PlaceStream(stream, lip, new Vector2(dst.Home.x, surface), _tubeWidth * 0.14f * Mathf.Clamp01(t / 0.05f));
                yield return null;
            }
            stream.gameObject.SetActive(false);
            dst.SetWave(0f);
            Refresh(r.To);
            Poured?.Invoke(r);

            // Back home.
            Vector2 p1 = src.rectTransform.anchoredPosition;
            float back = 0.22f / Speed;
            for (float t = 0; t < back; t += Time.deltaTime)
            {
                float k = Ease(t / back);
                src.SetAngle(Mathf.Lerp(endAngle, 0f, k));
                src.rectTransform.anchoredPosition = Vector2.Lerp(p1, src.Home, k);
                yield return null;
            }
            src.SetAngle(0f);
            src.rectTransform.anchoredPosition = src.Home;
            _animating.Remove(r.From);
            _animating.Remove(r.To);
            Refresh(r.From);
            Refresh(r.To);
            if (r.Completed) Burst(dst);
            _busy--;
            // A tube picked while it was pouring: lift it now that it is home.
            if (_selected == r.From || _selected == r.To) StartCoroutine(Move(_tubes[_selected], _tubes[_selected].Home + new Vector2(0, 46f), 0.12f));
            Pump();
        }

        private Image Stream()
        {
            // One per concurrent pour.
            foreach (var st in _streams) if (st != null && !st.gameObject.activeSelf) return st;
            var s = HueUI.Box(transform, "Stream", Color.white, 6f);
            s.rectTransform.anchorMin = s.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            s.rectTransform.pivot = new Vector2(0.5f, 1f);
            s.gameObject.SetActive(false);
            _streams.Add(s);
            return s;
        }

        private static void PlaceStream(Image s, Vector2 from, Vector2 to, float width)
        {
            var rt = s.rectTransform;
            rt.SetAsLastSibling();
            Vector2 d = to - from;
            rt.anchoredPosition = from;
            rt.sizeDelta = new Vector2(Mathf.Max(2f, width), Mathf.Max(0f, d.magnitude));
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg);
        }

        private void Burst(TubeView v)
        {
            if (_look.ReduceMotion) return;
            var burst = HueUI.Rect(transform, "Burst").gameObject.AddComponent<HueBurst>();
            ((RectTransform)burst.transform).anchoredPosition = v.Home + new Vector2(0, v.MouthY);
            burst.Play(_look.Particles, LiquidColor(_game.ColorAt(v.Index, 0)), _tubeWidth);
        }

        private IEnumerator Move(TubeView v, Vector2 to, float duration)
        {
            Vector2 from = v.rectTransform.anchoredPosition;
            duration /= Speed;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                if (IsBusyTube(v.Index)) yield break;
                v.rectTransform.anchoredPosition = Vector2.Lerp(from, to, Ease(t / duration));
                yield return null;
            }
            v.rectTransform.anchoredPosition = to;
        }

        private IEnumerator Shake(TubeView v)
        {
            var home = v.rectTransform.anchoredPosition;
            for (float t = 0; t < 0.28f; t += Time.deltaTime)
            {
                v.rectTransform.anchoredPosition = home + new Vector2(Mathf.Sin(t * 60f) * 10f * (1f - t / 0.28f), 0);
                yield return null;
            }
            v.rectTransform.anchoredPosition = home;
        }

        private static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return 1f - Mathf.Pow(1f - t, 3f);
        }

        // ---------------------------------------------------------------- hint

        public void ShowHint(int from, int to)
        {
            ClearHint();
            Deselect();
            _hintFrom = _tubes[from];
            _hintTo = _tubes[to];
            if (_hintArrow == null)
            {
                var arrow = HueUI.Icon(transform, HueIcons.ArrowDown, 76f, HueUI.S.Accent, "HintArrow");
                _hintArrow = arrow.rectTransform;
            }
            _hintArrow.gameObject.SetActive(true);
            _hintArrow.SetAsLastSibling();
            StartCoroutine(HintPulse());
        }

        private void ShowTarget(TubeView to)
        {
            _hintTo = to;
            _hintArrow.gameObject.SetActive(true);
            _hintArrow.SetAsLastSibling();
            StartCoroutine(TargetPulse(to));
        }

        private IEnumerator TargetPulse(TubeView to)
        {
            while (_hintTo == to && _hintFrom == null && to != null)
            {
                float k = 0.55f + 0.45f * Mathf.Sin(Time.time * 5f);
                to.SetGlow(1f - k * 0.6f);
                _hintArrow.anchoredPosition = to.Home + new Vector2(0, to.MouthY + 110f + Mathf.Sin(Time.time * 5f) * 12f);
                yield return null;
            }
        }

        public void ClearHint()
        {
            if (_hintFrom != null) _hintFrom.SetGlow(_hintFrom.Index == _selected ? 1f : 0f);
            if (_hintTo != null) _hintTo.SetGlow(_hintTo.Index == _selected ? 1f : 0f);
            _hintFrom = _hintTo = null;
            if (_hintArrow != null) _hintArrow.gameObject.SetActive(false);
        }

        private IEnumerator HintPulse()
        {
            var from = _hintFrom;
            var to = _hintTo;
            while (_hintFrom == from && _hintTo == to && from != null)
            {
                float k = 0.55f + 0.45f * Mathf.Sin(Time.time * 5f);
                from.SetGlow(k);
                to.SetGlow(1f - k * 0.6f);
                _hintArrow.anchoredPosition = to.Home + new Vector2(0, to.MouthY + 110f + Mathf.Sin(Time.time * 5f) * 12f);
                yield return null;
            }
        }
    }
}
