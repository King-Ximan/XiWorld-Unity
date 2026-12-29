// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - shared look of the hologram matrix world, ported from the C++ PixelShader.hlsl:
// blue-hour sky, low golden sun, height fog that takes the sky colour.
#ifndef XI_COMMON_INCLUDED
#define XI_COMMON_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float4 _XiSunDir;     // xyz: direction toward the sun (world space)
float4 _XiFog;        // x: fog density

static const float3 XiSunColor = float3(1.0, 0.78, 0.58) * 3.2;

float3 XiSky(float3 dir)
{
    float3 L = normalize(_XiSunDir.xyz + float3(0, 1e-4, 0));
    float sunSide = saturate(dot(normalize(float3(dir.x, 0.0, dir.z) + 1e-4), normalize(float3(L.x, 0.0, L.z) + 1e-4)));
    float h = saturate(dir.y);
    float3 zenith = float3(0.010, 0.020, 0.060);
    float3 horizon = lerp(float3(0.070, 0.080, 0.150), float3(0.42, 0.20, 0.12), sunSide * sunSide);
    float3 c = lerp(horizon, zenith, pow(h, 0.5));
    if (dir.y < 0.0) c = lerp(horizon * 0.5, float3(0.010, 0.012, 0.020), saturate(-dir.y * 4.0));
    float s = saturate(dot(dir, L));
    c += XiSunColor * (pow(s, 1500.0) * 12.0 + pow(s, 24.0) * 0.08);
    return c;
}

float3 XiFogColor(float3 viewDir)
{
    return XiSky(normalize(float3(viewDir.x, 0.03, viewDir.z)));
}

float XiFogAmount(float3 worldPos)
{
    float dist = length(worldPos - _WorldSpaceCameraPos);
    float heightFade = exp(-max(worldPos.y, 0.0) * 0.08);
    return saturate(1.0 - exp(-dist * _XiFog.x * 0.8 * heightFade));
}

// Sky light from above, bounce from below, one low sun.
float3 XiShade(float3 albedo, float3 n, float3 worldPos, float rough)
{
    float3 L = normalize(_XiSunDir.xyz);
    float ndl = saturate(dot(n, L));
    float3 skyAmb = lerp(float3(0.020, 0.018, 0.020), float3(0.10, 0.12, 0.20), n.y * 0.5 + 0.5);
    float3 V = normalize(_WorldSpaceCameraPos - worldPos);
    float3 R = reflect(-V, n);
    float fres = 0.04 + 0.96 * pow(1.0 - saturate(dot(n, V)), 5.0);
    float3 env = XiSky(R) * fres * (1.0 - rough * 0.8);
    return albedo * (skyAmb + XiSunColor * ndl * 0.35) + env;
}

#endif
