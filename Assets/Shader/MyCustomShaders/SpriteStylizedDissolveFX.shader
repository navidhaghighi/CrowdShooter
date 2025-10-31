Shader "Custom/SpriteStylizedDissolveFX"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _DissolveAmount ("Dissolve Amount", Range(0,1)) = 0
        _EdgeColor ("Edge Color", Color) = (1,0.5,0,1)
        _EdgeWidth ("Edge Width", Range(0,1)) = 0.1
        _GlowIntensity ("Glow Intensity", Range(0,5)) = 2
        _DistortStrength ("Distortion Strength", Range(0,0.1)) = 0.03
        _NoiseScrollSpeed ("Noise Scroll Speed", Range(0,2)) = 0.5
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _MainTex_ST;
            float _DissolveAmount;
            float4 _EdgeColor;
            float _EdgeWidth;
            float _GlowIntensity;
            float _DistortStrength;
            float _NoiseScrollSpeed;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Animate noise
                float2 noiseUV = i.uv * 5.0 + float2(_Time.y * _NoiseScrollSpeed, 0.0);
                float noise = tex2D(_NoiseTex, noiseUV).r;

                // Vertical dissolve gradient
                float verticalFactor = i.uv.y;
                float dissolve = noise + verticalFactor;

                // Edge glow pulse
                float edge = smoothstep(_DissolveAmount - _EdgeWidth, _DissolveAmount, dissolve);
                float pulse = abs(sin(_Time.y * 10.0));
                float glow = (1.0 - edge) * _GlowIntensity * pulse;

                // UV distortion
                float2 distortion = (tex2D(_NoiseTex, i.uv * 10.0).rg - 0.5) * _DistortStrength * (1.0 - _DissolveAmount);
                float2 distortedUV = i.uv + distortion;

                // Final color
                fixed4 col = tex2D(_MainTex, distortedUV);
                col.rgb += _EdgeColor.rgb * glow;
                col.a *= edge;

                // Clip invisible pixels
                if (dissolve < _DissolveAmount)
                    discard;

                return col;
            }
            ENDCG
        }
    }
}
