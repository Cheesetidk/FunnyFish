Shader "Unlit/NoSignalGlitch" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_GlitchTex ("Glitch Texture", 2D) = "white" {}
		_FuzzStrength ("Fuzz Strength", Range(0, 1)) = 0
		_SpikeStrength ("Spike Strength", Range(0, 1)) = 0
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 8
		[Enum(UnityEngine.Rendering.BlendMode)] _Src ("Source Blend", Float) = 1
		[Enum(UnityEngine.Rendering.BlendMode)] _Dest ("Dest Blend", Float) = 10
		[Enum(UnityEngine.Rendering.BlendMode)] _SrcA ("Alpha Source Blend", Float) = 1
		[Enum(UnityEngine.Rendering.BlendMode)] _DestA ("Alpha Dest Blend", Float) = 10
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [_ZTest]
        Blend [_Src] [_Dest], [_SrcA] [_DestA]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _GlitchTex;
            float4 _GlitchTex_ST;
            float _FuzzStrength;
            float _SpikeStrength;

            struct appdata { float4 vertex : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 glitchUV = float2(0.0, i.uv.y * 2.0 + _Time.y * 3.5);
                half4 glitch = tex2D(_GlitchTex, glitchUV);

                float spike = (glitch.r * 2.0 - 1.0) * _SpikeStrength;
                float fuzz = (tex2D(_GlitchTex, i.uv * 4.0 + float2(_Time.y * 11.0, _Time.y * 7.0)).g - 0.5) * _FuzzStrength * 0.15;

                float2 sampleUV = i.uv + float2(spike + fuzz, 0.0);
                half4 col = tex2D(_MainTex, sampleUV) * i.color;
                col.rgb = lerp(col.rgb, glitch.rgb, saturate(_FuzzStrength * 0.25));

                #ifdef UNITY_UI_ALPHACLIP
                    clip(col.a - 0.001);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
