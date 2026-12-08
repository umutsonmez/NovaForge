using System;
using System.Linq;
using NovaForge.Core.Economy;
using NovaForge.Core.Meta;
using NovaForge.Core.Progression;
using NovaForge.Core.Shop;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Cosmetics by slot: equip what you own, buy with coins, see how locked ones unlock.</summary>
    public sealed class CollectionView : HueView
    {
        private CosmeticSlot _slot = CosmeticSlot.Bottle;

        protected override void Build(RectTransform root, object args)
        {
            var body = Header(root, L(HueStrings.Collection), null, HueIds.Coin);
            // Slot tabs (scrolls horizontally if needed).
            var tabs = HueUI.Rect(body, "Tabs");
            HueUI.Band(tabs, 1f, 0f, 110f, 40f);
            HueUI.Row(tabs, 12, 0, TextAnchor.MiddleCenter, true);
            foreach (CosmeticSlot slot in Enum.GetValues(typeof(CosmeticSlot)))
            {
                bool on = slot == _slot;
                var tab = HueUI.Rect(tabs, slot.ToString());
                HueUI.Clickable(tab, () => { _slot = slot; Rebuild(); }, on ? S.Primary : S.Surface, 40f);
                var ic = HueUI.Icon(tab, SlotIcon(slot), 50f, on ? S.OnPrimary : S.Muted);
                HueUI.Fill(ic.rectTransform);
                HueUI.Size(tab, -1, 96);
            }
            var title = HueUI.Label(body, L(HueStrings.SlotName(_slot)), 44f, Weight.Bold, S.Text, TextAlignmentOptions.MidlineLeft);
            HueUI.Band(title.rectTransform, 1f, -120f, 80f, 60f);
            var area = HueUI.Fill(HueUI.Rect(body, "List"), 0, 210, 0, 0);
            var content = HueUI.Scroll(area, 24, 56, 10);
            foreach (var c in HueCosmetics.InSlot(_slot)) Item(content, c);
        }

        private static string SlotIcon(CosmeticSlot s) => s switch
        {
            CosmeticSlot.Bottle => HueIcons.Science,
            CosmeticSlot.Liquid => HueIcons.Drop,
            CosmeticSlot.Palette => HueIcons.Palette,
            CosmeticSlot.Theme => HueIcons.Dark,
            CosmeticSlot.Particles => HueIcons.Sparkle,
            _ => HueIcons.Flower,
        };

        private void Item(Transform parent, Cosmetic c)
        {
            var p = App.Profile;
            bool owned = p.Owned.Contains(c.Id);
            bool equipped = p.EquippedId(c.Slot) == c.Id;
            string sub = L(HueStrings.RarityName(c.Rarity));
            if (!owned && c.UnlockedBy != null)
                sub += " · " + F(HueStrings.UnlockBy, c.UnlockedBy.StartsWith("event.") ? L(HueStrings.EventName(c.UnlockedBy.Substring(6))) : L(HueStrings.AchievementName(c.UnlockedBy)));
            var col = Rows.Make(parent, null, S.Text, L(HueStrings.CosmeticName(c.Id)), sub, out var right, 220f);
            var row = (RectTransform)col.parent;
            var preview = Preview(c);
            preview.SetParent(row, false);
            preview.SetAsFirstSibling();
            HueUI.Size(preview, 150, 180);
            var rarity = HueUI.Box(row.parent, "Rarity", HueStyle.Rarity(c.Rarity), 4f);
            HueUI.Place(rarity.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(8, 120));
            if (equipped) Rows.Status(right, L(HueStrings.Equipped), S.Success);
            else if (owned) Rows.SmallButton(right, L(HueStrings.Equip), () => { App.Equip(c); Rebuild(); }, true);
            else if (c.Price > 0)
            {
                var b = Rows.SmallButton(right, c.Price.ToString("N0"), () => Buy(c), false);
                var ic = HueUI.Icon(b.transform.Find("Content"), HueIcons.Coin, 34f, HueStyle.Hex(0xC9A24B));
                ic.transform.SetAsFirstSibling();
                HueUI.Size(ic, 36, 36);
            }
            else Rows.Status(right, L(HueStrings.Locked), S.Muted);
        }

        private async void Buy(Cosmetic c)
        {
            if (App.Balance(HueIds.Coin) < c.Price)
            {
                HueToast.Show(L(HueStrings.NotEnoughCoins));
                return;
            }
            if (!await HueConfirm.AskAsync(L(HueStrings.CosmeticName(c.Id)), c.Price.ToString("N0") + " " + L(HueStrings.Coins))) return;
            if (App.TryBuy(c))
            {
                HueApp.Sfx(NovaForge.Unity.Audio.SoundIds.RewardCollect);
                App.Equip(c);
            }
            if (this != null) Rebuild();
        }

        /// <summary>Small preview: a tube for bottles / liquids / palettes, swatches for themes, icons otherwise.</summary>
        private RectTransform Preview(Cosmetic c)
        {
            var holder = HueUI.Rect(null, "Preview");
            var look = App.Look;
            switch (c.Slot)
            {
                case CosmeticSlot.Bottle: look.Bottle = c.Id; break;
                case CosmeticSlot.Liquid: look.Liquid = c.Id; break;
                case CosmeticSlot.Palette: look.Palette = c.Id; break;
            }
            if (c.Slot == CosmeticSlot.Bottle || c.Slot == CosmeticSlot.Liquid || c.Slot == CosmeticSlot.Palette)
            {
                var go = new GameObject("Tube", typeof(RectTransform), typeof(CanvasRenderer));
                go.transform.SetParent(holder, false);
                var v = go.AddComponent<TubeView>();
                v.rectTransform.anchorMin = v.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                v.Init(40f, 4, look.Bottle, look.Liquid, look.Dark);
                var colors = new Color[4];
                int[] idx = c.Slot == CosmeticSlot.Palette ? new[] { 0, 2, 5, 7 } : new[] { 5, 5, 3, 3 };
                for (int i = 0; i < 4; i++) colors[i] = HueStyle.Liquid(look.Palette, idx[i]);
                v.SetLayers(colors, 4, 0);
                if (c.Slot == CosmeticSlot.Palette)
                {
                    // Plus a strip of swatches.
                    var strip = HueUI.Rect(holder, "Swatches");
                    HueUI.Place(strip, new Vector2(0.5f, 0f), new Vector2(0, -6), new Vector2(150, 24), new Vector2(0.5f, 0f));
                    HueUI.Row(strip, 4, 0, TextAnchor.MiddleCenter);
                    for (int i = 0; i < 6; i++)
                    {
                        var sw = HueUI.Circle(strip, "S", HueStyle.Liquid(c.Id, i * 2), 20f);
                        HueUI.Size(sw, 20, 20);
                    }
                    v.rectTransform.anchoredPosition = new Vector2(0, 14);
                }
            }
            else if (c.Slot == CosmeticSlot.Theme)
            {
                var light = HueStyle.Skin(c.Id, false);
                var dark = HueStyle.Skin(c.Id, true);
                var a = HueUI.Box(holder, "Light", light.Background, 24f);
                HueUI.Place(a.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-26, 0), new Vector2(64, 140), new Vector2(0.5f, 0.5f));
                var b = HueUI.Box(holder, "Dark", dark.Background, 24f);
                HueUI.Place(b.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(26, 0), new Vector2(64, 140), new Vector2(0.5f, 0.5f));
                var dot = HueUI.Circle(holder, "Accent", light.Accent, 34f);
                dot.rectTransform.anchoredPosition = new Vector2(0, -50);
            }
            else
            {
                string glyph = c.Id switch
                {
                    "particles.petals" => HueIcons.Flower, "particles.bubbles" => "", "particles.stars" => HueIcons.Star,
                    "decor.leaves" => HueIcons.Leaf, "decor.waves" => "", "decor.blossom" => HueIcons.Flower,
                    "decor.constellation" => HueIcons.Sparkle, "decor.none" => HueIcons.Block, _ => HueIcons.Sparkle,
                };
                var bubble = HueUI.Circle(holder, "Bubble", S.SurfaceAlt, 130f);
                var ic = HueUI.Icon(bubble.transform, glyph, 64f, HueStyle.Rarity(c.Rarity));
                HueUI.Fill(ic.rectTransform);
            }
            return holder;
        }
    }

    // ------------------------------------------------------------------ rewards
}
