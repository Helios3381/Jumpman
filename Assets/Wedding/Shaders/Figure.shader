// The couple, the guests and everyone in the street (see Figure.cs). One draw for a whole person: the joints are applied here, not on the CPU.
//   COLOR      colour (sRGB), a = how open to the sky (soft shade in folds and under the chin)
//   TANGENT    direction of the hair or of the thread
//   TEXCOORD0  where on the painted face or on the woven pattern
//   TEXCOORD1  material, amount, alpha, tint
//   TEXCOORD2  first joint, second joint, share of the second
// Materials: 0 plain, 1 skin, 2 face, 3 hair, 4 cloth, 5 knitwear, 6 denim, 7 pinstripe, 8 silk, 9 lace, 10 leather, 11 gold, 12 pearl, 13 tulle, 14 glass, 15 petals
Shader "WeddingRun/Figure"
{
    Properties
    {
        [NoScaleOffset] _Faces ("Painted faces (4 x 4)", 2D) = "black" {}
        [NoScaleOffset] _Weave ("Woven patterns (4 x 2)", 2D) = "gray" {}
        // the see-through copy (veil, tulle) is made by Figure.cs
        [HideInInspector] _Src ("Source", Float) = 1
        [HideInInspector] _Dst ("Destination", Float) = 0
        [HideInInspector] _ZWrite ("Depth", Float) = 1
        [HideInInspector] _Cull ("Cull", Float) = 2
    }

    CGINCLUDE
    #include "UnityCG.cginc"

    float4 _Limb[57];       // three rows of a matrix for each of the 19 joints

    struct appdata
    {
        float4 vertex : POSITION;
        float3 normal : NORMAL;
        float4 tangent : TANGENT;
        fixed4 color : COLOR;
        float2 uv : TEXCOORD0;
        float4 mat : TEXCOORD1;
        float4 limb : TEXCOORD2;
    };

    void Move (inout appdata v)
    {
        int a = (int)(v.limb.x * 255.0 + 0.5) * 3, b = (int)(v.limb.y * 255.0 + 0.5) * 3;
        float w = v.limb.z;
        float4 r0 = lerp(_Limb[a], _Limb[b], w), r1 = lerp(_Limb[a + 1], _Limb[b + 1], w), r2 = lerp(_Limb[a + 2], _Limb[b + 2], w);
        float4 p = float4(v.vertex.xyz, 1);
        v.vertex = float4(dot(r0, p), dot(r1, p), dot(r2, p), 1);
        v.normal = normalize(float3(dot(r0.xyz, v.normal), dot(r1.xyz, v.normal), dot(r2.xyz, v.normal)));
        v.tangent.xyz = float3(dot(r0.xyz, v.tangent.xyz), dot(r1.xyz, v.tangent.xyz), dot(r2.xyz, v.tangent.xyz));
    }
    ENDCG

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }
            Blend [_Src] [_Dst], One OneMinusSrcAlpha
            ZWrite [_ZWrite]
            Cull [_Cull]

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight noshadowmask
            #pragma multi_compile_fog
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _Faces, _Weave;
            float _Face;            // which of the painted faces
            half4 _Tint[5];         // colours of clothes and hair that differ from person to person; 0 stays white
            half3 _WrHorizon;       // set by WorldEnvironment for every stage

            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 color : COLOR0;
                float2 uv : TEXCOORD0;
                nointerpolation half4 mat : TEXCOORD1;
                half4 more : TEXCOORD7;         // amount, alpha
                half3 normal : TEXCOORD2;
                half3 tangent : TEXCOORD3;
                float3 wpos : TEXCOORD4;
                UNITY_FOG_COORDS(5)
                SHADOW_COORDS(6)
            };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                Move(v);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.tangent = UnityObjectToWorldDir(v.tangent.xyz);
                o.color = half4(GammaToLinearSpace(v.color.rgb) * _Tint[(int)(v.mat.w * 255.0 + 0.5)].rgb, pow(v.color.a, 1.15));
                o.uv = v.uv;
                o.mat = half4(v.mat.x * 255.0, 0, 0, 0);
                o.more = half4(v.mat.yz, 0, 0);
                UNITY_TRANSFER_FOG(o, o.pos);
                TRANSFER_SHADOW(o);
                return o;
            }

            half Sheen (half3 t, half3 n, half3 h, half shift, half power)
            {
                half d = dot(normalize(t + n * shift), h);
                return pow(max(0.0001, 1 - d * d), power);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                int mat = (int)(i.mat.x + 0.5);
                half3 n = normalize(i.normal), t = i.tangent;
                half3 v = normalize(_WorldSpaceCameraPos - i.wpos);
                if (mat == 13 && dot(n, v) < 0) n = -n;
                half3 base = i.color.rgb;
                half ao = i.color.a, amount = i.more.x, alpha = 1, sh = SHADOW_ATTENUATION(i);
                half3 sun = _LightColor0.rgb, L = _WorldSpaceLightPos0.xyz;
                float2 dx = ddx(i.uv), dy = ddy(i.uv);

                // ---- woven patterns lift and shade the surface a little
                half carve = 1, shine = 0;
                UNITY_BRANCH
                if (mat == 5 || mat == 6 || mat == 7 || mat == 9)
                {
                    half cell = mat == 5 ? 0 : mat == 9 ? 1 : mat == 6 ? 2 : 3;
                    float2 f = clamp(frac(i.uv), 0.006, 0.994);
                    half4 w = tex2Dgrad(_Weave, (f + float2(cell, 1)) * float2(0.25, 0.5), dx * float2(0.25, 0.5), dy * float2(0.25, 0.5));
                    half fine = saturate(1.7 - 3.4 * max(length(dx), length(dy)));      // quiet when a whole pattern is only a few pixels wide
                    half2 slope = half2(w.b * 2 - 1, 1 - w.a * 2) * fine;
                    half3 across = cross(n, t);
                    n = normalize(n - (across * slope.x + t * slope.y) * (mat == 5 ? 0.9 : mat == 9 ? 0.22 + 0.33 * amount : 0.25));
                    if (mat == 5) carve = lerp(0.84, 0.55 + 0.52 * w.r, fine);
                    else if (mat == 9) { carve = 0.90 + 0.13 * w.r; shine = w.r * amount; half k = w.g * 0.16; base += (1 - base) * k * (0.35 + 0.65 * base); }
                    else if (mat == 6) base *= lerp(0.98, 0.80 + 0.42 * w.g, fine);
                    else base = lerp(base, half3(0.36, 0.30, 0.26), w.g * 0.55 * amount * fine);
                }

                half ndl = dot(n, L), ndv = max(0, dot(n, v)), e = 1 - ndv;
                half3 h = normalize(L + v);
                half ndh = max(0, dot(n, h));
                half3 amb = max(0, ShadeSH9(half4(n, 1)));
                half e2 = e * e;
                half rim = e2 * e2 * (0.35 + 0.65 * saturate(n.y * 0.6 + 0.5)) * (0.4 + 0.6 * ao);
                half3 edge = lerp(_WrHorizon, 1, 0.45);
                half3 col;

                UNITY_BRANCH
                if (mat == 1 || mat == 2)
                {
                    // ---- skin: light wraps round it and turns warm where the shade begins; eyes, cheeks and mouth are painted on
                    half ink = 0;
                    UNITY_BRANCH
                    if (mat == 2 && all(saturate(i.uv) == i.uv))
                    {
                        float2 cell = float2(fmod(_Face, 4), 3 - floor(_Face / 4));
                        half4 f = tex2Dgrad(_Faces, (cell + i.uv) * 0.25, dx * 0.25, dy * 0.25);
                        ink = f.a * amount;
                        base = lerp(base, f.rgb, ink);
                    }
                    half k = pow(saturate(ndl * 0.6 + 0.4), 1.15) * sh;
                    half3 wrap = pow(k + 0.0001, half3(0.82, 1.06, 1.14)), open = pow(ao + 0.0001, half3(0.62, 0.95, 1));
                    col = base * (amb * open * half3(1.08, 1.04, 1) + sun * wrap * (0.5 + 0.5 * open));
                    col += (pow(ndh, 26) * 0.07 * sh + e2 * e2 * 0.05) * (1 - ink) * sun;
                    col += base * rim * half3(0.4, 0.3, 0.3) * edge;
                }
                else if (mat == 3)
                {
                    // ---- hair: one broad quiet band of light lies across the strands
                    half d = saturate(ndl * 0.66 + 0.34) * sh, seen = saturate(ndl * 1.3 + 0.35) * sh * (0.25 + 0.75 * ao);
                    col = base * ao * (amb * 1.15 + sun * d);
                    col += sun * seen * (Sheen(t, n, h, 0.06, 34) * amount * half3(0.20, 0.175, 0.18) + Sheen(t, n, h, -0.10, 9) * (base * 1.7 + half3(0.010, 0.008, 0.009)));
                    col += rim * 0.42 * edge * (base + half3(0.16, 0.14, 0.17));
                }
                else if (mat == 11)
                {
                    half sky = 0.35 + 0.9 * saturate(reflect(-v, n).y * 0.9 + 0.35), sp = (pow(ndh, 40) * 1.6 + pow(ndh, 8) * 0.35) * sh;
                    half3 lit = amb * 0.8 + sun * 0.55;
                    col = base * (lit * sky * 0.8 * ao + sun * (sp + 0.3 * saturate(ndl) * sh));
                }
                else if (mat == 13 || mat == 14)
                {
                    alpha = mat == 13 ? saturate(i.more.y * (0.5 + 1.5 * e2)) : saturate(i.more.y * (0.35 + 1.6 * e2) + pow(ndh, 60) * 0.8);
                    col = base * (amb * 1.05 + sun * (0.62 + 0.36 * abs(ndl)));
                }
                else
                {
                    bool soft = mat == 4 || mat == 5 || mat == 6 || mat == 7 || mat == 15;
                    half w = soft ? 0.24 : 0.12, d = saturate(ndl * (1 - w) + w) * sh;
                    base *= carve;
                    col = base * (amb * ao + sun * d * (0.45 + 0.55 * ao));
                    if (soft) col += (base * 0.8 + 0.015) * (pow(e + 0.0001, 2.6) * 0.55) * (amb + 0.5 * sun * d);
                    half sp = mat == 8 ? pow(ndh, 14) * 0.30 * amount + pow(ndh, 60) * 0.25 * amount + e2 * e * 0.12
                            : mat == 0 || mat == 10 ? pow(ndh, 10 + 70 * amount) * 0.5 * amount + e2 * e2 * 0.25 * amount
                            : mat == 9 ? pow(ndh, 24) * 0.22 * shine + e2 * e * 0.1
                            : mat == 12 ? pow(ndh, 50) * 0.8 + e2 * 0.35 : 0;
                    col += sp * (0.3 + 0.7 * sh) * sun;
                    col += rim * 0.34 * edge * (base + 0.10);
                }
                // bright places roll off instead of burning out
                col = col < 0.7 ? col : 0.7 + 0.3 * (1 - exp(-(col - 0.7) / 0.3));
                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, alpha);
            }
            ENDCG
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster

            struct v2f { V2F_SHADOW_CASTER; };

            v2f vert (appdata v)
            {
                v2f o;
                Move(v);
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            float4 frag (v2f i) : SV_Target { SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
}
