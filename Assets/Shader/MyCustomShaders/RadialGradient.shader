Shader "Custom/RadialGradient"
{
    Properties
    {
        _InnerColor ("Inner Color", Color) = (1, 0.5, 0, 1)   // Orange
        _OuterColor ("Outer Color", Color) = (0.1, 0, 0, 1)   // Dark Red
        _Radius ("Gradient Radius", Range(0.1, 1)) = 0.5
        _Alpha ("Alpha", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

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

            fixed4 _InnerColor;
            fixed4 _OuterColor;
            float _Radius;
            float _Alpha;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 center = float2(0.5, 0.5);
                float dist = distance(i.uv, center);
                float t = saturate(dist / _Radius);
                fixed4 col = lerp(_InnerColor, _OuterColor, t);
                col.a *= _Alpha;
                return col;
            }
            ENDCG
        }
    }
}
