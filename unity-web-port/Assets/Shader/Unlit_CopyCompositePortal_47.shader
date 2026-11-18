Shader "Unlit/CopyCompositePortal" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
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

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _PortalCorners[4];
            float4x4 _PortalMatrix;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float4 top = lerp(_PortalCorners[0], _PortalCorners[1], i.uv.x);
                float4 bot = lerp(_PortalCorners[3], _PortalCorners[2], i.uv.x);
                float4 worldPos = lerp(top, bot, i.uv.y);
                worldPos.w = 1.0;

                float4 clipPos = mul(_PortalMatrix, worldPos);
                float2 projUV = clipPos.xy / max(abs(clipPos.w), 1e-5) * 0.5 + 0.5;
                #if UNITY_UV_STARTS_AT_TOP
                    projUV.y = 1.0 - projUV.y;
                #endif
                return tex2D(_MainTex, saturate(projUV));
            }
            ENDCG
        }
    }
}
