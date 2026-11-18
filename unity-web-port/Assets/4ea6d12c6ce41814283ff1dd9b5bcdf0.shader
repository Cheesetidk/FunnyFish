Shader "ULTRAKILL/PostProcessV2" {
	Properties {
		[NoScaleOffset] _MainTex ("Main Texture", 2D) = "white" {}
		[NoScaleOffset] _HudTex ("Hud Texture", 2D) = "white" {}
		[NoScaleOffset] _OutlineTex ("Outline Texture", 2D) = "black" {}
		[NoScaleOffset] _Dither ("Dither Texture", 2D) = "grey" {}
		[NoScaleOffset] _VignetteTex ("Dither Texture", 2D) = "grey" {}
		[Header(Underwater Controls)] [NoScaleOffset] _NoiseTex ("Tiling Noise", 2D) = "grey" {}
		_UnderWaterScale ("Underwater Warp Scaling", Float) = 1
		_UnderWaterStrength ("Underwater Warp Strength", Float) = 1
		_UnderWaterSpeed ("Underwater Warp Speed", Float) = 1
		_JFADistance ("JFA Distance", Float) = 1
	}
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #pragma multi_compile _ UNDERWATER
            #pragma multi_compile _ DEAD
            #pragma multi_compile _ WICKED
            #pragma multi_compile _ VIGNETTE
            #pragma multi_compile _ PALETTIZE
            #pragma multi_compile _ FOOLED Fooled

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            sampler2D _HudTex;
            sampler2D _OutlineTex;
            sampler2D _Dither;
            float4 _Dither_TexelSize;
            sampler2D _VignetteTex;
            sampler2D _NoiseTex;

            float _UnderWaterScale;
            float _UnderWaterStrength;
            float _UnderWaterSpeed;
            float _JFADistance;

            // Global uniforms set by PostProcessV2_Handler / GraphicsSettings / Gameplay scripts
            float _ResY;
            float2 _VirtualRes;
            float2 _ScreenRatio;
            float _Gamma;
            float _DitherStrength;
            float _ColorPrecision;
            sampler3D _LUT;
            sampler2D _PaletteTex;
            float _Sharpness;
            float _Deathness;
            float _RandomNoiseStrength;
            float4 _HurtScreenColor;
            float4 _VignetteColor;
            float4 _UnderwaterOverlay;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            float hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 baseUV = i.screenPos.xy / max(i.screenPos.w, 1e-6);
                float2 uv = baseUV;

                #ifdef UNDERWATER
                    float2 noiseUV = uv * max(_UnderWaterScale, 0.01) + float2(_Time.y * _UnderWaterSpeed * 0.1, _Time.y * _UnderWaterSpeed * 0.07);
                    float2 n = tex2D(_NoiseTex, noiseUV).rg * 2.0 - 1.0;
                    uv += n * 0.008 * _UnderWaterStrength;
                    uv = saturate(uv);
                #endif

                half4 col = tex2D(_MainTex, uv);

                #ifdef DEAD
                    float2 ts = _MainTex_TexelSize.xy;
                    half3 cL = tex2D(_MainTex, uv - float2(ts.x, 0.0)).rgb;
                    half3 cR = tex2D(_MainTex, uv + float2(ts.x, 0.0)).rgb;
                    half3 cD = tex2D(_MainTex, uv - float2(0.0, ts.y)).rgb;
                    half3 cU = tex2D(_MainTex, uv + float2(0.0, ts.y)).rgb;
                    half3 blur = (cL + cR + cD + cU) * 0.25;
                    col.rgb = lerp(col.rgb, col.rgb + (col.rgb - blur) * 1.5, saturate(_Sharpness));
                    half lum = dot(col.rgb, half3(0.299, 0.587, 0.114));
                    col.rgb = lerp(col.rgb, half3(lum, lum, lum) * (1.0 - saturate(_Deathness) * 0.55), saturate(_Deathness));
                #endif

                #ifdef UNDERWATER
                    col.rgb = lerp(col.rgb, _UnderwaterOverlay.rgb, saturate(_UnderwaterOverlay.a));
                #endif

                // Hurt flash tint
                col.rgb = lerp(col.rgb, _HurtScreenColor.rgb, saturate(_HurtScreenColor.a));

                #ifdef VIGNETTE
                    half4 vig = tex2D(_VignetteTex, baseUV);
                    half vigMask = saturate(vig.a * (1.0 - vig.r * 0.5));
                    col.rgb = lerp(col.rgb, _VignetteColor.rgb, saturate(vigMask * _VignetteColor.a));
                #endif

                #ifdef WICKED
                    float2 vResW = (_VirtualRes.x > 1.0 && _VirtualRes.y > 1.0) ? _VirtualRes.xy : _ScreenParams.xy;
                    float2 blockUV = floor(baseUV * vResW) / vResW;
                    float staticNoise = hash12(blockUV * 100.0 + floor(_Time.y * 24.0) * 13.37);
                    col.rgb = lerp(col.rgb, half3(staticNoise, staticNoise, staticNoise), saturate(_RandomNoiseStrength * 0.35));
                #endif

                // Dithering & color precision / palette quantization
                float2 vRes = (_VirtualRes.x > 1.0 && _VirtualRes.y > 1.0) ? _VirtualRes.xy : _ScreenParams.xy;
                float2 ditherScale = (_Dither_TexelSize.x > 0.0) ? (vRes * _Dither_TexelSize.xy) : (vRes / 16.0);
                float ditherVal = (tex2D(_Dither, baseUV * ditherScale).r - 0.5) * _DitherStrength;

                float prec = (_ColorPrecision > 1.0) ? _ColorPrecision : 2048.0;

                #ifdef PALETTIZE
                    col.rgb = saturate(col.rgb + ditherVal * 0.04);
                    col.rgb = tex3D(_LUT, col.rgb).rgb;
                #else
                    if (prec < 2047.0)
                    {
                        col.rgb = floor(saturate(col.rgb + ditherVal / prec * 2.0) * prec + 0.5) / prec;
                    }
                    else
                    {
                        col.rgb = saturate(col.rgb + ditherVal * 0.01);
                    }
                #endif

                #if defined(FOOLED) || defined(Fooled)
                    half lumF = dot(col.rgb, half3(0.299, 0.587, 0.114));
                    half3 gb = lerp(half3(0.06, 0.22, 0.06), half3(0.55, 0.74, 0.06), floor(lumF * 4.0) / 3.0);
                    col.rgb = gb;
                #endif

                float gamma = (_Gamma > 0.001) ? _Gamma : 1.0;
                if (abs(gamma - 1.0) > 0.001)
                {
                    col.rgb = pow(max(col.rgb, 1e-5), 1.0 / gamma);
                }

                return half4(col.rgb, 1.0);
            }
            ENDCG
        }
    }
}
