Shader "ULTRAKILL/Particles/Additive" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_EmissionColor ("Emission Color", Vector) = (0,0,0,1)
		_Strength ("Strength Multiplier", Float) = 1
		_MainTex ("Texture", 2D) = "white" {}
		[Toggle] _ShouldForceOutlines ("Should Outline Objects Behind", Float) = 1
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
	}
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Blend SrcAlpha One
        Cull [_Cull]
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            half4 _Color;
            half4 _EmissionColor;
            float _Strength;
            float4 _PortalClipPlane;

            struct appdata
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                if (dot(_PortalClipPlane.xyz, _PortalClipPlane.xyz) > 0.0001)
                {
                    clip(-(dot(i.worldPos, _PortalClipPlane.xyz) + _PortalClipPlane.w));
                }
                half4 tex = tex2D(_MainTex, i.uv);
                half4 col = tex * i.color * _Color * _Strength;
                col.rgb += _EmissionColor.rgb * tex.a * i.color.a * _Strength;
                UNITY_APPLY_FOG_COLOR(i.fogCoord, col, half4(0, 0, 0, 0));
                return col;
            }
            ENDCG
        }
    }
}
