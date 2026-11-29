Shader "Hidden/PortalOcclusionDownample" {
	Properties {
	}
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"

            sampler2D_float _PortalOcclusionData;
            float4 _PortalOcclusionData_TexelSize;

            struct appdata { uint vid : SV_VertexID; };
            struct v2f { float4 pos : SV_POSITION; float4 screenPos : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                float2 uv = float2((v.vid << 1) & 2, v.vid & 2);
                o.pos = float4(uv * 2.0 - 1.0, 0.0, 1.0);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                float2 ts = (_PortalOcclusionData_TexelSize.x > 0.0) ? _PortalOcclusionData_TexelSize.xy : (1.0 / _ScreenParams.xy);

                float4 s0 = tex2D(_PortalOcclusionData, uv + ts * float2(-0.5, -0.5));
                float4 s1 = tex2D(_PortalOcclusionData, uv + ts * float2( 0.5, -0.5));
                float4 s2 = tex2D(_PortalOcclusionData, uv + ts * float2(-0.5,  0.5));
                float4 s3 = tex2D(_PortalOcclusionData, uv + ts * float2( 0.5,  0.5));

                uint4 u0 = (uint4)round(saturate(s0) * 65535.0);
                uint4 u1 = (uint4)round(saturate(s1) * 65535.0);
                uint4 u2 = (uint4)round(saturate(s2) * 65535.0);
                uint4 u3 = (uint4)round(saturate(s3) * 65535.0);

                uint4 combined = u0 | u1 | u2 | u3;
                return float4(combined) / 65535.0;
            }
            ENDCG
        }
    }
}
