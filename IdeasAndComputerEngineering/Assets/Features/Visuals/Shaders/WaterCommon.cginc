// Wspólne funkcje shadera wody: fale Gerstnera liczone w przestrzeni świata.
// Używane zarówno przez przejście główne, jak i przez ShadowCaster (żeby cienie
// i bufor głębi zgadzały się z wyświetlaną powierzchnią).
#ifndef ICE_WATER_COMMON_INCLUDED
#define ICE_WATER_COMMON_INCLUDED

#include "UnityCG.cginc"

// Każda fala: xy = kierunek, z = stromość (0..1), w = długość fali w metrach.
float4 _WaveA;
float4 _WaveB;
float4 _WaveC;
float4 _WaveD;
float _WaveSpeed;

// Strefa spokojnej wody pod planszami: xy = środek (świat XZ), zw = połowa rozmiaru.
float4 _CalmArea;
float _CalmFalloff;
float _CalmStrength;

float3 GerstnerWave(float4 wave, float3 p, float strength, inout float3 tangent, inout float3 binormal)
{
    float steepness = wave.z * strength;
    float wavelength = max(wave.w, 0.01);
    float k = 2.0 * UNITY_PI / wavelength;
    float c = sqrt(9.8 / k);
    float2 d = normalize(wave.xy);
    float f = k * (dot(d, p.xz) - c * _Time.y * _WaveSpeed);
    float a = steepness / k;

    float sinF = sin(f);
    float cosF = cos(f);

    tangent += float3(-d.x * d.x * steepness * sinF, d.x * steepness * cosF, -d.x * d.y * steepness * sinF);
    binormal += float3(-d.x * d.y * steepness * sinF, d.y * steepness * cosF, -d.y * d.y * steepness * sinF);

    return float3(d.x * a * cosF, a * sinF, d.y * a * cosF);
}

// 1 = pełne fale, (1 - _CalmStrength) = środek strefy spokojnej wody.
float CalmFactor(float3 worldPos)
{
    float2 q = abs(worldPos.xz - _CalmArea.xy) - _CalmArea.zw;
    float dist = length(max(q, 0.0));
    float t = saturate(dist / max(_CalmFalloff, 0.001));
    return lerp(1.0 - _CalmStrength, 1.0, t * t * (3.0 - 2.0 * t));
}

// Przesuwa punkt świata o sumę fal i zwraca normalną powierzchni.
float3 DisplaceWater(float3 worldPos, out float3 normal)
{
    float strength = CalmFactor(worldPos);
    float3 tangent = float3(1, 0, 0);
    float3 binormal = float3(0, 0, 1);
    float3 p = worldPos;
    p += GerstnerWave(_WaveA, worldPos, strength, tangent, binormal);
    p += GerstnerWave(_WaveB, worldPos, strength, tangent, binormal);
    p += GerstnerWave(_WaveC, worldPos, strength, tangent, binormal);
    p += GerstnerWave(_WaveD, worldPos, strength, tangent, binormal);
    normal = normalize(cross(binormal, tangent));
    return p;
}

#endif
