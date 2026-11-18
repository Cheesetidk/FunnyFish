Shader "ULTRAKILL/SplashSprite-VertexLit" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Vector) = (1,1,1,1)
		_TransparencyScale ("Transparency Scale", Float) = 2
		[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
		[HideInInspector] _RendererColor ("RendererColor", Vector) = (1,1,1,1)
		[HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
		[PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
		[PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
		_Offset ("Depth Offset", Float) = -1000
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
        Offset 0, [_Offset]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Tags { "LightMode"="Vertex" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _AlphaTex;
            float _EnableExternalAlpha;
            half4 _Color;
            half4 _RendererColor;
            float4 _Flip;
            float _TransparencyScale;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                float4 pos = v.vertex;
                pos.xy *= _Flip.xy;
                o.pos = UnityObjectToClipPos(pos);
                #ifdef PIXELSNAP_ON
                    o.pos = UnityPixelSnap(o.pos);
                #endif
                o.uv = v.uv;
                half3 lit = ShadeVertexLights(v.vertex, v.normal);
                o.color = v.color * _Color * _RendererColor;
                o.color.rgb *= max(lit, half3(0.15, 0.15, 0.15));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv);
                #ifdef ETC1_EXTERNAL_ALPHA
                    if (_EnableExternalAlpha > 0.5)
                        c.a = tex2D(_AlphaTex, i.uv).r;
                #endif
                c *= i.color;
                c.a = saturate(c.a * _TransparencyScale);
                return c;
            }
            ENDCG
        }
    }
}
