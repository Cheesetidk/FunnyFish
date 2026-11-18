Shader "Hidden/HeatWave_PP" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_NoiseTex ("Noise Texture", 3D) = "white" {}
		_DistortionAmount ("Distortion Amount", Range(0, 1)) = 0.1
		_Scale ("Distortion Scale", Float) = 0.5
		_Speed ("Distortion Speed", Float) = 0.5
		_Opacity ("Opacity", Float) = 0.5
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
            sampler3D _NoiseTex;
            float _DistortionAmount;
            float _Scale;
            float _Speed;
            float _Opacity;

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
                float3 nCoord = float3(i.uv * _Scale, _Time.y * _Speed);
                float2 noise = tex3D(_NoiseTex, nCoord).rg * 2.0 - 1.0;
                float2 distortedUV = saturate(i.uv + noise * _DistortionAmount * _Opacity * 0.1);
                return tex2D(_MainTex, distortedUV);
            }
            ENDCG
        }
    }
}
