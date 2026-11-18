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
                float2 noise = tex3D(_NoiseTex, float3(grabUV * _Scale, _Time.y * _Speed)).rg * 2.0 - 1.0;
                grabUV += noise * _DistortionAmount * alpha;
                half4 col = tex2D(_GrabTexture, saturate(grabUV));
                col.a = alpha;
                return col;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
