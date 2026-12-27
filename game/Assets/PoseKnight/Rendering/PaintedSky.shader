// A sky in flat washes. The clouds are banks of round scallops with an ink line, the way miniatures draw them;
// heraldry calls that line "nebuly".
Shader "PoseKnight/Painted Sky"
{
    Properties
    {
        _Horizon("Horizon", Color) = (0.90, 0.85, 0.72, 1)
        _Middle("Middle", Color) = (0.66, 0.79, 0.80, 1)
        _Top("Top", Color) = (0.42, 0.62, 0.74, 1)
        _Cloud("Cloud", Color) = (0.97, 0.95, 0.89, 1)
        _Fold("Inside of the cloud", Color) = (0.70, 0.80, 0.82, 1)
        _Ink("Ink", Color) = (0.30, 0.33, 0.36, 1)
        _Low("Height of the lower bank", Range(0, 0.6)) = 0.10
        _High("Where the upper wash begins", Range(0, 0.9)) = 0.30
        _Drift("Drift", Float) = 0.004
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Horizon;
                half4 _Middle;
                half4 _Top;
                half4 _Cloud;
                half4 _Fold;
                half4 _Ink;
                float _Low;
                float _High;
                float _Drift;
            CBUFFER_END

            struct Point
            {
                float4 position : SV_POSITION;
                float3 toward : TEXCOORD0;
            };

            Point Place(float4 position : POSITION)
            {
                Point result;
                result.position = TransformObjectToHClip(position.xyz);
                result.toward = position.xyz;
                return result;
            }

            float Chance(float at)
            {
                return frac(sin(at * 91.7) * 4375.85);
            }

            // How deep a direction is inside a bank of cloud, in scallops. Negative = open sky.
            // The scallops are counted around the whole circle, so that the last one meets the first.
            float Bank(float around, float up, float height, float count, float seed, float swing)
            {
                float size = TWO_PI / count;
                float best = -10.0;
                float cell = floor(around / size);
                for (int i = -1; i <= 1; i++)
                {
                    float number = cell + i;
                    float turn = number * size;
                    float wave = sin(turn * 13.0 + seed) * 0.4 + sin(turn * 5.0 + seed * 3.0) * 1.1;
                    float2 middle = float2((number + 0.5) * size, height + wave * size * swing);
                    float radius = size * (0.60 + 0.16 * Chance(number - count * floor(number / count) + seed));
                    float2 off = float2(around, min(up, middle.y)) - middle;
                    off.y = max(up - middle.y, 0.0);
                    best = max(best, (radius - length(off)) / size);
                }

                return best;
            }

            // Rows of scallops, each covering the lower half of the one above it, like scales.
            half3 Clouds(half3 sky, float around, float up, float height, float count, float seed)
            {
                float size = TWO_PI / count;
                float soft = max(fwidth(up), 1e-5) / size;
                for (int row = 0; row < 4; row++)
                {
                    float inside = Bank(around + size * 0.5 * row, up, height - size * 0.62 * row, count, seed, 0.8);
                    half3 cloud = lerp(_Cloud.rgb, _Horizon.rgb, row * 0.33);
                    cloud = lerp(cloud, _Fold.rgb, (1.0 - row * 0.3) * smoothstep(0.06 + soft, 0.06 - soft, abs(inside - 0.27)));
                    cloud = lerp(cloud, _Ink.rgb, (0.85 - row * 0.2) * smoothstep(0.04 + soft, 0.04 - soft, abs(inside - 0.04)));
                    sky = lerp(sky, cloud, smoothstep(-soft, soft, inside));
                }

                return sky;
            }

            half4 Paint(Point at) : SV_Target
            {
                float3 toward = normalize(at.toward);
                float around = atan2(toward.x, toward.z) + PI;
                float up = asin(toward.y);
                float drift = _Time.y * _Drift;
                float soft = max(fwidth(up), 1e-5);
                float wash = Bank(around - drift, up, _High, 42.0, 2.0, 0.22);
                half3 color = lerp(_Top.rgb, _Middle.rgb, smoothstep(-soft * 7.0, soft * 7.0, wash));
                color = Clouds(color, around + drift, up, _Low, 101.0, 1.0);
                return half4(color, 1.0h);
            }
            ENDHLSL
        }
    }
}
