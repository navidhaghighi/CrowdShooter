Shader "Custom/NeonGateSprite"
{
    Properties
    {
        _GateColor ("Gate Color", Color) = (0, 1, 0, 1)   // Default green
        _EmissionStrength ("Emission Strength", Range(0,10)) = 3
        _Alpha ("Alpha", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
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

            float4 _GateColor;
            float _EmissionStrength;
            float _Alpha;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                // Base color
                half4 col = _GateColor;
                col.a = _Alpha;

                // Emission glow
                half3 emission = _GateColor.rgb * _EmissionStrength;

                return half4(col.rgb + emission, col.a);
            }
            ENDHLSL
        }
    }
}