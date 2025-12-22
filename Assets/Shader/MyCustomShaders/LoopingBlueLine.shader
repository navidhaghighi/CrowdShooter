Shader "Custom/LoopingBlueLineVertical"
{
    Properties
    {
        _LineTex ("Line Texture", 2D) = "white" {}
        _LineColor ("Line Color", Color) = (0, 0.5, 1, 1) // blue
        _EmissionStrength ("Emission Strength", Float) = 2
        _ScrollSpeed ("Scroll Speed", Float) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _LineTex;
            float4 _LineColor;
            float _EmissionStrength;
            float _ScrollSpeed;

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                // Scroll UVs vertically over time
                float2 uv = IN.uv;
                uv.y += _Time.y * _ScrollSpeed;

                // Sample line texture
                half lineMask = tex2D(_LineTex, uv).r;

                // Emission glow
                half3 emission = lineMask * _LineColor.rgb * _EmissionStrength;

                return half4(emission, 1.0);
            }
            ENDHLSL
        }
    }
}