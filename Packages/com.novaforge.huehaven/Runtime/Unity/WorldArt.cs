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
    /// <summary>
    /// Flat, geometric illustration of a world, drawn from simple shapes. Every shape belongs to a restoration stage:
    /// until that stage is restored it is shown in soft grey, afterwards in colour.
    /// </summary>
    public static class WorldArt
    {
        // kind x y w h rotation colour stage [glyph]   (x, y in 0..1 of the frame; w, h in px of a 1000x1000 frame)
        private static readonly Dictionary<string, string> Scenes = new Dictionary<string, string>
        {
            ["garden"] = @"
r .5 .82 1000 380 0 CFE3EE 0
r .5 .2 1000 400 0 A9CB90 0
r .5 .08 130 60 0 DCCDB6 0
r .46 .16 120 54 -6 DCCDB6 0
r .53 .24 110 50 5 DCCDB6 0
r .48 .31 96 44 -4 DCCDB6 0
r .5 .41 330 80 0 B8C8D0 1
r .5 .41 280 40 0 7FC4E8 1
r .5 .49 46 120 0 CBD5DA 1
r .5 .56 170 40 0 B8C8D0 1
i .5 .64 110 110 0 6FB7E0 1 e798
c .16 .26 70 70 0 E87A9A 2
c .25 .22 60 60 0 F2C14E 2
c .12 .17 66 66 0 A77BD1 2
c .84 .26 70 70 0 F2C14E 2
c .75 .21 60 60 0 E87A9A 2
c .88 .16 64 64 0 7FB3E0 2
r .14 .45 36 150 0 8A6A4E 3
c .14 .6 270 270 0 6FA36A 3
r .87 .43 40 160 0 8A6A4E 3
c .87 .6 300 300 0 5E9460 3
c .8 .7 150 150 0 7DB277 3
r .33 .62 30 300 0 B98466 4
r .67 .62 30 300 0 B98466 4
r .5 .77 420 40 0 B98466 4
c .36 .79 54 54 0 E25C6E 4
c .45 .8 46 46 0 F08AA0 4
c .55 .8 50 50 0 E25C6E 4
c .64 .79 44 44 0 F08AA0 4
i .3 .86 90 90 -12 E79B4B 5 ea1c
i .72 .9 80 80 14 9B7BD8 5 ea1c
i .58 .66 64 64 8 E2A33C 5 ea1c",
            ["greenhouse"] = @"
r .5 .5 1000 1000 0 E8F0EA 0
r .5 .62 760 640 0 DDE9E0 0
r .5 .32 780 40 0 6E7F86 0
r .14 .62 30 640 0 6E7F86 0
r .86 .62 30 640 0 6E7F86 0
r .5 .93 600 30 0 6E7F86 0
r .35 .62 18 640 0 7E8F96 0
r .65 .62 18 640 0 7E8F96 0
r .5 .14 1000 280 0 B9A58C 1
i .24 .38 200 200 0 4F9A6A 1 ea35
i .76 .38 220 220 0 5BA374 1 ea35
i .5 .4 150 150 0 3F8A5C 1 e406
i .3 .55 120 120 0 C77DD6 2 e545
i .7 .57 130 130 0 E58FB5 2 e545
i .5 .6 110 110 0 9B6FD1 2 e545
r .5 .86 620 26 0 5E9460 3
c .25 .82 70 70 0 6FA36A 3
c .5 .84 64 64 0 5E9460 3
c .75 .82 70 70 0 6FA36A 3
i .28 .72 80 80 0 F2C14E 4 f02a
i .72 .72 80 80 0 F2C14E 4 f02a
r .5 .76 120 160 0 9FD3E8 5
r .4 .76 70 140 0 F3B6C8 5
r .6 .76 70 140 0 C8E6A0 5",
            ["coast"] = @"
r .5 .8 1000 400 0 CFE5F2 0
r .5 .25 1000 500 0 6FB0D6 0
r .5 .02 1000 120 0 5A9CC6 0
r .2 .55 160 150 0 F3E4CF 1
r .2 .66 170 70 30 C8644E 1
r .42 .57 150 180 0 FFFFFF 1
r .42 .7 160 70 -30 4F7FBF 1
r .63 .55 140 140 0 F6D38A 1
r .63 .65 150 66 25 C8644E 1
i .35 .2 160 160 0 E9EEF2 2 e502
i .7 .14 130 130 0 F2EBDD 2 e532
r .87 .6 70 340 0 FFFFFF 3
r .87 .58 74 60 0 E25C5C 3
r .87 .72 74 50 0 E25C5C 3
c .87 .8 60 60 0 F6D38A 3
r .2 .5 160 26 0 E87A9A 4
r .42 .5 150 26 0 7FC4A8 4
r .63 .5 140 26 0 F2C14E 4
i .25 .9 70 70 -10 F2F2F2 5 e00b
i .55 .86 56 56 8 F2F2F2 5 e00b",
            ["atelier"] = @"
r .5 .5 1000 1000 0 EFE6DA 0
r .5 .1 1000 200 0 B9A58C 0
r .5 .6 800 20 0 D9C9B0 0
r .3 .38 20 360 10 8A6A4E 1
r .5 .38 20 360 -10 8A6A4E 1
r .4 .3 220 16 0 8A6A4E 1
r .4 .52 280 220 0 F9F6F0 2
c .34 .55 80 80 0 E8505B 2
c .45 .5 90 90 0 3A86FF 2
r .42 .46 160 30 0 F6D04D 2
r .82 .55 200 20 0 8A6A4E 3
c .76 .6 44 70 0 E8505B 3
c .82 .6 44 70 0 2BB3A6 3
c .88 .6 44 70 0 F9A03F 3
r .82 .42 200 20 0 8A6A4E 3
c .78 .47 44 70 0 6C5CE7 3
c .86 .47 44 70 0 7BC950 3
r .82 .82 220 240 0 BFE0F2 4
r .82 .82 10 240 0 F9F6F0 4
r .82 .82 220 10 0 F9F6F0 4
r .5 .12 520 90 0 C86F5B 5
r .5 .12 440 50 0 E9B872 5",
            ["crystal"] = @"
r .5 .7 1000 600 0 C9D3E8 0
r .5 .18 1000 360 0 9FB7A8 0
r .5 .1 1000 60 0 7FA0B8 1
r .52 .2 160 40 15 7FB8E0 1
r .42 .3 140 36 -10 7FB8E0 1
i .25 .3 160 160 0 8FD3E8 2 ead5
i .75 .26 200 200 0 B08FE0 2 ead5
i .62 .36 110 110 0 7FD6C8 2 ead5
i .3 .58 420 420 0 7F8FA8 3 e3df
i .7 .6 500 500 0 6E7F98 3 e3df
r .5 .85 1000 60 -4 8FE0B8 4
r .5 .8 1000 40 3 B08FE0 4
i .15 .93 50 50 0 F6E7A8 5 e838
i .45 .95 40 40 0 F6E7A8 5 e838
i .8 .92 56 56 0 F6E7A8 5 e838",
            ["paradise"] = @"
r .5 .75 1000 500 0 F6E3C8 0
r .5 .22 1000 440 0 6CC2B8 0
r .5 .32 1000 60 0 F3DDB0 0
r .2 .45 30 320 -8 9A7350 1
i .2 .62 260 260 0 3F9A6A 1 e406
r .82 .45 30 300 10 9A7350 1
i .82 .6 240 240 0 4FA874 1 e406
i .4 .4 120 120 0 F26A8D 2 e545
i .62 .42 110 110 0 F2C14E 2 e545
i .52 .36 90 90 0 E58F4B 2 e545
r .5 .62 80 300 0 8FD3E8 3
c .5 .45 120 60 0 BFE6F2 3
i .35 .82 80 80 -8 E25C5C 4 e00b
i .66 .86 70 70 10 3A86FF 4 e00b
r .5 .9 600 24 0 E8505B 5
r .5 .875 560 24 0 F9A03F 5
r .5 .85 520 24 0 F6D04D 5
r .5 .825 480 24 0 7BC950 5
r .5 .8 440 24 0 3A86FF 5",
        };

        public sealed class Piece
        {
            public Graphic G;
            public Color Color;
            public int Stage;
        }

        public static List<Piece> Draw(RectTransform frame, string worldId, int restored, float size)
        {
            var list = new List<Piece>();
            if (!Scenes.TryGetValue(worldId, out var src)) return list;
            float k = size / 1000f;
            foreach (var raw in src.Split('\n'))
            {
                var line = raw.Trim();
                if (line.Length == 0) continue;
                var f = line.Split(' ');
                float x = P(f[1]), y = P(f[2]), w = P(f[3]) * k, h = P(f[4]) * k, rot = P(f[5]);
                var color = HueStyle.Hex(uint.Parse(f[6], NumberStyles.HexNumber));
                int stage = int.Parse(f[7]);
                Graphic g;
                switch (f[0])
                {
                    case "c":
                        g = HueUI.Circle(frame, "C", color, w);
                        g.rectTransform.sizeDelta = new Vector2(w, h);
                        break;
                    case "i":
                        g = HueUI.Icon(frame, char.ConvertFromUtf32(int.Parse(f[8], NumberStyles.HexNumber)), w, color);
                        break;
                    default:
                    {
                        var img = HueUI.Box(frame, "R", color, Mathf.Min(w, h) * 0.5f > 24f * k ? 18f * k : Mathf.Min(w, h) * 0.5f);
                        img.rectTransform.sizeDelta = new Vector2(w, h);
                        g = img;
                        break;
                    }
                }
                var rt = g.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(x, y);
                rt.anchoredPosition = Vector2.zero;
                rt.localRotation = Quaternion.Euler(0, 0, rot);
                var piece = new Piece { G = g, Color = color, Stage = stage };
                g.color = stage < restored ? color : Grey(color);
                list.Add(piece);
            }
            return list;
        }

        public static Color Grey(Color c)
        {
            float l = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
            var bg = HueUI.S.Dark ? new Color(0.24f, 0.25f, 0.27f) : new Color(0.9f, 0.89f, 0.87f);
            var g = new Color(l, l, l, c.a);
            return Color.Lerp(g, bg, HueUI.S.Dark ? 0.55f : 0.45f);
        }

        private static float P(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    }

    // ------------------------------------------------------------------ world map
}
