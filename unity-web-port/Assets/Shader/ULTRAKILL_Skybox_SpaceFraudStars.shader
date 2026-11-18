Shader "ULTRAKILL/Skybox/SpaceFraudStars" {
	Properties {
		_RotateSky ("Sky Rotation", Range(0, 1)) = 0
		_Cubemap ("Cubemap", Cube) = "white" {}
		_Brightness ("Brightness", Float) = 1
		_Speed ("Speed", Float) = 1
	}
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend One One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _RotateSky;
            samplerCUBE _Cubemap;
            float _Brightness;
            float _Speed;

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
                o.dir = RotateY(v.vertex.xyz, _RotateSky * 6.2831853);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                half4 stars = texCUBE(_Cubemap, d);
                float twinkle = 0.7 + 0.3 * sin(_Time.y * _Speed * 6.0 + (d.x * 37.0 + d.y * 53.0 + d.z * 71.0));
                return half4(stars.rgb * _Brightness * twinkle, 1.0);
            }
            ENDCG
        }
    }
}
