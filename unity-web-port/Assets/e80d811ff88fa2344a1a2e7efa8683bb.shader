Shader "psx/unlit/transparent/nocull-nofog-billboard" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_OpacScale ("Transparency Scalar", Range(0, 1)) = 1
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
		_DepthOffset ("Depth Offset Scalar", Float) = 1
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
			float _DepthOffset;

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
				float3 objScale = float3(
					length(unity_ObjectToWorld._m00_m10_m20),
					length(unity_ObjectToWorld._m01_m11_m21),
					length(unity_ObjectToWorld._m02_m12_m22));
				float3 viewOrigin = mul(UNITY_MATRIX_MV, float4(0.0, 0.0, 0.0, 1.0)).xyz;
				viewOrigin += float3(localPos.x * objScale.x, localPos.y * objScale.y, localPos.z * objScale.z);
				viewOrigin.z += _DepthOffset * 0.05;
				float4 clipPos = mul(UNITY_MATRIX_P, float4(viewOrigin, 1.0));
				float viewDist = length(viewOrigin);
				o.pos = PSXSnapVertex(clipPos);
				float wFactor = PSXGetWFactor(o.pos.w);
				o.wFactor = wFactor;
				float2 uv = TRANSFORM_TEX(v.texcoord.xy, _MainTex);
				o.uv = uv * wFactor;
				o.color = v.color * _Color;
				o.worldNormal = SafeNormalize(UnityObjectToWorldNormal(localNormal));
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
				fout.outline = float4(0.0, 0.0, 0.0, 0.0);
				fout.normal = float4(0.0, 0.0, 0.0, 0.0);
				fout.color = col;
				return fout;
			}
			ENDCG
		}
	}
}
