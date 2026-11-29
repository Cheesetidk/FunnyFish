Shader "ULTRAKILL/Bloodstain_Fallback" {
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
            #pragma multi_compile _ VERTEX_WARPING
            #include "UnityCG.cginc"

            sampler2D _SplatterAtlas;
            sampler2D _DepthBuffer;
            float4 _SplatterAtlas_ST;
            float _VertexWarpScale;
            float _StainWarping;
            float4 _PortalClipPlane;

            struct appdata
            {
                float4 vertex : POSITION;
                float4 normal : NORMAL;
                float2 uv : TEXCOORD0;
                float3 center : TEXCOORD1;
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
                float4 wp = mul(unity_ObjectToWorld, v.vertex);
                o.worldPos = wp.xyz;
                o.viewDepth = -UnityObjectToViewPos(v.vertex).z;
                float4 clipPos = UnityObjectToClipPos(v.vertex);

                #ifdef VERTEX_WARPING
                    float warp = max(_StainWarping, 0.0) * _VertexWarpScale;
                    if (warp > 0.001)
                    {
                        float4 snap = clipPos;
                        snap.xyz = clipPos.xyz / max(clipPos.w, 1e-5);
                        snap.xy = floor(snap.xy * 160.0 + 0.5) / 160.0;
                        clipPos.xyz = snap.xyz * clipPos.w;
                    }
                #endif

                o.pos = clipPos;
                o.screenPos = ComputeScreenPos(clipPos);
                // Bloodsplatter_Atlas 1.png is a 5x1 horizontal sprite strip (160x32).
                float idx = floor(abs(v.normal.w) + 0.5);
                float colIdx = floor(fmod(idx, 5.0) + 0.1);
                o.uv = float2((saturate(v.uv.x) + colIdx) * 0.2, saturate(v.uv.y));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                if (dot(_PortalClipPlane.xyz, _PortalClipPlane.xyz) > 0.0001)
                {
                    clip(-(dot(i.worldPos, _PortalClipPlane.xyz) + _PortalClipPlane.w));
                }

                // ReusableBufferB has no depth attachment; test against _DepthBuffer manually
                // to cull bloodstains occluded by walls or floating off geometry edges.
                float2 screenUV = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                float rawDepth = tex2D(_DepthBuffer, screenUV).r;
                float sceneEyeDepth = LinearEyeDepth(rawDepth);
                if (sceneEyeDepth + 0.08 < i.viewDepth) discard;
                if (sceneEyeDepth - i.viewDepth > 0.45) discard;

                half4 tex = tex2D(_SplatterAtlas, i.uv);
                if (tex.a < 0.05) discard;

                // Atlas packs thickness in G (center=1, rim=0) and edge mask in R/B (1 - G).
                half core = saturate(tex.g);
                half3 bloodCol = lerp(half3(0.62, 0.02, 0.02), half3(0.36, 0.005, 0.005), core);
                return half4(bloodCol, tex.a);
            }
            ENDCG
        }
    }
}
