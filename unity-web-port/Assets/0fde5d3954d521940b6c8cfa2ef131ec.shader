Shader "ULTRAKILL/Particles/Standard Unlit" {
	Properties {
		_MainTex ("Albedo", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_BumpScale ("Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_EmissionColor ("Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DistortionStrength ("Strength", Float) = 1
		_DistortionBlend ("Blend", Range(0, 1)) = 0.5
		_SoftParticlesNearFadeDistance ("Soft Particles Near Fade", Float) = 0
		_SoftParticlesFarFadeDistance ("Soft Particles Far Fade", Float) = 1
		_CameraNearFadeDistance ("Camera Near Fade", Float) = 1
		_CameraFarFadeDistance ("Camera Far Fade", Float) = 2
		[HideInInspector] _Mode ("__mode", Float) = 0
		[HideInInspector] _ColorMode ("__colormode", Float) = 0
		[HideInInspector] _FlipbookMode ("__flipbookmode", Float) = 0
		[HideInInspector] _LightingEnabled ("__lightingenabled", Float) = 0
		[HideInInspector] _DistortionEnabled ("__distortionenabled", Float) = 0
		[HideInInspector] _EmissionEnabled ("__emissionenabled", Float) = 0
		[HideInInspector] _BlendOp ("__blendop", Float) = 0
		[HideInInspector] _SrcBlend ("__src", Float) = 1
		[HideInInspector] _DstBlend ("__dst", Float) = 0
		[HideInInspector] _ZWrite ("__zw", Float) = 1
		[HideInInspector] _Cull ("__cull", Float) = 2
		[HideInInspector] _SoftParticlesEnabled ("__softparticlesenabled", Float) = 0
		[HideInInspector] _CameraFadingEnabled ("__camerafadingenabled", Float) = 0
		[HideInInspector] _SoftParticleFadeParams ("__softparticlefadeparams", Vector) = (0,0,0,0)
		[HideInInspector] _CameraFadeParams ("__camerafadeparams", Vector) = (0,0,0,0)
		[HideInInspector] _ColorAddSubDiff ("__coloraddsubdiff", Vector) = (0,0,0,0)
		[HideInInspector] _DistortionStrengthScaled ("__distortionstrengthscaled", Float) = 0
	}
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        BlendOp [_BlendOp]
        Blend [_SrcBlend] [_DstBlend]
        ZWrite [_ZWrite]
        Cull [_Cull]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma shader_feature_local _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature_local _EMISSION
            #pragma multi_compile _ VERTEX_WARPING
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            half4 _Color;
            half _Cutoff;
            sampler2D _EmissionMap;
            half4 _EmissionColor;
            float _VertexWarping;
            float4 _PortalClipPlane;

            struct appdata
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                float4 clipPos = UnityObjectToClipPos(v.vertex);

                #ifdef VERTEX_WARPING
                    if (_VertexWarping > 0.001)
                    {
                        float4 snap = clipPos;
                        snap.xyz = clipPos.xyz / max(clipPos.w, 1e-5);
                        snap.xy = floor(snap.xy * _VertexWarping + 0.5) / _VertexWarping;
                        clipPos.xyz = snap.xyz * clipPos.w;
                    }
                #endif

                o.pos = clipPos;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                if (dot(_PortalClipPlane.xyz, _PortalClipPlane.xyz) > 0.0001)
                {
                    clip(-(dot(i.worldPos, _PortalClipPlane.xyz) + _PortalClipPlane.w));
                }
                half4 col = tex2D(_MainTex, i.uv) * _Color * i.color;

                #ifdef _ALPHATEST_ON
                    clip(col.a - _Cutoff);
                #endif

                #ifdef _EMISSION
                    col.rgb += tex2D(_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
                #endif

                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    Fallback "VertexLit"
    //CustomEditor "StandardParticlesShaderGUI"
}
