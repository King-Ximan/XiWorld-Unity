// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - the landing world floor: dark polished tiles that reflect the sky,
// with glowing cyan grid lines every metre (same as the C++ ModeFloor).
Shader "XiWorld/Floor"
{
    Properties
    {
        _GridColor ("Grid colour", Color) = (0, 0.7, 1, 1)
        _GridGlow ("Grid glow", Float) = 1.6
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "XiCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _GridColor;
                float _GridGlow;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 cell = floor(i.positionWS.xz);
                float checker = fmod(abs(cell.x + cell.y), 2.0);
                float3 albedo = lerp(float3(0.010, 0.014, 0.020), float3(0.016, 0.030, 0.042), checker);
                float2 f = abs(frac(i.positionWS.xz) - 0.5);
                float gridLine = smoothstep(0.465, 0.49, max(f.x, f.y));
                float3 lit = XiShade(albedo, float3(0, 1, 0), i.positionWS, 0.22);
                lit += _GridColor.rgb * gridLine * _GridGlow;
                float3 viewDir = normalize(i.positionWS - _WorldSpaceCameraPos);
                lit = lerp(lit, XiFogColor(viewDir), XiFogAmount(i.positionWS));
                return half4(lit, 1.0);
            }
            ENDHLSL
        }
    }
}
