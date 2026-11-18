Shader "ULTRAKILL/PortalMask" {
	Properties {
	}
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        // Pass 0: Write portal occlusion bitmask into portalCompositeOcclusionData
        Pass
        {
            Cull Back
            ZTest LEqual
            ZWrite On
            Blend One One

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _PortalDrawBit;
            float4 _PortalClipPlane;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 worldPos : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                if (dot(_PortalClipPlane.xyz, _PortalClipPlane.xyz) > 0.0001)
                {
                    clip(dot(i.worldPos, _PortalClipPlane.xyz) + _PortalClipPlane.w);
                }
                return _PortalDrawBit;
            }
            ENDCG
        }

        // Pass 1: Occluder mesh clears occlusion data and writes depth
        Pass
        {
            Cull Back
            ZTest LEqual
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                return float4(0.0, 0.0, 0.0, 0.0);
            }
            ENDCG
        }

        // Pass 2: Write Stencil = 1 for portal silhouette
        Pass
        {
            Cull Back
            ZTest LEqual
            ZWrite Off
            ColorMask 0

            Stencil
            {
                Ref 1
                Comp Always
                Pass Replace
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _PortalClipPlane;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 worldPos : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                if (dot(_PortalClipPlane.xyz, _PortalClipPlane.xyz) > 0.0001)
                {
                    clip(dot(i.worldPos, _PortalClipPlane.xyz) + _PortalClipPlane.w);
                }
                return 0;
            }
            ENDCG
        }

        // Pass 3: Clear depth inside Stencil == 1
        Pass
        {
            Cull Back
            ZTest Always
            ZWrite On
            ColorMask 0

            Stencil
            {
                Ref 1
                Comp Equal
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.pos.z = 0.0;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                return 0;
            }
            ENDCG
        }

        // Pass 4: Recursion portal depth stamp on portalCam
        Pass
        {
            Cull Back
            ZTest Always
            ZWrite On
            ColorMask 0

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _PortalCompositeOcclusion;
            float4 _PortalDrawBit;
            float _SkipOcclusionDiscard;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float4 screenPos : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                if (_SkipOcclusionDiscard < 0.5)
                {
                    float2 uv = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                    float4 occ = tex2D(_PortalCompositeOcclusion, uv);
                    if (dot(occ, _PortalDrawBit) < 1e-7)
                    {
                        discard;
                    }
                }
                return 0;
            }
            ENDCG
        }

        // Pass 5: Composite portal color & outline inside Stencil == 1 (nested portal)
        Pass
        {
            Cull Back
            ZTest Always
            ZWrite On

            Stencil
            {
                Ref 1
                Comp Equal
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _PortalColor;
            sampler2D _PortalOutlineData;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float4 screenPos : TEXCOORD0; };
            struct fragOut { half4 color : SV_Target0; half4 outline : SV_Target1; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            fragOut frag(v2f i)
            {
                float2 uv = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                fragOut o;
                o.color = tex2D(_PortalColor, uv);
                o.outline = tex2D(_PortalOutlineData, uv);
                return o;
            }
            ENDCG
        }

        // Pass 6: Composite root portal color & outline
        Pass
        {
            Cull Back
            ZTest LEqual
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _PortalColor;
            sampler2D _PortalOutlineData;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float4 screenPos : TEXCOORD0; };
            struct fragOut { half4 color : SV_Target0; half4 outline : SV_Target1; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            fragOut frag(v2f i)
            {
                float2 uv = i.screenPos.xy / max(i.screenPos.w, 1e-5);
                fragOut o;
                o.color = tex2D(_PortalColor, uv);
                o.outline = tex2D(_PortalOutlineData, uv);
                return o;
            }
            ENDCG
        }
    }
}
