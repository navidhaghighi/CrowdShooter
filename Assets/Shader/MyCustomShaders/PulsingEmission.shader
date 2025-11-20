Shader "Custom/PulsingEmission"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _EmissionColor ("Emission Color", Color) = (0,1,1,1)
        _PulseSpeed ("Pulse Speed", Range(0.1,10)) = 2
        _EmissionIntensity ("Emission Intensity", Range(0,5)) = 1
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
            fixed4 _EmissionColor;
            float _PulseSpeed;
            float _EmissionIntensity;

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
                // Rim glow factor (optional, for gates)
                float rim = 1.0 - saturate(dot(i.viewDir, i.worldNormal));

                // Pulse factor using time
                float pulse = (sin(_Time.y * _PulseSpeed) * 0.5 + 0.5); // 0 → 1 oscillation

                // Final emission
                fixed3 emission = _EmissionColor.rgb * (_EmissionIntensity * pulse);

                return _BaseColor + fixed4(emission, 1.0) * rim;
            }
            ENDCG
        }
    }
}
