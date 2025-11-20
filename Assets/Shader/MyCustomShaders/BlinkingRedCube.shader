Shader "Custom/BlinkingRedCube"
{
    Properties
    {
        _Color ("Base Color", Color) = (0.2, 0, 0, 1)
        _EmissionColor ("Emission Color", Color) = (1, 0, 0, 1)
        _EmissionStrength ("Emission Strength", Range(0, 5)) = 2
        _BlinkSpeed ("Blink Speed", Range(0.1, 10)) = 2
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
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            fixed4 _Color;
            fixed4 _EmissionColor;
            float _EmissionStrength;
            float _BlinkSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float blink = abs(sin(_Time.y * _BlinkSpeed));
                fixed4 emission = blink * _EmissionColor * _EmissionStrength;
                return _Color + emission;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
