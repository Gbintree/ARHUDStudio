Shader "Custom/URP/ShadowCatcher"
{
    Properties
    {
        _ShadowStrength ("Shadow Strength", Range(0,1)) = 0.6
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
        ZTest LEqual

        Pass
        {
            Name "ShadowCatcher"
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

            float _ShadowStrength;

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
                // 1 = lit, 0 = full shadow
                float shadowAtten = MainLightRealtimeShadow(IN.shadowCoord);

                // Shadow amount (0 in light, 1 in shadow)
                float shadowAmount = (1.0 - shadowAtten) * _ShadowStrength;

                // Only alpha carries shadow; RGB = 0 so plane is "invisible"
                return half4(0, 0, 0, shadowAmount);
            }
            ENDHLSL
        }
    }
}
