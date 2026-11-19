Shader "ULTRAKILL/HeatWave_Camera" {
	Properties {
		_MainTex ("Particle Texture", 2D) = "white" {}
		_NoiseTex ("Noise Texture", 3D) = "white" {}
		_DistortionAmount ("Distortion Amount", Range(0, 1)) = 0.1
		_Scale ("Distortion Scale", Float) = 0.5
		_Speed ("Distortion Speed", Float) = 0.5
		_AlphaMin ("Alpha Min Clip", Float) = 0
		_AlphaMax ("Alpha Max Clip", Float) = 1
		[Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 3
	}
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Stencil
        {
            Ref 0
            Comp [_StencilComp]
        }

        GrabPass { "_GrabTexture" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _GrabTexture;
            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler3D _NoiseTex;
            float4 _NoiseTex_ST;
            float _DistortionAmount;
            float _Scale;
            float _Speed;
            float _AlphaMin;
            float _AlphaMax;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 grabPos : TEXCOORD1;
                half4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.grabPos = ComputeGrabScreenPos(o.pos);
                o.color = v.color;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 mask = tex2D(_MainTex, i.uv);
                half alpha = smoothstep(_AlphaMin, max(_AlphaMax, _AlphaMin + 0.001), mask.a) * i.color.a;
                float2 grabUV = i.grabPos.xy / max(i.grabPos.w, 1e-5);
                // 3D_Noise_0 is R8 (G=0); sample opposing .r pairs for unbiased 2D shimmer without full-screen wave.
                float2 tileScale = max(_NoiseTex_ST.xy * 0.5, float2(_Scale * 3.0, _Scale * 5.0));
                float t = _Time.y * max(_Speed, 0.05);
                float nAx = tex3D(_NoiseTex, float3(grabUV * tileScale, t)).r;
                float nBx = tex3D(_NoiseTex, float3(grabUV * tileScale + float2(0.37, 0.71), t + 0.43)).r;
                float nAy = tex3D(_NoiseTex, float3(grabUV * tileScale + float2(0.19, 0.53), t + 0.27)).r;
                float nBy = tex3D(_NoiseTex, float3(grabUV * tileScale + float2(0.61, 0.13), t + 0.79)).r;
                float2 noise = float2(nAx - nBx, nAy - nBy);
                grabUV = clamp(grabUV + noise * (_DistortionAmount * 0.08) * alpha, 0.001, 0.999);
                half4 col = tex2D(_GrabTexture, grabUV);
                col.a = alpha;
                return col;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
