Shader "ULTRAKILL/HeatWave" {
	Properties {
		_MainTex ("Particle Texture", 2D) = "white" {}
		_NoiseTex ("Noise Texture", 2D) = "white" {}
		_DistortionAmount ("Distortion Amount", Range(0, 1)) = 0.1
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
            sampler2D _NoiseTex;
            float4 _NoiseTex_ST;
            float _DistortionAmount;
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
                float2 noiseUV : TEXCOORD1;
                float4 grabPos : TEXCOORD2;
                half4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.noiseUV = TRANSFORM_TEX(v.uv, _NoiseTex);
                o.grabPos = ComputeGrabScreenPos(o.pos);
                o.color = v.color;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 mask = tex2D(_MainTex, i.uv);
                half alpha = smoothstep(_AlphaMin, max(_AlphaMax, _AlphaMin + 0.001), mask.a) * i.color.a;
                // Sample opposing scrolling ripples with fine tiling so distortion is zero-centered and subtle (~2-4px).
                float2 uvA = i.noiseUV * 3.5 + float2(0.0, -_Time.y * 0.35);
                float2 uvB = i.noiseUV * 4.5 + float2(0.37, -_Time.y * 0.55);
                float2 noise = tex2D(_NoiseTex, uvA).rg - tex2D(_NoiseTex, uvB).rg;
                float2 grabUV = i.grabPos.xy / max(i.grabPos.w, 1e-5);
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
