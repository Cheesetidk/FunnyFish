Shader "PostProcess/CompositeBlood" {
	Properties {
	}
    SubShader
    {
        Tags { "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        // Pass 0: Portal mesh composite (PortalRenderV2.cs)
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _BloodstainTex;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float4 screenPos : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 uv = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                half4 blood = tex2D(_BloodstainTex, uv);
                if (blood.a < 0.005) discard;
                return blood;
            }
            ENDCG
        }

        // Pass 1: Procedural fullscreen triangle (PostProcessV2_Handler.cs)
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _BloodstainTex;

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

            half4 frag(v2f i) : SV_Target
            {
                float2 uv = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                half4 blood = tex2D(_BloodstainTex, uv);
                if (blood.a < 0.005) discard;
                return blood;
            }
            ENDCG
        }
    }
}
