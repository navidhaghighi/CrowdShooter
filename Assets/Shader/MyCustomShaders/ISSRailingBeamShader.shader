Shader "Custom/EnergyBarrier"
{
    Properties
    {
        _MainColor ("Beam Color", Color) = (0, 1, 1, 1)
        _InsetHeight ("Inset Height", Range(0,1)) = 0.15
        _Alpha ("Beam Alpha", Range(0,1)) = 0.4
        _PulseSpeed ("Pulse Speed", Range(0,10)) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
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

            float4 _MainColor;
            float _InsetHeight;
            float _Alpha;
            float _PulseSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Pulse factor
                float pulse = 0.5 + 0.5 * sin(_Time.y * _PulseSpeed);

                // Default translucent beam
                float alpha = _Alpha * pulse;

                // Opaque insets at top and bottom
                if (i.uv.y < _InsetHeight || i.uv.y > 1.0 - _InsetHeight)
                {
                    alpha = 1.0; // fully opaque
                }

                return fixed4(_MainColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
}