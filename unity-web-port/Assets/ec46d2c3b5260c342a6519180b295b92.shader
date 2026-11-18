Shader "psx/water" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_OpacScale ("Transparency Scalar", Range(0, 1)) = 1
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
		_VertexNoise ("Vertex Noise Texture Lookup", 2D) = "black" {}
		_VertexNoiseScale ("Vertex Distortion Density", Range(0, 10)) = 1
		_VertexNoiseSpeed ("Vertex Distortion Speed", Range(0, 10)) = 1
		_VertexNoiseAmplitude ("Vertex Distortion Amplitude", Range(0, 10)) = 1
		_FlowDirection ("Vertex Distortion Flow Direction (Normalized XYZ)", Vector) = (0,1,0,1)
		[Toggle] _LocalOffset ("Use Local Space Offset", Float) = 0
		_ScrollMainTextureX ("Scroll MainTex X", Float) = 0
		_ScrollMainTextureY ("Scroll MainTex Y", Float) = 0
	}
	SubShader
	{
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200

		Pass
		{
			Lighting On
			Cull Off
			ZWrite Off
			Blend SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#pragma multi_compile_fog

			#include "UnityCG.cginc"

			uniform float _VertexWarping;
			uniform float _TextureWarping;
			uniform float _ForceOutline;
			fixed4 _Color;
			float _VertexWarpScale;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			uniform float _Outline;
			float _OpacScale;
			sampler2D _VertexNoise;
			float4 _VertexNoise_ST;
			float _VertexNoiseScale;
			float _VertexNoiseSpeed;
			float _VertexNoiseAmplitude;
			float4 _FlowDirection;
			float _LocalOffset;
			float _ScrollMainTextureX;
			float _ScrollMainTextureY;

			float3 SafeNormalize(float3 v)
			{
				float lenSq = dot(v, v);
				return (lenSq > 1e-6) ? (v * rsqrt(lenSq)) : float3(0.0, 0.0, 1.0);
			}

			float4 PSXSnapVertex(float4 clipPos)
			{
				if (_VertexWarping > 0.0 && _VertexWarpScale > 0.0 && clipPos.w > 0.0001)
				{
					float2 grid = float2(_VertexWarping, _VertexWarping * 0.75) / _VertexWarpScale;
					float2 ndc = clipPos.xy / clipPos.w;
					ndc = floor(ndc * grid) / grid;
					clipPos.xy = ndc * clipPos.w;
				}
				return clipPos;
			}

			float PSXGetWFactor(float clipW)
			{
				float warpAmount = saturate(_TextureWarping * 2.0);
				return lerp(1.0, max(clipW, 0.0001), warpAmount);
			}

			float3 PSXVertexLights(float3 localPos, float3 localNormal, float ambientMult)
			{
				float3 viewPos = UnityObjectToViewPos(localPos);
				float3 viewN = SafeNormalize(mul((float3x3)UNITY_MATRIX_IT_MV, localNormal));
				float3 lightColor = UNITY_LIGHTMODEL_AMBIENT.rgb * 2.0 * ambientMult;
				for (int i = 0; i < 4; i++)
				{
					float3 toLight = unity_LightPosition[i].xyz - viewPos * unity_LightPosition[i].w;
					float lengthSq = max(dot(toLight, toLight), 1e-6);
					toLight *= rsqrt(lengthSq);
					float atten = 1.0 / (1.0 + lengthSq * unity_LightAtten[i].z);
					float rho = max(dot(toLight, unity_SpotDirection[i].xyz), 0.0);
					float spotAtt = saturate((rho - unity_LightAtten[i].x) * unity_LightAtten[i].y);
					atten *= spotAtt;
					float diff = max(dot(viewN, toLight), 0.0);
					lightColor += unity_LightColor[i].rgb * (diff * atten);
				}
				return lightColor;
			}

			struct appdata
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 texcoord : TEXCOORD0;
				float4 texcoord1 : TEXCOORD1;
				fixed4 color : COLOR;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float wFactor : TEXCOORD1;
				fixed4 color : COLOR;
				float3 worldNormal : TEXCOORD2;
				float fogFactor : TEXCOORD6;
			};

			struct FragmentOutput
			{
				fixed4 color : SV_Target0;
				float4 outline : SV_Target1;
				float4 normal : SV_Target2;
			};

			v2f vert(appdata v)
			{
				v2f o;
				float4 localPos = v.vertex;
				float3 localNormal = SafeNormalize(v.normal);
				float3 worldPre = mul(unity_ObjectToWorld, localPos).xyz;
				float3 distRef = (_LocalOffset > 0.5) ? localPos.xyz : worldPre;
				float2 noiseUV = distRef.xz * (_VertexNoiseScale * 0.1) + _FlowDirection.xy * (_Time.y * _VertexNoiseSpeed * 0.1);
				float3 noiseSample = tex2Dlod(_VertexNoise, float4(TRANSFORM_TEX(noiseUV, _VertexNoise), 0.0, 0.0)).rgb;
				localPos.xyz += localNormal * ((noiseSample.r - 0.5) * _VertexNoiseAmplitude * 0.1);
				float4 clipPos = UnityObjectToClipPos(localPos.xyz);
				float viewDist = length(UnityObjectToViewPos(localPos.xyz));
				o.pos = PSXSnapVertex(clipPos);
				float wFactor = PSXGetWFactor(o.pos.w);
				o.wFactor = wFactor;
				float2 uv = TRANSFORM_TEX(v.texcoord.xy, _MainTex);
				uv += float2(_ScrollMainTextureX, _ScrollMainTextureY) * _Time.y;
				o.uv = uv * wFactor;
				float3 lit = PSXVertexLights(localPos.xyz, localNormal, 1.0);
				o.color = float4(lit, 1.0) * v.color * _Color;
				o.worldNormal = SafeNormalize(UnityObjectToWorldNormal(localNormal));
				o.fogFactor = 1.0;
				#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
				UNITY_CALC_FOG_FACTOR_RAW(viewDist);
				o.fogFactor = saturate(unityFogFactor);
				#endif
				return o;
			}

			FragmentOutput frag(v2f i)
			{
				FragmentOutput fout;
				float wInv = 1.0 / max(i.wFactor, 1e-5);
				float2 uv = i.uv * wInv;
				fixed4 tex = tex2D(_MainTex, uv);
				fixed4 col = tex * i.color;
				col.a *= _OpacScale;
				#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
				col.rgb = lerp(unity_FogColor.rgb, col.rgb, i.fogFactor);
				#endif
				fout.outline = float4(0.0, 0.0, 0.0, 0.0);
				fout.normal = float4(0.0, 0.0, 0.0, 0.0);
				fout.color = col;
				return fout;
			}
			ENDCG
		}
	}
}
