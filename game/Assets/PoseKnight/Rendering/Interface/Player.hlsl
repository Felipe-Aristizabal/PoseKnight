// What both steps of painting the player share.
#ifndef POSEKNIGHT_PLAYER
#define POSEKNIGHT_PLAYER

sampler2D _MainTex;
float4 _MainTex_TexelSize;
sampler2D _Silhouette;
float4 _Joints[7];   // position in the picture and how sure it is
float4 _Picture;     // proportion of the picture, 1 when the joints are known, 1 when mirrored

float Brightness(float3 color)
{
    return dot(color, float3(0.299, 0.587, 0.114));
}

float FarFrom(float2 at, float2 from, float2 to)
{
    float2 bone = to - from;
    float along = saturate(dot(at - from, bone) / max(dot(bone, bone), 1e-5));
    return length(at - from - bone * along);
}

// The silhouette network sometimes keeps a piece of the room. What is far from every bone cannot be the player.
float Belongs(float2 uv)
{
    if (_Picture.y < 0.5)
    {
        return 1.0;
    }

    float2 stretch = float2(_Picture.x, 1.0);
    float2 at = uv * stretch;
    float2 left = _Joints[1].xy * stretch;
    float2 right = _Joints[2].xy * stretch;
    float2 neck = (left + right) * 0.5;
    float size = max(length(left - right), 0.08);
    float away = FarFrom(at, neck, neck - float2(0.0, 6.0 * size)) - size * 0.80;
    away = min(away, FarFrom(at, neck, _Joints[0].xy * stretch) - size * 0.60);
    for (int side = 1; side <= 2; side++)
    {
        float reach = size * 0.34;
        if (_Joints[side + 2].z > 0.3) away = min(away, FarFrom(at, _Joints[side].xy * stretch, _Joints[side + 2].xy * stretch) - reach);
        if (_Joints[side + 4].z > 0.3)
        {
            float2 elbow = _Joints[side + 2].xy * stretch;
            float2 wrist = _Joints[side + 4].xy * stretch;
            away = min(away, FarFrom(at, elbow, wrist + (wrist - elbow) * 0.55) - reach);
        }
    }

    return 1.0 - smoothstep(0.0, size * 0.25, away);
}

#endif
