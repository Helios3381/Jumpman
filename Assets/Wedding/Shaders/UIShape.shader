// Panels, buttons, rings and soft shadows of the UI: rounded rectangles drawn from their distance field, so they stay
// crisp at every size and screen resolution. Every parameter travels in the vertices (see UIShape.cs), so the whole UI
// shares this one material and batches together. Colours are mixed in sRGB, like in the design, then converted.
Shader "WeddingRun/UI Shape"
{
    Properties
    {
        [PerRendererData] _MainTex ("Unused", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float4 place : TEXCOORD0;   // position inside the shape (centre = 0), half size
                float4 form : TEXCOORD1;    // corner radius, border width, blur, mode (fill + 4 * detail + 16 * glint)
                float4 fill : TEXCOORD2;    // packed rgb, alpha, packed rgb, alpha
                float4 edge : TEXCOORD3;    // border: packed rgb, alpha; detail: offset, alpha
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 color : COLOR;
                float4 place : TEXCOORD0;
                float4 form : TEXCOORD1;    // w = fill
                half4 from : TEXCOORD2;
                half4 to : TEXCOORD3;
                half4 edge : TEXCOORD4;
                float4 detail : TEXCOORD5;  // offset, alpha, kind, glint
            };

            float3 unpack(float f)
            {
                f = floor(f + 0.5);
                float r = floor(f / 65536), g = floor((f - r * 65536) / 256);
                return float3(r, g, f - r * 65536 - g * 256) / 255;
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.place = v.place;
                float mode = floor(v.form.w + 0.5);
                float glint = step(16, mode);
                mode -= glint * 16;
                float kind = floor(mode / 4);
                o.form = float4(v.form.xyz, mode - kind * 4);
                o.from = half4(unpack(v.fill.x), v.fill.y);
                o.to = half4(unpack(v.fill.z), v.fill.w);
                o.edge = half4(unpack(v.edge.x), v.edge.y);
                o.detail = float4(v.edge.zw, kind, glint);
                return o;
            }

            float box(float2 p, float2 b, float r)
            {
                float2 q = abs(p) - b + r;
                return length(max(q, 0)) + min(max(q.x, q.y), 0) - r;
            }

            // gold foil: #B98D3D, #F3DFA2 32%, #CFA856 55%, #F8E9BD 78%, #B98D3D
            half3 foil(float t)
            {
                half3 a = half3(0.725, 0.553, 0.239);
                half3 c = lerp(a, half3(0.953, 0.875, 0.635), saturate(t / 0.32));
                c = lerp(c, half3(0.812, 0.659, 0.337), saturate((t - 0.32) / 0.23));
                c = lerp(c, half3(0.973, 0.914, 0.741), saturate((t - 0.55) / 0.23));
                return lerp(c, a, saturate((t - 0.78) / 0.22));
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 p = i.place.xy, b = i.place.zw;
                float px = max(length(float2(ddx(p.x), ddy(p.x))), 1e-4);   // one screen pixel, in canvas units
                float d = box(p, b, i.form.x);

                // fill: 0 top to bottom, 1 left to right, 2 foil (120 degrees), 3 disc lit from the upper left
                float t = 0.5 - 0.5 * p.y / b.y;
                if (i.form.w > 2.5) t = saturate(length(p / b - float2(-0.2, 0.4)) / 1.365);
                else if (i.form.w > 1.5) t = 0.5 + (0.866 * p.x - 0.5 * p.y) / (1.732 * b.x + b.y);
                else if (i.form.w > 0.5) t = 0.5 + 0.5 * p.x / b.x;
                half4 c = lerp(i.from, i.to, t);
                if (i.form.w > 1.5 && i.form.w < 2.5) c.rgb = foil(t);
                if (i.detail.w > 0.5) c.rgb += 0.5 * smoothstep(0.16, 0, abs(t - frac(_Time.y * 0.17) * 4 + 0.5));

                if (i.detail.z > 1.5)       // hairline frame inside the edge
                    c.rgb = lerp(c.rgb, i.edge.rgb, i.detail.y * saturate(0.5 + (1.125 - abs(d + i.detail.x + 1.125)) / px));
                else if (i.detail.z > 0.5)  // light catching the upper edge
                    c.rgb = lerp(c.rgb, 1, i.detail.y * saturate(0.5 + box(p + float2(0, i.detail.x), b, i.form.x) / px));

                if (i.form.y > 0)
                {
                    half e = i.edge.a * saturate(0.5 + (d + i.form.y) / px);
                    half a = e + c.a * (1 - e);
                    c = half4((i.edge.rgb * e + c.rgb * c.a * (1 - e)) / max(a, 0.001), a);
                }

                half cover = i.form.z > 0 ? 1 - smoothstep(-i.form.z, i.form.z, d) : saturate(0.5 - d / px);
                half alpha = c.a * cover * i.color.a;
                #ifndef UNITY_COLORSPACE_GAMMA
                c.rgb = GammaToLinearSpace(c.rgb);
                #endif
                return half4(c.rgb * i.color.rgb * alpha, alpha);
            }
            ENDCG
        }
    }
}
