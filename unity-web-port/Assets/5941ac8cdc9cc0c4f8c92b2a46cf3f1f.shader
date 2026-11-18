Shader "Hidden/PaletteCalc" {
	Properties {
		_PaletteTex ("Palette", 2D) = "white" {}
		_Slice ("Current slice (0-1)", Range(0, 1)) = 0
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

            #include "UnityCG.cginc"

            sampler2D _PaletteTex;
            float4 _PaletteTex_TexelSize;
            float _Slice;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 target = float3(i.uv.x, i.uv.y, _Slice);
                float w = max(_PaletteTex_TexelSize.z, 1.0);
                float h = max(_PaletteTex_TexelSize.w, 1.0);

                // Bound loop iterations for WebGL2 safety while supporting up to 32x32 or 1D palettes
                int stepX = (int)max(1.0, ceil(w / 32.0));
                int stepY = (int)max(1.0, ceil(h / 16.0));
                int maxX = (int)min(w, 32.0);
                int maxY = (int)min(h, 16.0);

                float bestDist = 1e9;
                float3 bestCol = target;

                for (int y = 0; y < 16; y++)
                {
                    if (y >= maxY) break;
                    float py = ((float)(y * stepY) + 0.5) * _PaletteTex_TexelSize.y;
                    for (int x = 0; x < 32; x++)
                    {
                        if (x >= maxX) break;
                        float px = ((float)(x * stepX) + 0.5) * _PaletteTex_TexelSize.x;
                        float3 palCol = tex2Dlod(_PaletteTex, float4(px, py, 0.0, 0.0)).rgb;
                        float3 diff = target - palCol;
                        float d = dot(diff, diff);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bestCol = palCol;
                        }
                    }
                }

                return half4(bestCol, 1.0);
            }
            ENDCG
        }
    }
}
