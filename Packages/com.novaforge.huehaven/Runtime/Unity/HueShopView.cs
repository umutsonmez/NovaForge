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
    /// <summary>Helpers for coins, cosmetics shortcut, remove ads (store integration pending: shown as unavailable).</summary>
    public sealed class HueShopView : HueView
    {
        protected override void Build(RectTransform root, object args)
        {
            var body = Header(root, L(HueStrings.Shop), null, HueIds.Coin);
            var content = HueUI.Scroll(body, 24);
            Core.Shop.NotifyOpened("menu");
            Section(content, L(HueStrings.Boosters));
            foreach (var item in Core.Shop.GetItems(ShopCategories.Hints))
            {
                var payout = item.Payout.Items[0];
                string title = payout.ResourceId == HueIds.Hint ? F(HueStrings.HintPack, payout.Amount) : F(HueStrings.TubePack, payout.Amount);
                var (glyph, color) = BalanceIcon(payout.ResourceId);
                var price = item.SoftPrice[0].Amount;
                Rows.Make(content, glyph, color, title, L(RewardsView.ResourceKey(payout.ResourceId)) + ": " + App.Balance(payout.ResourceId), out var right, 200f);
                var b = Rows.SmallButton(right, price.ToString("N0"), () => Buy(item.Id), false);
                var ic = HueUI.Icon(b.transform.Find("Content"), HueIcons.Coin, 34f, HueStyle.Hex(0xC9A24B));
                ic.transform.SetAsFirstSibling();
                HueUI.Size(ic, 36, 36);
            }
            // Free coins via rewarded video.
            Rows.Make(content, HueIcons.Video, S.Accent, "+40 " + L(HueStrings.Coins), L(HueStrings.WatchAd), out var adRight, 200f);
            Rows.SmallButton(adRight, L(HueStrings.Free), async () =>
            {
                if (await App.RewardedAsync("shop_coins") && this != null)
                {
                    Core.Economy.Apply(new EconomyTransaction("shop_ad:" + Guid.NewGuid().ToString("N"), "rewarded_shop").Credit(HueIds.Coin, 40));
                    Rebuild();
                }
            }, true);

            Section(content, L(HueStrings.Cosmetics));
            Rows.Make(content, HueIcons.Palette, HueStyle.Pink, L(HueStrings.Collection), L(HueStrings.SlotName(CosmeticSlot.Bottle)) + ", " + L(HueStrings.SlotName(CosmeticSlot.Palette)) + ", " + L(HueStrings.SlotName(CosmeticSlot.Theme)), out var colRight, 200f);
            Rows.SmallButton(colRight, L(HueStrings.Preview), () => Navigation.PushScreenAsync(HueViews.Collection).Forget(), false);

            Section(content, L(HueStrings.RemoveAds));
            Rows.Make(content, HueIcons.Block, S.Muted, L(HueStrings.RemoveAds), L(HueStrings.RemoveAdsDesc), out var raRight, 230f);
            Rows.Status(raRight, L(HueStrings.StoreUnavailable), S.Muted);
        }

        private void Buy(string itemId)
        {
            var status = Core.Shop.BuyWithSoftCurrency(itemId);
            if (status == ShopPurchaseStatus.Success) HueApp.Sfx(NovaForge.Unity.Audio.SoundIds.RewardCollect);
            else if (status == ShopPurchaseStatus.InsufficientFunds) HueToast.Show(L(HueStrings.NotEnoughCoins));
            Rebuild();
        }
    }

    // ------------------------------------------------------------------ statistics
}
