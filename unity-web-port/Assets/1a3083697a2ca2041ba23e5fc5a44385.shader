Shader "Hidden/CreateScreenNormal" {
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
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _DepthBuffer;
            float4 _DepthBuffer_TexelSize;
            float4x4 _InvProjection_NonOblique;
            float4x4 _InverseView;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float3 ReconstructViewPos(float2 uv, float depth)
            {
                float4 clipPos = float4(uv * 2.0 - 1.0, depth * 2.0 - 1.0, 1.0);
                float4 viewPos = mul(_InvProjection_NonOblique, clipPos);
                return viewPos.xyz / max(abs(viewPos.w), 1e-5);
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 ts = (_DepthBuffer_TexelSize.x > 0.0) ? _DepthBuffer_TexelSize.xy : (1.0 / _ScreenParams.xy);
                float dC = tex2D(_DepthBuffer, i.uv).r;
                float dR = tex2D(_DepthBuffer, i.uv + float2(ts.x, 0.0)).r;
                float dU = tex2D(_DepthBuffer, i.uv + float2(0.0, ts.y)).r;

                float3 pC = ReconstructViewPos(i.uv, dC);
                float3 pR = ReconstructViewPos(i.uv + float2(ts.x, 0.0), dR);
                float3 pU = ReconstructViewPos(i.uv + float2(0.0, ts.y), dU);

                float3 n = normalize(cross(pU - pC, pR - pC));
                return half4(n * 0.5 + 0.5, 1.0);
            }
            ENDCG
        }
    }
}
