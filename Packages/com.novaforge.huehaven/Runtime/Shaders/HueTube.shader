// Glass tube with layered liquid for Hue Haven, drawn analytically in one UI quad (crisp at any resolution).
// The liquid surface stays level when the tube tilts: layer boundaries are horizontal lines placed by the fill
// fraction between the lowest and highest point of the cavity along "world up", which keeps the volume roughly
// right from upright to pouring angles. Glass: thin rim, soft inner tint, a vertical reflection and a selection glow.
Shader "HueHaven/Tube"
{
    Properties
    {
        [PerRendererData] _MainTex ("Unused", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Body ("Body half size (px), wall, lip height", Vector) = (40, 180, 5, 18)
        _Capacity ("Capacity", Float) = 4
        _Headroom ("Empty headroom in layers", Float) = 0.45
        _Fill ("Liquid amount in layers", Float) = 0
        _Angle ("Tilt (radians, ccw)", Float) = 0
        _Wave ("Surface wave", Float) = 0
        _Glow ("Selection glow", Range(0,1)) = 0
        _GlowColor ("Glow colour", Color) = (0.16,0.17,0.18,1)
        _Frost ("Frost", Range(0,1)) = 0
        _Dim ("Dim (inactive)", Range(0,1)) = 0
        _HiddenMask ("Hidden layer bits", Float) = 0
        _RimColor ("Glass rim", Color) = (0.16,0.17,0.18,0.28)
        _GlassColor ("Glass fill", Color) = (1,1,1,0.38)
        _Dark ("Dark background", Range(0,1)) = 0
        _Shape ("Bottle: x unused, bottom radius scale, top radius, lip scale", Vector) = (1,1,3,1)
        _Effect ("Liquid effect: gloss, shimmer, rainbow", Vector) = (0,0,0,0)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 local : TEXCOORD0; float4 world : TEXCOORD1; };

            fixed4 _Color;
            float4 _Body;
            float _Capacity, _Headroom, _Fill, _Angle, _Wave, _Glow, _Frost, _Dim, _HiddenMask, _Dark;
            float4 _Shape, _Effect;
            fixed4 _GlowColor, _RimColor, _GlassColor;
            float4 _Colors[8];
            float4 _ClipRect;

            v2f vert(appdata v)
            {
                v2f o;
                o.world = v.vertex;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.local = v.uv; // local position in px, centred on the tube (set by TubeGraphic)
                o.color = v.color * _Color;
                return o;
            }

            // Rounded box SDF with separate bottom / top corner radii.
            float RoundBox(float2 p, float2 halfSize, float rBottom, float rTop)
            {
                float r = p.y < 0 ? rBottom : rTop;
                float2 q = abs(p) - halfSize + r;
                return length(max(q, 0)) + min(max(q.x, q.y), 0) - r;
            }

            float Tube(float2 p, float2 hs, float lip, float inset)
            {
                float2 body = float2(hs.x - inset, hs.y - inset);
                float d = RoundBox(p, body, min(body.x * _Shape.y, body.x), _Shape.z);
                // Rim at the mouth: a little wider and rounded.
                float2 lipP = p - float2(0, hs.y - lip * 0.5);
                float dl = RoundBox(lipP, float2(hs.x + lip * 0.22 - inset, lip * 0.5 - inset * 0.3), lip * 0.4, lip * 0.4);
                return min(d, dl);
            }

            float Cavity(float2 p, float2 hs, float wall)
            {
                float2 c = float2(hs.x - wall, hs.y - wall * 0.5);
                return RoundBox(p - float2(0, -wall * 0.5), c, min(c.x * _Shape.y, c.x), max(1, _Shape.z - wall));
            }

            float Hash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 p = i.local;
                float2 hs = _Body.xy;
                float wall = _Body.z;
                float lip = _Body.w * _Shape.w;
                float aa = max(fwidth(p.x), fwidth(p.y)) * 1.2;

                float dOut = Tube(p, hs, lip, 0);
                float dIn = Cavity(p, hs, wall);
                float outerA = 1 - smoothstep(-aa, aa, dOut);
                float innerA = 1 - smoothstep(-aa, aa, dIn);

                // Liquid: cavity span along world-up.
                float2 up = float2(sin(_Angle), cos(_Angle));
                float2 cHalf = float2(hs.x - wall, hs.y - wall * 0.5);
                float2 cCenter = float2(0, -wall * 0.5);
                float hMin = dot(cCenter, up) - (abs(up.x) * cHalf.x + abs(up.y) * cHalf.y);
                float hMax = dot(cCenter, up) + (abs(up.x) * cHalf.x + abs(up.y) * cHalf.y);
                float totalLayers = _Capacity + _Headroom;
                float h = dot(p, up);
                float t = (h - hMin) / max(1e-3, hMax - hMin) * totalLayers; // position in layer units
                float wave = _Wave * sin(p.x * 0.09 + _Time.y * 7.0) * (0.6 + 0.4 * sin(_Time.y * 3.1));
                float surface = _Fill + wave;
                float liquidA = innerA * (1 - smoothstep(surface - aa * totalLayers / (hMax - hMin), surface, t)) * step(0.001, _Fill);

                int layer = (int)clamp(floor(t), 0, 7);
                int top = (int)clamp(ceil(_Fill) - 1, 0, 7);
                layer = min(layer, top);
                float4 liquid = _Colors[layer];
                // Hidden layers: neutral graphite with a fine diagonal pattern.
                float hidden = fmod(floor(_HiddenMask / pow(2, layer)), 2);
                float stripes = step(0.5, frac((p.x + p.y) * 0.06));
                liquid.rgb = lerp(liquid.rgb, lerp(float3(0.36, 0.37, 0.39), float3(0.42, 0.43, 0.45), stripes), hidden);

                // Cylindrical shading across the tube, darker towards the bottom of each layer, bright meniscus line.
                float x = p.x / cHalf.x;
                float shade = 1.0 - 0.28 * x * x + 0.06 * (1 - abs(x));
                // No per-layer gradient: stacked layers of one colour read as a single, even liquid.
                float meniscus = smoothstep(surface - 0.09, surface - 0.02, t) * (1 - step(surface, t));
                float3 liquidRgb = liquid.rgb * shade + meniscus * 0.22;
                // Liquid effects (cosmetic): gloss band, moving shimmer, gentle hue drift.
                float glossBand = smoothstep(-0.55, -0.35, x) * (1 - smoothstep(-0.25, -0.05, x));
                liquidRgb += glossBand * 0.16 * _Effect.x;
                float sweep = frac((p.y + p.x * 0.6) * 0.004 - _Time.y * 0.35);
                liquidRgb += smoothstep(0.0, 0.04, sweep) * (1 - smoothstep(0.04, 0.1, sweep)) * 0.22 * _Effect.y;
                float drift = sin(_Time.y * 0.8 + p.y * 0.01) * 0.5 + 0.5;
                liquidRgb = lerp(liquidRgb, liquidRgb.gbr * 0.25 + liquidRgb * 0.8, drift * 0.25 * _Effect.z);
                // Thin seam between layers so stacked colours read crisply.
                // Only where the colour actually changes (or a hidden layer starts or ends).
                int edge = (int)clamp(floor(t + 0.5), 1, 7);
                float hidA = fmod(floor(_HiddenMask / pow(2, edge)), 2);
                float hidB = fmod(floor(_HiddenMask / pow(2, edge - 1)), 2);
                float differs = step(0.004, distance(_Colors[edge].rgb, _Colors[edge - 1].rgb)) + abs(hidA - hidB);
                float seamLine = (1 - smoothstep(0.0, 0.03, abs(t - edge))) * step(0.5, t) * step(t, surface - 0.2) * saturate(differs);
                liquidRgb *= lerp(1, 0.86, seamLine);

                // Glass.
                float rimA = saturate(outerA - innerA);
                float3 glassRgb = lerp(_GlassColor.rgb, float3(0.2, 0.22, 0.25), _Dark * 0.6);
                float glassA = _GlassColor.a * innerA;
                float3 col = glassRgb;
                float a = glassA;
                col = lerp(col, liquidRgb, liquidA);
                a = max(a, liquidA);
                // Frost: icy veil over everything inside.
                float n = Hash(floor(p * 0.25));
                float3 frost = lerp(float3(0.86, 0.93, 0.98), float3(0.95, 0.98, 1.0), n);
                col = lerp(col, frost, _Frost * innerA * 0.78);
                a = max(a, _Frost * innerA * 0.85);
                // Rim.
                float3 rimRgb = lerp(_RimColor.rgb, float3(0.85, 0.87, 0.9), _Dark);
                col = lerp(col, rimRgb, rimA);
                a = max(a, rimA * _RimColor.a * (1 + _Dark));
                // Reflections: a long soft strip on the left, a short one on the right.
                float strip = smoothstep(0.0, 0.08, x + 0.62) * (1 - smoothstep(0.08, 0.2, x + 0.62));
                float strip2 = smoothstep(0.0, 0.05, x - 0.52) * (1 - smoothstep(0.05, 0.11, x - 0.52));
                float yFade = smoothstep(-hs.y * 0.9, -hs.y * 0.4, p.y) * (1 - smoothstep(hs.y * 0.55, hs.y * 0.85, p.y));
                float refl = (strip * 0.55 + strip2 * 0.3) * yFade * innerA;
                col = lerp(col, float3(1, 1, 1), refl);
                a = max(a, refl * 0.8);

                // Selection glow outside the glass.
                float glow = _Glow * (1 - smoothstep(0, 14, dOut)) * step(0, dOut);
                col = lerp(col, _GlowColor.rgb, glow * (1 - a));
                a = max(a, glow * 0.55);

                col = lerp(col, col * 0.55 + 0.25, _Dim);
                fixed4 result = fixed4(col, a) * fixed4(1, 1, 1, i.color.a);
                #ifdef UNITY_UI_CLIP_RECT
                result.a *= UnityGet2DClipping(i.world.xy, _ClipRect);
                #endif
                return result;
            }
            ENDCG
        }
    }
}
