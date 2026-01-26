Shader "Custom/ShieldEffect"
{
    Properties
    {
        _Color ("Shield Color", Color) = (0.2, 0.8, 1.0, 0.5)
        _NoiseTex ("Energy Swirl", 2D) = "white" {}
        _ScrollSpeed ("Scroll Speed", Float) = 0.5
        _FresnelPower ("Fresnel Power", Float) = 2.0
        _EmissionStrength ("Emission Strength", Float) = 1.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _NoiseTex;
            float4 _Color;
            float _ScrollSpeed;
            float _FresnelPower;
            float _EmissionStrength;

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
                float3 viewDir : TEXCOORD1;
                float3 normal : TEXCOORD2;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv + float2(_ScrollSpeed * _Time.y, 0);
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.viewDir = normalize(_WorldSpaceCameraPos - worldPos);
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float fresnel = pow(1.0 - saturate(dot(i.viewDir, i.normal)), _FresnelPower);
                float4 noise = tex2D(_NoiseTex, i.uv);
                float4 finalColor = _Color;
                finalColor.rgb += (noise.rgb + fresnel) * _EmissionStrength;
                return finalColor;
            }
            ENDCG
        }
    }
}