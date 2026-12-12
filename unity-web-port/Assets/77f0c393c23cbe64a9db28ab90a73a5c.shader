Shader "ULTRAKILL/Master" {
	Properties {
		[UltraCategory] _MainSettings ("Main Settings", Float) = 1
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		[Toggle] _VertexColors ("Vertex Colors", Float) = 1
		[Toggle] _VertexLighting ("Vertex Lighting", Float) = 1
		_VertexWarpScale ("Vertex Warping Scalar", Range(0, 10)) = 1
		[Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Culling Mode", Float) = 2
		[KeywordEnum(On, Off, Transparent)] _Fog ("Fog Mode", Float) = 0
		[UltraHeader(Blending Options)] [Enum(Opaque,0,Cutout,1,Transparent,2,Advanced,3)] _BlendMode ("Blend Mode", Float) = 0
		[ShowIf(_BlendMode(3))] [Enum(UnityEngine.Rendering.BlendOp)] _BlendOp ("Blend Op", Float) = 0
		[ShowIf(_BlendMode(3))] [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source Blend", Float) = 1
		[ShowIf(_BlendMode(3))] [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dest Blend", Float) = 0
		[UltraHeader(Outline Blending Options)] [ShowIf(_BlendMode(3))] [Enum(UnityEngine.Rendering.BlendOp)] _BlendOp1 ("Blend Op Outline", Float) = 4
		[ShowIf(_BlendMode(3))] [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend1 ("Source Blend Outline", Float) = 4
		[EndUltraHeader] [ShowIf(_BlendMode(3))] [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend1 ("Dest Blend Outline", Float) = 1
		[ShowIf(_BlendMode(1, 2, 3))] _Opacity ("Opacity", Range(0, 1)) = 1
		[ShowIf(_BlendMode(2, 3))] [Toggle] _ZWrite ("ZWrite", Float) = 1
		[EndUltraHeader] [ShowRenderQueue] [ShowIf(_BlendMode(2, 3))] [Toggle] _ForceOutlineBehind ("Should Outline Objects Behind", Float) = 0
		[UltraCategory] _SurfaceSettings ("Surface Settings", Float) = 1
		[Enum(SurfaceType)] _SurfaceType ("Surface Type", Float) = 0
		_EnviroParticleColor ("Environment Particle Color", Vector) = (1,1,1,1)
		[UltraCategory] _StencilSettings ("Stencil Settings", Float) = 0
		_Stencil ("Stencil ID", Float) = 0
		[Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8
		[Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 2
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		[UltraCategory] _ShaderFeatures ("Shader Features", Float) = 1
		[HelpBox] _HelpBox ("Hover over a Feature label for tooltips!", Float) = 0
		[KeywordToggle] ALLOW_MIPMAPS ("Name(Allow Mipmaps) Tooltip()", Float) = 0
		[KeywordToggle] ANIMATED_TEXTURE ("Name(Animated Texture) Tooltip(Scales and scrolls uv0 based on the provided frame count and framerate.)", Float) = 0
		[KeywordToggle] BILLBOARD ("Name(Billboard) Tooltip(Forces the object to look at the camera.)", Float) = 0
		[KeywordToggle] CAUSTICS ("Name(Caustics) Tooltip(Adds water caustics.)", Float) = 0
		[KeywordToggle] CUSTOM_LIGHTMAP ("Name(Custom Lightmap) Tooltip(Applies a baked lightmap texture.)", Float) = 0
		[KeywordToggle] CUSTOM_COLORS ("Name(Custom Colors) Tooltip(Controls weapon customization.)", Float) = 0
		[KeywordToggle] CYBER_GRIND ("Name(Cyber Grind) Tooltip(Controls the CyberGrind pulse visuals.)", Float) = 0
		[KeywordToggle] BLOOD_FILLER ("Name(Blood Filler) Tooltip(Used on 7-3 Blood Trees.\nFills upwards via scripting, using the noise texture to add detail.)", Float) = 0
		[KeywordToggle] BLOOD_ABSORBER ("Name(Blood Absorber) Tooltip(Used on 7-S.\nSupports receiving and washing of blood via scripting.)", Float) = 0
		[KeywordToggle] BURNING ("Name(Burning) Tooltip()", Float) = 0
		[KeywordToggle] DISTANCE_FADE ("Name(Distance Fade) Tooltip()", Float) = 0
		[KeywordToggle] ENEMY ("Name(Enemy) Tooltip()", Float) = 0
		[KeywordToggle] EMISSIVE ("Name(Emissive) Tooltip()", Float) = 0
		[KeywordToggle] FADEABLE_AMBIENT ("Name(Fadeable Ambient - Scripting Only) Tooltip()", Float) = 0
		[KeywordToggle] FRESNEL ("Name(Fresnel) Tooltip()", Float) = 0
		[KeywordToggle] LIMBO_WALLS ("Name(Limbo Walls) Tooltip()", Float) = 0
		[KeywordToggle] LIMBO_WATER_FADE ("Name(Limbo Water Fade) Tooltip(For Limbo, fade out the material when a player or enemy is intersecting the surface.)", Float) = 0
		[KeywordToggle] RADIANCE ("Name(Radiance) Tooltip()", Float) = 0
		[KeywordToggle] RAIN ("Name(Rain) Tooltip()", Float) = 0
		[KeywordToggle] REFLECTION ("Name(Reflection) Tooltip()", Float) = 0
		[KeywordToggle] SCROLLING ("Name(Scrolling) Tooltip()", Float) = 0
		[KeywordToggle] SPARKLES ("Name(Sparkles) Tooltip()", Float) = 0
		[KeywordToggle] TRANSMISSION ("Name( Transmission) Tooltip(For light passing through an object.)", Float) = 0
		[KeywordToggle] VERTEX_BLENDING ("Name(Vertex Blending) Tooltip(Red Channel blends between main texture/color and secondary texture/color.\nGreen Channel blends lighting contribution.)", Float) = 0
		[KeywordToggle] VERTEX_DISPLACEMENT ("Name(Vertex Displacement) Tooltip()", Float) = 0
		[Keyword(BILLBOARD)] _BillboardAxes ("Axes To Lock", Vector) = (0,0,0,0)
		[Keyword(BILLBOARD)] _DepthOffset ("Depth Offset Scalar", Float) = 1
		[Keyword(CAUSTICS)] [NoScaleOffset] _Cells ("Cells", 2D) = "white" {}
		[Keyword(CAUSTICS)] [NoScaleOffset] _Perlin ("Perlin", 2D) = "white" {}
		[Keyword(CAUSTICS)] _CausticColor ("Caustics Color", Vector) = (1,1,1,1)
		[Keyword(CAUSTICS)] _Scale ("World Scale", Float) = 1
		[Keyword(CAUSTICS)] _Falloff ("Mask Falloff", Float) = 1
		[Keyword(CAUSTICS)] _Speed ("Speed", Float) = 0.5
		[Keyword(CAUSTICS)] [Enum(Basic,0,Vertex Blended,1,Caustic Volumes,2)] _CausticMode ("Caustic Mode", Float) = 0
		[Keyword(CAUSTICS)] _CausticsDirection ("Direction", Vector) = (0,1,0,0)
		[Keyword(REFLECTION)] _ReflectionMask ("Reflection Mask", 2D) = "white" {}
		[Keyword(CUSTOM_COLORS, REFLECTION)] _CubeTex ("Cube Texture", Cube) = "_Skybox" {}
		[Keyword(CUSTOM_COLORS)] _IDTex ("ID Texture", 2D) = "white" {}
		[Keyword(CUSTOM_COLORS)] _CustomColor1 ("Color 1", Vector) = (1,1,1,1)
		[Keyword(CUSTOM_COLORS)] _CustomColor2 ("Color 2", Vector) = (1,1,1,1)
		[Keyword(CUSTOM_COLORS)] _CustomColor3 ("Color 3", Vector) = (1,1,1,1)
		[Keyword(CUSTOM_COLORS, REFLECTION)] [Enum(Replace,0,Add,1)] _CubeMode ("Cubemap Mode", Float) = 0
		[Keyword(CUSTOM_COLORS, REFLECTION)] _ReflectionStrength ("Reflection Strength", Float) = 1
		[Keyword(CUSTOM_COLORS)] _ReflectionFalloff ("Reflection Falloff", Float) = 1
		[Keyword(CUSTOM_LIGHTMAP)] _LightMapTex ("Light Map Texture", 2D) = "white" {}
		[Keyword(BLOOD_ABSORBER] [HideInInspector] _BloodTex ("BloodTex", 2D) = "black" {}
		[Keyword(BLOOD_FILLER)] _BloodNoiseTex ("Blood Noise Texture", 2D) = "white" {}
		[Keyword(BURNING)] _BurningTex ("Burning Texture", 2D) = "white" {}
		[Keyword(CYBER_GRIND, EMISSIVE)] _EmissiveColor ("Emissive Color", Vector) = (1,1,1,1)
		[Keyword(CYBER_GRIND, EMISSIVE)] _EmissiveTex ("Emissive Texture", 2D) = "white" {}
		[Keyword(EMISSIVE)] [Toggle] _EmissiveMask ("Use Emissive Mask (Color Alpha)", Float) = 0
		[Keyword(CYBER_GRIND, EMISSIVE)] _EmissiveIntensity ("Emissive Strength", Float) = 1
		[Keyword(CYBER_GRIND, EMISSIVE)] _EmissiveSaturation ("Emissive Saturation", Float) = 1
		[Keyword(CYBER_GRIND, EMISSIVE)] [Toggle] _UseAlbedoAsEmissive ("Use Albedo As Emissive", Float) = 1
		[Keyword(CYBER_GRIND, EMISSIVE)] [Toggle] _EmissiveReplaces ("Emissive Replaces Instead of Adding to Underlying Color", Float) = 0
		[Keyword(EMISSIVE)] [Toggle] _FakeHDR ("Fake HDR", Float) = 0
		[Keyword(EMISSIVE)] [ShowIf(_FakeHDR)] _HDRBoost ("HDR Boost", Float) = 0
		[Keyword(EMISSIVE)] _EmissiveToVertexColors ("Vertex Colors Emissive Tint", Float) = 0
		[Keyword(EMISSIVE)] [Toggle] _UseCustomFogDists ("Use Custom Fog Dists", Float) = 1
		[Keyword(CYBER_GRIND, EMISSIVE)] [ShowIf(_UseCustomFogDists(1))] _EmissiveFogStart ("Emissive Fog Start", Float) = 99999
		[Keyword(CYBER_GRIND, EMISSIVE)] [ShowIf(_UseCustomFogDists(1))] _EmissiveFogEnd ("Emissive Fog End", Float) = 99999
		[Keyword(CYBER_GRIND)] _GradientFalloff ("Gradient Falloff", Float) = 1
		[Keyword(CYBER_GRIND)] _GradientScale ("Gradient Scale", Float) = 1
		[Keyword(CYBER_GRIND)] _GradientSpeed ("Gradient Speed", Float) = 1
		[Keyword(CYBER_GRIND)] [Toggle] _PCGamerMode ("PC Gamer Mode", Float) = 0
		[Keyword(CYBER_GRIND)] _RainbowDensity ("Rainbow Density", Float) = 1
		[Keyword(DISTANCE_FADE, LIMBO_WATER_FADE)] [Toggle] _UseSoftFade ("Use Soft Fade", Float) = 0
		[Keyword(DISTANCE_FADE, LIMBO_WATER_FADE)] _NearClip ("Near Clip", Float) = 0
		[Keyword(DISTANCE_FADE, LIMBO_WATER_FADE)] _FarClip ("Far Clip", Float) = 1
		[Keyword(DISTANCE_FADE, LIMBO_WATER_FADE)] _DitherTexture ("Dither Texture", 2D) = "grey" {}
		[Keyword(ENEMY)] _BlessedFalloff ("Blessed Falloff", Float) = 1
		[Keyword(ENEMY)] _BlessedStrength ("Blessed Strength", Float) = 1
		[Keyword(ENEMY)] _Blessedmoothness ("Blessed Normal Smoothness", Range(0, 1)) = 1
		[Keyword(FRESNEL)] _FresnelColor ("Fresnel Color", Vector) = (1,1,1,1)
		[Keyword(FRESNEL)] _FresnelStrength ("Fresnel Strength", Float) = 1
		[Keyword(LIMBO_WALLS)] _GlitchTex ("Glitch Texture", 2D) = "white" {}
		[Keyword(LIMBO_WALLS)] _ChromaticAberration ("Chromatic Aberration", Float) = 2
		[Keyword(LIMBO_WALLS)] _GlitchBlockStrength ("Glitch Block Strength", Float) = 0.1
		[Keyword(LIMBO_WALLS)] _GlitchBlockColor ("Glitch Block Color", Float) = 0.1
		[Keyword(LIMBO_WALLS)] _TextureWarpingOverride ("Texture Warping Override", Float) = 0.1
		[Keyword(LIMBO_WALLS)] [Toggle] _OffAxisPanelFeature ("Allow Broken Panels (Requires NoBatch script)", Float) = 0
		[Keyword(LIMBO_WALLS)] [KeywordEnum(None, Small, Large)] _GlitchMode ("GlitchMode", Float) = 0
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
		[Keyword(REFLECTION)] _LightingContribution ("Lighting Contribution ", Float) = 0
		[Keyword(REFLECTION)] _ColorContribution ("Color Contribution", Float) = 0
		[Keyword(RADIANCE)] _BuffTex ("Buff Tex (RGB)", 2D) = "white" {}
		[Keyword(RADIANCE)] _InflateStrength ("Inflate Strength", Float) = 1
		[Keyword(SCROLLING)] _ScrollSpeed ("Custom Scroll Speed", Vector) = (0,0,0,0)
		[Keyword(SPARKLES)] [NoScaleOffset] _NoiseTex ("Noise", 2D) = "black" {}
		[Keyword(SPARKLES)] _SpecularStrength ("Reflection Strength", Float) = 1
		[Keyword(SPARKLES)] _Scattering ("Scattering", Float) = 0.25
		[Keyword(SPARKLES)] _Saturation ("Saturation", Float) = 1
		[Keyword(SPARKLES)] _NoiseScale ("UV Scale", Float) = 1
		[Keyword(SPARKLES)] _Sharpness ("Reflection Sharpness", Float) = 50
		[Keyword(SPARKLES)] _FresnelBoost ("Fresnel Boost", Float) = 1
		[Keyword(SPARKLES)] _ScatterinNearFade ("Near Fade", Float) = 0
		[Keyword(SPARKLES)] _ScatterinFarFade ("Far Fade", Float) = 200
		[Keyword(SPARKLES)] _FadeCurve ("Fade Gamma Curve", Float) = 1
		[Keyword(SPARKLES)] _SparkleSpeed ("Speed", Float) = 2
		[Keyword(TRANSMISSION)] _TransmissionColor ("Transmission Color", Vector) = (1,1,1,1)
		[Keyword(TRANSMISSION)] _TransmissionAmount ("Transmission Amount", Float) = 0
		[Keyword(TRANSMISSION)] [NoScaleOffset] _TransmissionMask ("Transmission Mask", 2D) = "white" {}
		[Keyword(VERTEX_BLENDING)] _BlendColor ("Secondary Color", Vector) = (1,1,1,1)
		[Keyword(VERTEX_BLENDING)] [NoScaleOffset] _BlendTex ("Secondary Texture", 2D) = "white" {}
		[Keyword(VERTEX_BLENDING)] [Enum(SurfaceType)] _SecondarySurfaceType ("Secondary Surface Type", Float) = 0
		[Keyword(VERTEX_BLENDING)] _SecondaryEnviroParticleColor ("Secondray Environment Particle Color", Vector) = (1,1,1,1)
		[Keyword(VERTEX_DISPLACEMENT)] [Enum(Texture,0,UV Coordinate,1,Vertex Color,2,UV Texture,3)] _VertexMode ("Vertex Displacement Mode", Float) = 0
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(0, 3))] [NoScaleOffset] _VertexNoiseTex ("Vertex Noise Texture Lookup", 2D) = "black" {}
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(0, 1, 2))] _VertexNoiseScale ("Vertex Distortion Density", Range(0, 10)) = 1
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(0, 1, 2))] _VertexNoiseSpeed ("Vertex Distortion Speed", Range(0, 10)) = 1
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(3))] _UVNoiseScale ("UV Noise Scale ", Vector) = (1,1,0,0)
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(3))] _UVNoiseSpeed ("UV Noise Speed", Vector) = (1,1,0,0)
		[Keyword(VERTEX_DISPLACEMENT)] _VertexNoiseAmplitude ("Vertex Distortion Amplitude", Range(0, 50)) = 1
		[Keyword(VERTEX_DISPLACEMENT)] _VertexScale ("Vertex Inflation Scale", Range(0, 1)) = 0
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(0))] _FlowDirection ("Vertex Distortion Flow Direction (Normalized XYZ)", Vector) = (0,1,0,1)
		[Keyword(VERTEX_DISPLACEMENT)] [Toggle] _ReverseFlow ("Reverse Flow", Float) = 0
		[Keyword(VERTEX_DISPLACEMENT)] [Toggle] _PreventClipping ("Prevent Clipping", Float) = 0
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(0, 2))] [Toggle] _VColStrength ("Green Channel Controls Strength", Float) = 0
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_VertexMode(0))] [Toggle] _LocalOffset ("Use Local Space Offset", Float) = 0
		[Keyword(VERTEX_DISPLACEMENT)] [Toggle] _RecalculateNormals ("Recalculate Normals", Float) = 0
		[Keyword(VERTEX_DISPLACEMENT)] [ShowIf(_RecalculateNormals)] _NormalOffsetScale ("Normal Offset Scale", Float) = 1
		[HideInInspector] _ForceSecondary ("Force Secondary", Float) = 0
		[HideInInspector] _BatchingID ("Batching ID", Int) = 0
		[HideInInspector] _Outline ("Assist Outline", Float) = 0
	}

	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200

		Pass {
			Tags { "LightMode"="Vertex" }
			Lighting On
			Cull [_CullMode]
			ZWrite [_ZWrite]
			BlendOp [_BlendOp]
			Blend [_SrcBlend] [_DstBlend]

			Stencil {
				Ref [_Stencil]
				Comp [_StencilComp]
				Pass [_StencilOp]
				ReadMask [_StencilReadMask]
				WriteMask [_StencilWriteMask]
			}

			CGPROGRAM
			#pragma target 3.0
			#pragma vertex vert
			#pragma fragment frag

			// Keep compiled WebGL variant count fast:
			// Fog limited to scenes used (Linear + Exp2); _FOG_*, VERTEX_LIGHTING, SCROLLING,
			// PORTAL_CLIP_PLANE, BURNING, ENEMY, ALLOW_MIPMAPS handled dynamically via uniforms.
			#pragma multi_compile _ FOG_LINEAR FOG_EXP2

			#pragma shader_feature_local _ ALPHA_TEST TRANSPARENCY
			#pragma shader_feature_local _ EMISSIVE CYBER_GRIND
			#pragma shader_feature_local _ VERTEX_BLENDING
			#pragma shader_feature_local _ REFLECTION
			#pragma shader_feature_local _ FRESNEL
			#pragma shader_feature_local _ RAIN
			#pragma shader_feature_local _ VERTEX_DISPLACEMENT
			#pragma shader_feature_local _ CAUSTICS
			#pragma shader_feature_local _ TRANSMISSION
			#pragma shader_feature_local _ CUSTOM_COLORS
			#pragma shader_feature_local _ DISTANCE_FADE LIMBO_WATER_FADE
			#pragma shader_feature_local _ SPARKLES
			#pragma shader_feature_local _ BLOOD_ABSORBER
			#pragma shader_feature_local _ FADEABLE_AMBIENT
			#pragma shader_feature_local _ LIMBO_WALLS
			#pragma shader_feature_local _ CUSTOM_LIGHTMAP
			#pragma shader_feature_local _ BLOOD_FILLER
			#pragma shader_feature_local _ BILLBOARD
			#pragma shader_feature_local _ RADIANCE

			#include "UnityCG.cginc"

			// Core properties & globals
			fixed4 _Color;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _VertexColors;
			float _VertexLighting;
			float _VertexWarpScale;
			float _Fog;
			float _Opacity;
			float _Cutoff;
			float _ForceOutlineBehind;
			float _Outline;
			float _ForceOutline;

			// PSX & global post-process/portal uniforms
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

			// Scrolling & runtime status uniforms (zero-cost when inactive)
			float4 _ScrollSpeed;
			float4 _ScrollOffset;
			float _AmbientStrength;
			float _Blessed;
			float _BlessedFalloff;
			float _BlessedStrength;
			float _Blessedmoothness;
			float _HasSandBuff;
			float _Sanded;
			float _OiledAmount;
			sampler2D _SandTex;
			sampler2D _OilSlick;
			float _BurnTime;
			float _BurnTimeFade;
			float4 _MeshScale;
			float4 _MeshCenter;
			sampler2D _BurningTex;

			// Optional feature uniforms
			#ifdef BILLBOARD
			float4 _BillboardAxes;
			float _DepthOffset;
			#endif

			#ifdef VERTEX_DISPLACEMENT
			float _VertexMode;
			sampler2D _VertexNoiseTex;
			float _VertexNoiseScale;
			float _VertexNoiseSpeed;
			float4 _UVNoiseScale;
			float4 _UVNoiseSpeed;
			float _VertexNoiseAmplitude;
			float _VertexScale;
			float4 _FlowDirection;
			float _ReverseFlow;
			float _PreventClipping;
			float _VColStrength;
			float _LocalOffset;
			float _RecalculateNormals;
			float _NormalOffsetScale;
			#endif

			#ifdef VERTEX_BLENDING
			fixed4 _BlendColor;
			sampler2D _BlendTex;
			#endif

			#if defined(EMISSIVE) || defined(CYBER_GRIND)
			float4 _EmissiveColor;
			sampler2D _EmissiveTex;
			float4 _EmissiveTex_ST;
			float _EmissiveMask;
			float _EmissiveIntensity;
			float _EmissiveSaturation;
			float _UseAlbedoAsEmissive;
			float _EmissiveReplaces;
			float _FakeHDR;
			float _HDRBoost;
			float _EmissiveToVertexColors;
			float _UseCustomFogDists;
			float _EmissiveFogStart;
			float _EmissiveFogEnd;
			#endif

			#ifdef CYBER_GRIND
			float _GradientFalloff;
			float _GradientScale;
			float _GradientSpeed;
			float _PCGamerMode;
			float _RainbowDensity;
			float4 _WorldOffset;
			#endif

			#ifdef FRESNEL
			float4 _FresnelColor;
			float _FresnelStrength;
			#endif

			#if defined(REFLECTION) || defined(CUSTOM_COLORS)
			samplerCUBE _CubeTex;
			float _CubeMode;
			float _ReflectionStrength;
			#endif

			#ifdef REFLECTION
			sampler2D _ReflectionMask;
			float _LightingContribution;
			float _ColorContribution;
			#endif

			#ifdef CUSTOM_COLORS
			sampler2D _IDTex;
			fixed4 _CustomColor1;
			fixed4 _CustomColor2;
			fixed4 _CustomColor3;
			float _ReflectionFalloff;
			#endif

			#ifdef CUSTOM_LIGHTMAP
			sampler2D _LightMapTex;
			float4 _LightMapTex_ST;
			#endif

			#ifdef CAUSTICS
			sampler2D _Cells;
			sampler2D _Perlin;
			float4 _CausticColor;
			float _Scale;
			float _Falloff;
			float _Speed;
			float _CausticMode;
			float4 _CausticsDirection;
			#if !defined(UNITY_WEBGL) && !defined(SHADER_API_GLES3) && !defined(SHADER_API_GLES)
			struct CausticVolume { float4 pos_radius; float4 color_intensity; };
			StructuredBuffer<CausticVolume> _CausticVolumeData;
			#endif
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

			#ifdef TRANSMISSION
			float4 _TransmissionColor;
			float _TransmissionAmount;
			sampler2D _TransmissionMask;
			#endif

			#ifdef SPARKLES
			sampler2D _NoiseTex;
			float _SpecularStrength;
			float _Scattering;
			float _Saturation;
			float _NoiseScale;
			float _Sharpness;
			float _FresnelBoost;
			float _ScatterinNearFade;
			float _ScatterinFarFade;
			float _FadeCurve;
			float _SparkleSpeed;
			#endif

			#if defined(DISTANCE_FADE) || defined(LIMBO_WATER_FADE)
			float _UseSoftFade;
			float _NearClip;
			float _FarClip;
			sampler2D _DitherTexture;
			float4 _DitherTexture_TexelSize;
			#endif

			#ifdef LIMBO_WATER_FADE
			int _FadePositionsCount;
			#if !defined(UNITY_WEBGL) && !defined(SHADER_API_GLES3) && !defined(SHADER_API_GLES)
			StructuredBuffer<float4> _FadePositions;
			#endif
			#endif

			#ifdef BLOOD_ABSORBER
			sampler2D _BloodTex;
			sampler2D _BloodBuffer;
			sampler2D _DilationMask;
			float _IsWashing;
			#endif

			#ifdef BLOOD_FILLER
			sampler2D _BloodNoiseTex;
			float _FillAmount;
			#endif

			#ifdef LIMBO_WALLS
			sampler2D _GlitchTex;
			sampler2D _LimboSky;
			float _LimboSkyWidth;
			float _LimboSkyHeight;
			float _ChromaticAberration;
			float _GlitchBlockStrength;
			float _GlitchBlockColor;
			float _TextureWarpingOverride;
			float _OffAxisPanelFeature;
			float _GlitchMode;
			#endif

			#ifdef RADIANCE
			sampler2D _BuffTex;
			float _InflateStrength;
			#endif

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				fixed4 color : COLOR;
				float4 uv0 : TEXCOORD0;       // xy: mainUV * affineW, zw: emissiveUV * affineW
				float4 uv1 : TEXCOORD1;       // xy: lightmapUV * affineW, z: affineW, w: camDist
				float3 worldPos : TEXCOORD2;
				float3 worldNormal : TEXCOORD3;
				fixed3 vertexLight : TEXCOORD4;
				float3 localPos : TEXCOORD5;
				UNITY_FOG_COORDS(6)
				#if defined(DISTANCE_FADE) || defined(LIMBO_WATER_FADE) || defined(LIMBO_WALLS)
				float4 screenPos : TEXCOORD7;
				#endif
			};

			#ifdef VERTEX_DISPLACEMENT
			float3 ComputeVertexDisplacementOffset(float3 samplePos, float3 dirNormal, float2 baseUV, fixed4 baseCol) {
				float flowSign = (_ReverseFlow > 0.5) ? -1.0 : 1.0;
				float3 offset = float3(0, 0, 0);
				if (_VertexMode < 0.5) {
					// 0: Texture mode
					float3 dir = normalize(_FlowDirection.xyz + 1e-5);
					float2 noiseUV = samplePos.xz * (_VertexNoiseScale * 0.1) + dir.xz * (_Time.y * _VertexNoiseSpeed * 0.25 * flowSign);
					float n = tex2Dlod(_VertexNoiseTex, float4(noiseUV, 0, 0)).r * 2.0 - 1.0;
					float strength = (_VColStrength > 0.5) ? baseCol.g : 1.0;
					if (_PreventClipping > 0.5) n = max(0.0, n);
					offset = dir * (n * _VertexNoiseAmplitude * 0.05 * strength) + dirNormal * (_VertexScale * 0.1);
				} else if (_VertexMode < 1.5) {
					// 1: UV Coordinate sine wave
					float t = _Time.y * _VertexNoiseSpeed * flowSign;
					float wave = sin(baseUV.x * _VertexNoiseScale * 6.28318 + t) * cos(baseUV.y * _VertexNoiseScale * 6.28318 + t);
					if (_PreventClipping > 0.5) wave = max(0.0, wave);
					offset = dirNormal * (wave * _VertexNoiseAmplitude * 0.05 + _VertexScale * 0.1);
				} else if (_VertexMode < 2.5) {
					// 2: Vertex Color wave
					float strength = (_VColStrength > 0.5) ? baseCol.g : baseCol.r;
					float wave = sin((samplePos.x + samplePos.y + samplePos.z) * _VertexNoiseScale + _Time.y * _VertexNoiseSpeed * flowSign);
					if (_PreventClipping > 0.5) wave = max(0.0, wave);
					offset = dirNormal * (wave * _VertexNoiseAmplitude * 0.05 * strength + _VertexScale * 0.1);
				} else {
					// 3: UV Texture scrolling lookup
					float2 noiseUV = baseUV * _UVNoiseScale.xy + _UVNoiseSpeed.xy * (_Time.y * flowSign);
					float n = tex2Dlod(_VertexNoiseTex, float4(noiseUV, 0, 0)).r * 2.0 - 1.0;
					if (_PreventClipping > 0.5) n = max(0.0, n);
					offset = dirNormal * (n * _VertexNoiseAmplitude * 0.05 + _VertexScale * 0.1);
				}
				return offset;
			}
			#endif

			inline fixed3 ApplySaturation(fixed3 c, float sat) {
				fixed luma = dot(c, fixed3(0.299, 0.587, 0.114));
				return lerp(fixed3(luma, luma, luma), c, sat);
			}

			inline fixed3 HueToRGB(float h) {
				float3 rgb = saturate(abs(fmod(h * 6.0 + float3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0);
				return rgb;
			}

			v2f vert(appdata v) {
				v2f o;
				float4 localPos = v.vertex;
				float3 localNormal = v.normal;

				#ifdef BILLBOARD
				{
					float3 objScale = float3(
						length(float3(unity_ObjectToWorld[0].x, unity_ObjectToWorld[1].x, unity_ObjectToWorld[2].x)),
						length(float3(unity_ObjectToWorld[0].y, unity_ObjectToWorld[1].y, unity_ObjectToWorld[2].y)),
						length(float3(unity_ObjectToWorld[0].z, unity_ObjectToWorld[1].z, unity_ObjectToWorld[2].z))
					);
					float3 centerWorld = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
					float3 toCam = normalize(_WorldSpaceCameraPos - centerWorld);
					float3 camUp = UNITY_MATRIX_V[1].xyz;
					if (_BillboardAxes.y > 0.5) camUp = float3(0, 1, 0);
					if (_BillboardAxes.x > 0.5) toCam.y = 0.0;
					toCam = normalize(toCam + 1e-5);
					float3 camRight = normalize(cross(camUp, toCam));
					camUp = normalize(cross(toCam, camRight));
					float3 scaledLocal = localPos.xyz * objScale;
					float3 worldBillboard = centerWorld + camRight * scaledLocal.x + camUp * scaledLocal.y + toCam * scaledLocal.z;
					localPos = mul(unity_WorldToObject, float4(worldBillboard, 1.0));
					localNormal = mul((float3x3)unity_WorldToObject, toCam);
				}
				#endif

				#ifdef VERTEX_DISPLACEMENT
				{
					float3 vNormSafe = (dot(localNormal, localNormal) > 1e-6) ? normalize(localNormal) : float3(0, 1, 0);
					if (_LocalOffset > 0.5) {
						float3 disp = ComputeVertexDisplacementOffset(localPos.xyz, vNormSafe, v.texcoord, v.color);
						if (_RecalculateNormals > 0.5) {
							float eps = max(_NormalOffsetScale * 0.05, 0.005);
							float3 t1 = normalize(abs(vNormSafe.y) < 0.99 ? cross(vNormSafe, float3(0, 1, 0)) : cross(vNormSafe, float3(1, 0, 0)));
							float3 t2 = cross(vNormSafe, t1);
							float3 p1 = (localPos.xyz + t1 * eps) + ComputeVertexDisplacementOffset(localPos.xyz + t1 * eps, vNormSafe, v.texcoord + float2(eps, 0), v.color);
							float3 p2 = (localPos.xyz + t2 * eps) + ComputeVertexDisplacementOffset(localPos.xyz + t2 * eps, vNormSafe, v.texcoord + float2(0, eps), v.color);
							float3 p0 = localPos.xyz + disp;
							localNormal = normalize(cross(p1 - p0, p2 - p0) + 1e-6);
						}
						localPos.xyz += disp;
					} else {
						// Default: apply displacement in world space so scaled meshes (e.g. 1100x Vortex) don't amplify offsets
						float3 wPos = mul(unity_ObjectToWorld, localPos).xyz;
						float3 wNorm = normalize(UnityObjectToWorldNormal(vNormSafe) + 1e-6);
						float3 worldDisp = ComputeVertexDisplacementOffset(wPos, wNorm, v.texcoord, v.color);
						if (_RecalculateNormals > 0.5) {
							float eps = max(_NormalOffsetScale * 0.05, 0.005);
							float uvEps = eps * 0.05;
							float3 t1 = normalize(abs(wNorm.y) < 0.99 ? cross(wNorm, float3(0, 1, 0)) : cross(wNorm, float3(1, 0, 0)));
							float3 t2 = cross(wNorm, t1);
							float3 p0 = wPos + worldDisp;
							float3 p1 = (wPos + t1 * eps) + ComputeVertexDisplacementOffset(wPos + t1 * eps, wNorm, v.texcoord + float2(uvEps, 0), v.color);
							float3 p2 = (wPos + t2 * eps) + ComputeVertexDisplacementOffset(wPos + t2 * eps, wNorm, v.texcoord + float2(0, uvEps), v.color);
							float3 newWNorm = normalize(cross(p1 - p0, p2 - p0) + 1e-6);
							localNormal = normalize(mul((float3x3)unity_WorldToObject, newWNorm) + 1e-6);
						}
						localPos = mul(unity_WorldToObject, float4(wPos + worldDisp, 1.0));
					}
				}
				#endif

				float3 safeLocalNormal = (dot(localNormal, localNormal) > 1e-6) ? normalize(localNormal) : float3(0, 1, 0);
				#ifdef RADIANCE
				localPos.xyz += safeLocalNormal * (_InflateStrength * 0.015);
				#endif

				o.localPos = localPos.xyz;
				float3 worldPos = mul(unity_ObjectToWorld, localPos).xyz;
				float3 worldN = UnityObjectToWorldNormal(safeLocalNormal);
				o.worldPos = worldPos;
				o.worldNormal = worldN;

				// Clip space + PSX vertex grid snapping
				float4 clipPos = UnityObjectToClipPos(localPos);
				#ifdef BILLBOARD
				clipPos.z += _DepthOffset * 0.0001;
				#endif

				if (_VertexWarping > 0.5 && _VertexWarpScale > 0.001) {
					float2 ratio = (_ScreenRatio.x > 0.001 && _ScreenRatio.y > 0.001)
						? _ScreenRatio
						: (_ScreenParams.xy / max(_ScreenParams.x, _ScreenParams.y));
					float2 grid = _VertexWarping * _VertexWarpScale * ratio;
					float wSafe = max(abs(clipPos.w), 0.0001);
					clipPos.xy = floor((clipPos.xy / wSafe) * grid) / grid * wSafe;
				}
				o.pos = clipPos;

				// PSX affine texture warping factor
				float texWarp = saturate(_TextureWarping);
				#ifdef LIMBO_WALLS
				texWarp = saturate(max(texWarp, _TextureWarpingOverride));
				#endif
				float affineW = lerp(1.0, clamp(clipPos.w, 0.35, 64.0), texWarp);

				float2 scroll = _ScrollSpeed.xy * _Time.y + _ScrollOffset.xy;
				float2 mainUV = TRANSFORM_TEX(v.texcoord, _MainTex) + scroll;
				#if defined(EMISSIVE) || defined(CYBER_GRIND)
				float2 emissiveUV = TRANSFORM_TEX(v.texcoord, _EmissiveTex) + scroll;
				#else
				float2 emissiveUV = mainUV;
				#endif
				#ifdef CUSTOM_LIGHTMAP
				float2 lmUV = TRANSFORM_TEX(v.texcoord1, _LightMapTex);
				#else
				float2 lmUV = v.texcoord1;
				#endif

				o.uv0 = float4(mainUV * affineW, emissiveUV * affineW);
				o.uv1 = float4(lmUV * affineW, affineW, length(_WorldSpaceCameraPos - worldPos));
				o.color = v.color;

				// Vertex lighting (8 Unity lights + ambient + up to 16 Portal Lights)
				float3 vLight = float3(1.0, 1.0, 1.0);
				if (_VertexLighting > 0.5) {
					vLight = ShadeVertexLightsFull(localPos, safeLocalNormal, 8, true);
					#ifdef FADEABLE_AMBIENT
					vLight = UNITY_LIGHTMODEL_AMBIENT.rgb * _AmbientStrength + (vLight - UNITY_LIGHTMODEL_AMBIENT.rgb);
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
				}
				o.vertexLight = vLight;

				UNITY_TRANSFER_FOG(o, clipPos);

				#if defined(DISTANCE_FADE) || defined(LIMBO_WATER_FADE) || defined(LIMBO_WALLS)
				o.screenPos = ComputeScreenPos(clipPos);
				#endif

				return o;
			}

			struct FragOutput {
				fixed4 color  : SV_Target0;
				half4 outline : SV_Target1;
				half4 normal  : SV_Target2;
			};

			FragOutput frag(v2f i) {
				// 1. Portal & per-renderer clip planes (always active via uniforms)
				clip(-(dot(_PortalClipPlane.xyz, i.worldPos) + _PortalClipPlane.w));
				if (_ClipPlaneCount > 0.5) {
					int cCount = min((int)(_ClipPlaneCount + 0.5), 4);
					for (int c = 0; c < cCount; c++) {
						clip(-(dot(_ClipPlanes[c].xyz, i.worldPos) + _ClipPlanes[c].w));
					}
				}

				float invW = 1.0 / max(i.uv1.z, 0.0001);
				float2 mainUV = i.uv0.xy * invW;
				float2 emissiveUV = i.uv0.zw * invW;
				float2 lmUV = i.uv1.xy * invW;

				// 2. Burn dissolve (CentaurDeath runtime uniform)
				fixed3 burnEdgeGlow = fixed3(0, 0, 0);
				if (_BurnTime > 0.0001) {
					float3 meshScaleSafe = max(_MeshScale.xyz, float3(0.001, 0.001, 0.001));
					float burnNoise = tex2D(_BurningTex, mainUV * 2.0 + float2(i.localPos.y / meshScaleSafe.y, 0.0)).r;
					float burnVal = burnNoise - (_BurnTime - 0.15);
					clip(burnVal);
					float edge = 1.0 - saturate(burnVal / max(_BurnTimeFade, 0.02));
					burnEdgeGlow = lerp(fixed3(1.0, 0.25, 0.0), fixed3(1.0, 0.95, 0.6), edge) * (edge * 3.0);
				}

				// 3. Limbo Walls skybox screen projection, glitch UVs & block overlay
				fixed3 limboGlitchColor = fixed3(0, 0, 0);
				fixed3 limboSkyColor = fixed3(1, 1, 1);
				#ifdef LIMBO_WALLS
				float2 skyUV = saturate(i.screenPos.xy / max(i.screenPos.w, 0.0001));
				if (_LimboSkyWidth > 0.5 && _LimboSkyHeight > 0.5) {
					limboSkyColor = tex2D(_LimboSky, skyUV).rgb;
				}
				if (_GlitchMode > 0.5) {
					float blockScale = (_GlitchMode > 1.5) ? 6.0 : 18.0;
					float2 blockUV = floor(mainUV * blockScale) / blockScale + floor(_Time.y * 12.0) * 0.17;
					float gNoise = tex2D(_GlitchTex, blockUV).r;
					float trig = step(1.0 - saturate(_GlitchBlockStrength), gNoise);
					float2 caShift = float2(_ChromaticAberration * 0.004 * trig, 0.0);
					if (_LimboSkyWidth > 0.5 && _LimboSkyHeight > 0.5) {
						fixed rCh = tex2D(_LimboSky, saturate(skyUV + caShift)).r;
						fixed gCh = tex2D(_LimboSky, skyUV).g;
						fixed bCh = tex2D(_LimboSky, saturate(skyUV - caShift)).b;
						limboSkyColor = fixed3(rCh, gCh, bCh);
					} else {
						fixed rCh = tex2D(_MainTex, mainUV + caShift).r;
						fixed gCh = tex2D(_MainTex, mainUV).g;
						fixed bCh = tex2D(_MainTex, mainUV - caShift).b;
						limboGlitchColor = fixed3(rCh, gCh, bCh) * (_GlitchBlockColor * trig);
					}
					mainUV.x += (gNoise - 0.5) * _GlitchBlockStrength * trig * 0.25;
				}
				#endif

				// 4. Albedo + Vertex Colors / Vertex Blending / Custom Colors
				fixed4 mainSample = tex2D(_MainTex, mainUV);
				fixed4 albedo = mainSample * _Color;
				#ifdef LIMBO_WALLS
				albedo.rgb *= limboSkyColor;
				#endif
				fixed3 lightContribution = i.vertexLight;

				#ifdef CUSTOM_COLORS
				{
					fixed4 idMask = tex2D(_IDTex, mainUV);
					fixed3 customTint = lerp(fixed3(1, 1, 1), _CustomColor1.rgb, idMask.r);
					customTint = lerp(customTint, _CustomColor2.rgb, idMask.g);
					customTint = lerp(customTint, _CustomColor3.rgb, idMask.b);
					albedo.rgb *= customTint;
				}
				#endif

				#ifdef VERTEX_BLENDING
				{
					fixed4 secSample = tex2D(_BlendTex, mainUV) * _BlendColor;
					albedo = lerp(albedo, secSample, saturate(i.color.r));
					lightContribution = lerp(fixed3(1.0, 1.0, 1.0), i.vertexLight, saturate(i.color.g));
				}
				#else
				if (_VertexColors > 0.5) {
					albedo *= i.color;
				}
				#endif

				#ifdef LIMBO_WALLS
				albedo.rgb += limboGlitchColor;
				#endif

				// 5. Cutout / Transparency / Distance Fade
				#ifdef ALPHA_TEST
				float alphaThreshold = (_Cutoff > 0.001) ? _Cutoff : min(_Opacity, 0.99);
				clip(albedo.a - alphaThreshold);
				#endif

				#ifdef TRANSPARENCY
				albedo.a *= _Opacity;
				#endif

				#if defined(DISTANCE_FADE) || defined(LIMBO_WATER_FADE)
				{
					float camDist = i.uv1.w;
					float fadeDenom = _FarClip - _NearClip;
					fadeDenom = (abs(fadeDenom) < 0.001) ? ((fadeDenom >= 0.0) ? 0.001 : -0.001) : fadeDenom;
					float fadeAlpha = 1.0;
					#ifdef DISTANCE_FADE
					fadeAlpha = saturate((camDist - _NearClip) / fadeDenom);
					#endif
					#ifdef LIMBO_WATER_FADE
					#if !defined(UNITY_WEBGL) && !defined(SHADER_API_GLES3) && !defined(SHADER_API_GLES)
					int fpCount = min(_FadePositionsCount, 32);
					for (int fi = 0; fi < fpCount; fi++) {
						float4 fp = _FadePositions[fi];
						float d = distance(i.worldPos, fp.xyz);
						float localFade = saturate((d - _NearClip) / fadeDenom);
						fadeAlpha = min(fadeAlpha, localFade);
					}
					#else
					fadeAlpha = min(fadeAlpha, saturate((camDist - _NearClip) / fadeDenom));
					#endif
					#endif
					if (_UseSoftFade > 0.5) {
						if (fadeAlpha <= 0.0005) discard;
						albedo.a *= fadeAlpha;
					} else {
						float2 scrUV = (i.screenPos.xy / max(i.screenPos.w, 0.0001)) * _ScreenParams.xy * 0.25;
						float dither = tex2D(_DitherTexture, scrUV).r;
						clip(fadeAlpha - dither);
					}
				}
				#endif

				// 6. Lighting + Custom Lightmap + Blood Filler
				float3 worldN = (dot(i.worldNormal, i.worldNormal) > 1e-6) ? normalize(i.worldNormal) : float3(0, 1, 0);
				float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos + 1e-6);

				#ifdef CUSTOM_LIGHTMAP
				lightContribution *= tex2D(_LightMapTex, lmUV).rgb;
				#endif

				fixed3 litColor = albedo.rgb * lightContribution;

				#ifdef TRANSMISSION
				{
					fixed tMask = tex2D(_TransmissionMask, mainUV).r;
					float3 lightDir = normalize(unity_LightPosition[0].xyz);
					float backLight = pow(saturate(dot(-viewDir, lightDir)), 2.0) * 0.65 + 0.35;
					litColor += albedo.rgb * _TransmissionColor.rgb * (_TransmissionAmount * tMask * backLight);
				}
				#endif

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

				#ifdef CAUSTICS
				{
					float3 cDir = normalize(_CausticsDirection.xyz + 1e-5);
					float2 cUV = (i.worldPos.xz - cDir.xz * i.worldPos.y) * (_Scale * 0.1);
					float ct = _Time.y * _Speed;
					fixed c1 = tex2D(_Cells, cUV + float2(ct * 0.3, ct * 0.2)).r;
					fixed c2 = tex2D(_Perlin, cUV * 0.7 - float2(ct * 0.25, -ct * 0.15)).r;
					float cMask = (_CausticMode > 0.5 && _CausticMode < 1.5) ? saturate(i.color.r) : 1.0;
					float falloffMask = pow(saturate(dot(worldN, cDir) * 0.5 + 0.5), max(_Falloff, 0.1));
					litColor += _CausticColor.rgb * (c1 * c2 * _CausticColor.a * cMask * falloffMask);
				}
				#endif

				// 7. Reflection / Custom Colors Cubemap / Fresnel / Sparkles
				#ifdef REFLECTION
				{
					float3 reflDir = reflect(-viewDir, worldN);
					fixed3 cubeCol = texCUBE(_CubeTex, reflDir).rgb;
					fixed reflMask = tex2D(_ReflectionMask, mainUV).r;
					float rAmt = saturate(_ReflectionStrength) * reflMask;
					fixed3 contribBase = lerp(fixed3(1, 1, 1), lightContribution, saturate(_LightingContribution))
									   * lerp(fixed3(1, 1, 1), albedo.rgb, saturate(_ColorContribution));
					cubeCol *= contribBase;
					if (_CubeMode < 0.5) {
						litColor = lerp(litColor, cubeCol, rAmt);
					} else {
						litColor += cubeCol * _ReflectionStrength * reflMask;
					}
				}
				#elif defined(CUSTOM_COLORS)
				if (_ReflectionStrength > 0.001) {
					float3 reflDir = reflect(-viewDir, worldN);
					fixed3 cubeCol = texCUBE(_CubeTex, reflDir).rgb;
					float rTerm = pow(1.0 - saturate(abs(dot(worldN, viewDir))), max(_ReflectionFalloff, 0.1));
					if (_CubeMode < 0.5) {
						litColor = lerp(litColor, cubeCol, saturate(rTerm * _ReflectionStrength));
					} else {
						litColor += cubeCol * (rTerm * _ReflectionStrength);
					}
				}
				#endif

				#ifdef FRESNEL
				{
					float fTerm = 1.0 - saturate(abs(dot(worldN, viewDir)));
					litColor += _FresnelColor.rgb * (fTerm * _FresnelStrength);
				}
				#endif

				#ifdef SPARKLES
				{
					float2 spUV = mainUV * _NoiseScale + float2(_Time.y * _SparkleSpeed * 0.1, _Time.y * _SparkleSpeed * 0.07);
					fixed spNoise = tex2D(_NoiseTex, spUV).r;
					float fBoost = 1.0 + (1.0 - saturate(abs(dot(worldN, viewDir)))) * _FresnelBoost;
					float spDot = pow(saturate(spNoise * fBoost + _Scattering * 0.25), max(_Sharpness, 1.0));
					float distFade = saturate((_ScatterinFarFade - i.uv1.w) / max(_ScatterinFarFade - _ScatterinNearFade, 0.001));
					distFade = pow(distFade, max(_FadeCurve, 0.01));
					fixed3 spCol = ApplySaturation(albedo.rgb + 0.5, _Saturation) * (_SpecularStrength * spDot * distFade);
					litColor += spCol;
				}
				#endif

				// 8. Blood Absorber (7-S) & Blood Filler (7-3)
				#ifdef BLOOD_ABSORBER
				{
					fixed4 bloodS = tex2D(_BloodTex, mainUV);
					float bloodMask = saturate(bloodS.r * (1.0 - saturate(_IsWashing)));
					litColor = lerp(litColor, fixed3(0.45, 0.02, 0.02) * lightContribution, bloodMask);
				}
				#endif

				#ifdef BLOOD_FILLER
				{
					float3 scaleSafe = max(_MeshScale.xyz, float3(0.001, 0.001, 0.001));
					float relY = (i.localPos.y - (_MeshCenter.y - scaleSafe.y * 0.5)) / scaleSafe.y;
					float bNoise = tex2D(_BloodNoiseTex, mainUV * 2.0 + float2(0.0, _Time.y * 0.05)).r * 0.15;
					float fillMask = step(relY + bNoise, _FillAmount);
					litColor = lerp(litColor, fixed3(0.55, 0.02, 0.02) * lightContribution, fillMask);
				}
				#endif

				// 9. Enemy / Runtime Status Effects (Sanded, Blessed, Oiled, Radiance, Burn Edge)
				if (_HasSandBuff > 0.5 || _Sanded > 0.5) {
					fixed3 sandCol = tex2D(_SandTex, i.worldPos.xz * 0.25 + float2(_Time.y * 0.2, _Time.y * 0.15)).rgb;
					litColor = lerp(litColor, sandCol * fixed3(1.0, 0.85, 0.35) * lightContribution, 0.65);
				}
				if (_OiledAmount > 0.001) {
					float oilAmt = saturate(_OiledAmount);
					fixed3 oilCol = tex2D(_OilSlick, mainUV * 2.0 + viewDir.xy * 0.2).rgb;
					float oilRim = pow(1.0 - saturate(abs(dot(worldN, viewDir))), 2.0);
					litColor = lerp(litColor, fixed3(0.05, 0.05, 0.07) + oilCol * (0.25 + oilRim * 0.6), oilAmt * 0.85);
				}
				if (_Blessed > 0.5) {
					float bSmooth = lerp(worldN.y, saturate(abs(dot(worldN, viewDir))), _Blessedmoothness);
					float bRim = pow(1.0 - bSmooth, max(_BlessedFalloff, 0.1));
					litColor += fixed3(0.25, 0.75, 1.0) * (bRim * max(_BlessedStrength, 0.5));
				}
				#ifdef RADIANCE
				{
					fixed3 buffCol = tex2D(_BuffTex, mainUV + _Time.y * 0.1).rgb;
					litColor += buffCol * fixed3(1.0, 0.5, 0.15) * 0.4;
				}
				#endif
				litColor += burnEdgeGlow;

				// 10. Emissive / CyberGrind
				fixed3 emissiveOut = fixed3(0, 0, 0);
				fixed emissiveReplaceMask = 0.0;
				#if defined(EMISSIVE) || defined(CYBER_GRIND)
				{
					fixed3 baseEmissive = (_UseAlbedoAsEmissive > 0.5) ? albedo.rgb : tex2D(_EmissiveTex, emissiveUV).rgb;
					baseEmissive = ApplySaturation(baseEmissive, _EmissiveSaturation);
					float intensity = max(_EmissiveIntensity, 0.0);
					if (_FakeHDR > 0.5) {
						intensity *= (1.0 + _HDRBoost);
					}
					fixed3 emCol = baseEmissive * _EmissiveColor.rgb * intensity;

					#ifdef CYBER_GRIND
					{
						float gDist = length(i.worldPos - _WorldOffset.xyz) * max(_GradientScale, 0.001);
						float wave = saturate(sin(gDist - _Time.y * _GradientSpeed) * 0.5 + 0.5);
						wave = pow(wave, max(_GradientFalloff, 0.1));
						if (_PCGamerMode > 0.5) {
							emCol *= HueToRGB(frac((i.worldPos.x + i.worldPos.z) * (_RainbowDensity * 0.02) + _Time.y * 0.25));
						}
						emCol *= lerp(0.35, 1.5, wave);
					}
					#endif

					if (_EmissiveMask > 0.5) {
						emCol *= mainSample.a;
						emissiveReplaceMask = mainSample.a;
					} else {
						emissiveReplaceMask = 1.0;
					}
					if (_EmissiveToVertexColors > 0.001) {
						emCol *= lerp(fixed3(1, 1, 1), i.color.rgb, saturate(_EmissiveToVertexColors));
					}
					emissiveOut = emCol;
				}
				#endif

				// 11. Combine lit + emissive + Fog (_FOG_ON, _FOG_OFF, _FOG_TRANSPARENT)
				fixed4 col = fixed4(litColor, albedo.a);

				if (_Fog < 0.5) {
					// _FOG_ON
					#if defined(EMISSIVE) || defined(CYBER_GRIND)
					if (_EmissiveReplaces > 0.5) {
						fixed4 baseFogged = col;
						UNITY_APPLY_FOG(i.fogCoord, baseFogged);
						if (_UseCustomFogDists > 0.5) {
							float emFog = saturate((_EmissiveFogEnd - i.uv1.w) / max(_EmissiveFogEnd - _EmissiveFogStart, 0.001));
							fixed3 emFogged = lerp(unity_FogColor.rgb, emissiveOut, emFog);
							col.rgb = lerp(baseFogged.rgb, emFogged, emissiveReplaceMask);
						} else {
							fixed4 emFogged4 = fixed4(emissiveOut, 1.0);
							UNITY_APPLY_FOG(i.fogCoord, emFogged4);
							col.rgb = lerp(baseFogged.rgb, emFogged4.rgb, emissiveReplaceMask);
						}
					} else {
						UNITY_APPLY_FOG(i.fogCoord, col);
						if (_UseCustomFogDists > 0.5) {
							float emFog = saturate((_EmissiveFogEnd - i.uv1.w) / max(_EmissiveFogEnd - _EmissiveFogStart, 0.001));
							col.rgb += emissiveOut * emFog;
						} else {
							fixed4 emF4 = fixed4(emissiveOut, 1.0);
							UNITY_APPLY_FOG_COLOR(i.fogCoord, emF4, fixed4(0, 0, 0, 0));
							col.rgb += emF4.rgb;
						}
					}
					#else
					UNITY_APPLY_FOG(i.fogCoord, col);
					#endif
				} else if (_Fog > 1.5) {
					// _FOG_TRANSPARENT: fade alpha cleanly in fog (portable across SM3.0 & WebGL2/MOBILE)
					#if defined(EMISSIVE) || defined(CYBER_GRIND)
					if (_EmissiveReplaces > 0.5) {
						col.rgb = lerp(col.rgb, emissiveOut, emissiveReplaceMask);
					} else {
						col.rgb += emissiveOut;
					}
					#endif
					fixed4 fogAlphaMask = fixed4(1.0, 1.0, 1.0, 1.0);
					UNITY_APPLY_FOG_COLOR(i.fogCoord, fogAlphaMask, fixed4(0.0, 0.0, 0.0, 0.0));
					col.a *= fogAlphaMask.r;
				} else {
					// _FOG_OFF
					#if defined(EMISSIVE) || defined(CYBER_GRIND)
					if (_EmissiveReplaces > 0.5) {
						col.rgb = lerp(col.rgb, emissiveOut, emissiveReplaceMask);
					} else {
						col.rgb += emissiveOut;
					}
					#endif
				}

				// 12. 3-MRT Outputs: Color, Outlines (RG16), WorldNormal (RGB565)
				FragOutput fout;
				fout.color = col;
				half outlineR = (half)saturate(_Outline);
				half outlineG = (half)saturate(_ForceOutline);
				#ifdef TRANSPARENCY
				fout.outline = (outlineR > 0.001h || outlineG > 0.001h) ? half4(outlineR, outlineG, 0.0h, 1.0h) : half4(0.0h, 0.0h, 0.0h, 0.0h);
				#else
				fout.outline = half4(outlineR, outlineG, 0.0h, 1.0h);
				#endif
				fout.normal = half4(worldN * 0.5 + 0.5, 1.0h);
				return fout;
			}
			ENDCG
		}
	}
	//CustomEditor "ULTRAShaderEditor"
}
