Shader "Custom/FieryAsteroid"
{
    Properties
    {
        _BaseTex ("Base Texture", 2D) = "white" {}
        _CrackTex ("Crack Mask", 2D) = "black" {}
        _CrackColor ("Crack Color", Color) = (1, 0.4, 0, 1) // orange-red
        _EmissionStrength ("Emission Strength", Float) = 2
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

            sampler2D _BaseTex;
            sampler2D _CrackTex;
            float4 _CrackColor;
            float _EmissionStrength;

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                half3 baseColor = tex2D(_BaseTex, IN.uv).rgb;
                half crackMask = tex2D(_CrackTex, IN.uv).r;

                half3 emission = crackMask * _CrackColor.rgb * _EmissionStrength;

                return half4(baseColor + emission, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Forward"
}