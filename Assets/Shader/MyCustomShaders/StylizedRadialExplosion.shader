Shader "Custom/StylizedRadialExplosionV2"
{
    Properties
    {
        _InnerColor ("Inner Color", Color) = (1, 1, 1, 1)
        _OuterColor ("Outer Color", Color) = (1, 0.3, 0.1, 1)
        _Radius     ("Radius", Range(0.0, 2.0)) = 0.5
        _Softness   ("Edge Softness", Range(0.001, 0.5)) = 0.1
        _Alpha      ("Alpha", Range(0, 1)) = 1
        _RimBoost   ("Rim Boost", Range(0, 3)) = 1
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
            float  _Radius;
            float  _Softness;
            float  _Alpha;
            float  _RimBoost;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                // center UVs to (0,0), range roughly [-1,1]
                o.uv = v.uv * 2.0 - 1.0;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float dist = length(i.uv);

                // Soft inside mask: 1 inside, 0 outside, with soft edge
                // As _Radius shrinks, the visible area shrinks but stays bright.
                float edgeStart = _Radius;
                float edgeEnd   = _Radius + _Softness;
                float insideMask = 1.0 - saturate(smoothstep(edgeStart, edgeEnd, dist));

                // Rim: highlight near edge for readability
                float rim = saturate(smoothstep(_Radius - _Softness, _Radius, dist));
                rim = pow(rim, 2.0) * _RimBoost;

                // Color blend from center to edge
                fixed4 col = lerp(_InnerColor, _OuterColor, saturate(dist / max(_Radius, 0.0001)));
                col.rgb += rim * _OuterColor.rgb * 0.35; // subtle rim glow

                // Final alpha: inside area visible, rim adds a little glow
                col.a = saturate(insideMask + rim * 0.25) * _Alpha;

                return col;
            }
            ENDCG
        }
    }
}
