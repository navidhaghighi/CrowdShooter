Shader "Custom/SoldierRimGlow"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Base Color", Color) = (1,1,1,1)
        _RimColor ("Rim Color", Color) = (0.8, 1, 1, 1)
        _RimPower ("Rim Power", Range(1, 8)) = 3
        _RimIntensity ("Rim Intensity", Range(0, 2)) = 1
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
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
                float worldX : TEXCOORD3;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float4 _RimColor;
            float _RimPower;
            float _RimIntensity;

            v2f vert (appdata v)
            {
                v2f o;
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(_WorldSpaceCameraPos - worldPos);
                o.worldX = worldPos.x;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Subtle directional bias based on X position
                float rimFactor = dot(i.worldNormal, i.viewDir);
                float bias = clamp(i.worldX * 0.0005, -0.0005, 0.005); // gentle lean
                rimFactor += bias;

                float rim = pow(1.0 - saturate(rimFactor), _RimPower);
                fixed4 tex = tex2D(_MainTex, i.uv) * _Color;
                tex.rgb += rim * _RimColor.rgb * _RimIntensity;
                return tex;
            }
            ENDCG
        }
    }
}
