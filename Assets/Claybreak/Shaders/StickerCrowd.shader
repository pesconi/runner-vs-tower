// D42.2 (studio art standard, D42 = A / D45 = B): the crowd, the leader and the victory pieces drawn as "stickers" - one
// camera-facing quad per instance, cut out of an atlas of frames photographed in Blender with the outline and the 2-tone
// shading already in them (Tools/blender/bibopzi_figurinhas.py, packed by Tools/art/bibopzi_atlas.py).
// It reads the kit's instances (ToonInstanceData.hlsl, both routes) exactly as the toon meshes did, so SwarmRenderer,
// CrowdLeader and VictoryShowcase draw it unchanged:
// - position: the instance translation is the feet; the quad stands on it, facing the camera, scaled by the instance's
//   X (width) and Y (height) scale - the hop, the squash and the leader's size still come from the instance;
// - frame: the hop phase (animated layout, motion.y in 0..2pi = two steps) picks one of the run frames; an instance turned
//   toward the camera uses the front row, standing, or cheering with motion.w (hands open);
// - paint: tint.rgb multiplies the neutral body where the mask is red; the accent (the kit's global second paint, or the
//   material's own colour) where it is green.
// Mesh: UV0 = the back-view cell of column 0 of the shape's rows (the front row is the next one down), UV1 = the quad
// corner (0..1). Opaque with alpha test: no sorting, no blending cost for 300 overlapping units.
// STICKER_SILHOUETTE: the leader's rim - the same quad, the alpha widened by _OutlineWidth and painted flat with the tint,
// pushed just behind the body.
Shader "Claybreak/StickerCrowd"
{
    Properties
    {
        _MainTex ("Frames (neutral body and accent)", 2D) = "white" {}
        _MaskTex ("Paint mask (r = body, g = accent, b = ink line and joints)", 2D) = "black" {}
        _LineTint ("How much the ink line and the joints take a dark tone of the paint", Range(0, 1)) = 1
        _AccentColor ("Own accent colour", Color) = (1, 0.769, 0.157, 1)
        _Grid ("Columns, rows, run frames, standing column", Vector) = (10, 8, 8, 8)
        _Cell ("Cell width, cell height (m), feet height in the back cell, in the front cell (0..1)", Vector) = (1, 1.25, 0.2, 0.17)
        _TintGain ("Paint gain (1 / the neutral body value)", Float) = 1.656
        _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
        _OutlineWidth ("Silhouette width (uv)", Float) = 0.004
        _TintColor ("Tint without instances", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest" }

        Pass
        {
            Name "Sticker"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma target 4.5 STUDIOKIT_TOON_BUFFER
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile_local _ STUDIOKIT_TOON_INSTANCES
            #pragma multi_compile _ STUDIOKIT_TOON_BUFFER
            // The layout follows the keyword (ToonInstanceMotion.LayoutOf): its variant must exist in every build.
            #pragma multi_compile_local _ STUDIOKIT_TOON_ANIMATED
            #pragma shader_feature_local _ STICKER_SILHOUETTE
            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nolightprobe nolightmap nolodfade forcemaxcount:256

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.jungledegree.studiokit/Shared/Shaders/ToonInstanceData.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_MaskTex);
            SAMPLER(sampler_MaskTex);
            float4 _StudioKitVinylAccent; // rgb, strength (the kit's second paint: ToonVinylAccent)

            CBUFFER_START(UnityPerMaterial)
                half4 _AccentColor;
                float4 _Grid;
                float4 _Cell;
                half _TintGain;
                half _LineTint;
                half _Cutoff;
                float _OutlineWidth;
                half4 _TintColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 corner : TEXCOORD1;
                uint instanceID : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 tintFog : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                TOON_SETUP_INSTANCE(input);
#if defined(STUDIOKIT_TOON_INSTANCES)
                ToonInstanceData instance = ToonLoadInstance(input.instanceID);
                float3 feet = float3(instance.row0.w, instance.row1.w, instance.row2.w);
                float3 axisX = float3(instance.row0.x, instance.row1.x, instance.row2.x);
                float3 axisY = float3(instance.row0.y, instance.row1.y, instance.row2.y);
                float3 axisZ = float3(instance.row0.z, instance.row1.z, instance.row2.z);
                half3 tint = instance.tint.rgb;
#if defined(STUDIOKIT_TOON_ANIMATED)
                float4 motion = instance.motion;
#else
                float4 motion = 0.0;
#endif
#else
                float4x4 m = GetObjectToWorldMatrix();
                float3 feet = float3(m[0].w, m[1].w, m[2].w);
                float3 axisX = float3(m[0].x, m[1].x, m[2].x);
                float3 axisY = float3(m[0].y, m[1].y, m[2].y);
                float3 axisZ = float3(m[0].z, m[1].z, m[2].z);
                half3 tint = _TintColor.rgb;
                float4 motion = 0.0;
#endif
                float3 cameraRight = UNITY_MATRIX_V[0].xyz;
                float3 cameraUp = UNITY_MATRIX_V[1].xyz;
                float3 cameraForward = -UNITY_MATRIX_V[2].xyz;
                bool front = dot(axisZ, cameraForward) < 0.0;

                // The instance's own up axis, as seen on the screen, turns the sticker: the steering tilt, the dance and
                // the tumble of a unit thrown in the air.
                float3 unitUp = normalize(axisY);
                float2 screenUp = float2(dot(unitUp, cameraRight), dot(unitUp, cameraUp));
                float seen = length(screenUp);
                screenUp = seen > 0.2 ? screenUp / seen : float2(0.0, 1.0);
                float3 up = cameraRight * screenUp.x + cameraUp * screenUp.y;
                float3 right = cameraRight * screenUp.y - cameraUp * screenUp.x;
                float feetV = front ? _Cell.w : _Cell.z;
                float2 local = float2((input.corner.x - 0.5) * _Cell.x * length(axisX), (input.corner.y - feetV) * _Cell.y * length(axisY));
                float3 positionWS = feet + right * local.x + up * local.y;
                output.positionCS = TransformWorldToHClip(positionWS);

                float column = min(floor(motion.y * (_Grid.z / 6.2831853)), _Grid.z - 1.0);
                if (front)
                {
                    column = _Grid.w + step(0.5, motion.w); // standing, or the next column: cheering
                }

                output.uv = input.uv + float2(column / _Grid.x, front ? -1.0 / _Grid.y : 0.0);
                output.tintFog = half4(tint, ComputeFogFactor(output.positionCS.z));
#if defined(STICKER_SILHOUETTE)
                // Just behind the body, so only the widened rim shows.
#if UNITY_REVERSED_Z
                output.positionCS.z -= 0.0006 * output.positionCS.w;
#else
                output.positionCS.z += 0.0006 * output.positionCS.w;
#endif
#endif
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
#if defined(STICKER_SILHOUETTE)
                float2 w = float2(_OutlineWidth, _OutlineWidth * _Grid.y / _Grid.x * 0.8);
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a;
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + float2(w.x, 0.0)).a);
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv - float2(w.x, 0.0)).a);
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + float2(0.0, w.y)).a);
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv - float2(0.0, w.y)).a);
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + w * 0.7).a);
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv - w * 0.7).a);
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + float2(w.x, -w.y) * 0.7).a);
                a = max(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + float2(-w.x, w.y) * 0.7).a);
                clip(a - _Cutoff);
                return half4(MixFog(input.tintFog.rgb, input.tintFog.a), 1.0);
#else
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                clip(color.a - _Cutoff);
                half3 mask = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, input.uv).rgb;
                half3 accent = lerp(_AccentColor.rgb, _StudioKitVinylAccent.rgb, saturate(_StudioKitVinylAccent.a));
                half3 rgb = color.rgb * lerp(half3(1.0, 1.0, 1.0), input.tintFog.rgb * _TintGain, mask.r)
                    * lerp(half3(1.0, 1.0, 1.0), accent * _TintGain, mask.g);
                // The ink line and the joints: a dark tone of the paint instead of a neutral dark (D36: the crowd stays the
                // most saturated thing on screen also when it is 300 small figures, mostly line).
                half luma = dot(color.rgb, half3(0.299, 0.587, 0.114));
                rgb = lerp(rgb, input.tintFog.rgb * (0.42 + luma), mask.b * _LineTint);
                return half4(MixFog(rgb, input.tintFog.a), 1.0);
#endif
            }
            ENDHLSL
        }
    }

    Fallback Off
}
