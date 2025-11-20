Shader "Custom/TransparentRimGlow"
{
    Properties
    {
        _MainColor ("Main Color", Color) = (1, 0.3, 0.1, 0.5) // red-orange with alpha
        _RimColor ("Rim Glow Color", Color) = (1, 0.5, 0.2, 1)
        _RimPower ("Rim Glow Intensity", Range(0.5, 8)) = 3
        _Alpha ("Global Alpha", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off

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
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
            };

            fixed4 _MainColor;
            fixed4 _RimColor;
            float _RimPower;
            float _Alpha;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(_WorldSpaceCameraPos - worldPos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float rim = 1.0 - saturate(dot(i.viewDir, normalize(i.worldNormal)));
                rim = pow(rim, _RimPower);

                fixed4 col = _MainColor;
                col.rgb += _RimColor.rgb * rim;
                col.a *= _Alpha;

                return col;
            }
            ENDCG
        }
    }
}
