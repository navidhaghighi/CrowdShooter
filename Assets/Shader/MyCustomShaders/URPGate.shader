Shader "Custom/URP_StylizedGate_ProceduralRipple"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (1, 0.3, 0.3, 1)
        _BottomColor ("Bottom Color", Color) = (0.6, 0.1, 0.1, 1)
        _OverlayStrength ("Ripple Strength", Float) = 0.2
        _ScrollSpeed ("Scroll Speed", Float) = 1
        _Alpha ("Alpha", Range(0,1)) = 1

        // ✅ New bevel properties
        _BevelStrength ("Bevel Strength", Range(0,1)) = 0.15
        _BevelRange ("Bevel Range", Range(0,1)) = 0.3
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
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

            float4 _TopColor;
            float4 _BottomColor;
            float _OverlayStrength;
            float _ScrollSpeed;
            float _Alpha;

            // ✅ Bevel uniforms
            float _BevelStrength;
            float _BevelRange;

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // Base vertical gradient
                float4 baseColor = lerp(_BottomColor, _TopColor, uv.y);

                // Procedural horizontal ripple scrolling upward
                float ripple = sin((uv.x + _Time.y * _ScrollSpeed) * 20.0) * 0.5 + 0.5;
                float rippleMod = lerp(1.0, 1.0 + _OverlayStrength, ripple);

                // ✅ Bevel effect: darken bottom edge
                float bevel = smoothstep(0.0, _BevelRange, uv.y);
                float bevelDarken = lerp(1.0 - _BevelStrength, 1.0, bevel);

                float3 finalColor = baseColor.rgb * rippleMod * bevelDarken;
                return float4(finalColor, baseColor.a * _Alpha);
            }
            ENDHLSL
        }
    }
}