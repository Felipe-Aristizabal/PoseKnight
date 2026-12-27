// The painted border of the page: a red band, a chain of lozenges on blue and a gold line.
// The chain is gilded from the middle of the bottom to the middle of the top.
Shader "PoseKnight/Interface/Page Frame"
{
    Properties
    {
        [PerRendererData] _MainTex("Unused", 2D) = "white" {}
        _Ink("Ink", Color) = (0.114, 0.075, 0.055, 1)
        _Band("Outer band and corners", Color) = (0.8, 0.24, 0.13, 1)
        _Ground("Ground of the chain", Color) = (0.12, 0.37, 0.62, 1)
        _Plain("Lozenge before gilding", Color) = (0.95, 0.925, 0.863, 1)
        _Gold("Gold", Color) = (0.93, 0.73, 0.21, 1)
        _Gilding("Gilding", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma target 3.0
            #include "UnityCG.cginc"

            half4 _Ink;
            half4 _Band;
            half4 _Ground;
            half4 _Plain;
            half4 _Gold;
            float _Gilding;

            struct Corner
            {
                float4 position : POSITION;
                half4 color : COLOR;
                float4 place : TEXCOORD0; // along the side from its middle, depth from the outer edge (0 to 1), length of a lozenge, 1 for a corner block
                float4 rise : TEXCOORD1;  // height in the page: start, growth with the distance from the middle, growth along the side
            };

            struct Point
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float4 place : TEXCOORD0;
                nointerpolation float3 rise : TEXCOORD1;
            };

            Point Place(Corner corner)
            {
                Point result;
                result.position = UnityObjectToClipPos(corner.position);
                result.color = corner.color;
                result.place = corner.place;
                result.rise = corner.rise.xyz;
                return result;
            }

            half4 Paint(Point at) : SV_Target
            {
                // The border is drawn on a grid of 40 lines, whatever its size on the screen.
                float hand = sin(at.place.x * 0.047) * 0.4 + sin(at.place.x * 0.019 + 2.0) * 0.4;
                float depth = at.place.y * 40.0 + (at.place.w > 0.5 ? 0.0 : hand);
                float soft = max(fwidth(at.place.y) * 40.0, 1e-4);
                #define BELOW(edge) saturate((depth - (edge)) / soft + 0.5)

                if (at.place.w > 0.5)
                {
                    float2 cell = float2(at.place.x, at.place.y) * 40.0 - 20.0;
                    float square = 20.0 - max(abs(cell.x), abs(cell.y));
                    float lozenge = (13.0 - abs(cell.x) - abs(cell.y)) * 0.7071;
                    half3 block = lerp(_Ink.rgb, _Band.rgb, saturate((square - 3.0) / soft + 0.5));
                    block = lerp(block, _Ink.rgb, saturate((lozenge + 1.6) / soft + 0.5));
                    block = lerp(block, _Gold.rgb * (cell.y < 0.0 ? 1.12 : 0.88), saturate(lozenge / soft + 0.5));
                    return half4(block * at.color.a, at.color.a);
                }

                float cell = at.place.x / at.place.z;
                float2 off = float2(abs(frac(cell) - 0.5) * 2.0, abs(depth - 20.0) / 10.5);
                float inside = (1.0 - off.x - off.y) * 7.4;
                float middle = (floor(cell) + 0.5) * at.place.z;
                float height = at.rise.x + at.rise.y * abs(middle) + at.rise.z * middle;
                half3 leaf = _Gold.rgb * (depth < 20.0 ? 1.12 : 0.88);

                half3 color = lerp(_Ink.rgb, _Band.rgb, BELOW(3.0));
                color = lerp(color, _Ink.rgb, BELOW(8.0));
                color = lerp(color, _Ground.rgb, BELOW(10.0));
                color = lerp(color, _Ink.rgb, saturate((inside + 1.6) / soft + 0.5));
                color = lerp(color, height < _Gilding ? leaf : _Plain.rgb, saturate(inside / soft + 0.5));
                color = lerp(color, _Ink.rgb, BELOW(30.5));
                color = lerp(color, _Gold.rgb, BELOW(32.5));
                color = lerp(color, _Ink.rgb, BELOW(36.0));
                half alpha = at.color.a * saturate((39.0 + hand - at.place.y * 40.0) / soft);
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
