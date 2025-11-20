Shader "Custom/BombGlowCracks_Controlled"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.0,0.0,0.0,1)
        _MainTex ("Main Texture", 2D) = "white" {}
        
        _CrackTex ("Crack Mask (white bg, black lines)", 2D) = "white" {}
        _CrackColor ("Crack Glow Color", Color) = (1,0.8,0,1)
        _CrackIntensity ("Crack Emission Intensity", Range(0,10)) = 2
        _CrackInvert ("Invert Crack Mask", Float) = 1
        _CrackThreshold ("Crack Threshold", Range(0,1)) = 0.6
        _CrackSoftness ("Crack Softness", Range(0,0.2)) = 0.05
        _CrackSharpness ("Crack Sharpness (pow)", Range(0.5,8)) = 2

        _RimColor ("Rim Glow Color", Color) = (1,0.2,0,1)
        _RimPower ("Rim Power", Range(1,8)) = 4

        _DissolveAmount ("Dissolve Amount", Range(0,1)) = 0
        _DissolveTex ("Dissolve Noise", 2D) = "white" {}
        _EdgeColor ("Edge Glow", Color) = (1,0.5,0,1)
        _EdgeWidth ("Edge Width", Range(0,0.5)) = 0.1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float3 worldNormal : TEXCOORD0; float3 viewDir : TEXCOORD1; float2 uv : TEXCOORD2; };

            sampler2D _MainTex, _CrackTex, _DissolveTex;
            float4 _BaseColor, _CrackColor, _RimColor, _EdgeColor;
            float _CrackIntensity, _CrackInvert, _CrackThreshold, _CrackSoftness, _CrackSharpness;
            float _RimPower, _DissolveAmount, _EdgeWidth;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(_WorldSpaceCameraPos - mul(unity_ObjectToWorld, v.vertex).xyz);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Base
                fixed4 baseCol = tex2D(_MainTex, i.uv) * _BaseColor;

                // Rim glow
                float rim = 1.0 - saturate(dot(i.viewDir, i.worldNormal));
                float rimGlow = pow(rim, _RimPower);
                fixed4 rimCol = _RimColor * rimGlow;

                // Crack mask: assume white background, black lines → invert to get lines = 1
                float crackSample = tex2D(_CrackTex, i.uv).r;
                float crackMask = (_CrackInvert > 0.5) ? (1.0 - crackSample) : crackSample;
                // Keep only thin lines via threshold and softness
                float lineMask = smoothstep(_CrackThreshold, _CrackThreshold + _CrackSoftness, crackMask);
                // Sharpen lines
                lineMask = pow(saturate(lineMask), _CrackSharpness);
                // Emissive cracks
                fixed3 crackEmission = _CrackColor.rgb * lineMask * _CrackIntensity;

                // Dissolve edge
                float noise = tex2D(_DissolveTex, i.uv).r;
                float edge = smoothstep(_DissolveAmount - _EdgeWidth, _DissolveAmount, noise);
                baseCol.rgb = lerp(baseCol.rgb, _EdgeColor.rgb, edge);
                // Alpha test for dissolve
                clip(noise - _DissolveAmount);

                // Combine: base + rim as color, cracks as strong emission
                fixed4 finalColor = baseCol + rimCol;
                finalColor.rgb += crackEmission;

                return finalColor;
            }
            ENDCG
        }
    }
}
