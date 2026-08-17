Shader "Custom/URP/ShadowOnly"
{
    Properties
    {
        _ShadowColor ("Shadow Color", Color) = (0,0,0,0.5)
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "Queue"="Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            Name "ShadowOnly"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // Shadow variants
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float4 shadowCoord : TEXCOORD1;
            };

            float4 _ShadowColor;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                float3 worldPos = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(worldPos);
                OUT.positionWS  = worldPos;
                OUT.shadowCoord = TransformWorldToShadowCoord(worldPos);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 1 = fully lit, 0 = fully shadowed
                float shadowAtten = MainLightRealtimeShadow(IN.shadowCoord);

                // Convert to "shadow amount": 0 in light, 1 in shadow
                float shadowAmount = 1.0 - shadowAtten;

                float4 col = _ShadowColor;
                col.a *= shadowAmount;

                return col;
            }
            ENDHLSL
        }
    }
}
