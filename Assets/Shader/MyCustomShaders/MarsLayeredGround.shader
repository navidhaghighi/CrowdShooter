Shader "Custom/URPMarsLayeredGround"
{
    Properties
    {
        _BaseTex         ("Base Texture", 2D) = "white" {}
        _DustTex         ("Dust Overlay", 2D) = "white" {}
        _ShadowTex       ("Shadow Mask", 2D) = "white" {}
        _EmissionTex     ("Emission Mask", 2D) = "white" {}
        _EmissionColor   ("Emission Color", Color) = (1, 0.5, 0, 1)
        _DustScrollSpeed ("Dust Scroll Speed", Float) = 0.01
        _EmissionStrength("Emission Strength", Float) = 1.0
        _Color           ("Albedo Tint", Color) = (1,1,1,1)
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

            // URP lighting variants
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT

            // URP includes
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // Textures
            TEXTURE2D(_BaseTex);     SAMPLER(sampler_BaseTex);
            TEXTURE2D(_DustTex);     SAMPLER(sampler_DustTex);
            TEXTURE2D(_ShadowTex);   SAMPLER(sampler_ShadowTex);
            TEXTURE2D(_EmissionTex); SAMPLER(sampler_EmissionTex);

            float4 _BaseTex_ST;
            float4 _DustTex_ST;
            float4 _ShadowTex_ST;
            float4 _EmissionTex_ST;

            float4 _EmissionColor;
            float4 _Color;
            float  _DustScrollSpeed;
            float  _EmissionStrength;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uvBase      : TEXCOORD0;
                float2 uvDust      : TEXCOORD1;
                float2 uvShadow    : TEXCOORD2;
                float2 uvEmission  : TEXCOORD3;
                float3 positionWS  : TEXCOORD4;
                float3 normalWS    : TEXCOORD5;
            };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionWS  = TransformObjectToWorld(v.positionOS.xyz);
                float3 nWS    = TransformObjectToWorldNormal(v.normalOS);
                o.normalWS    = (length(nWS) > 0.0001) ? normalize(nWS) : float3(0,1,0);
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);

                o.uvBase      = TRANSFORM_TEX(v.uv, _BaseTex);
                o.uvDust      = TRANSFORM_TEX(v.uv, _DustTex);
                o.uvShadow    = TRANSFORM_TEX(v.uv, _ShadowTex);
                o.uvEmission  = TRANSFORM_TEX(v.uv, _EmissionTex);
                return o;
            }

            // Ambient/environment lighting via spherical harmonics
            half3 ComputeAmbient(half3 albedo, float3 normalWS)
            {
                half3 sh = SampleSH(normalWS);
                return sh * albedo;
            }

            // Main directional light (parameterless for stability across URP versions)
            half3 ComputeMainLight(half3 albedo, float3 normalWS)
            {
                Light mainLight = GetMainLight();
                half  NdotL     = saturate(dot(normalize(normalWS), mainLight.direction));
                return albedo * mainLight.color * NdotL;
            }

            // Additional lights (point/spot)
            half3 ComputeAdditionalLights(half3 albedo, float3 normalWS, float3 positionWS)
            {
                half3 sum = 0;
                #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                [loop]
                for (uint li = 0; li < count; li++)
                {
                    Light l = GetAdditionalLight(li, positionWS);
                    half NdotL = saturate(dot(normalize(normalWS), l.direction));
                    sum += albedo * l.color * NdotL;
                }
                #endif
                return sum;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float time = _Time.y;

                // Scroll dust UV
                float2 dustUV = i.uvDust;
                dustUV.y += time * _DustScrollSpeed;

                // Sample textures
                half3 baseCol      = SAMPLE_TEXTURE2D(_BaseTex, sampler_BaseTex, i.uvBase).rgb * _Color.rgb;
                half  dustMask     = SAMPLE_TEXTURE2D(_DustTex, sampler_DustTex, dustUV).r;
                half  shadowMask   = SAMPLE_TEXTURE2D(_ShadowTex, sampler_ShadowTex, i.uvShadow).r;
                half  emissionMask = SAMPLE_TEXTURE2D(_EmissionTex, sampler_EmissionTex, i.uvEmission).r;

                // Blend layers (tune weights to taste)
                half3 dusted    = baseCol * lerp(1.0h, dustMask, 0.5h);   // soften dust influence
                half3 shadowed  = dusted  * lerp(1.0h, shadowMask, 0.6h); // deepen mounds
                half3 emission  = _EmissionColor.rgb * emissionMask * _EmissionStrength;

                // Lighting
                half3 ambient   = ComputeAmbient(shadowed, i.normalWS);
                half3 mainLit   = ComputeMainLight(shadowed, i.normalWS);
                half3 addLit    = ComputeAdditionalLights(shadowed, i.normalWS, i.positionWS);

                half3 litColor  = ambient + mainLit + addLit + emission;

                return half4(litColor, 1.0h);
            }
            ENDHLSL
        }
    }
}