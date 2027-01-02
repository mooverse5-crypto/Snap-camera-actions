Shader "RunwayRaid/Gloss"
{
    Properties
    {
        _BaseColor ("Base", Color) = (0.005,0.005,0.005,1)
        _ShineColor ("Shine", Color) = (1,0.75,0.25,1)
        _Gloss ("Highlight tightness", Range(4,200)) = 60
        _Rim ("Edge glow", Range(0,2)) = 0.5
        _Sweep ("Moving shimmer", Range(0,2)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor, _ShineColor;
            float _Gloss, _Rim, _Sweep;
            CBUFFER_END

            struct A { float4 pos : POSITION; float3 n : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 pos : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };

            V vert (A i)
            {
                V o;
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = TransformObjectToWorld(i.pos.xyz);
                o.pos = TransformWorldToHClip(o.w);
                o.n = TransformObjectToWorldNormal(i.n);
                return o;
            }

            half4 frag (V i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 n = normalize(i.n);
                float3 v = normalize(GetWorldSpaceViewDir(i.w));
                float3 r = reflect(-v, n);
                float spot = pow(saturate(dot(r, normalize(float3(0.4, 0.8, -0.3)))), _Gloss)
                           + pow(saturate(dot(r, normalize(float3(-0.7, 0.3, 0.6)))), _Gloss);
                float rim = pow(1 - saturate(dot(n, v)), 3) * _Rim;
                float wave = pow(saturate(sin((i.w.x + i.w.y) * 3 - _Time.y * 2)), 12) * _Sweep;
                return half4(_BaseColor.rgb + _ShineColor.rgb * (spot + rim + wave), 1);
            }
            ENDHLSL
        }
    }
}
