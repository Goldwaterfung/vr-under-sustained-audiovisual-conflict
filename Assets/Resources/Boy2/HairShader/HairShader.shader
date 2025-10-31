Shader "Custom/URP_DepthSorted_Transparent"
{
    Properties
    {
        _BaseMap ("Base Texture", 2D) = "white" {}
        _Color ("Base Color", Color) = (1,1,1,1)
        _DitherThreshold ("Dither Threshold", Range(0,1)) = 0.5
        [Enum(Both, 0, Back, 1, Front, 2)] _CullMode ("Render Face", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha // Standard transparency blending
            ZWrite Off  // Disable depth writing for transparency
            ZTest LEqual // Ensures correct depth testing
            Cull [_CullMode]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float2 uv : TEXCOORD0;
                float4 positionCS : SV_POSITION;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            float4 _Color;
            float _DitherThreshold;

            // Bayer 4x4 Dithering Matrix for Transparency
            static const float4x4 ditherMatrix = float4x4(
                0.0,  0.5,  0.125, 0.625,
                0.75, 0.25, 0.875, 0.375,
                0.1875, 0.6875, 0.0625, 0.5625,
                0.9375, 0.4375, 0.8125, 0.3125
            );

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _Color;

                // Calculate screen position for dithering
                uint2 pixelPos = uint2(IN.positionCS.xy) % 4;
                float ditherValue = ditherMatrix[pixelPos.y][pixelPos.x];

                // Dithered Transparency: Discard pixels based on threshold
                clip(texColor.a - (_DitherThreshold * ditherValue));

                return texColor;
            }
            ENDHLSL
        }
    }
}
