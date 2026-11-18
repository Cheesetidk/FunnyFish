Shader "ULTRAKILL/Sun_Transparent" {
	Properties {
		_RotateSky ("Sky Rotation", Range(0, 1)) = 0
		_Opacity ("Opacity", Float) = 1
		_Cubemap ("Cubemap", Cube) = "white" {}
		_FlowCube ("Flow Map", Cube) = "white" {}
	}
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Back
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _RotateSky;
            float _Opacity;
            samplerCUBE _Cubemap;
            samplerCUBE _FlowCube;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            float3 RotateY(float3 d, float radians)
            {
                float s, c;
                sincos(radians, s, c);
                return float3(d.x * c - d.z * s, d.y, d.x * s + d.z * c);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = RotateY(v.vertex.xyz, _RotateSky * 6.2831853 + _Time.y * 0.03);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float3 flow = texCUBE(_FlowCube, d).xyz * 2.0 - 1.0;
                float t0 = frac(_Time.y * 0.12);
                float t1 = frac(t0 + 0.5);
                half4 c0 = texCUBE(_Cubemap, normalize(d + flow * (t0 - 0.5) * 0.2));
                half4 c1 = texCUBE(_Cubemap, normalize(d + flow * (t1 - 0.5) * 0.2));
                half4 col = lerp(c0, c1, abs(t0 * 2.0 - 1.0));
                col.a *= saturate(_Opacity);
                return col;
            }
            ENDCG
        }
    }
}
