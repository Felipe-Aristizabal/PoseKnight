// Runs once over the finished picture of the world. It draws ink contours where depth or surface
// direction jumps, and pulls every colour toward the pigments measured in the Codex Manesse.
Shader "Hidden/PoseKnight/Miniature"
{
    Properties
    {
        _InkColor("Ink", Color) = (0.11, 0.07, 0.055, 1)
        _InkWidth("Pen width at 1080 lines", Range(0.5, 4)) = 1.6
        _InkReach("Distance at which the pen gets lighter", Float) = 60
        _Pigment("Pull toward the pigments", Range(0, 1)) = 0.45
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "Miniature"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Draw
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"
            #include "Pigments.hlsl"

            half4 _InkColor;
            float _InkWidth;
            float _InkReach;
            float _Pigment;

            float Wobble(float2 at)
            {
                float2 cell = floor(at);
                float2 inside = frac(at);
                inside = inside * inside * (3.0 - 2.0 * inside);
                float4 corners = frac(sin(float4(
                    dot(cell, float2(12.99, 78.23)), dot(cell + float2(1, 0), float2(12.99, 78.23)),
                    dot(cell + float2(0, 1), float2(12.99, 78.23)), dot(cell + 1, float2(12.99, 78.23)))) * 43758.5);
                return lerp(lerp(corners.x, corners.y, inside.x), lerp(corners.z, corners.w, inside.x), inside.y);
            }

            float Contour(float2 uv, float2 pen, float depth)
            {
                float2 across[4] = { float2(-1, -1), float2(1, 1), float2(-1, 1), float2(1, -1) };
                float distances[4];
                float3 normals[4];
                for (int i = 0; i < 4; i++)
                {
                    float2 at = uv + across[i] * pen * 0.5;
                    distances[i] = LinearEyeDepth(SampleSceneDepth(at), _ZBufferParams);
                    normals[i] = SampleSceneNormals(at);
                }

                // A floor seen at a low angle changes depth quickly too, so its slope raises the threshold.
                float3 view = normalize(float3((uv - 0.5) * 2.0 / float2(UNITY_MATRIX_P._m00, UNITY_MATRIX_P._m11), 1.0));
                float slope = 1.0 - saturate(abs(dot(TransformWorldToViewDir(normals[0]), view)));
                float jump = (abs(distances[0] - distances[1]) + abs(distances[2] - distances[3])) / depth;
                float edge = smoothstep(0.03, 0.06, jump / (1.0 + 7.0 * slope * slope));
                float fold = 2.0 - dot(normals[0], normals[1]) - dot(normals[2], normals[3]);
                return max(edge, 0.85 * smoothstep(0.35, 0.8, fold));
            }

            half4 Draw(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                half3 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
                color = TowardPigments(color, _Pigment);

                float raw = SampleSceneDepth(uv);
                float depth = LinearEyeDepth(raw, _ZBufferParams);
                float2 page = uv * _ScreenParams.xy * (1080.0 / _ScreenParams.y);
                float hand = Wobble(page / 26.0);
                float near = saturate(1.0 - depth / _InkReach);
                float2 pen = _InkWidth * (0.6 + 0.7 * hand) * (0.5 + 0.7 * near) * (_ScreenParams.y / 1080.0) / _ScreenParams.xy;
                float ink = Contour(uv, pen, depth) * _InkColor.a;
                half3 stroke = lerp(color * 0.55, _InkColor.rgb, smoothstep(0.0, 0.6, near)); // thinned ink in the distance
                return half4(lerp(color, stroke, ink), 1.0h);
            }
            ENDHLSL
        }
    }
}
