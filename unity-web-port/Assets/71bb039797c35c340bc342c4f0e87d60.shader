Shader "ULTRAKILL/Bloodstain_ProceduralInstancing" {
	Properties {
		_SplatterAtlas ("Atlas", 2D) = "white" {}
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
	}
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _SplatterAtlas;
            sampler2D _DepthBuffer;
            float _VertexWarpScale;
            float4 _PortalClipPlane;

            #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGL)
            struct InstanceProperties
            {
                float3 pos;
                int parentIndex;
                float3 norm;
                int clipState;
            };
            StructuredBuffer<InstanceProperties> instanceBuffer;
            StructuredBuffer<float4x4> parentBuffer;
            #endif

            struct appdata
            {
                float4 vertex : POSITION;
                float4 normal : NORMAL;
                float2 uv : TEXCOORD0;
                uint instanceID : SV_InstanceID;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float4 screenPos : TEXCOORD2;
                float viewDepth : TEXCOORD3;
            };

            v2f vert(appdata v)
            {
                v2f o;
                float colIdx = 0.0;
                #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGL)
                    InstanceProperties inst = instanceBuffer[v.instanceID];
                    float4x4 pMat = parentBuffer[inst.parentIndex];
                    float3 worldCenter = mul(pMat, float4(inst.pos, 1.0)).xyz;
                    float3 wp = worldCenter + v.vertex.xyz;
                    o.worldPos = wp;
                    o.viewDepth = -mul(UNITY_MATRIX_V, float4(wp, 1.0)).z;
                    o.pos = UnityWorldToClipPos(wp);
                    colIdx = floor(fmod((float)v.instanceID, 5.0) + 0.1);
                #else
                    o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                    o.viewDepth = -UnityObjectToViewPos(v.vertex).z;
                    o.pos = UnityObjectToClipPos(v.vertex);
                    float idx = floor(abs(v.normal.w) + 0.5);
                    colIdx = floor(fmod(idx, 5.0) + 0.1);
                #endif
                o.screenPos = ComputeScreenPos(o.pos);
                o.uv = float2((saturate(v.uv.x) + colIdx) * 0.2, saturate(v.uv.y));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                if (dot(_PortalClipPlane.xyz, _PortalClipPlane.xyz) > 0.0001)
                {
                    clip(-(dot(i.worldPos, _PortalClipPlane.xyz) + _PortalClipPlane.w));
                }

                float2 screenUV = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                float rawDepth = tex2D(_DepthBuffer, screenUV).r;
                float sceneEyeDepth = LinearEyeDepth(rawDepth);
                if (sceneEyeDepth + 0.08 < i.viewDepth) discard;
                if (sceneEyeDepth - i.viewDepth > 0.45) discard;

                half4 tex = tex2D(_SplatterAtlas, i.uv);
                if (tex.a < 0.05) discard;
                half core = saturate(tex.g);
                half3 bloodCol = lerp(half3(0.62, 0.02, 0.02), half3(0.36, 0.005, 0.005), core);
                return half4(bloodCol, tex.a);
            }
            ENDCG
        }
    }
}
