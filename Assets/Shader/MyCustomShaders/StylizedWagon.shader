Shader "Custom/StylizedWagonWithAlbedo"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}          // Albedo texture
        _RimColor ("Rim Color", Color) = (1, 0.6, 0.2, 1)    // Orange rim glow
        _RimPower ("Rim Power", Range(1, 10)) = 4
        _EmissionStrength ("Emission Strength", Range(0, 5)) = 1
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

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _RimColor;
            float _RimPower;
            float _EmissionStrength;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(_WorldSpaceCameraPos - mul(unity_ObjectToWorld, v.vertex).xyz);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 albedo = tex2D(_MainTex, i.uv);
                float rim = pow(1.0 - saturate(dot(i.viewDir, i.worldNormal)), _RimPower);
                fixed4 rimGlow = rim * _RimColor * _EmissionStrength;
                return albedo + rimGlow;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
