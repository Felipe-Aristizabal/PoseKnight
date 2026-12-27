// Paints a model the way a medieval miniature is painted: one flat tone in the light, a darker one in
// the shade and a hard edge between them.
Shader "PoseKnight/Painted"
{
    Properties
    {
        [MainTexture] _BaseMap("Pigment", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1, 1, 1, 1)
        _ShadeColor("Shade", Color) = (0.55, 0.53, 0.72, 1)
        _GlowColor("Touch of light", Color) = (0, 0, 0, 0)
        _Facets("Use the colours of the facets", Range(0, 1)) = 0
        _Cutoff("Cutoff", Range(0, 1)) = 0.5
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull [_Cull]

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _ShadeColor;
            half4 _GlowColor;
            half _Facets;
            half _Cutoff;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Paint"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Corner
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Point
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                half3 normal : TEXCOORD2;
                half fog : TEXCOORD3;
                half3 color : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Point Place(Corner corner)
            {
                Point result;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_TRANSFER_INSTANCE_ID(corner, result);
                result.world = TransformObjectToWorld(corner.position.xyz);
                result.position = TransformWorldToHClip(result.world);
                result.normal = TransformObjectToWorldNormal(corner.normal);
                result.uv = TRANSFORM_TEX(corner.uv, _BaseMap);
                result.fog = ComputeFogFactor(result.position.z);
                result.color = lerp(half3(1, 1, 1), corner.color.rgb, _Facets) * _BaseColor.rgb;
                return result;
            }

            half4 Paint(Point at, bool front : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(at);
                half3 pigment = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, at.uv).rgb * at.color;
                half3 normal = normalize(at.normal) * (front ? 1.0h : -1.0h);
                Light sun = GetMainLight(TransformWorldToShadowCoord(at.world));
                half facing = dot(normal, sun.direction);
                half lit = smoothstep(0.02h, 0.08h, facing) * smoothstep(0.35h, 0.6h, sun.shadowAttenuation);
                half top = smoothstep(0.86h, 0.89h, facing) * lit;
                half3 color = lerp(pigment * _ShadeColor.rgb, pigment, lit) * (1.0h + 0.10h * top) * sun.color;
                color += _GlowColor.rgb * _GlowColor.a;
                return half4(MixFog(color, at.fog), 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthNormalsPass.hlsl"
            ENDHLSL
        }
    }
}
