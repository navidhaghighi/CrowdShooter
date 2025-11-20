Shader "Custom/RimGlowDissolve_Clip_Flashable"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _RimColor ("Rim Glow Color", Color) = (0,1,1,1)
        _RimPower ("Rim Power", Range(1,8)) = 4

        _DissolveTex ("Dissolve Noise", 2D) = "white" {}
        _DissolveAmount ("Dissolve Amount", Range(0,1)) = 0
        _EdgeColor ("Edge Color", Color) = (1,0.5,0,1)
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

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            fixed4 _BaseColor;
            fixed4 _RimColor;
            float _RimPower;

            sampler2D _DissolveTex;
            float _DissolveAmount;
            fixed4 _EdgeColor;
            float _EdgeWidth;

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
                float rim = 1.0 - saturate(dot(i.viewDir, i.worldNormal));
                float glow = pow(rim, _RimPower);

                // Base color is the main fill
                fixed4 baseCol = _BaseColor;

                // Rim glow
                fixed4 rimCol = _RimColor * glow;

                // Dissolve mask
                float noise = tex2D(_DissolveTex, i.uv).r;
                float edge = smoothstep(_DissolveAmount - _EdgeWidth, _DissolveAmount, noise);

                if (_DissolveAmount > 0.001)
                    baseCol.rgb = lerp(baseCol.rgb, _EdgeColor.rgb, edge);

                clip(noise - _DissolveAmount);

                // Combine base + rim
                return baseCol + rimCol;
            }


            ENDCG
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _DissolveTex;
            float _DissolveAmount;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float noise = tex2D(_DissolveTex, i.uv).r;
                clip(noise - _DissolveAmount);
                return 0;
            }
            ENDCG
        }
    }
}
