Shader "Unlit/BleedSurface" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_NoiseTex ("NoiseTex", 2D) = "white" {}
		_VisibilityMask ("VisibilityMask", 2D) = "white" {}
	}
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        ZWrite Off
        ZTest Always

        // Pass 0: Paint blood hit onto UV2 paintBuffer
        Pass
        {
            Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _HitPos;
            float4 _HitNorm;
            float4x4 _RotMat;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv1 : TEXCOORD1;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float3 worldNorm : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                float2 uv2 = v.uv1 * 2.0 - 1.0;
                #if UNITY_UV_STARTS_AT_TOP
                    uv2.y = -uv2.y;
                #endif
                o.pos = float4(uv2, 0.0, 1.0);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNorm = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 diff = i.worldPos - _HitPos.xyz;
                float dist = length(diff);
                float noise = tex2D(_NoiseTex, diff.xz * 0.5 + 0.5).r;
                float mask = saturate(1.0 - dist / (1.2 + noise * 0.6));
                return half4(mask, mask, mask, 1.0);
            }
            ENDCG
        }

        // Pass 1: Fill paintBuffer white
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; };
            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); return o; }
            half4 frag(v2f i) : SV_Target { return half4(1.0, 1.0, 1.0, 1.0); }
            ENDCG
        }

        // Pass 2: Merge paintBuffer into bloodMap with _VisibilityMask
        Pass
        {
            Blend One One
            BlendOp Max
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _VisibilityMask;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            half4 frag(v2f i) : SV_Target
            {
                half paint = tex2D(_MainTex, i.uv).r;
                half vis = tex2D(_VisibilityMask, i.uv).r;
                half res = paint * vis;
                return half4(res, res, res, 1.0);
            }
            ENDCG
        }

        // Pass 3: Wash paintBuffer out of bloodMap
        Pass
        {
            Blend One One
            BlendOp RevSub
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            half4 frag(v2f i) : SV_Target
            {
                half paint = tex2D(_MainTex, i.uv).r;
                return half4(paint, paint, paint, 1.0);
            }
            ENDCG
        }

        // Pass 4: Wash spray hits onto UV2 paintBuffer
        Pass
        {
            Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _NoiseTex;
            float _HitCount;

            #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGL)
            struct CollisionData { float3 position; float distance; };
            StructuredBuffer<CollisionData> _HitData;
            #endif

            struct appdata { float4 vertex : POSITION; float2 uv1 : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; float3 worldPos : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                float2 uv2 = v.uv1 * 2.0 - 1.0;
                #if UNITY_UV_STARTS_AT_TOP
                    uv2.y = -uv2.y;
                #endif
                o.pos = float4(uv2, 0.0, 1.0);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float mask = 0.0;
                #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGL)
                int count = (int)min(_HitCount, 32.0);
                for (int k = 0; k < count; k++)
                {
                    float d = length(i.worldPos - _HitData[k].position);
                    mask = max(mask, saturate(1.0 - d / 1.0));
                }
                #endif
                return half4(mask, mask, mask, 1.0);
            }
            ENDCG
        }

        // Pass 5: Clamp bloodMap to clampedMap
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _VisibilityMask;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            half4 frag(v2f i) : SV_Target
            {
                half b = tex2D(_MainTex, i.uv).r;
                half v = tex2D(_VisibilityMask, i.uv).r;
                half r = min(b, v);
                return half4(r, r, r, 1.0);
            }
            ENDCG
        }

        // Pass 6: Render UV2 islands into dilationMask
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv1 : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; };

            v2f vert(appdata v)
            {
                v2f o;
                float2 uv2 = v.uv1 * 2.0 - 1.0;
                #if UNITY_UV_STARTS_AT_TOP
                    uv2.y = -uv2.y;
                #endif
                o.pos = float4(uv2, 0.0, 1.0);
                return o;
            }

            half4 frag(v2f i) : SV_Target { return half4(1.0, 1.0, 1.0, 1.0); }
            ENDCG
        }

        // Pass 7: Copy visibilityMask into bloodMap
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            half4 frag(v2f i) : SV_Target
            {
                half c = tex2D(_MainTex, i.uv).r;
                return half4(c, c, c, 1.0);
            }
            ENDCG
        }
    }
}
