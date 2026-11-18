Shader "ULTRAKILL/Oilstain_Fallback" {
	Properties {
		_SplatterAtlas ("Atlas", 2D) = "white" {}
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
	}
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        ZWrite Off
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _SplatterAtlas;
            float _VertexWarpScale;
            float4 _PortalClipPlane;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _Index)
                UNITY_DEFINE_INSTANCED_PROP(float, _ClipToSurface)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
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
                UNITY_SETUP_INSTANCE_ID(v);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityObjectToClipPos(v.vertex);
                float idx = UNITY_ACCESS_INSTANCED_PROP(Props, _Index);
                float colIdx = fmod(idx, 2.0);
                float rowIdx = floor(fmod(idx, 4.0) * 0.5);
                o.uv = v.uv * 0.5 + float2(colIdx * 0.5, rowIdx * 0.5);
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
                half3 irid = 0.5 + 0.5 * cos(i.worldPos.x * 3.0 + i.worldPos.z * 3.0 + half3(0.0, 2.1, 4.2));
                half3 oilCol = lerp(half3(0.04, 0.04, 0.05), irid * 0.25, 0.35);
                return half4(oilCol, tex.a * 0.92);
            }
            ENDCG
        }
    }
}
