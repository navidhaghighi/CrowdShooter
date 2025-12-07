Shader "Custom/FlatOcean"
{
    Properties {
        _Color ("Color", Color) = (0, 1, 1, 1)
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
            };

            struct v2f {
                float4 pos : SV_POSITION;
            };

            fixed4 _Color;

            v2f vert (appdata v) {
                v.vertex.y += sin(v.vertex.x * 2 + _Time.y * 2) * 0.2;
                v.vertex.y += sin(v.vertex.z * 2 + _Time.y * 2) * 0.2;
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                return _Color;
            }
            ENDCG
        }
    }
}
