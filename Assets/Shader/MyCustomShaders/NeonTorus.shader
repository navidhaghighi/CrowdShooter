Shader "Custom/TorusGirthGlow"
{
    Properties
    {
        _LineTex ("Line Texture", 2D) = "white" {}
        _LineColor ("Line Color", Color) = (0, 0.5, 1, 1) // blue
        _EmissionStrength ("Emission Strength", Float) = 2
        _ScrollSpeed ("Scroll Speed", Float) = 1
        _Scale ("Line Scale", Float) = 1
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
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 posOS : TEXCOORD0;
            };

            sampler2D _LineTex;
            float4 _LineColor;
            float _EmissionStrength;
            float _ScrollSpeed;
            float _Scale;

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.posOS = IN.positionOS.xyz;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                // Use object-space radial distance (girth of torus)
                float radius = length(IN.posOS.xz); // distance around tube
                float2 uv;
                uv.x = radius * _Scale;
                uv.y = IN.posOS.y * _Scale + _Time.y * _ScrollSpeed;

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