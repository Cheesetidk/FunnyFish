Shader "ULTRAKILL/Skybox/Panoramic" {
	Properties {
		_Tint ("Tint Color", Vector) = (0.5,0.5,0.5,0.5)
		[Gamma] _Exposure ("Exposure", Range(0, 8)) = 1
		_Rotation ("Rotation", Range(0, 360)) = 0
		[NoScaleOffset] _MainTex ("Spherical  (HDR)", 2D) = "grey" {}
		[KeywordEnum(6 Frames Layout, Latitude Longitude Layout)] _Mapping ("Mapping", Float) = 1
		[Enum(360 Degrees, 0, 180 Degrees, 1)] _ImageType ("Image Type", Float) = 0
		[Toggle] _MirrorOnBack ("Mirror on Back", Float) = 0
		[Enum(None, 0, Side by Side, 1, Over Under, 2)] _Layout ("3D Layout", Float) = 0
		_Stencil ("Stencil ID", Float) = 0
		[Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8
		[Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
	}
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            half4 _Tint;
            half _Exposure;
            float _Rotation;
            sampler2D _MainTex;
            float _ImageType;
            float _MirrorOnBack;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 texcoord : TEXCOORD0; };

            float3 RotateAroundYInDegrees(float3 vertex, float degrees)
            {
                float alpha = degrees * UNITY_PI / 180.0;
                float sina, cosa;
                sincos(alpha, sina, cosa);
                float2x2 m = float2x2(cosa, -sina, sina, cosa);
                return float3(mul(m, vertex.xz), vertex.y).xzy;
            }

            v2f vert(appdata v)
            {
                v2f o;
                float3 rotated = RotateAroundYInDegrees(v.vertex.xyz, _Rotation);
                o.pos = UnityObjectToClipPos(rotated);
                o.texcoord = v.vertex.xyz;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 tc = normalize(i.texcoord);
                float2 latlong = float2(atan2(tc.x, tc.z), acos(clamp(tc.y, -1.0, 1.0))) / float2(2.0 * UNITY_PI, UNITY_PI);
                latlong.x += 0.5;
                latlong.y = 1.0 - latlong.y;
                if (_ImageType > 0.5)
                {
                    latlong.x = (_MirrorOnBack > 0.5) ? abs(frac(latlong.x) * 2.0 - 1.0) : frac(latlong.x * 2.0);
                }
                half4 tex = tex2D(_MainTex, latlong);
                half3 c = tex.rgb * _Tint.rgb * unity_ColorSpaceDouble.rgb * _Exposure;
                return half4(c, 1.0);
            }
            ENDCG
        }
    }
}
