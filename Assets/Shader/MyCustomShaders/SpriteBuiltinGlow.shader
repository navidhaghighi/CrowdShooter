Shader "Custom/AnimatedSpriteOutline"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (1,1,0.5,1)
        _OutlineThickness ("Outline Thickness", Range(0.001, 0.1)) = 0.02
        _PulseSpeed ("Pulse Speed", Range(0,10)) = 2
        _Alpha ("Alpha", Range(0,1)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _OutlineColor;
            float _OutlineThickness;
            float _PulseSpeed;
            float _Alpha;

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

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                fixed4 tex = tex2D(_MainTex, uv);

                // Sample surrounding pixels for outline
                float outline = 0.0;
                float2 offset = float2(_OutlineThickness, 0);
                outline += tex2D(_MainTex, uv + offset).a;
                outline += tex2D(_MainTex, uv - offset).a;
                offset = float2(0, _OutlineThickness);
                outline += tex2D(_MainTex, uv + offset).a;
                outline += tex2D(_MainTex, uv - offset).a;

                outline = saturate(outline - tex.a); // only show outline outside original sprite

                // Animate pulse
                float pulse = 0.5 + 0.5 * sin(_Time.y * _PulseSpeed);

                fixed4 finalColor = tex;
                finalColor.rgb += _OutlineColor.rgb * outline * pulse;
                finalColor.a *= _Alpha;

                return finalColor;
            }
            ENDCG
        }
    }
}
