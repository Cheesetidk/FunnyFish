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
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ VERTEX_WARPING
            #include "UnityCG.cginc"

            sampler2D _SplatterAtlas;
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
            };

            v2f vert(appdata v)
            {
                v2f o;
                float4 wp = mul(unity_ObjectToWorld, v.vertex);
                o.worldPos = wp.xyz;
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
                float idx = floor(abs(v.normal.w) + 0.5);
                float colIdx = fmod(idx, 2.0);
                float rowIdx = floor(fmod(idx, 4.0) * 0.5);
                o.uv = (v.uv * 0.5) + float2(colIdx * 0.5, rowIdx * 0.5);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                if (dot(_PortalClipPlane.xyz, _PortalClipPlane.xyz) > 0.0001)
                {
                    clip(dot(i.worldPos, _PortalClipPlane.xyz) + _PortalClipPlane.w);
                }
                half4 tex = tex2D(_SplatterAtlas, i.uv);
                if (tex.a < 0.05) discard;
                return half4(0.55 * tex.rgb, tex.a);
            }
            ENDCG
        }
    }
}
