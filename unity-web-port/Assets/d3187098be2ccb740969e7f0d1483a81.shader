Shader "Unlit/Volumetric" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_Center ("Center", Float) = 1
		_Radius ("Radius", Float) = 1
	}
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Back
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Center;
            float _Radius;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 localPos : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
                float3 localNormal : TEXCOORD3;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.localPos = v.vertex.xyz;
                o.localNormal = normalize(v.normal);
                o.viewDir = normalize(ObjSpaceViewDir(v.vertex));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 col = tex2D(_MainTex, i.uv);
                float fresnel = saturate(abs(dot(normalize(i.localNormal), normalize(i.viewDir))));
                float dist = length(i.localPos) / max(_Radius, 0.001);
                col.a *= saturate(fresnel * (1.0 - dist * 0.5));
                return col;
            }
            ENDCG
        }
    }
}
