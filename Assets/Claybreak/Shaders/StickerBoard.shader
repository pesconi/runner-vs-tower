// D42.3 (D43 = A + X): a big standing sticker - the Scrap King at the end of the track. One quad per state, cut out of a
// sheet photographed in Blender with the outline and the 2-tone shading in it (Tools/blender/rei_sucata.py, packed by
// Tools/art/rei_atlas.py). Unlit, opaque with alpha test (it writes depth: the flyers and the giant sort against it for
// free), fogged like everything else. _Flash whitens it for the frame of a hit.
Shader "Claybreak/StickerBoard"
{
    Properties
    {
        _MainTex ("Sheet", 2D) = "white" {}
        _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
        _Flash ("White flash", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest" }

        Pass
        {
            Name "Board"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half _Cutoff;
                half _Flash;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half fog : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.fog = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                clip(color.a - _Cutoff);
                half3 rgb = lerp(color.rgb, half3(1.0, 1.0, 1.0), _Flash);
                return half4(MixFog(rgb, input.fog), 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
