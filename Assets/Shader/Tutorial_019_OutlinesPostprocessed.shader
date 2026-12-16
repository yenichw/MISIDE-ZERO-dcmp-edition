Shader "Tutorial/019_OutlinesPostprocessed" {
    Properties {
        [HideInInspector] _MainTex ("Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Vector) = (0,0,0,1)
        _NormalMult ("Normal Outline Multiplier", Range(0, 4)) = 1
        _NormalBias ("Normal Outline Bias", Range(1, 4)) = 1
        _DepthMult ("Depth Outline Multiplier", Range(0, 4)) = 1
        _DepthBias ("Depth Outline Bias", Range(1, 4)) = 1
        _BumpMap ("Normal Map", 2D) = "bump" {}
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Opaque" "IgnoreProjector"="True" }
        Pass {
            ZTest Always Cull Off ZWrite Off
            Fog { Mode off }
            Offset -1, -1

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
            };

            v2f vert (appdata_base v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            sampler2D _MainTex;
            sampler2D _CameraDepthTexture;
            sampler2D _CameraNormalsTexture;
            sampler2D _BumpMap;
            float4 _OutlineColor;
            float _NormalMult;
            float _NormalBias;
            float _DepthMult;
            float _DepthBias;

            float SampleDepth(float2 uv) {
                return Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, uv));
            }

            float3 SampleCameraNormal(float2 uv) {
                return tex2D(_CameraNormalsTexture, uv).rgb * 2.0 - 1.0;
            }

            void AccumulateNeighbor(float2 uv, float centerDepth, float3 centerNormal,
                inout float depthSum, inout float normalSum) {
                float neighborDepth = SampleDepth(uv);
                depthSum += abs(centerDepth - neighborDepth);
                float3 neighborNormal = SampleCameraNormal(uv);
                normalSum += 1.0 - saturate(dot(centerNormal, neighborNormal));
            }

            fixed4 frag (v2f i) : SV_Target {
                // Sample the main texture
                fixed4 originalColor = tex2D(_MainTex, i.uv);

                // Sample depth at current pixel
                float centerDepth = SampleDepth(i.uv);
                float3 centerNormal = SampleCameraNormal(i.uv);

                // Compute pixel size in texture coordinates
                float2 px = float2(1.0 / _ScreenParams.x, 1.0 / _ScreenParams.y);

                // Accumulate depth and normal differences over 8 neighbors
                float depthSum = 0;
                float normalSum = 0;
                AccumulateNeighbor(clamp(i.uv + float2(-px.x, 0), 0, 1), centerDepth, centerNormal, depthSum, normalSum);
                AccumulateNeighbor(clamp(i.uv + float2( px.x, 0), 0, 1), centerDepth, centerNormal, depthSum, normalSum);
                AccumulateNeighbor(clamp(i.uv + float2(0, -px.y), 0, 1), centerDepth, centerNormal, depthSum, normalSum);
                AccumulateNeighbor(clamp(i.uv + float2(0,  px.y), 0, 1), centerDepth, centerNormal, depthSum, normalSum);
                AccumulateNeighbor(clamp(i.uv + float2(-px.x, -px.y), 0, 1), centerDepth, centerNormal, depthSum, normalSum);
                AccumulateNeighbor(clamp(i.uv + float2(-px.x,  px.y), 0, 1), centerDepth, centerNormal, depthSum, normalSum);
                AccumulateNeighbor(clamp(i.uv + float2( px.x, -px.y), 0, 1), centerDepth, centerNormal, depthSum, normalSum);
                AccumulateNeighbor(clamp(i.uv + float2( px.x,  px.y), 0, 1), centerDepth, centerNormal, depthSum, normalSum);

                // Compute average differences
                float averageDepthDiff = depthSum / 8;
                float averageNormalDiff = normalSum / 8;

                // Weight the differences
                float weightedDepthDiff = averageDepthDiff * _DepthMult;
                float weightedNormalDiff = averageNormalDiff * _NormalMult;

                // Decide if it's an edge based on weighted depth and normal differences and their biases
                if (weightedDepthDiff > _DepthBias || weightedNormalDiff > _NormalBias) {
                    return _OutlineColor;
                } else {
                    return originalColor;
                }
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
