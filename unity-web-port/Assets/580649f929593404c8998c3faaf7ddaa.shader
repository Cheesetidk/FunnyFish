Shader "psx/vertexlit/cyber" {
	Properties {
		[Header(Main)] [Space] _Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
		[Toggle] _Outline ("Assist Outline", Float) = 0
		[Header(Emissive)] [Space] _EmissiveTex ("Emissive Mask Texture (G)", 2D) = "black" {}
		[MaterialToggle] _UseAlbedoAsEmissive ("Use Base Texture as Emissve Color", Float) = 0
		[MaterialToggle] _EmissiveReplaces ("Emissive Replaces Instead of Adding to Underlying Color", Float) = 0
		_EmissiveColor ("Emissive Color (RGB)", Vector) = (0,0,0,0)
		_EmissiveIntensity ("Emissive Strength", Float) = 1
		[Header(Special Pulsate Controls)] [Space] [MaterialToggle] _PCGamerMode ("Engage Rainbow Mode", Float) = 0
		[IntRange] _RainbowDensity ("RainbowDensity", Range(0, 200)) = 1
		_GradientScale ("Gradient Scale", Range(0, 2)) = 1
		_GradientFalloff ("Gradient Falloff", Range(0, 10)) = 5
		_GradientSpeed ("Gradient Speed", Range(0, 50)) = 5
		_WorldOffset ("World Center Offset", Vector) = (0,0,0,1)
	}
	SubShader
	{
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200

		Pass
		{
			Lighting On
			Cull Back
			ZWrite On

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
			float _Outline;
			sampler2D _EmissiveTex;
			float4 _EmissiveTex_ST;
			fixed4 _EmissiveColor;
			float _EmissiveIntensity;
			float _UseAlbedoAsEmissive;
			float _EmissiveReplaces;
			float _PCGamerMode;
			float _RainbowDensity;
			float _GradientScale;
			float _GradientFalloff;
			float _GradientSpeed;
			float4 _WorldOffset;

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

			float3 HsvToRgb(float3 c)
			{
				float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
				float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
				return c.z * lerp(K.xxx, saturate(p - K.xxx), c.y);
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
				float3 worldPos : TEXCOORD3;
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
				float4 clipPos = UnityObjectToClipPos(localPos.xyz);
				float viewDist = length(UnityObjectToViewPos(localPos.xyz));
				o.pos = PSXSnapVertex(clipPos);
				float wFactor = PSXGetWFactor(o.pos.w);
				o.wFactor = wFactor;
				float2 uv = TRANSFORM_TEX(v.texcoord.xy, _MainTex);
				o.uv = uv * wFactor;
				float3 lit = PSXVertexLights(localPos.xyz, localNormal, 1.0);
				o.color = float4(lit, 1.0) * v.color * _Color;
				o.worldNormal = SafeNormalize(UnityObjectToWorldNormal(localNormal));
				o.worldPos = mul(unity_ObjectToWorld, localPos).xyz;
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
				fixed4 emSample = tex2D(_EmissiveTex, uv);
				float emMask = emSample.g;
				float3 emBase = (_UseAlbedoAsEmissive > 0.5) ? (tex.rgb * emMask) : emMask.xxx;
				float distCenter = length(i.worldPos - _WorldOffset.xyz) * _GradientScale;
				float pulse = pow(sin(distCenter - _Time.y * _GradientSpeed) * 0.5 + 0.5, max(_GradientFalloff, 0.01));
				float3 rainbowCol = HsvToRgb(float3(frac((i.worldPos.x + i.worldPos.z) * (_RainbowDensity * 0.01) - _Time.y * (_GradientSpeed * 0.1)), 1.0, 1.0));
				float3 cyberTint = (_PCGamerMode > 0.5) ? rainbowCol : _EmissiveColor.rgb;
				float3 emissiveOut = emBase * cyberTint * (_EmissiveIntensity * (0.35 + 0.65 * pulse));
				col.rgb = (_EmissiveReplaces > 0.5) ? lerp(col.rgb, emissiveOut, saturate(emMask)) : (col.rgb + emissiveOut);
				#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
				col.rgb = lerp(unity_FogColor.rgb, col.rgb, i.fogFactor);
				#endif
				fout.outline = float4(_Outline, _ForceOutline, 0.0, 1.0);
				fout.normal = float4(SafeNormalize(i.worldNormal) * 0.5 + 0.5, 1.0);
				fout.color = col;
				return fout;
			}
			ENDCG
		}
	}
}
