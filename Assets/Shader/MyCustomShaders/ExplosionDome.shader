Shader "FX/ExplosionDome"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,0.3,0.1,0.5)   // red-orange with alpha
        _EmissionColor ("Emission Color", Color) = (1,1,1,1) // white-hot glow
        _Cutoff ("Dissolve Cutoff", Range(0,1)) = 0.0        // dissolve control
        _MainTex ("Noise Texture", 2D) = "white" {}          // optional dissolve noise
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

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
            float4 _BaseColor;
            float4 _EmissionColor;
            float _Cutoff;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Noise dissolve
                float noise = tex2D(_MainTex, i.uv).r;
                if (noise < _Cutoff) discard;

                // Base + emission
                fixed4 col = _BaseColor;
                col.rgb += _EmissionColor.rgb;

                return col;
            }
            ENDCG
        }
    }
}
