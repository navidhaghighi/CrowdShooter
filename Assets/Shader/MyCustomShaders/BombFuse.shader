Shader "Custom/FlashingFuse"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}          // Fuse texture
        _EmissionColor ("Emission Color", Color) = (1, 0.5, 0, 1) // Orange glow
        _EmissionStrength ("Emission Strength", Range(0, 5)) = 1
        _FlashSpeed ("Flash Speed", Range(0.1, 10)) = 2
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
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _EmissionColor;
            float _EmissionStrength;
            float _FlashSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 albedo = tex2D(_MainTex, i.uv);
                float flash = abs(sin(_Time.y * _FlashSpeed));
                fixed4 emission = flash * _EmissionColor * _EmissionStrength;
                return albedo + emission;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
