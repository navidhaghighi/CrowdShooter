Shader "Custom/URP_Gradient4Color_HazyDustDir"
{
    Properties
    {
        // Gradient colors
        _Color1 ("Bottom Color", Color) = (0.79, 0.80, 0.83, 0.85)
        _Color2 ("Lower Mid Color", Color) = (0.54, 0.57, 0.64, 0.65)
        _Color3 ("Upper Mid Color", Color) = (0.18, 0.20, 0.25, 0.45)
        _Color4 ("Top Color", Color) = (0.04, 0.05, 0.07, 0.25)

        _Stop2  ("Lower Mid Stop", Range(0,1)) = 0.33
        _Stop3  ("Upper Mid Stop", Range(0,1)) = 0.66

        _BaseColor ("Base Tint", Color) = (0,0,0,1)
        _HazeStrength ("Haze Strength", Range(0,2)) = 1.0

        // Dust controls
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _NoiseScale ("Noise Scale", Float) = 4.0
        _DustThreshold ("Dust Threshold", Range(0,1)) = 0.7
        _DustIntensity ("Dust Intensity", Range(0,1)) = 0.5
        _DustScroll ("Dust Scroll Speed", Float) = 0.05
        _DustDirection ("Dust Direction", Float) = 1.0 // +1 = bottom→top, -1 = top→bottom
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 50

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "UnlitGradientDust"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
            };

            float4 _Color1, _Color2, _Color3, _Color4, _BaseColor;
            float  _Stop2, _Stop3, _HazeStrength;

            TEXTURE2D(_NoiseTex); SAMPLER(sampler_NoiseTex);
            float4 _NoiseTex_ST;
            float  _NoiseScale, _DustThreshold, _DustIntensity, _DustScroll, _DustDirection;

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            float4 Gradient4(float t)
            {
                t = saturate(t);
                float s2 = saturate(_Stop2);
                float s3 = saturate(_Stop3);
                s2 = min(s2, s3 - 1e-4);

                if (t <= s2)
                {
                    float u = saturate(t / max(s2, 1e-4));
                    return lerp(_Color1, _Color2, u);
                }
                else if (t <= s3)
                {
                    float u = saturate((t - s2) / max(s3 - s2, 1e-4));
                    return lerp(_Color2, _Color3, u);
                }
                else
                {
                    float u = saturate((t - s3) / max(1.0 - s3, 1e-4));
                    return lerp(_Color3, _Color4, u);
                }
            }

            float4 frag (Varyings i) : SV_Target
            {
                float t = i.uv.y;
                float4 hazeCol = Gradient4(t);
                float alpha = hazeCol.a * _HazeStrength;
                float3 blended = lerp(_BaseColor.rgb, hazeCol.rgb, alpha);

                // Sample noise for dust specks
                float2 nUV = i.uv * _NoiseScale;
                nUV.y += _Time.y * _DustScroll * _DustDirection; // direction controlled here
                float noise = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, TRANSFORM_TEX(nUV, _NoiseTex)).r;

                // Threshold into dots
                float dustMask = step(_DustThreshold, noise);

                // Dust contribution (white specks)
                float3 dustCol = float3(1.0, 1.0, 1.0) * dustMask * _DustIntensity;

                // Blend haze + dust
                float3 finalCol = blended + dustCol;
                float finalAlpha = saturate(alpha + dustMask * _DustIntensity);

                return float4(finalCol, finalAlpha);
            }
            ENDHLSL
        }
    }
}