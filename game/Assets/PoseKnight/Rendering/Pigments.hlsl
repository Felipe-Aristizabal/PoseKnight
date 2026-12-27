// The pigments of the world, in Oklab: lead white, parchment, yellow, ochre, vermilion, madder, azurite, sky, malachite, verdigris, iron grey, oak brown, ink.
// Measured by clustering six pages of the Codex Manesse (about 1300-1340), see DESIGN.md.
#ifndef POSEKNIGHT_PIGMENTS
#define POSEKNIGHT_PIGMENTS

static const int PigmentCount = 13;
static const float3 Pigments[13] =
{
    float3(0.9435, 0.0001, 0.0222),
    float3(0.8779, 0.0003, 0.0473),
    float3(0.8155, 0.0084, 0.1516),
    float3(0.6527, 0.0483, 0.1058),
    float3(0.5672, 0.1549, 0.0997),
    float3(0.4793, 0.0981, 0.0180),
    float3(0.4786, -0.0378, -0.1139),
    float3(0.7426, -0.0405, -0.0357),
    float3(0.5956, -0.0963, 0.0687),
    float3(0.4371, -0.0697, 0.0421),
    float3(0.6271, -0.0041, -0.0028),
    float3(0.4649, 0.0362, 0.0467),
    float3(0.1981, 0.0130, 0.0143)
};

float3 ToOklab(float3 color)
{
    float3 cones = mul(float3x3(0.4122214708, 0.5363325363, 0.0514459929, 0.2119034982, 0.6806995451, 0.1073969566,
        0.0883024619, 0.2817188376, 0.6299787005), color);
    cones = pow(max(cones, 0.0), 1.0 / 3.0);
    return mul(float3x3(0.2104542553, 0.7936177850, -0.0040720468, 1.9779984951, -2.4285922050, 0.4505937099,
        0.0259040371, 0.7827717662, -0.8086757660), cones);
}

float3 FromOklab(float3 lab)
{
    float3 cones = float3(lab.x + 0.3963377774 * lab.y + 0.2158037573 * lab.z,
        lab.x - 0.1055613458 * lab.y - 0.0638541728 * lab.z, lab.x - 0.0894841775 * lab.y - 1.2914855480 * lab.z);
    cones = cones * cones * cones;
    return max(mul(float3x3(4.0767416621, -3.3077115913, 0.2309699292, -1.2684380046, 2.6097574011, -0.3413193965,
        -0.0041960863, -0.7034186147, 1.7076147010), cones), 0.0);
}

// Hue and strength follow the nearest pigments, light and shade mostly stay as they were lit.
float3 TowardPigments(float3 color, float pull)
{
    float3 lab = ToOklab(color);
    float3 mix = 0.0;
    float total = 0.0;
    for (int i = 0; i < PigmentCount; i++)
    {
        float3 away = (lab - Pigments[i]) * float3(0.6, 1.6, 1.6);
        float weight = exp(-dot(away, away) * 90.0);
        mix += Pigments[i] * weight;
        total += weight;
    }

    float3 target = mix / max(total, 1e-5);
    return FromOklab(lerp(lab, target, pull * float3(0.5, 1.0, 1.0) * saturate(total * 50.0)));
}

#endif
