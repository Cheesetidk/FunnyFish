Shader "ULTRAKILL/CloudySky" {
	Properties {
		_AmbientColor ("Ambient Cloud Color", Vector) = (0.1,0.3,0.5,0)
		_AmbientStrength ("Ambient Cloud Strength", Float) = 1
		_LightStrength ("Light Intensity", Float) = 1
		_LightColor ("Light Color", Vector) = (1,0.5,0.25,0)
		_LightDir ("Light Direction", Vector) = (1,0,0,0)
		_CloudTex ("Cloud Texture", 2D) = "white" {}
		[NoScaleOffset] _CloudNormals ("Cloud Normals", 2D) = "normal" {}
		_CloudHeight ("Cloud Height", Float) = 1
		_SkyColor ("Sky Color", Vector) = (1,1,1,1)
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

            half4 _AmbientColor;
            float _AmbientStrength;
            float _LightStrength;
            half4 _LightColor;
            float4 _LightDir;
            sampler2D _CloudTex;
            float4 _CloudTex_ST;
            sampler2D _CloudNormals;
            float _CloudHeight;
            half4 _SkyColor;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                if (d.y <= 0.02)
                    return half4(_SkyColor.rgb, 1.0);

                float2 cloudUV = (d.xz / max(d.y, 0.05)) * max(_CloudHeight, 0.1) * 0.25;
                cloudUV = cloudUV * _CloudTex_ST.xy + _CloudTex_ST.zw + float2(_Time.y * 0.01, _Time.y * 0.005);

                half4 cloudSample = tex2D(_CloudTex, cloudUV);
                float3 n = UnpackNormal(tex2D(_CloudNormals, cloudUV));
                float3 worldN = normalize(float3(n.x, n.z, n.y));
                float ndotl = saturate(dot(worldN, normalize(_LightDir.xyz)));

                half3 cloudCol = _AmbientColor.rgb * _AmbientStrength + _LightColor.rgb * (_LightStrength * ndotl);
                float horizonFade = smoothstep(0.02, 0.25, d.y);
                half3 finalCol = lerp(_SkyColor.rgb, cloudCol * cloudSample.rgb, cloudSample.a * horizonFade);
                return half4(finalCol, 1.0);
            }
            ENDCG
        }
    }
}
