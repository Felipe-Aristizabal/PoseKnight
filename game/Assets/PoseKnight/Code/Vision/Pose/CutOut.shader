// Cuts a region out of the camera picture. What lies outside the picture becomes black, as in the study.
Shader "Hidden/PoseKnight/CutOut"
{
    Properties
    {
        _MainTex ("Camera picture", 2D) = "black" {}
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Region; // left, top, width and height as shares of the picture, from its top left corner
            float _IsUpsideDown;

            float4 frag(v2f_img input) : SV_Target
            {
                float2 place = _Region.xy + float2(input.uv.x, 1 - input.uv.y) * _Region.zw;
                float2 uv = float2(place.x, _IsUpsideDown > 0.5 ? place.y : 1 - place.y);
                bool isInside = all(place >= 0) && all(place <= 1);
                float3 color = tex2Dlod(_MainTex, float4(uv, 0, 0)).rgb;
                return float4(isInside ? color : 0, 1);
            }
            ENDHLSL
        }
    }
}
