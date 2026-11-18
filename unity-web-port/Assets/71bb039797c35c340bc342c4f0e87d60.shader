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
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _SplatterAtlas;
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
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                uint instanceID : SV_InstanceID;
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
                #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGL)
                    InstanceProperties inst = instanceBuffer[v.instanceID];
                    float4x4 pMat = parentBuffer[inst.parentIndex];
                    float3 worldCenter = mul(pMat, float4(inst.pos, 1.0)).xyz;
                    float3 wp = worldCenter + v.vertex.xyz;
                    o.worldPos = wp;
                    o.pos = UnityWorldToClipPos(wp);
                #else
                    o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                    o.pos = UnityObjectToClipPos(v.vertex);
                #endif
                o.uv = v.uv * 0.5;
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
