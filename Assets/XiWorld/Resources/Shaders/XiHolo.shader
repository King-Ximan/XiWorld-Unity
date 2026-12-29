// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - see-through street holograms: glowing rim, moving scan lines, a slight flicker.
Shader "XiWorld/Hologram"
{
    Properties
    {
        _Color ("Colour", Color) = (0.1, 0.9, 1, 1)
        _Emissive ("Emissive", Float) = 0
        _Opacity ("Opacity", Float) = 0.55
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha One
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "XiCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Emissive;
                float _Opacity;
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
                float3 n = normalize(i.normalWS);
                float3 V = normalize(_WorldSpaceCameraPos - i.positionWS);
                float rim = pow(1.0 - saturate(abs(dot(n, V))), 2.0);
                float scan = 0.75 + 0.25 * sin(i.positionWS.y * 40.0 - _Time.y * 4.0);
                float flicker = 0.94 + 0.06 * sin(_Time.y * 23.0 + i.positionWS.x * 3.0);
                float3 c = _Color.rgb;
                float3 holo = c * (0.35 + 2.2 * rim) * scan * flicker + c * _Emissive * 1.5;
                float fog = XiFogAmount(i.positionWS);
                float3 viewDir = -V;
                float alpha = saturate(_Opacity * (0.6 + rim));
                return half4(lerp(holo, XiFogColor(viewDir), fog * 0.7), alpha * (1.0 - fog * 0.7));
            }
            ENDHLSL
        }
    }
}
