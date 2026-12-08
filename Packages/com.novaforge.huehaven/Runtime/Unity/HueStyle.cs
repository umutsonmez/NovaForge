using UnityEngine;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Material Icons Outlined codepoints used by Hue Haven (all verified present in the bundled font).</summary>
    public static class HueIcons
    {
        public const string Home = "", Play = "", Pause = "", Settings = "", Undo = "",
            Restart = "", Hint = "", Add = "", Lock = "", LockOpen = "", Snow = "",
            ArrowUp = "", ArrowDown = "", Check = "", Close = "", Back = "", ChevronRight = "",
            Calendar = "", Trophy = "", Palette = "", Store = "", Stats = "", Language = "",
            Gift = "", Map = "", Brush = "", Flower = "", Leaf = "", Sparkle = "",
            Volume = "", Music = "", Vibration = "", Dark = "", Visibility = "", Motion = "",
            Privacy = "", Mail = "", Info = "", Coin = "", Timer = "", Flag = "",
            Cup = "", Drop = "", Star = "", StarOutline = "", Premium = "", Bag = "",
            Event = "", Video = "", Restore = "", Infinite = "", Sun = "", Park = "",
            Grid = "", Block = "", Collections = "", Diamond = "", Science = "";

        /// <summary>Colour-blind symbols, one per liquid colour index.</summary>
        public static readonly string[] Symbols =
        {
            "", "", "", "", "", "", "", "", "", "", "", "", "", "",
        };
    }

    /// <summary>Surface colours of one look (light or dark, per theme cosmetic).</summary>
    public struct HueSkin
    {
        public Color Background, BackgroundDeep, Surface, SurfaceAlt, Line, Text, Muted, Primary, OnPrimary, Accent, Gold, Danger, Success, Dim, Glow1, Glow2, Glow3;
        public bool Dark;
    }

    /// <summary>
    /// Hue Haven's visual system: ivory / cream / charcoal surfaces, one restrained accent, vibrant liquids. Light and
    /// dark variants of every theme; liquids come from the equipped palette.
    /// </summary>
    public static class HueStyle
    {
        public static Color Hex(uint rgb, float a = 1f) =>
            new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, a);

        public static readonly Color Ivory = Hex(0xF7F5F0), Cream = Hex(0xEFEBE2), Charcoal = Hex(0x292B2D), MutedGray = Hex(0x92918D);

        /// <summary>Signature colours used for icons, bubbles and the background glow (same in every theme).</summary>
        public static readonly Color Coral = Hex(0xF0645A), Amber = Hex(0xF4A62A), Teal = Hex(0x17A99A), Blue = Hex(0x3D7BF0),
            Violet = Hex(0x7B5CE6), Pink = Hex(0xE85F9C);

        public static HueSkin Skin(string themeId, bool dark)
        {
            // (light bg, light deep, dark bg, dark deep, primary, accent, glow A, glow B, glow C)
            (uint light, uint lightDeep, uint darkBg, uint darkDeep, uint primary, uint accent, uint g1, uint g2, uint g3) t = themeId switch
            {
                "theme.sage" => (0xEEF3EC, 0xE0EADC, 0x18201C, 0x121814, 0x1F8A6B, 0xF0A030, 0x7FD6B0, 0xF6D27A, 0x8FC7F0),
                "theme.sand" => (0xF8F0E4, 0xEEE1CC, 0x231E19, 0x1A1612, 0xD6603A, 0x2F9E8F, 0xF7B37A, 0xF29BB0, 0x9AD3C4),
                "theme.mist" => (0xEEF3F8, 0xDFE8F2, 0x171C24, 0x11151B, 0x2F6FE0, 0xF08A3C, 0x8DB8F7, 0xB7A2F2, 0x86E0D2),
                "theme.dusk" => (0xF6EFF5, 0xEADDE8, 0x1F1924, 0x16121A, 0x8A4FD6, 0xF08A5D, 0xC9A2F2, 0xF7A6C1, 0x9FB4F7),
                _ => (0xF8F5EF, 0xEEE8DC, 0x1B1C20, 0x141518, 0x3552D8, 0xF09A2A, 0xF7B58A, 0x9CC2F7, 0xF2A3C4),
            };
            var primary = Hex(t.primary);
            if (!dark)
                return new HueSkin
                {
                    Background = Hex(t.light), BackgroundDeep = Hex(t.lightDeep), Surface = Color.white, SurfaceAlt = Hex(t.lightDeep),
                    Line = Hex(0x292B2D, 0.08f), Text = Charcoal, Muted = Hex(0x85837E), Primary = primary, OnPrimary = Color.white,
                    Accent = Hex(t.accent), Gold = Hex(0xE0A526), Danger = Hex(0xE5534B), Success = Hex(0x2FA66A),
                    Dim = Hex(0x1B1C1E, 0.45f), Dark = false,
                    Glow1 = Hex(t.g1, 0.55f), Glow2 = Hex(t.g2, 0.5f), Glow3 = Hex(t.g3, 0.45f),
                };
            return new HueSkin
            {
                Background = Hex(t.darkBg), BackgroundDeep = Hex(t.darkDeep), Surface = Hex(0x272A30), SurfaceAlt = Hex(0x33363D),
                Line = Hex(0xFFFFFF, 0.08f), Text = Cream, Muted = Hex(0x9A9893), Primary = Color.Lerp(primary, Color.white, 0.12f), OnPrimary = Color.white,
                Accent = Hex(t.accent), Gold = Hex(0xF0B940), Danger = Hex(0xF0766C), Success = Hex(0x5CC98C),
                Dim = Hex(0x000000, 0.6f), Dark = true,
                Glow1 = Hex(t.g1, 0.22f), Glow2 = Hex(t.g2, 0.18f), Glow3 = Hex(t.g3, 0.16f),
            };
        }

        /// <summary>Soft tinted bubble behind a coloured icon.</summary>
        public static Color Tint(Color c, bool dark) => new Color(c.r, c.g, c.b, dark ? 0.2f : 0.14f);

        private static readonly uint[] Classic =
        {
            0xE8505B, 0xF9A03F, 0xF6D04D, 0x7BC950, 0x2BB3A6, 0x3A86FF, 0x6C5CE7, 0xC86FD8, 0xFF8FB1, 0x8D5B4C, 0x9AD1F5, 0x264653, 0x8E1B3A, 0x1F7A4C,
        };
        private static readonly uint[] Nordic =
        {
            0xD0645A, 0xE2A05B, 0xE9CF74, 0x8DB580, 0x5FA8A0, 0x5B84C4, 0x7B6FB8, 0xB07AAE, 0xE7A1B0, 0x8A6A5C, 0xA9CBE0, 0x34495E, 0x8C3B4F, 0x3F7A5A,
        };
        private static readonly uint[] Earth =
        {
            0xC4573A, 0xD98E3B, 0xD9B44A, 0x8A9A3B, 0x4F8A7A, 0x4E6E9A, 0x6B5B8A, 0x9C5F7E, 0xD98C8C, 0x7A4E36, 0xB9C7B0, 0x2F3E46, 0x7F2F2F, 0x4D6B3A,
        };
        private static readonly uint[] Winter =
        {
            0xD9475C, 0xE98F6F, 0xF1D9A0, 0x8FC9A9, 0x4FB3C9, 0x4F7FD9, 0x7A6FD9, 0xB98FE0, 0xF2B6C8, 0x9A7B73, 0xCDE7F5, 0x2B3A55, 0x7F2346, 0x2F6E62,
        };

        /// <summary>Liquid colour for index <paramref name="i"/> in the equipped palette.</summary>
        public static Color Liquid(string paletteId, int i)
        {
            i = Mathf.Clamp(i, 0, Classic.Length - 1);
            switch (paletteId)
            {
                case "palette.nordic": return Hex(Nordic[i]);
                case "palette.earth": return Hex(Earth[i]);
                case "palette.winter": return Hex(Winter[i]);
                case "palette.pastel":
                {
                    var c = Hex(Classic[i]);
                    return Color.Lerp(c, Color.white, 0.32f);
                }
                case "palette.jewel":
                {
                    Color.RGBToHSV(Hex(Classic[i]), out var h, out var s, out var v);
                    return Color.HSVToRGB(h, Mathf.Clamp01(s * 1.12f + 0.05f), v * 0.82f);
                }
                default: return Hex(Classic[i]);
            }
        }

        public static Color Rarity(Rarity r) => r switch
        {
            HueHaven.Rarity.Rare => Hex(0x4F7FBF),
            HueHaven.Rarity.Epic => Hex(0x8A5FBF),
            HueHaven.Rarity.Legendary => Hex(0xC9A24B),
            _ => Hex(0x8C8B86),
        };

        /// <summary>Tube body shape for the bottle cosmetic: (width scale, bottom radius scale, top radius px, lip scale).</summary>
        public static Vector4 Bottle(string id) => id switch
        {
            "bottle.slender" => new Vector4(0.84f, 1f, 3f, 0.8f),
            "bottle.flask" => new Vector4(1.06f, 1.25f, 3f, 1.15f),
            "bottle.square" => new Vector4(1f, 0.25f, 6f, 1f),
            "bottle.royal" => new Vector4(1f, 1f, 3f, 1.5f),
            _ => new Vector4(1f, 1f, 3f, 1f),
        };

        /// <summary>Liquid effect: (gloss, shimmer, rainbow) strengths.</summary>
        public static Vector4 LiquidEffect(string id) => id switch
        {
            "liquid.gloss" => new Vector4(1f, 0f, 0f, 0f),
            "liquid.shimmer" => new Vector4(0.6f, 1f, 0f, 0f),
            "liquid.aurora" => new Vector4(0.6f, 0.6f, 1f, 0f),
            _ => Vector4.zero,
        };
    }
}
