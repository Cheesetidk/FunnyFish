Shader "ULTRAKILL/Skybox/Skybox" {
	Properties {
		_RotateSky ("Sky Rotation", Range(0, 1)) = 0
		_CloudTex ("Texture", 2D) = "white" {}
		_CloudHeight ("Cloud Height", Float) = 1
		_SkyColor ("Sky Color", Vector) = (1,1,1,1)
		[KeywordEnum(Panorama, Cubemap)] _TexMode ("Texture Type", Float) = 0
		_MainTex ("Texture", 2D) = "white" {}
		_Cubemap ("Cubemap", Cube) = "hiwte" {}
		[IntRange] _SkyTile ("Pano Sky Latitude Tile", Range(1, 4)) = 4
		_SkyHeightOffset ("Pano Sky Height Offset", Float) = 0.5
		_SkyStretch ("Pano Sky Stretch", Float) = 1
		_SkyTopSharpness ("Pano Sky Top Sharpness", Float) = 4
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
            #pragma shader_feature_local _TEXMODE_PANORAMA _TEXMODE_CUBEMAP
            #include "UnityCG.cginc"

            float _RotateSky;
            sampler2D _CloudTex;
            float4 _CloudTex_ST;
            float _CloudHeight;
            half4 _SkyColor;
            sampler2D _MainTex;
            samplerCUBE _Cubemap;
            float _SkyTile;
            float _SkyHeightOffset;
            float _SkyStretch;
            float _SkyTopSharpness;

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
                half4 skyCol;

                #ifdef _TEXMODE_CUBEMAP
                    skyCol = texCUBE(_Cubemap, d);
                #else
                    float phi = atan2(d.x, d.z);
                    float u = frac((phi / 6.2831853 + 0.5) * max(_SkyTile, 1.0));
                    float v = saturate(d.y * _SkyStretch + _SkyHeightOffset);
                    v = pow(max(v, 1e-5), max(_SkyTopSharpness * 0.25, 0.1));
                    skyCol = tex2D(_MainTex, float2(u, v));
                #endif

                skyCol.rgb *= _SkyColor.rgb * 2.0;
                return half4(skyCol.rgb, 1.0);
            }
            ENDCG
        }
    }
}
