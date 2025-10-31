Shader "Custom/Hologram"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Color ("Tint Color", Color) = (0, 1, 1, 1)
        _ScrollSpeed ("Scanline Speed", Float) = 2
        _LineDensity ("Scanline Density", Float) = 50
        _FresnelPower ("Fresnel Power", Range(0.1, 8)) = 3
        _FresnelStrength ("Fresnel Strength", Range(0, 2)) = 1
        _Alpha ("Alpha", Range(0,1)) = 0.6
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back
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
            float _ScrollSpeed;
            float _LineDensity;
            float _FresnelPower;
            float _FresnelStrength;
            float _Alpha;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(WorldSpaceViewDir(v.vertex));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Base texture
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                // Scanline effect
                float scan = sin((i.pos.y * _LineDensity) + (_Time.y * _ScrollSpeed));
                scan = saturate(scan);

                // Fresnel glow
                float fresnel = pow(1.0 - saturate(dot(i.worldNormal, i.viewDir)), _FresnelPower);
                fresnel *= _FresnelStrength;

                // Combine
                col.rgb *= (0.5 + 0.5 * scan);
                col.rgb += fresnel * _Color.rgb;

                col.a = _Alpha;

                return col;
            }
            ENDCG
        }
    }
}
