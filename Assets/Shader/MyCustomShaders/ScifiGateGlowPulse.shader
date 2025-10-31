Shader "Custom/SciFiGateGlowPulse"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1,1,1,1)
        _GlowSpeed ("Glow Scroll Speed", Float) = 1
        _GlowStrength ("Glow Strength", Float) = 1
        _PulseSpeed ("Pulse Speed", Float) = 2
        _HitFlash ("Hit Flash", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _GlowSpeed;
            float _GlowStrength;
            float _PulseSpeed;
            float _HitFlash;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Scroll UV vertically
                float2 glowUV = i.uv;
                glowUV.y += sin(_Time.y * _GlowSpeed) * 0.5;

                // Pulse strength from sine wave
                float pulse = sin(_Time.y * _PulseSpeed) * 0.5 + 0.5;

                // Sample texture
                fixed4 tex = tex2D(_MainTex, glowUV);

                // Base color with fixed alpha
                fixed4 baseColor = tex * _Color;
                baseColor.a = 0.5; // ✅ Always 50% transparent

                // Glow overlay
                fixed3 glow = tex.rgb * _GlowStrength * pulse;

                // Optional hit flash
                glow += _HitFlash;

                // Final color: base + glow
                fixed4 finalColor;
                finalColor.rgb = baseColor.rgb + glow;
                finalColor.a = baseColor.a;

                return finalColor;
            }
            ENDCG
        }
    }
}
