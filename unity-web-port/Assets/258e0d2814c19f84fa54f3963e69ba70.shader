Shader "ULTRAKILL/AtlasSprite" {
	Properties {
		_MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Vector) = (1,1,1,1)
		_AtlasCount ("Atlas Count", Int) = 1E-45
		[Toggle] _VertexLighting ("Use Lighting", Float) = 0
		[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
		[HideInInspector] _RendererColor ("RendererColor", Vector) = (1,1,1,1)
		[HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
		[PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
		[PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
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
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _AlphaTex;
            float _EnableExternalAlpha;
            float _AtlasCount;
            half4 _Color;
            half4 _RendererColor;
            float4 _Flip;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _AtlasOffsetArray)
                UNITY_DEFINE_INSTANCED_PROP(half4, _PerInstanceColor)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                float4 pos = v.vertex;
                pos.xy *= _Flip.xy;
                o.pos = UnityObjectToClipPos(pos);
                #ifdef PIXELSNAP_ON
                    o.pos = UnityPixelSnap(o.pos);
                #endif

                float count = max(_AtlasCount, 1.0);
                float offset = UNITY_ACCESS_INSTANCED_PROP(Props, _AtlasOffsetArray);
                o.uv = float2((v.uv.x + offset) / count, v.uv.y);

                half4 instCol = UNITY_ACCESS_INSTANCED_PROP(Props, _PerInstanceColor);
                // If _PerInstanceColor is unset (0,0,0,0), treat as white
                if (dot(instCol, instCol) < 1e-5) instCol = half4(1, 1, 1, 1);
                o.color = v.color * _Color * _RendererColor * instCol;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                half4 c = tex2D(_MainTex, i.uv);
                #ifdef ETC1_EXTERNAL_ALPHA
                    if (_EnableExternalAlpha > 0.5)
                        c.a = tex2D(_AlphaTex, i.uv).r;
                #endif
                c *= i.color;
                if (c.a < 0.01) discard;
                return c;
            }
            ENDCG
        }
    }
}
