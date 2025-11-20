Shader "Custom/BombFuseGlow"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _RimColor ("Rim Color", Color) = (1, 0.5, 0, 1)
        _RimPower ("Rim Power", Range(1, 10)) = 4
        _EmissionStrength ("Emission Strength", Range(0, 5)) = 1
        _FuseHeight ("Fuse Height Threshold", Float) = 1.5
        _FuseSharpness ("Fuse Sharpness", Range(0.1, 10)) = 5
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
                float3 worldPos : TEXCOORD2;
                float2 uv : TEXCOORD3;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _RimColor;
            float _RimPower;
            float _EmissionStrength;
            float _FuseHeight;
            float _FuseSharpness;

            v2f vert (appdata v)
            {
                v2f o;
                float4 world = mul(unity_ObjectToWorld, v.vertex);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(_WorldSpaceCameraPos - world.xyz);
                o.worldPos = world.xyz;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 albedo = tex2D(_MainTex, i.uv);

                float rim = pow(1.0 - saturate(dot(i.viewDir, i.worldNormal)), _RimPower);

                // Fuse mask based on world Y position
                float fuseMask = saturate((i.worldPos.y - _FuseHeight) * _FuseSharpness);

                fixed4 rimGlow = rim * _RimColor * _EmissionStrength * fuseMask;

                return albedo + rimGlow;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
