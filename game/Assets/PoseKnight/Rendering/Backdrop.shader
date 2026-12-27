// A painted cut-out far behind the road, like the back wall of a stage. It ignores the fog and is only paled a little.
Shader "PoseKnight/Backdrop"
{
    Properties
    {
        [MainTexture] _BaseMap("Picture", 2D) = "white" {}
        _Air("Air in front of it", Color) = (0.90, 0.85, 0.72, 0.3)
        _Haze("Share of its height that fades into the ground", Range(0.01, 1)) = 0.3
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-400" "RenderType" = "Transparent" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _Air;
                half _Haze;
            CBUFFER_END

            struct Point
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Point Place(float4 position : POSITION, float2 uv : TEXCOORD0)
            {
                Point result;
                result.position = TransformObjectToHClip(position.xyz);
                result.uv = TRANSFORM_TEX(uv, _BaseMap);
                return result;
            }

            half4 Paint(Point at) : SV_Target
            {
                half4 picture = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, at.uv);
                half air = max(_Air.a, 1.0h - smoothstep(0.0h, _Haze, at.uv.y));
                half3 color = lerp(picture.rgb, _Air.rgb, air);
                return half4(color * picture.a, picture.a);
            }
            ENDHLSL
        }
    }
}
