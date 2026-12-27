// Turns the camera picture into a painted figure without its room: four tones, a few ink lines, an ink contour.
Shader "PoseKnight/Interface/Painted Player"
{
    Properties
    {
        [PerRendererData] _MainTex("Camera", 2D) = "black" {}
        _Silhouette("Share of the player in every point", 2D) = "black" {}
        _Measured("Light of the player, see MeasurePlayer.shader", 2D) = "black" {}
        _Ink("Ink", Color) = (0.114, 0.075, 0.055, 1)
        _Shade("Shade", Color) = (0.48, 0.42, 0.35, 1)
        _Half("Half light", Color) = (0.75, 0.71, 0.61, 1)
        _Light("Light", Color) = (0.95, 0.925, 0.863, 1)
    }

    SubShader
    {
        Cull Off
        ZWrite Off

        Pass
        {
            Name "Paint"
            Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
            ZTest [unity_GUIZTestMode]
            Blend One OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Player.hlsl"

            sampler2D _Measured;
            half4 _Ink;
            half4 _Shade;
            half4 _Half;
            half4 _Light;

            struct Corner
            {
                float4 position : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Point
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Point Place(Corner corner)
            {
                Point result;
                result.position = UnityObjectToClipPos(corner.position);
                result.color = corner.color;
                result.uv = corner.uv;
                return result;
            }

            // The Kuwahara filter: every point takes the mean of its calmest neighbourhood, like a dab of a brush.
            float Dab(float2 uv, float2 size)
            {
                float best = 1e9;
                float result = 0.0;
                for (int corner = 0; corner < 4; corner++)
                {
                    float2 toward = float2((corner & 1) == 0 ? -1.0 : 1.0, corner < 2 ? -1.0 : 1.0);
                    float sum = 0.0;
                    float squares = 0.0;
                    for (int x = 0; x < 4; x++)
                    {
                        for (int y = 0; y < 4; y++)
                        {
                            float light = tex2Dlod(_Measured, float4(uv + toward * float2(x, y) * size, 0.0, 0.0)).a;
                            sum += light;
                            squares += light * light;
                        }
                    }

                    float mean = sum / 16.0;
                    float spread = squares / 16.0 - mean * mean;
                    if (spread < best)
                    {
                        best = spread;
                        result = mean;
                    }
                }

                return result;
            }

            half4 Paint(Point at) : SV_Target
            {
                float share = tex2D(_Silhouette, at.uv).r * Belongs(at.uv);
                clip(share - 0.04);

                float4 whole = tex2Dlod(_Measured, float4(0.5, 0.5, 0.0, 12.0));
                float mean = whole.r / max(whole.b, 1e-4);
                float spread = sqrt(max(whole.g / max(whole.b, 1e-4) - mean * mean, 1e-5));
                float low = mean - 1.7 * spread;
                float range = max(3.3 * spread, 0.16);

                float2 dot1 = float2(1.0 / 400.0 / _Picture.x, 1.0 / 400.0);
                float light = (Dab(at.uv, dot1) - low) / range;
                float fine = tex2Dlod(_Measured, float4(at.uv, 0.0, 0.6)).a;
                float wide = tex2Dlod(_Measured, float4(at.uv, 0.0, 2.2)).a;
                float folds = smoothstep(0.02, 0.06, (wide - fine) / range);

                #define TONE(edge) saturate((light - (edge)) / 0.035 + 0.5)
                half3 color = lerp(_Ink.rgb, _Shade.rgb, TONE(0.14));
                color = lerp(color, _Half.rgb, TONE(0.40));
                color = lerp(color, _Light.rgb, TONE(0.66));
                color = lerp(color, _Ink.rgb, folds * 0.85);

                half contour = smoothstep(0.09, 0.16, share);
                half inside = smoothstep(0.46, 0.54, share);
                color = lerp(_Ink.rgb, color, inside);
                half alpha = contour * at.color.a;
                return half4(color * alpha, alpha);
            }
            ENDCG
        }
    }
}
