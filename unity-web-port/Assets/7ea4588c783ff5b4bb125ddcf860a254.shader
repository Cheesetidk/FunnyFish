Shader "psx/vertexlit/vertexlit-customcolors-emissive" {
	Properties {
		_Color ("Base Color", Vector) = (1,1,1,1)
		_CustomColor1 ("Custom Color 1", Vector) = (1,1,1,1)
		_CustomColor2 ("Custom Color 2", Vector) = (1,1,1,1)
		_CustomColor3 ("Custom Color 3", Vector) = (1,1,1,1)
		_HighlightStrength ("CC Highlight Strength", Range(0, 1)) = 0.5
		_HighlightFalloff ("CC Highlight Falloff", Range(0.5, 10)) = 2
		_Cube ("Cubemap", Cube) = "white" {}
		_IDTex ("ID Texture", 2D) = "white" {}
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_EmissiveTex ("Emissive Texture", 2D) = "black" {}
		[Toggle] _UseAlbedoAsEmissive ("Use Base Texture as Emissve Color", Float) = 0
		[Toggle] _EmissiveReplaces ("Emissive Replaces Instead of Adding to Underlying Color", Float) = 0
		_EmissiveColor ("Emissive Color (RGB)", Vector) = (0,0,0,0)
		_EmissiveIntensity ("Emissive Strength", Float) = 1
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
		[Toggle] _Outline ("Assist Outline", Float) = 0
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
			samplerCUBE _Cube;
			sampler2D _EmissiveTex;
			float4 _EmissiveTex_ST;
			fixed4 _EmissiveColor;
			float _EmissiveIntensity;
			float _UseAlbedoAsEmissive;
			float _EmissiveReplaces;
			fixed4 _CustomColor1;
			fixed4 _CustomColor2;
			fixed4 _CustomColor3;
			float _HighlightStrength;
			float _HighlightFalloff;
			sampler2D _IDTex;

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
				fixed4 id = tex2D(_IDTex, uv);
				float idMask = saturate(id.r + id.g + id.b);
				float3 customTint = id.r * _CustomColor1.rgb + id.g * _CustomColor2.rgb + id.b * _CustomColor3.rgb;
				float3 baseAlbedo = tex.rgb * lerp(float3(1.0, 1.0, 1.0), customTint, idMask);
				float3 viewDirCC = SafeNormalize(UnityWorldSpaceViewDir(i.worldPos));
				float3 worldNCC = SafeNormalize(i.worldNormal);
				float3 reflDirCC = reflect(-viewDirCC, worldNCC);
				float3 cubeCC = texCUBE(_Cube, reflDirCC).rgb;
				float fresnelCC = pow(1.0 - saturate(dot(worldNCC, viewDirCC)), _HighlightFalloff);
				float3 colRgb = baseAlbedo * i.color.rgb + cubeCC * _HighlightStrength * fresnelCC * idMask;
				fixed4 col = fixed4(colRgb, tex.a * i.color.a);
				fixed4 emSample = tex2D(_EmissiveTex, uv);
				float emMask = emSample.g;
				float3 emBase = (_UseAlbedoAsEmissive > 0.5) ? (tex.rgb * emMask) : emMask.xxx;
				float3 emissiveOut = emBase * _EmissiveColor.rgb * _EmissiveIntensity;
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
