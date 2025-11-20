Shader "Custom/StylizedWagon"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 0, 0, 1) // Solid red
        _RimColor ("Rim Color", Color) = (1, 1, 1, 1)   // White rim light
        _RimPower ("Rim Power", Range(1, 10)) = 3
        _EmissionColor ("Emission Color", Color) = (1, 0.5, 0, 1) // Optional FX glow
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
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
            };

            fixed4 _BaseColor;
            fixed4 _RimColor;
            float _RimPower;
            fixed4 _EmissionColor;
            float _EmissionStrength;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(_WorldSpaceCameraPos - mul(unity_ObjectToWorld, v.vertex).xyz);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float rim = pow(1.0 - saturate(dot(i.viewDir, i.worldNormal)), _RimPower);
                fixed4 rimLight = rim * _RimColor;
                fixed4 emission = _EmissionColor * _EmissionStrength;
                return _BaseColor + rimLight + emission;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
