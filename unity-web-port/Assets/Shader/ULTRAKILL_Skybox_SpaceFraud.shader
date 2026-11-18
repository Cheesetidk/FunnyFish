Shader "ULTRAKILL/Skybox/SpaceFraud" {
	Properties {
		_RotateSky ("Sky Rotation", Range(0, 1)) = 0
		_LerpTest ("LerpTest", Float) = 1
		_SkyColor ("Sky Color", Vector) = (1,1,1,1)
		_Cubemap ("Cubemap", Cube) = "white" {}
		_FlowCube ("Flow Map", Cube) = "white" {}
		_Brightness ("Brightness", Float) = 1
	}
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _RotateSky;
            float _LerpTest;
            half4 _SkyColor;
            samplerCUBE _Cubemap;
            samplerCUBE _FlowCube;
            float _Brightness;

            struct appdata { float4 vertex : POSITION; };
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
                o.dir = RotateY(v.vertex.xyz, _RotateSky * 6.2831853 + _Time.y * 0.01);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float3 flow = texCUBE(_FlowCube, d).xyz * 2.0 - 1.0;
                float t0 = frac(_Time.y * 0.05);
                float t1 = frac(t0 + 0.5);
                half3 c0 = texCUBE(_Cubemap, normalize(d + flow * (t0 - 0.5) * 0.15)).rgb;
                half3 c1 = texCUBE(_Cubemap, normalize(d + flow * (t1 - 0.5) * 0.15)).rgb;
                float w = abs(t0 * 2.0 - 1.0);
                half3 col = lerp(c0, c1, lerp(w, 0.5, saturate(_LerpTest))) * _SkyColor.rgb * _Brightness;
                return half4(col, 1.0);
            }
            ENDCG
        }
    }
}
