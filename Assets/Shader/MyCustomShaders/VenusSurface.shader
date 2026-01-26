Shader "Custom/URPVenusSurface_Lit"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _EmissionColor ("Emission Color", Color) = (1,0.5,0,1)
        _ScrollSpeed ("Scroll Speed", Float) = 0.02
        _DistortionStrength ("Distortion Strength", Float) = 0.01
        _GlowSpeed ("Glow Pulse Speed", Float) = 2.0
        _EmissionStrength ("Emission Strength", Float) = 1.0
        _Color ("Albedo Tint", Color) = (1,1,1,1)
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

            // Lighting variants
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT

            // URP shader library
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // Textures (URP style)
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            float4 _MainTex_ST;
            float4 _EmissionColor;
            float4 _Color;
            float _ScrollSpeed;
            float _DistortionStrength;
            float _GlowSpeed;
            float _EmissionStrength;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalOS   : NORMAL;     // optional—if your mesh has normals
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 positionWS  : TEXCOORD1;
                float3 normalWS    : TEXCOORD2;
            };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionWS  = TransformObjectToWorld(v.positionOS.xyz);
                // Use mesh normal if available; otherwise flat up
                float3 nWS    = TransformObjectToWorldNormal(v.normalOS);
                o.normalWS    = (length(nWS) > 0.0001) ? normalize(nWS) : float3(0,1,0);
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv          = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            half3 ComputeEnvironmentLighting(float3 normalWS)
            {
                // Ambient from spherical harmonics (environment lighting)
                // Provided by URP Lighting.hlsl
                return SampleSH(normalWS);
            }

            half4 frag (Varyings i) : SV_Target
            {
                float time = _Time.y;

                // Scrolling + distortion
                float2 uv = i.uv;
                uv.y += time * _ScrollSpeed;

                float2 noiseUV   = i.uv * 0.5 + time * 0.01;
                half  distortion = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, noiseUV).r;
                uv += distortion * _DistortionStrength;

                // Albedo
                half4 baseTex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                half3 albedo  = baseTex.rgb * _Color.rgb;

                // Ambient/environment
                half3 ambient = ComputeEnvironmentLighting(normalize(i.normalWS));

                // Main light (directional)
                Light mainLight = GetMainLight(i.positionWS);
                half  NdotL     = saturate(dot(normalize(i.normalWS), mainLight.direction));
                half3 mainLit   = albedo * mainLight.color * NdotL;

                // Additional lights (point/spot)
                half3 addLit = 0;
                #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                [loop]
                for (uint li = 0; li < count; li++)
                {
                    Light l = GetAdditionalLight(li, i.positionWS);
                    half NdotL2 = saturate(dot(normalize(i.normalWS), l.direction));
                    addLit += albedo * l.color * NdotL2;
                }
                #endif

                // Emission pulse
                half glow     = sin(time * _GlowSpeed) * 0.5h + 0.5h;
                half3 emission = (_EmissionColor.rgb * _EmissionStrength) * glow;

                // Final color: ambient + direct lights + emission
                half3 litColor = ambient * albedo + mainLit + addLit + emission;

                return half4(litColor, 1.0h);
            }
            ENDHLSL
        }
    }
}