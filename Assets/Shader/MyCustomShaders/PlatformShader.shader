Shader "Custom/URP_PlatformRoad"
{
    Properties
    {
        // Core textures
        _BaseMap     ("Base Color", 2D) = "white" {}
        _NormalMap   ("Normal Map", 2D) = "bump" {}
        _OverlayMap  ("Overlay Mask", 2D) = "white" {}
        _EmissionMap ("Emission Map", 2D) = "black" {}

        // Detail texture
        _DetailMap       ("Detail Map", 2D) = "gray" {}
        _DetailStrength  ("Detail Strength", Range(0,1)) = 0.35

        // Controls
        _BaseColor        ("Base Tint", Color) = (1,1,1,1)
        _EmissionColor    ("Emission Tint", Color) = (0.2,0.6,1,1)
        _EmissionStrength ("Emission Strength", Range(0,5)) = 1.0
        _OverlayStrength  ("Overlay Strength", Range(0,1)) = 0.5
        _PlanetID         ("Planet ID", Range(0,4)) = 0 // 0=Moon,1=Mars,2=Venus,3=Ice,4=Lava
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
            };

            // Textures & samplers
            TEXTURE2D(_BaseMap);      SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NormalMap);    SAMPLER(sampler_NormalMap);
            TEXTURE2D(_OverlayMap);   SAMPLER(sampler_OverlayMap);
            TEXTURE2D(_EmissionMap);  SAMPLER(sampler_EmissionMap);
            TEXTURE2D(_DetailMap);    SAMPLER(sampler_DetailMap);

            // ST (tiling/offset) — Unity auto-populates these
            float4 _BaseMap_ST;
            float4 _NormalMap_ST;
            float4 _OverlayMap_ST;
            float4 _EmissionMap_ST;
            float4 _DetailMap_ST;

            // Controls
            float4 _BaseColor;
            float4 _EmissionColor;
            float  _EmissionStrength;
            float  _OverlayStrength;
            float  _DetailStrength;
            int    _PlanetID;

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            float4 frag (Varyings i) : SV_Target
            {
                // Apply tiling/offset to UVs for each texture
                float2 uvBase     = TRANSFORM_TEX(i.uv, _BaseMap);
                float2 uvNormal   = TRANSFORM_TEX(i.uv, _NormalMap);
                float2 uvOverlay  = TRANSFORM_TEX(i.uv, _OverlayMap);
                float2 uvEmission = TRANSFORM_TEX(i.uv, _EmissionMap);
                float2 uvDetail   = TRANSFORM_TEX(i.uv, _DetailMap);

                // Base albedo
                float4 baseTex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uvBase) * _BaseColor;

                // Detail (grain overlay)
                float3 detailTex = SAMPLE_TEXTURE2D(_DetailMap, sampler_DetailMap, uvDetail).rgb;
                baseTex.rgb = lerp(baseTex.rgb, baseTex.rgb * detailTex, _DetailStrength);

                // Normal
                float3 normalTex = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, uvNormal));
                float3 normalWS = normalize(i.normalWS + normalTex);

                // Overlay
                float overlay = SAMPLE_TEXTURE2D(_OverlayMap, sampler_OverlayMap, uvOverlay).r;
                baseTex.rgb = lerp(baseTex.rgb, baseTex.rgb * (1.0 - overlay), _OverlayStrength);

                // Emission
                float emissionMask = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, uvEmission).r;
                float3 emission = _EmissionColor.rgb * emissionMask * _EmissionStrength;

                // Planet-specific tint
                if (_PlanetID == 1) baseTex.rgb *= float3(1.2, 0.6, 0.4); // Mars
                if (_PlanetID == 2) baseTex.rgb *= float3(0.8, 1.0, 0.6); // Venus
                if (_PlanetID == 3) baseTex.rgb *= float3(0.6, 0.8, 1.2); // Ice
                if (_PlanetID == 4) baseTex.rgb *= float3(1.0, 0.5, 0.3); // Lava

                // Lighting
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(normalWS, mainLight.direction));
                float3 litColor = baseTex.rgb * mainLight.color * NdotL;

                return float4(litColor + emission, baseTex.a);
            }
            ENDHLSL
        }
    }
}