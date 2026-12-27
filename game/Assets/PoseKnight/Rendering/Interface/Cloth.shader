// A banner made of flat facets: it billows in the vertex step, and every facet keeps one tone, like the world.
// The outline, the cut of the end and the pattern are computed, so they stay sharp at any size.
Shader "PoseKnight/Interface/Cloth"
{
    Properties
    {
        [PerRendererData] _MainTex("Unused", 2D) = "white" {}
        _Ink("Ink", Color) = (0.114, 0.075, 0.055, 1)
        _InkWidth("Pen width", Float) = 5
        [HideInInspector] _StencilComp("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Hang
            #pragma fragment Dye
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #include "Cloth.hlsl"

            half4 _Ink;
            float _InkWidth;
            float4 _ClipRect;

            struct Corner
            {
                float4 position : POSITION;
                half4 color : COLOR;
                float4 place : TEXCOORD0;  // along the cloth from where it is fastened, across it, length, width
                float4 cut : TEXCOORD1;    // end (0 straight, 1 swallowtail, 2 point, 3 dagged), depth of the cut, pattern, shift
                float4 second : TEXCOORD2; // second tincture
                float4 hang : TEXCOORD3;   // direction of the length, size of the waves, width of the border
            };

            struct Point
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float4 place : TEXCOORD0;
                nointerpolation float4 cut : TEXCOORD1;
                nointerpolation half4 second : TEXCOORD2;
                float4 rest : TEXCOORD3;   // canvas position, depth of the fold, width of the border
            };

            Point Hang(Corner corner)
            {
                Point result;
                float2 billow = Billow(corner.place.x, corner.hang.z, corner.cut.w);
                float2 along = corner.hang.xy;
                float2 across = float2(-along.y, along.x);
                float4 position = corner.position;
                position.xy += across * billow.x - along * abs(billow.y) * 0.35;
                result.position = UnityObjectToClipPos(position);
                result.color = corner.color;
                result.place = corner.place;
                result.cut = corner.cut;
                result.second = corner.second;
                result.rest = float4(position.xy, billow.y, corner.hang.w);
                return result;
            }

            float Wobble(float at)
            {
                return sin(at * 0.061) * 0.5 + sin(at * 0.023 + 1.3) * 0.5;
            }

            // How far inside the cloth a point is, in canvas units.
            float Inside(float2 at, float2 size, float kind, float depth)
            {
                float side = min(at.y, size.y - at.y);
                float middle = abs(2.0 * at.y / size.y - 1.0);
                float end = size.x - at.x;
                float lean = 1.0 / sqrt(1.0 + pow(2.0 * depth / size.y, 2.0));
                if (kind > 2.5)
                {
                    float teeth = max(1.0, round(size.y / 74.0));
                    float tooth = abs(frac(at.y / size.y * teeth) * 2.0 - 1.0);
                    end = (size.x - depth * tooth - at.x) / sqrt(1.0 + pow(2.0 * depth * teeth / size.y, 2.0));
                }
                else if (kind > 1.5)
                {
                    end = (size.x - depth * middle - at.x) * lean;
                }
                else if (kind > 0.5)
                {
                    end = (size.x - depth * (1.0 - middle) - at.x) * lean;
                }

                return min(min(side, at.x + 6.0), end);
            }

            float Stripe(float at, float period, float width)
            {
                float offset = abs(frac(at / period) - 0.5) * period;
                return saturate((width * 0.5 - (period * 0.5 - offset)) / max(fwidth(at), 1e-4) + 0.5);
            }

            // The share of the second tincture. 1 to 3 are the engravers' hatchings for red, blue and green.
            float Pattern(float2 at, float2 size, float kind)
            {
                if (kind < 0.5) return 0.0;
                if (kind < 1.5) return Stripe(at.x, 15.0, 3.2);
                if (kind < 2.5) return Stripe(at.y, 15.0, 3.2);
                if (kind < 3.5) return Stripe((at.x + at.y) * 0.7071, 15.0, 3.2);
                float2 turned = float2(at.x + (at.y - size.y * 0.5) * 0.62, at.x - (at.y - size.y * 0.5) * 0.62);
                if (kind < 4.5) // a lattice of lozenges with a small lozenge in each
                {
                    float2 cell = abs(frac(turned / 58.0) - 0.5) * 58.0;
                    float lines = max(cell.x, cell.y) - 27.4;
                    float seed = 5.2 - max(cell.x, cell.y);
                    return saturate(max(lines, seed) / max(fwidth(at.x) * 1.3, 1e-4) + 0.5);
                }

                float2 field = frac(turned / 116.0) - 0.5; // lozengy
                float2 soft = max(fwidth(turned) / 116.0, 1e-4);
                float2 step2 = saturate(field / soft + 0.5) * 2.0 - 1.0;
                return saturate(step2.x * step2.y * 0.5 + 0.5);
            }

            half4 Dye(Point at) : SV_Target
            {
                float2 size = at.place.zw;
                float inside = Inside(at.place.xy, size, at.cut.x, at.cut.y);
                float unit = max(length(float2(ddx(at.place.y), ddy(at.place.y))), 1e-4);

                half3 color = lerp(at.color.rgb, at.second.rgb, Pattern(at.place.xy, size, at.cut.z) * at.second.a);
                float border = at.rest.w;
                if (border > 0.5)
                {
                    float line1 = saturate((_InkWidth + border + 3.0 - inside) / unit + 0.5);
                    color = lerp(color, _Ink.rgb, line1);
                    color = lerp(color, at.second.rgb, saturate((_InkWidth + border - inside) / unit + 0.5));
                }

                // The slope of a facet is constant, because its three corners span a plane.
                float2 stepAlong = float2(ddx(at.place.x), ddy(at.place.x));
                float2 stepDepth = float2(ddx(at.rest.z), ddy(at.rest.z));
                float slope = dot(stepDepth, stepAlong) / max(dot(stepAlong, stepAlong), 1e-6);
                color *= 1.0 + clamp(slope * 1.7, -0.30, 0.18);

                float pen = _InkWidth * (1.0 + 0.28 * Wobble(at.place.x + at.place.y * 1.7));
                color = lerp(color, _Ink.rgb, saturate((pen - inside) / unit + 0.5));
                half alpha = at.color.a * saturate(inside / unit + 0.5);
                #ifdef UNITY_UI_CLIP_RECT
                alpha *= UnityGet2DClipping(at.rest.xy, _ClipRect);
                #endif
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
