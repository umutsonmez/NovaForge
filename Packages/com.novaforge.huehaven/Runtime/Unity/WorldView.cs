using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>One world: the illustration, the stage list and the restore action (args: world id).</summary>
    public sealed class WorldView : HueView
    {
        private string _id;
        private List<WorldArt.Piece> _pieces;
        private int _animateStage = -1;

        protected override void Build(RectTransform root, object args)
        {
            if (args is string id) _id = id;
            var w = HueWorlds.Find(_id) ?? HueWorlds.All[0];
            var p = App.Profile;
            int done = HueWorlds.Restored(p, w);
            var body = Header(root, L(HueStrings.WorldName(w.Id)), null, HueIds.Pigment);

            // Body rect is not laid out yet on the first build: derive it from the view (header is 190 tall).
            float bodyW = root.rect.width > 0 ? root.rect.width : 1080f;
            float bodyH = root.rect.height > 0 ? root.rect.height - 190f : 2150f;
            const float panelSpace = 520f; // chips + stage name + progress + action button
            float size = Mathf.Max(520f, Mathf.Min(960f, bodyW - 80f, bodyH - panelSpace - 60f));
            float top = Mathf.Max(20f, (bodyH - panelSpace - size) * 0.5f);
            var frame = HueUI.Card(body, "Frame", 52f, S.SurfaceAlt);
            HueUI.Place(frame, new Vector2(0.5f, 1f), new Vector2(0, -top), new Vector2(size, size));
            // Stencil mask on the rounded card so the art keeps the rounded corners.
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            _pieces = WorldArt.Draw(frame, w.Id, _animateStage >= 0 ? _animateStage : done, size);
            if (_animateStage >= 0)
            {
                StartCoroutine(Reveal(_animateStage));
                _animateStage = -1;
            }

            var panel = HueUI.Rect(body, "Panel");
            panel.anchorMin = new Vector2(0, 0);
            panel.anchorMax = new Vector2(1, 0);
            panel.pivot = new Vector2(0.5f, 0);
            panel.anchoredPosition = new Vector2(0, 60);
            panel.sizeDelta = new Vector2(-100, 0);
            HueUI.Column(panel, 22, 0, 0, 0, TextAnchor.LowerCenter);
            var fit = panel.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Stage chips.
            var chips = HueUI.Rect(panel, "Stages");
            HueUI.Size(chips, -1, 110);
            HueUI.Row(chips, 14, 0, TextAnchor.MiddleCenter, true);
            for (int i = 0; i < w.Stages.Length; i++)
            {
                var chip = HueUI.Box(chips, "S" + i, i < done ? S.Accent : i == done ? S.Surface : S.SurfaceAlt, 30f);
                HueUI.Size(chip, -1, 90);
                var ic = HueUI.Icon(chip.transform, i < done ? HueIcons.Check : (i + 1).ToString(), i < done ? 44f : 36f, i < done ? Color.white : S.Muted);
                if (i >= done) ic.font = HueUI.A.bold;
                HueUI.Fill(ic.rectTransform);
            }

            if (done >= w.Stages.Length)
            {
                var t = HueUI.Label(panel, L(HueStrings.WorldComplete), 52f, Weight.Display);
                HueUI.Size(t, -1, 80);
                Body(panel, L(HueStrings.WorldDesc(w.Id)));
                int next = w.Index + 1;
                if (next < HueWorlds.All.Length)
                {
                    var nw = HueWorlds.All[next];
                    HueUI.Size(HueUI.Primary(panel, L(HueStrings.WorldName(nw.Id)), () => { _id = nw.Id; Rebuild(); }, HueIcons.ChevronRight), -1, 148);
                }
                return;
            }
            var stageName = HueUI.Fit(HueUI.Label(panel, L(HueStrings.StageName(w.Id, w.Stages[done])), 54f, Weight.Display));
            HueUI.Size(stageName, -1, 80);
            Body(panel, F(HueStrings.StageN, done + 1, w.Stages.Length), 34f);
            int cost = HueWorlds.NextCost(p, w);
            bool afford = App.Balance(HueIds.Pigment) >= cost;
            var btn = HueUI.Accent(panel, F(HueStrings.RestoreCost, cost), () => Restore(w), HueIcons.Brush, 148f);
            HueUI.Size(btn, -1, 148);
            if (!afford)
            {
                btn.GetComponent<Image>().color = S.SurfaceAlt;
                foreach (var tmp in btn.GetComponentsInChildren<TMP_Text>()) tmp.color = S.Muted;
                var hint = Body(panel, L(HueStrings.NeedPigment), 34f);
                HueUI.Size(hint, -1, 50);
                var play = HueUI.Primary(panel, L(HueStrings.Play), () => App.Play(GameMode.Relax, App.NextNumber(GameMode.Relax)), HueIcons.Play, 140f);
                HueUI.Size(play, -1, 140);
            }
        }

        private void Restore(WorldDef w)
        {
            int before = HueWorlds.Restored(App.Profile, w);
            if (!App.TryRestore(w))
            {
                HueToast.Show(L(HueStrings.NeedPigment));
                return;
            }
            HueApp.Sfx(HueSounds.Restore);
            NovaForge.Unity.Audio.Haptics.Play(NovaForge.Unity.Audio.HapticStrength.Medium);
            _animateStage = before;
            Rebuild();
        }

        private IEnumerator Reveal(int stage)
        {
            var targets = _pieces.FindAll(x => x.Stage == stage);
            float dur = App.Profile.ReduceMotion ? 0.2f : 1.1f;
            for (float t = 0; t < dur; t += Time.deltaTime)
            {
                for (int i = 0; i < targets.Count; i++)
                {
                    var piece = targets[i];
                    float local = Mathf.Clamp01((t - i * 0.04f) / (dur * 0.6f));
                    piece.G.color = Color.Lerp(WorldArt.Grey(piece.Color), piece.Color, local);
                    float s = 1f + Mathf.Sin(local * Mathf.PI) * 0.08f;
                    piece.G.rectTransform.localScale = new Vector3(s, s, 1);
                }
                yield return null;
            }
            foreach (var piece in targets)
            {
                piece.G.color = piece.Color;
                piece.G.rectTransform.localScale = Vector3.one;
            }
        }
    }
}
