// The crowd leader's outline (universo-bibopzi, 2026-11-29: the leader is told from the crowd by its size and an outline
// in the world's accent, not by a crown). LOCAL TO THIS GAME, drawn by Claybreak.CrowdLeader only.
// Technique: an inverted hull. The leader's body is drawn a second time from a copy of its mesh whose normals are smoothed
// across hard edges (LeaderArt.OutlineMesh: no crack at a seam), each vertex pushed out along its normal IN SCREEN SPACE
// by _OutlineWidth (a share of the screen height), only the back faces kept (Cull Front) and painted one flat color, unlit.
// The body's own front faces hide the inside, so only a rim of constant thickness stays around the silhouette, the same
// on a near or far leader and on any phone resolution.
// It reads the instance the body was drawn with (the kit's ToonInstanceData.hlsl, both routes: buffer and blocks of 256)
// and moves the spring, hands and key like the body (ToonVinylMotion.hlsl, the animated layout); the motion parameters
// (_VinylSpring, _VinylHands, _VinylKeyAxis, _VinylKeyPivot) are copied from the crowd material by LeaderArt.
// Cost: one more instanced draw of one instance (3-5 thousand triangles), no lighting, no texture.
Shader "Claybreak/LeaderOutline"
{
    Properties
    {
        _OutlineColor ("Outline color (sRGB; the instance tint wins when instanced)", Color) = (1, 0.85, 0.2, 1)
        _OutlineWidth ("Width (share of the screen height)", Range(0, 0.02)) = 0.004
        _VinylMotion ("Motion without instances (face cell, hop phase, hop speed, hands open)", Vector) = (0, 0, 0, 0)
        _VinylSpring ("Spring (bend xyz, lag s)", Vector) = (0, -0.12, -0.1, 0.07)
        _VinylHands ("Hands (swing, open out, open up)", Vector) = (0.04, 0.12, 0.1, 0)
        _VinylKeyAxis ("Spin axis (xyz, turns per hop cycle)", Vector) = (0, 0, 1, 1)
        _VinylKeyPivot ("Spin pivot", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "LeaderOutline"
            Tags { "LightMode" = "UniversalForward" }
            Cull Front
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma target 4.5 STUDIOKIT_TOON_BUFFER
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ STUDIOKIT_TOON_INSTANCES
            #pragma multi_compile _ STUDIOKIT_TOON_BUFFER
            // The layout follows the keyword (ToonInstanceMotion.LayoutOf): its variant must exist in every build.
            #pragma multi_compile_local _ STUDIOKIT_TOON_ANIMATED
            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nolightprobe nolightmap nolodfade forcemaxcount:256

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.jungledegree.studiokit/Shared/Shaders/ToonInstanceData.hlsl"
            #include "Packages/com.jungledegree.studiokit/Shared/Shaders/ToonVinylMotion.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineWidth;
                float4 _VinylMotion;
                float4 _VinylSpring;
                float4 _VinylHands;
                float4 _VinylKeyAxis;
                float4 _VinylKeyPivot;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            #if defined(STUDIOKIT_TOON_ANIMATED)
                float4 marks : TEXCOORD1; // x spring weight, y hand side, z spin weight, w face mask
            #endif
                uint instanceID : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 color : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionOS = input.positionOS.xyz;
                float3 normalOS = input.normalOS;
                float3 positionWS;
                float3 normalWS;
            #if defined(STUDIOKIT_TOON_INSTANCES)
                TOON_SETUP_INSTANCE(input);
                ToonInstanceData instance = ToonLoadInstance(input.instanceID);
            #endif
            #if defined(STUDIOKIT_TOON_ANIMATED)
            #if defined(STUDIOKIT_TOON_INSTANCES)
                float4 motion = instance.motion;
            #else
                float4 motion = _VinylMotion;
            #endif
                positionOS = ToonDeform(positionOS, normalOS, input.marks, motion, _VinylSpring, _VinylHands, _VinylKeyAxis,
                    _VinylKeyPivot.xyz);
            #endif
            #if defined(STUDIOKIT_TOON_INSTANCES)
                positionWS = ToonInstancePosition(instance, positionOS);
                normalWS = ToonInstanceNormal(instance, normalOS);
                output.color = instance.tint.rgb; // linear, written by the owner
            #else
                positionWS = TransformObjectToWorld(positionOS);
                normalWS = TransformObjectToWorldNormal(normalOS);
                output.color = _OutlineColor.rgb;
            #if !defined(UNITY_COLORSPACE_GAMMA)
                output.color = SRGBToLinear(output.color);
            #endif
            #endif
                float4 positionCS = TransformWorldToHClip(positionWS);
                // The normal's direction on screen; a normal facing the camera has none, and the vertex stays (no NaN).
                float2 onScreen = mul((float3x3)GetWorldToHClipMatrix(), normalWS).xy;
                float lengthSq = dot(onScreen, onScreen);
                onScreen = lengthSq > 1e-8 ? onScreen * rsqrt(lengthSq) : float2(0.0, 0.0);
                // Clip space spans 2 units across the screen height: width x 2 x w keeps it a share of the height at any
                // depth; x is squeezed by the aspect ratio so the rim is as thick across as up and down.
                float aspect = _ScreenParams.y / max(_ScreenParams.x, 1.0);
                positionCS.xy += onScreen * float2(aspect, 1.0) * (_OutlineWidth * 2.0 * positionCS.w);
                output.positionCS = positionCS;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return half4(input.color, 1.0h);
            }
            ENDHLSL
        }
    }
}
