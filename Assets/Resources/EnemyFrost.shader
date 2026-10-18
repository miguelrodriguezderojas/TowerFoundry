Shader "TowerFoundry/Enemy Frost"
{
    Properties
    {
        _FrostColor ("Frost color", Color) = (0.45, 0.8, 1, 1)
        _CrystalColor ("Crystal color", Color) = (0.9, 0.98, 1, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0
        _PatternScale ("Crystal density", Float) = 24
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Name "Frost"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Offset -1, -1
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _FrostColor;
                half4 _CrystalColor;
                float _Opacity;
                float _PatternScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 surfacePosition : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float CrystalHash(float3 cell)
            {
                return frac(sin(dot(cell, float3(127.1, 311.7, 74.7))) * 43758.5453);
            }

            float FrostNoise(float3 position)
            {
                float3 cell = floor(position);
                float3 blend = frac(position);
                blend = blend * blend * (3 - 2 * blend);
                float bottom = lerp(
                    lerp(CrystalHash(cell), CrystalHash(cell + float3(1, 0, 0)), blend.x),
                    lerp(CrystalHash(cell + float3(0, 1, 0)), CrystalHash(cell + float3(1, 1, 0)), blend.x), blend.y);
                float top = lerp(
                    lerp(CrystalHash(cell + float3(0, 0, 1)), CrystalHash(cell + float3(1, 0, 1)), blend.x),
                    lerp(CrystalHash(cell + float3(0, 1, 1)), CrystalHash(cell + float3(1, 1, 1)), blend.x), blend.y);
                return lerp(bottom, top, blend.z);
            }
            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                // Object space also works on models using tiny palette-texture UV islands.
                output.surfacePosition = input.positionOS.xyz * _PatternScale;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 normal = normalize(input.normalWS);
                float rim = pow(1 - saturate(abs(dot(normal, GetWorldSpaceNormalizeViewDir(input.positionWS)))), 2);
                float crystal = FrostNoise(input.surfacePosition);
                float facet = smoothstep(0.35, 0.75, crystal);
                float fracture = abs(FrostNoise(input.surfacePosition * 0.65) - 0.5);
                float veins = (1 - smoothstep(0.008, 0.035, fracture)) * smoothstep(0.4, 0.65, crystal);
                float coverage = saturate(0.12 + facet * 0.6 + rim * 0.5 + veins * 0.5);
                half3 color = lerp(_FrostColor.rgb, _CrystalColor.rgb, saturate(facet * 0.65 + rim + veins));
                return half4(color, saturate(_Opacity * coverage));
            }
            ENDHLSL
        }
    }
}
