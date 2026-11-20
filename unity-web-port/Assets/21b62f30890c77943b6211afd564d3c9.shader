Shader "Hidden/ULTRAKILL/ULTRAKILL-Stationary" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_BlendTex ("Secondary Texture", 2D) = "white" {}
		[Keyword(RAIN)] _RainDarkening ("Wet Darkening Color", Vector) = (1,1,1,1)
		[Keyword(RAIN)] _RainColor ("Rain Color", Vector) = (0.2,0.2,0.3,1)
		[Keyword(RAIN)] _RainDrops ("Rain Drops", 2D) = "white" {}
		[Keyword(RAIN)] _RainTrails ("Rain Trails", 2D) = "white" {}
		[Keyword(RAIN)] _RainSpeed ("Rain Speed", Float) = 2
		[Keyword(RAIN)] _RaindropsIntensity ("Raindrops Intensity", Float) = 1
		[Keyword(RAIN)] _RainScale ("Rain Scale", Float) = 1
		[Keyword(RAIN)] _WarpDetail ("Warp Detail", Float) = 1
		[Keyword(RAIN)] [Toggle] _LocalOffsetRain ("Use Local Space", Float) = 0
		[Keyword(RAIN)] [Toggle] _RainCeilingToggle ("Hide Ceiling Drops", Float) = 1
	}

	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200

		Pass {
			Tags { "LightMode"="Vertex" }
			Lighting On
			Cull Back
			ZWrite On

			CGPROGRAM
			#pragma target 3.5
			#pragma vertex vert
			#pragma fragment frag

			#pragma multi_compile _ FOG_LINEAR FOG_EXP2
			#pragma multi_compile_local _ RAIN
			#pragma multi_compile_local _ WEBGL_TEX_LIGHTS
			#pragma shader_feature_local _ NO_COMPUTE

			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			sampler2D _BlendTex;
			float4 _BlendTex_TexelSize;

			// PSX & Portal globals
			float _VertexWarping;
			float _TextureWarping;
			float2 _ScreenRatio;
			float4 _PortalClipPlane;
			float _ClipPlaneCount;
			float4 _ClipPlanes[4];

			// Portal dynamic lights (up to 16)
			float _PortalLightCount;
			float4 _PortalLightPositions[16];
			float4 _PortalLightDirs[16];
			float4 _PortalLightColors[16];
			float4 _PortalLightAttens[16];
			float4 _PortalLightPlanes[16];

			#ifdef WEBGL_TEX_LIGHTS
			sampler2D _GlobalLightIndicesTex;
			sampler2D _GlobalLightDataTex;
			float4 _GlobalLightParams;
			#endif

			#ifdef RAIN
			fixed4 _RainDarkening;
			fixed4 _RainColor;
			sampler2D _RainDrops;
			sampler2D _RainTrails;
			float _RainSpeed;
			float _RaindropsIntensity;
			float _RainScale;
			float _WarpDetail;
			float _LocalOffsetRain;
			float _RainCeilingToggle;
			#endif

			#if !defined(UNITY_WEBGL) && !defined(SHADER_API_GLES3) && !defined(SHADER_API_GLES) && !defined(NO_COMPUTE)
			struct StationaryLightData {
				float4 lightPosition_attenX;
				float4 lightDir_attenY;
				float4 lightColor_attenZ;
			};
			StructuredBuffer<StationaryLightData> _GlobalLightData;
			StructuredBuffer<uint> _GlobalLightIndices;
			#endif

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				fixed4 color : COLOR;
				float2 uv0 : TEXCOORD0;
				float4 mainAtlasRect : TEXCOORD1;
				float4 blendAtlasRect : TEXCOORD2;
				float lightData : TEXCOORD3;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				fixed4 color : COLOR;
				float3 uv0 : TEXCOORD0;            // xy: uv * affineW, z: affineW
				float4 mainAtlasRect : TEXCOORD1;
				float4 blendAtlasRect : TEXCOORD2;
				float3 worldPos : TEXCOORD3;
				float3 worldNormal : TEXCOORD4;
				fixed3 vertexLight : TEXCOORD5;
				float3 localPos : TEXCOORD6;
				UNITY_FOG_COORDS(7)
			};

			v2f vert(appdata v) {
				v2f o;
				o.localPos = v.vertex.xyz;
				float3 safeNormal = (dot(v.normal, v.normal) > 1e-6) ? normalize(v.normal) : float3(0, 1, 0);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				float3 worldN = UnityObjectToWorldNormal(safeNormal);
				o.worldPos = worldPos;
				o.worldNormal = worldN;

				// Clip space + PSX vertex grid snapping
				float4 clipPos = UnityObjectToClipPos(v.vertex);
				if (_VertexWarping > 0.5) {
					float2 ratio = (_ScreenRatio.x > 0.001 && _ScreenRatio.y > 0.001)
						? _ScreenRatio
						: (_ScreenParams.xy / max(_ScreenParams.x, _ScreenParams.y));
					float2 grid = _VertexWarping * ratio;
					float wSafe = max(abs(clipPos.w), 0.0001);
					clipPos.xy = floor((clipPos.xy / wSafe) * grid) / grid * wSafe;
				}
				o.pos = clipPos;

				// Affine texture warping factor
				float affineW = lerp(1.0, max(clipPos.w, 0.001), saturate(_TextureWarping));
				o.uv0 = float3(v.uv0 * affineW, affineW);
				o.mainAtlasRect = v.mainAtlasRect;
				o.blendAtlasRect = v.blendAtlasRect;
				o.color = v.color;

				// Lighting: evaluate Unity dynamic/ambient lights via ShadeVertexLightsFull, then add
				// baked StaticSceneOptimizer lights from WebGL2 Texture2D LUTs (no 8-light eviction,
				// and globalLights already have baked layers 6 & 7 masked out so nothing double-counts).
				float3 vLight = ShadeVertexLightsFull(v.vertex, safeNormal, 8, true);
				#if defined(WEBGL_TEX_LIGHTS) && (defined(SHADER_API_GLES3) || defined(SHADER_API_WEBGL) || SHADER_TARGET >= 35)
				if (_GlobalLightParams.w > 0.5 && _GlobalLightParams.z > 0.5)
				{
					uint packed = asuint(v.lightData);
					uint lightStart = packed & 0xFFFFu;
					uint lightCount = min(packed >> 16u, 32u);
					uint idxW = max((uint)_GlobalLightParams.x, 1u);
					float invW = 1.0 / (float)idxW;
					float invH = 1.0 / max(_GlobalLightParams.y, 1.0);
					float invLC = 1.0 / max(_GlobalLightParams.z, 1.0);
					for (uint li = 0u; li < lightCount; li++)
					{
						uint idxPos = lightStart + li;
						uint row = idxPos / idxW;
						uint col = idxPos - row * idxW;
						float idxU = ((float)col + 0.5) * invW;
						float idxV = ((float)row + 0.5) * invH;
						float lightIdx = tex2Dlod(_GlobalLightIndicesTex, float4(idxU, idxV, 0.0, 0.0)).r;
						float lightV = (lightIdx + 0.5) * invLC;
						float4 posAttX = tex2Dlod(_GlobalLightDataTex, float4(0.5 / 3.0, lightV, 0.0, 0.0));
						float4 dirAttY = tex2Dlod(_GlobalLightDataTex, float4(1.5 / 3.0, lightV, 0.0, 0.0));
						float4 colRng  = tex2Dlod(_GlobalLightDataTex, float4(2.5 / 3.0, lightV, 0.0, 0.0));
						if (colRng.r < -100.0) continue;
						float range = colRng.w;
						if (range <= 0.0001)
						{
							float ndotl = max(0.0, dot(worldN, posAttX.xyz));
							vLight += colRng.rgb * ndotl;
						}
						else
						{
							float3 toLight = posAttX.xyz - worldPos;
							float d2 = max(dot(toLight, toLight), 0.000001);
							float r2 = range * range;
							float3 dirL = toLight * rsqrt(d2);
							float atten = 1.0 / (1.0 + 25.0 * d2 / r2);
							if (posAttX.w > -0.99)
							{
								float rho = max(0.0, dot(dirL, dirAttY.xyz));
								float spotAtt = saturate((rho - posAttX.w) * dirAttY.w);
								atten *= spotAtt;
							}
							float ndotl = max(0.0, dot(worldN, dirL));
							vLight += colRng.rgb * (ndotl * atten);
						}
					}
				}
				#endif

				if (_PortalLightCount > 0.5) {
					int plCount = min((int)(_PortalLightCount + 0.5), 16);
					for (int pi = 0; pi < plCount; pi++) {
						if (dot(_PortalLightPlanes[pi].xyz, worldPos) + _PortalLightPlanes[pi].w <= 0.0) {
							float3 toPL = _PortalLightPositions[pi].xyz - worldPos;
							float d2 = max(dot(toPL, toPL), 0.0001);
							float range = max(_PortalLightAttens[pi].z, 0.001);
							float r2 = range * range;
							if (d2 < r2) {
								float3 dirPL = toPL * rsqrt(d2);
								float ndotl = max(0.0, dot(worldN, dirPL));
								float atten = (1.0 / (1.0 + 25.0 * d2 / r2)) * saturate(1.0 - d2 / r2);
								float rho = max(0.0, dot(dirPL, normalize(_PortalLightDirs[pi].xyz + 1e-6)));
								float spot = saturate((rho - _PortalLightAttens[pi].x) * _PortalLightAttens[pi].y);
								vLight += _PortalLightColors[pi].rgb * (ndotl * atten * spot);
							}
						}
					}
				}

				o.vertexLight = vLight;
				UNITY_TRANSFER_FOG(o, clipPos);
				return o;
			}

			fixed4 SampleAtlas(sampler2D tex, float4 texelSize, float2 uv, float2 uvDx, float2 uvDy, float4 rect) {
				float2 rectSize = rect.zw - rect.xy;
				bool hasRect = (rectSize.x > 0.0001 && rectSize.y > 0.0001);
				float2 safeMin = rect.xy + texelSize.xy * 0.5;
				float2 safeMax = max(safeMin, rect.zw - texelSize.xy * 0.5);
				float2 atlasUV = clamp(rect.xy + frac(uv) * rectSize, safeMin, safeMax);
				float2 sampleUV = hasRect ? atlasUV : uv;
				float2 sampleDx = hasRect ? (uvDx * rectSize) : uvDx;
				float2 sampleDy = hasRect ? (uvDy * rectSize) : uvDy;
				return tex2Dgrad(tex, sampleUV, sampleDx, sampleDy);
			}

			struct FragOutput {
				fixed4 color  : SV_Target0;
				half4 outline : SV_Target1;
				half4 normal  : SV_Target2;
			};

			FragOutput frag(v2f i) {
				// Compute UV derivatives unconditionally before any clip/branch for WebGL2 GLSL ES 3.00 safety
				float2 uv = i.uv0.xy / max(i.uv0.z, 0.0001);
				float2 uvDx = ddx(uv);
				float2 uvDy = ddy(uv);

				// Portal clip planes
				clip(-(dot(_PortalClipPlane.xyz, i.worldPos) + _PortalClipPlane.w));
				if (_ClipPlaneCount > 0.5) {
					int cCount = min((int)(_ClipPlaneCount + 0.5), 4);
					for (int c = 0; c < cCount; c++) {
						clip(-(dot(_ClipPlanes[c].xyz, i.worldPos) + _ClipPlanes[c].w));
					}
				}

				fixed4 mainSample = SampleAtlas(_MainTex, _MainTex_TexelSize, uv, uvDx, uvDy, i.mainAtlasRect);
				fixed3 albedo = mainSample.rgb;

				float2 blendSize = i.blendAtlasRect.zw - i.blendAtlasRect.xy;
				if (blendSize.x > 0.0001 && blendSize.y > 0.0001) {
					fixed4 blendSample = SampleAtlas(_BlendTex, _BlendTex_TexelSize, uv, uvDx, uvDy, i.blendAtlasRect);
					float blendWeight = 1.0 - saturate(i.color.a);
					albedo = lerp(albedo, blendSample.rgb, blendWeight);
				}

				albedo *= i.color.rgb;
				fixed3 litColor = albedo * i.vertexLight;
				float3 worldN = (dot(i.worldNormal, i.worldNormal) > 1e-6) ? normalize(i.worldNormal) : float3(0, 1, 0);

				#ifdef RAIN
				{
					float upMask = saturate(worldN.y * 2.0 + 0.25);
					float ceilMask = (_RainCeilingToggle > 0.5) ? step(-0.15, worldN.y) : 1.0;
					litColor = lerp(litColor, litColor * _RainDarkening.rgb, saturate(0.5 + upMask * 0.5));
					float3 rainPos = (_LocalOffsetRain > 0.5) ? i.localPos : i.worldPos;
					float t = _Time.y * _RainSpeed;
					float2 dropUV = rainPos.xz * (_RainScale * 0.25) + sin(rainPos.xz * _WarpDetail + t) * 0.02;
					float2 trailUV = float2(rainPos.x + rainPos.z, rainPos.y) * (_RainScale * 0.2) + float2(0.0, t * 0.6);
					fixed4 dropSamp = tex2D(_RainDrops, dropUV + float2(0.0, t * 0.05));
					float dropTime = frac(t * 0.8 + dropSamp.r);
					float dropRing = saturate(1.0 - abs((1.0 - dropSamp.g) - dropTime) * 14.0) * (1.0 - dropTime) * smoothstep(0.05, 0.2, dropSamp.g);
					fixed drops = dropRing * saturate(worldN.y) * 0.35;
					fixed4 trailSamp = tex2D(_RainTrails, trailUV);
					float trailPhase = frac(trailSamp.g - t * 0.7);
					fixed trails = smoothstep(0.75, 1.0, trailPhase) * trailSamp.a * (1.0 - abs(worldN.y)) * 0.25;
					litColor += _RainColor.rgb * ((drops + trails) * _RaindropsIntensity * ceilMask);
				}
				#endif

				fixed4 col = fixed4(litColor, 1.0);
				UNITY_APPLY_FOG(i.fogCoord, col);

				FragOutput fout;
				fout.color = col;
				fout.outline = half4(0.0h, 0.0h, 0.0h, 1.0h);
				fout.normal = half4(worldN * 0.5 + 0.5, 1.0h);
				return fout;
			}
			ENDCG
		}
	}
}
