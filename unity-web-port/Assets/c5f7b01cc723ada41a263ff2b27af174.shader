Shader "psx/unlit/transparent/nocull-fresnel-fogfix" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_OpacScale ("Transparency Scalar", Range(0, 1)) = 1
		_FresnelCol ("Fresnel Color", Vector) = (0,0.25,1,1)
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
		[Toggle] _ShouldForceOutlines ("Should Outline Objects Behind", Float) = 0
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
			fixed4 _FresnelCol;
			float _ShouldForceOutlines;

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
				o.color = v.color * _Color;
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
				col.a *= _OpacScale;
				float3 viewDirF = SafeNormalize(UnityWorldSpaceViewDir(i.worldPos));
				float fresnelF = pow(1.0 - saturate(abs(dot(SafeNormalize(i.worldNormal), viewDirF))), 2.0);
				col.rgb += _FresnelCol.rgb * (fresnelF * _FresnelCol.a);
				col.a = saturate(col.a + fresnelF * _FresnelCol.a * _OpacScale);
				#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
				col.rgb = lerp(unity_FogColor.rgb, col.rgb, i.fogFactor);
				#endif
				fout.outline = (_ShouldForceOutlines > 0.5) ? float4(0.0, 0.0, 0.0, 0.0) : float4(0.0, 0.0, 0.0, col.a);
				fout.normal = float4(0.0, 0.0, 0.0, 0.0);
				fout.color = col;
				return fout;
			}
			ENDCG
		}
	}
}
