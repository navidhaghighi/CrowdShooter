Shader "Custom/WagonFlash"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _FlashColor ("Flash Color", Color) = (1,0,0,1)
        _FlashIntensity ("Flash Intensity", Float) = 1.0
        _FlashSpeed ("Flash Speed", Float) = 5.0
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
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _BaseColor;
            float4 _FlashColor;
            float _FlashIntensity;
            float _FlashSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float flicker = abs(sin(_Time.y * _FlashSpeed));
                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed4 flash = lerp(_BaseColor, _FlashColor, flicker * _FlashIntensity);
                return tex * flash;
            }
            ENDCG
        }
    }
}
