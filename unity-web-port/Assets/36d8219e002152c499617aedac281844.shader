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
                // 3D_Noise is R8 (G=0); sample opposing .r pairs for unbiased subtle shimmer.
                float2 uvScale = float2(max(_Scale * 10.0, 4.0), max(_Scale * 14.0, 6.0));
                float t = _Time.y * max(_Speed, 0.05);
                float nAx = tex3D(_NoiseTex, float3(i.uv * uvScale, t)).r;
                float nBx = tex3D(_NoiseTex, float3(i.uv * uvScale + float2(0.37, 0.71), t + 0.43)).r;
                float nAy = tex3D(_NoiseTex, float3(i.uv * uvScale + float2(0.19, 0.53), t + 0.27)).r;
                float nBy = tex3D(_NoiseTex, float3(i.uv * uvScale + float2(0.61, 0.13), t + 0.79)).r;
                float2 noise = float2(nAx - nBx, nAy - nBy);
                float2 distortedUV = clamp(i.uv + noise * (_DistortionAmount * _Opacity * 0.05), 0.001, 0.999);
                return tex2D(_MainTex, distortedUV);
            }
            ENDCG
        }
    }
}
