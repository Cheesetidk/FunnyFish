Shader "ULTRAKILL/OutlinePx" {
	Properties {
		_MainTex ("Main Texture", 2D) = "white" {}
	}
    SubShader
    {
        Tags { "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest Always

        // Pass 0: JFA Seed pass (reusableBufferA -> reusableBufferB)
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float2 _Resolution;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 val = tex2D(_MainTex, i.uv).rg;
                if (val.x > 0.001 || val.y > 0.001)
                {
                    return float4(i.uv, 1.0, 1.0);
                }
                return float4(0.0, 0.0, 0.0, 0.0);
            }
            ENDCG
        }

        // Pass 1: JFA Step pass (Ping-pong reusableBufferB <-> reusableBufferA)
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float2 _Resolution;
            float _TestDistance;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 res = max(_Resolution, float2(1.0, 1.0));
                float2 stepUV = _TestDistance / res;
                float2 bestSeed = float2(0.0, 0.0);
                float bestDist = 1e9;

                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 sampleUV = i.uv + float2(x, y) * stepUV;
                        float2 seed = tex2Dlod(_MainTex, float4(sampleUV, 0.0, 0.0)).rg;
                        if (seed.x > 0.0 || seed.y > 0.0)
                        {
                            float2 diff = (i.uv - seed) * res;
                            float d = dot(diff, diff);
                            if (d < bestDist)
                            {
                                bestDist = d;
                                bestSeed = seed;
                            }
                        }
                    }
                }
                return float4(bestSeed, 0.0, 1.0);
            }
            ENDCG
        }

        // Pass 2: JFA Composite onto mainTex
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float2 _Resolution;
            float _OutlineDistance;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 res = max(_Resolution, float2(1.0, 1.0));
                float2 seed = tex2D(_MainTex, i.uv).rg;
                if (seed.x <= 0.0 && seed.y <= 0.0)
                    return half4(0.0, 0.0, 0.0, 0.0);

                float dist = length((i.uv - seed) * res);
                if (dist > 0.5 && dist <= _OutlineDistance)
                    return half4(0.0, 0.0, 0.0, 1.0);

                return half4(0.0, 0.0, 0.0, 0.0);
            }
            ENDCG
        }

        // Pass 3: 1-Pixel Fast Edge Outline onto mainTex
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _OutlineTex;
            float2 _Resolution;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 res = max(_Resolution, float2(1.0, 1.0));
                float2 px = 1.0 / res;

                float2 c = tex2D(_OutlineTex, i.uv).rg;
                float2 l = tex2D(_OutlineTex, i.uv - float2(px.x, 0.0)).rg;
                float2 r = tex2D(_OutlineTex, i.uv + float2(px.x, 0.0)).rg;
                float2 d = tex2D(_OutlineTex, i.uv - float2(0.0, px.y)).rg;
                float2 u = tex2D(_OutlineTex, i.uv + float2(0.0, px.y)).rg;

                float edge = max(max(length(c - l), length(c - r)), max(length(c - d), length(c - u)));
                float isOutside = step(length(c), 0.01);
                float alpha = saturate(step(0.1, edge) * isOutside);
                return half4(0.0, 0.0, 0.0, alpha);
            }
            ENDCG
        }
    }
}
