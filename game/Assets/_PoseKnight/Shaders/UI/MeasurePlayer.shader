// Collects light, light squared and share of the player. The smallest mip level then tells how bright the player
// is, so that the painted tones fit a dark room as well as a bright one.
Shader "Hidden/PoseKnight/Measure Player"
{
    Properties
    {
        _MainTex("Camera", 2D) = "black" {}
        _Silhouette("Share of the player in every point", 2D) = "black" {}
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Measure
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Player.hlsl"

            float4 Measure(v2f_img at) : SV_Target
            {
                float light = Brightness(tex2D(_MainTex, at.uv).rgb);
                float share = smoothstep(0.4, 0.8, tex2D(_Silhouette, at.uv).r) * Belongs(at.uv);
                return float4(light * share, light * light * share, share, light);
            }
            ENDCG
        }
    }
}
