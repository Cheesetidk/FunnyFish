Shader "ULTRAKILL/TheatreVoid" {
	Properties {
		_VoidMask ("Void Texture", 2D) = "white" {}
		_VoidAO ("Void AO", 2D) = "white" {}
		_VoidNormal ("Void Normal Map", 2D) = "bump" {}
		_Size ("Size", Float) = 5
		_MaxDist ("Max Distance", Float) = 5
	}
    SubShader
    {
        Tags { "Queue"="Transparent+50" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite On
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _VoidTex;
            sampler2D _VoidMask;
            float4 _VoidMask_ST;
            sampler2D _VoidAO;
            sampler2D _VoidNormal;
            float _Size;
            float _MaxDist;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
                float viewDist : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _VoidMask);
                o.screenPos = ComputeScreenPos(o.pos);
                o.viewDist = -UnityObjectToViewPos(v.vertex).z;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 screenUV = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                float3 n = UnpackNormal(tex2D(_VoidNormal, i.uv));
                float2 voidUV = saturate(screenUV + n.xy * 0.02);

                half3 voidCol = tex2D(_VoidTex, voidUV).rgb;
                half mask = tex2D(_VoidMask, i.uv).r;
                half ao = tex2D(_VoidAO, i.uv).r;
                float distFade = saturate(i.viewDist / max(_MaxDist, 0.001));

                half3 finalCol = voidCol * ao * distFade;
                return half4(finalCol, mask);
            }
            ENDCG
        }
    }
}
