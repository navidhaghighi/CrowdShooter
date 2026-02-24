Shader "Custom/URP_StylizedGate_BorderFlash"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (1, 0.3, 0.3, 1)
        _BottomColor ("Bottom Color", Color) = (0.6, 0.1, 0.1, 1)
        _OverlayStrength ("Ripple Strength", Float) = 0.2
        _ScrollSpeed ("Scroll Speed", Float) = 1
        _Alpha ("Alpha", Range(0,1)) = 1

        _BevelStrength ("Bevel Strength", Range(0,1)) = 0.15
        _BevelRange ("Bevel Range", Range(0,1)) = 0.3

        _BorderGlowStrength ("Border Glow Strength", Range(0,5)) = 2
        _BorderThickness ("Border Thickness", Range(0,1)) = 0.1

        _FlashSpeed ("Flash Speed", Float) = 2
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

            float _BevelStrength;
            float _BevelRange;

            float _BorderGlowStrength;
            float _BorderThickness;
            float _FlashSpeed;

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

                // Procedural ripple
                float ripple = sin((uv.x + _Time.y * _ScrollSpeed) * 20.0) * 0.5 + 0.5;
                float rippleMod = lerp(1.0, 1.0 + _OverlayStrength, ripple);

                // Bevel effect
                float bevel = smoothstep(0.0, _BevelRange, uv.y);
                float bevelDarken = lerp(1.0 - _BevelStrength, 1.0, bevel);

                // Border mask
                float borderMask = smoothstep(0.0, _BorderThickness, uv.x) *
                                   smoothstep(0.0, _BorderThickness, 1.0 - uv.x) *
                                   smoothstep(0.0, _BorderThickness, uv.y) *
                                   smoothstep(0.0, _BorderThickness, 1.0 - uv.y);
                borderMask = 1.0 - borderMask;

                // Flash animation (sin wave between 0–1)
                float flash = (sin(_Time.y * _FlashSpeed) * 0.5 + 0.5);

                // Border glow using gradient colors
                float3 borderGlow = lerp(_BottomColor.rgb, _TopColor.rgb, uv.y) * borderMask * _BorderGlowStrength * flash;

                // Final color
                float3 finalColor = baseColor.rgb * rippleMod * bevelDarken + borderGlow;
                return float4(finalColor, baseColor.a * _Alpha);
            }
            ENDHLSL
        }
    }
}