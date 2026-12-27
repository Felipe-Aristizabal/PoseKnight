// The movement of all cloth in the interface. Wind.cs repeats the same sum, so that words and signs can ride on it.
#ifndef POSEKNIGHT_CLOTH
#define POSEKNIGHT_CLOTH

float4 _Wind; // x how far the waves have travelled, y strength

// x = sideways movement, y = movement toward the viewer, both in canvas units.
float2 Billow(float along, float size, float shift)
{
    float hold = saturate(along / 240.0);
    float wave = along * 0.0165 - _Wind.x + shift;
    float swell = along * 0.0071 - _Wind.x * 0.57 + shift * 1.7;
    float side = sin(wave) * 0.62 + sin(swell) * 0.38;
    float depth = cos(wave - 0.7) * 0.7 + cos(swell) * 0.3;
    return float2(side, depth) * hold * size * _Wind.y;
}

#endif
