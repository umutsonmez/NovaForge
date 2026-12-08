using System;
using System.Collections;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Grid of numbered levels for one mode (args: GameMode). Shows stars and the next level.</summary>
    public sealed class LevelSelectView : HueView
    {
        private GameMode _mode;
        private int _page;
        private const int PerPage = 30;

        protected override void Build(RectTransform root, object args)
        {
            if (args is GameMode m && m != _mode)
            {
                _mode = m;
                _page = -1;
            }
            int next = App.NextNumber(_mode);
            int pages = Mathf.CeilToInt(HueLevels.CountOf(_mode) / (float)PerPage);
            if (_page < 0) _page = (next - 1) / PerPage;
            _page = Mathf.Clamp(_page, 0, pages - 1);

            string name = _mode switch { GameMode.Challenge => HueStrings.ModeChallenge, GameMode.Master => HueStrings.ModeMaster, _ => HueStrings.ModeRelax };
            var body = Header(root, L(name));

            var grid = HueUI.Rect(body, "Grid");
            HueUI.Fill(grid, 60, 30, 60, 220);
            var g = grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(168, 196);
            g.spacing = new Vector2(30, 34);
            g.childAlignment = TextAnchor.UpperCenter;
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = 5;
            int first = _page * PerPage + 1;
            int last = Mathf.Min(HueLevels.CountOf(_mode), first + PerPage - 1);
            for (int n = first; n <= last; n++) Cell(grid, n, next);

            // Pager.
            var pager = HueUI.Rect(body, "Pager");
            HueUI.Band(pager, 0f, 60f, 130f, 80f);
            HueUI.Row(pager, 40, 0, TextAnchor.MiddleCenter);
            var prev = HueUI.IconButton(pager, HueIcons.Back, () => { _page--; Rebuild(); }, 120f);
            HueUI.Size(prev, 120, 120);
            prev.interactable = _page > 0;
            var label = HueUI.Label(pager, $"{first}–{last}", 40f, Weight.Bold, S.Muted);
            HueUI.Size(label, 300, 80);
            var nextB = HueUI.IconButton(pager, HueIcons.ChevronRight, () => { _page++; Rebuild(); }, 120f);
            HueUI.Size(nextB, 120, 120);
            nextB.interactable = _page < pages - 1;
            Fade(prev);
            Fade(nextB);
        }

        private static void Fade(Button b)
        {
            var cg = b.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = b.interactable ? 1f : 0.3f;
        }

        private void Cell(Transform parent, int n, int next)
        {
            var p = App.Profile;
            bool unlocked = p.IsUnlocked(_mode, n);
            bool current = n == next;
            int stars = p.Stars(HueLevels.Id(_mode, n));
            bool hard = HueLevels.IsHard(_mode, n);
            var cell = HueUI.Rect(parent, "L" + n);
            var face = HueUI.Box(cell, "Face", current ? S.Primary : unlocked ? S.Surface : S.SurfaceAlt, 44f);
            face.rectTransform.anchorMin = new Vector2(0, 0.22f);
            face.rectTransform.anchorMax = Vector2.one;
            face.rectTransform.offsetMin = face.rectTransform.offsetMax = Vector2.zero;
            if (unlocked && !current) face.gameObject.AddComponent<HueCardShadow>();
            if (unlocked)
            {
                var num = HueUI.Fit(HueUI.Label(face.transform, n.ToString(), 54f, Weight.Bold, current ? S.OnPrimary : S.Text));
                HueUI.Fill(num.rectTransform, 8, 0, 8, 0);
            }
            else
            {
                var ic = HueUI.Icon(face.transform, HueIcons.Lock, 44f, S.Muted);
                HueUI.Fill(ic.rectTransform);
            }
            if (hard)
            {
                var dot = HueUI.Circle(face.transform, "Hard", S.Accent, 18f);
                HueUI.Place(dot.rectTransform, new Vector2(1, 1), new Vector2(-20, -20), new Vector2(18, 18), new Vector2(0.5f, 0.5f));
            }
            var row = HueUI.Rect(cell, "Stars");
            row.anchorMin = Vector2.zero;
            row.anchorMax = new Vector2(1, 0.2f);
            row.offsetMin = row.offsetMax = Vector2.zero;
            HueUI.Row(row, 2, 0, TextAnchor.MiddleCenter);
            if (stars > 0)
                for (int i = 0; i < 3; i++)
                {
                    var s = HueUI.Icon(row, HueIcons.Star, 34f, i < stars ? S.Gold : S.Line);
                    HueUI.Size(s, 34, 34);
                }
            if (unlocked) HueUI.Clickable((RectTransform)cell, () => App.Play(_mode, n));
        }
    }
}
