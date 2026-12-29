// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - solid street pieces: satin finish, sky light, low sun; emissive parts glow (bloom on PC).
Shader "XiWorld/Solid"
{
    Properties
    {
        _Color ("Colour", Color) = (1, 1, 1, 1)
        _Emissive ("Emissive", Float) = 0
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
                float4 _Color;
                float _Emissive;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 albedo = _Color.rgb;   // Unity already turns material colours linear (Linear colour space)
                float3 lit = XiShade(albedo, normalize(i.normalWS), i.positionWS, 0.42);
                lit += albedo * _Emissive * 2.5;
                float3 viewDir = normalize(i.positionWS - _WorldSpaceCameraPos);
                lit = lerp(lit, XiFogColor(viewDir), XiFogAmount(i.positionWS));
                return half4(lit, 1.0);
            }
            ENDHLSL
        }
    }
}
