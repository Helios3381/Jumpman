// Everything behind and beside the road: buildings, trees, water, street furniture.
// One material for a whole street, so a skyline full of windows is drawn in a single call. A vertex carries
//   COLOR      colour (sRGB)
//   TEXCOORD0  pattern coordinates (one unit = one window, brick, tile …)
//   TEXCOORD1  pattern number, seed (bytes), amount (0 … 1)
//   TEXCOORD2  gloss, own light, haze, metal (signed bytes, 64 = 1)
// Windows, bricks, roof tiles, leaves and ripples are computed per pixel and softened with the size of a pixel,
// so they stay sharp on any screen and need no texture. The numbers of the patterns are listed in SceneryKit.cs (Pat).
Shader "WeddingRun/Scenery"
{
    Properties
    {
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _WrFront ("Shown from the front: shift per metre, plane", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Cull ("Cull", Float) = 2
    }

    CGINCLUDE
    #include "UnityCG.cginc"

    float4 _WrFront;

    // A building with _WrFront set is always seen straight from the front: whatever lies behind its façade slides
    // sideways by just as much as the perspective would have shifted it (FaceOn keeps the numbers up to date).
    float4 FaceOn (float4 vertex)
    {
        float3 w = mul(unity_ObjectToWorld, vertex).xyz;
        w.x += _WrFront.x * (w.z - _WrFront.y);
        return _WrFront.x == 0 ? vertex : mul(unity_WorldToObject, float4(w, 1));
    }
    ENDCG

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }
            Cull [_Cull]

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight noshadowmask
            #pragma multi_compile_fog
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            fixed4 _Color;
            // set by WorldEnvironment for every stage (linear colours)
            half3 _WrSkyTop, _WrSkyLow, _WrHorizon;
            half _WrNight;      // 1 = the windows are lit

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 what : TEXCOORD1;
                float4 mat : TEXCOORD2;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                half4 color : COLOR0;
                float4 uv : TEXCOORD0;
                half4 mat : TEXCOORD1;
                half3 normal : TEXCOORD2;
                float3 wpos : TEXCOORD3;
                half3 ambient : TEXCOORD4;
                UNITY_FOG_COORDS(5)
                SHADOW_COORDS(6)
            };

            v2f vert (appdata v)
            {
                v2f o;
                v.vertex = FaceOn(v.vertex);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.color = half4(GammaToLinearSpace(v.color.rgb) * _Color.rgb, v.color.a);
                o.uv = float4(v.uv, round(v.what.x * 255), round(v.what.y * 255) + clamp(v.what.z, 0.01, 0.98));
                o.mat = v.mat * (127.0 / 64.0);
                o.ambient = max(0, ShadeSH9(half4(o.normal, 1)));
                UNITY_TRANSFER_FOG(o, o.pos);
                TRANSFER_SHADOW(o);
                return o;
            }

            float Hash (float2 p)
            {
                float3 q = frac(p.xyx * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            // 1 between a and b, softened over one pixel
            half Band (float x, float a, float b, float w)
            {
                return saturate((x - a) / w + 0.5) * saturate((b - x) / w + 0.5);
            }

            // the sky seen in a mirror: light of the horizon below, deep sky above
            half3 Sky (half y)
            {
                half3 up = lerp(_WrSkyLow, _WrSkyTop, saturate(y * 1.7 - 0.25));
                return lerp(_WrHorizon, up, saturate(y * 3.2 + 0.12));
            }

            // light of a lit room: mostly champagne, some amber, a few cool ones
            half3 Lamp (half h)
            {
                half3 c = lerp(half3(1.0, 0.50, 0.17), half3(1.0, 0.74, 0.40), saturate(h * 1.6));
                return h > 0.9 ? half3(0.72, 0.84, 1.0) : c;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half3 toEye = normalize(_WorldSpaceCameraPos - i.wpos);
                half3 sunDir = _WorldSpaceLightPos0.xyz;
                half shadow = SHADOW_ATTENUATION(i);
                // the light of the runners comes from in front; at night it must not flood the skyline far behind them
                half dusk = _WrNight * saturate((i.wpos.z - 28.0) / 24.0);
                half3 sun = _LightColor0.rgb * (1 - 0.56 * dusk);
                half3 light = i.ambient * (1 - 0.16 * dusk) + sun * (saturate(dot(n, sunDir) * 0.88 + 0.12) * shadow);
                half3 mirrored = reflect(-toEye, n);
                half3 halfway = normalize(sunDir + toEye);
                half facing = saturate(dot(n, toEye));

                half3 base = i.color.rgb;
                half gloss = i.mat.x, glow = i.mat.y, metal = i.mat.w;
                half3 own = 0;          // light the surface gives off itself
                half glass = 0;         // 1 where the surface is a window
                half tilt = 0;          // window panes are never perfectly parallel

                float2 uv = i.uv.xy;
                float2 px = clamp(fwidth(uv), 0.0004, 0.75);
                half fine = saturate(1.7 - 2.6 * max(px.x, px.y));      // 0 when a cell is smaller than a pixel or two
                int pat = (int)(i.uv.z + 0.5);
                float seed = floor(i.uv.w);
                half amount = i.uv.w - seed;

                UNITY_BRANCH
                if (pat > 0 && pat <= 5)
                {
                    // ---------------------------------------------------- walls with windows
                    float2 c = floor(uv), f = uv - c;
                    half r1 = Hash(c + seed * 7.31), r2 = Hash(float2(c.y * 3.7 + 11.0, seed)), r3 = Hash(float2(floor((c.x + seed) / 3.0), c.y + seed * 1.3));
                    half open, frame = 1, room = 1;
                    if (pat == 1)           // glass curtain wall
                    {
                        open = Band(f.x, 0.045, 0.955, px.x) * Band(f.y, 0.1, 0.985, px.y);
                        frame = 1.18;
                    }
                    else if (pat == 2)      // windows in a wall
                    {
                        open = Band(f.x, 0.2, 0.8, px.x) * Band(f.y, 0.2, 0.83, px.y);
                        half trim = Band(f.x, 0.13, 0.87, px.x) * Band(f.y, 0.1, 0.9, px.y) - open;
                        frame = 1 + 0.2 * trim * fine;
                        room = 1 - 0.75 * Band(f.x, 0.475, 0.525, px.x) * fine;
                        room *= 0.6 + 0.4 * saturate((0.83 - f.y) * 9);
                    }
                    else if (pat == 3)      // long bands of windows
                    {
                        open = Band(f.y, 0.34, 0.9, px.y) * (1 - 0.6 * (1 - Band(f.x, 0.05, 0.95, px.x)) * fine);
                        frame = 1 + 0.1 * Band(f.y, 0.24, 0.34, px.y);
                    }
                    else if (pat == 4)      // arched windows
                    {
                        float2 q = float2(f.x - 0.5, max(f.y - 0.56, 0) * 1.55);
                        half d = length(q), w = max(px.x, px.y);
                        open = saturate((0.27 - d) / w + 0.5) * saturate((f.y - 0.14) / px.y + 0.5);
                        half trim = saturate((0.36 - d) / w + 0.5) * saturate((f.y - 0.07) / px.y + 0.5) - open;
                        frame = 1 + 0.26 * trim * fine;
                        room = 1 - 0.75 * Band(f.x, 0.478, 0.522, px.x) * fine;
                    }
                    else                    // slender piers from bottom to top, windows between them
                    {
                        open = Band(f.x, 0.3, 0.98, px.x) * Band(f.y, 0.16, 0.97, px.y);
                        frame = 0.72 + 0.62 * Band(f.x, 0.02, 0.28, px.x);
                    }
                    half on = step(r1 * 0.34 + r2 * 0.26 + r3 * 0.4, 0.16 + 0.68 * amount) * _WrNight;
                    own = Lamp(frac(r3 * 7.0 + r1 * 0.4)) * (open * on * room * (0.6 + 0.62 * f.y) * (0.45 + 0.85 * r1));
                    glass = open * (1 - on * 0.92);
                    tilt = (r1 - 0.5) * 0.16;
                    base *= lerp(frame, 0.34, open);
                    gloss = lerp(gloss, 0.9, open);
                }
                else if (pat == 6 || pat == 7)
                {
                    // ---------------------------------------------------- 6 bricks and ashlar, 7 slabs
                    float row = floor(uv.y), x = uv.x + (pat == 6 ? frac(row * 0.5) : 0);
                    float2 f = float2(frac(x), uv.y - row);
                    half stone = Band(f.x, 0.025, 0.975, px.x) * Band(f.y, 0.05, 0.95, px.y);
                    half lit = Band(f.y, 0.86, 0.95, px.y) * stone;
                    base *= 1 + (Hash(float2(floor(x), row) + seed) - 0.5) * (pat == 6 ? 0.2 : 0.09) * fine;
                    base *= lerp(lerp(1, amount * 1.6, 0.55 * fine), 1 + 0.12 * lit * fine, stone);
                }
                else if (pat == 8)
                {
                    // ---------------------------------------------------- roof tiles: round ribs, overlapping rows
                    float2 f = frac(uv);
                    half rib = 0.5 + 0.5 * cos(f.x * 6.2832);
                    half lap = saturate(f.y * 5) * (0.9 + 0.2 * f.y);
                    base *= lerp(1, (0.7 + 0.5 * rib) * (0.72 + 0.32 * lap), fine) * (1 + (Hash(floor(uv) + seed) - 0.5) * 0.14 * fine);
                }
                else if (pat == 9)
                {
                    // ---------------------------------------------------- leaves and petals
                    half shade = 0;
                    [unroll] for (int k = 0; k < 2; k++)
                    {
                        float2 q = uv + k * float2(0.47, 0.31), c = floor(q);
                        float2 f = q - c - 0.5;
                        half a = Hash(c + seed + k * 19.0) * 6.2832, s, co;
                        sincos(a, s, co);
                        f = float2(f.x * co - f.y * s, f.x * s + f.y * co) * float2(1.0, 1.9);
                        half leaf = saturate((0.46 - length(f)) * 5.0);
                        shade = max(shade, leaf * (0.45 + 0.55 * frac(a * 3.7)));
                    }
                    base *= lerp(1.04, 0.74 + 0.62 * shade, fine * amount * 1.02);
                    light = i.ambient * 1.06 + sun * (saturate(dot(n, sunDir) * 0.68 + 0.32) * lerp(0.35, 1, shadow));
                }
                else if (pat == 10)
                {
                    // ---------------------------------------------------- water: uv = metres along and across
                    float t = _Time.y;
                    float2 q = uv;
                    // three swells of different length; each fades out where it would be finer than the pixels
                    half3 fade = saturate(1.7 - px.y * float3(1.3, 3.1, 6.4));
                    half w1 = sin(q.y * 1.9 + q.x * 0.21 + t * 0.7 + 1.5 * sin(q.x * 0.29 - t * 0.23));
                    half w2 = sin(q.y * 4.4 - q.x * 0.43 - t * 1.1 + 1.3 * sin(q.x * 0.71 + q.y * 0.3 + t * 0.31));
                    half w3 = sin(q.y * 9.1 + q.x * 1.1 + t * 1.8 + 1.7 * sin(q.x * 1.63 - q.y * 0.6 - t * 0.5));
                    half wave = w1 * 0.42 * fade.x + w2 * 0.36 * fade.y + w3 * 0.3 * fade.z;
                    half away = saturate((i.wpos.z - 14.0) / 44.0);
                    half3 deep = base * (i.ambient + sun * 0.5);
                    half3 sky = lerp(_WrSkyLow, _WrHorizon, away * 0.6);
                    base = lerp(deep, sky, saturate(0.07 + 0.4 * away * away + 0.09 * wave));
                    // lights on the far shore drawn out towards the viewer, so they hang straight down on the screen
                    float3 eye = _WorldSpaceCameraPos;
                    float shore = eye.x + (i.wpos.x - eye.x) * (58.0 - eye.z) / (i.wpos.z - eye.z) - (i.wpos.x - q.x);
                    half broken = 0.3 + 0.7 * smoothstep(-0.5, 0.6, wave);
                    [unroll] for (int s = 0; s < 2; s++)
                    {
                        float at = shore * (s == 0 ? 0.36 : 0.95) + wave * (s == 0 ? 0.1 : 0.2), ci = floor(at);
                        half ch = Hash(float2(ci + s * 57.0, seed + 3.0)), cf = abs(at - ci - 0.5);
                        own += Lamp(frac(ch * 13.7)) * (saturate(1 - cf * (s == 0 ? 2.1 : 2.6)) * ch * ch * (s == 0 ? 0.42 : 0.5));
                    }
                    own *= broken * (0.1 + 0.95 * away) * amount * _WrNight;
                    // sunlight glittering by day
                    half spark = Hash(floor(float2(q.x * 1.5, q.y * 2.2)) + floor(t * 1.4));
                    own += (1 - _WrNight) * step(0.965, spark) * saturate(wave * 1.4) * 0.5 * fade.y;
                    light = 1; gloss = 0;
                }
                else if (pat == 11)
                {
                    // ---------------------------------------------------- a rose seen from the front: uv = -1 … 1
                    half r = length(uv), a = atan2(uv.y, uv.x) * 0.15915;
                    half s = frac(a * 2 + r * 2.4 + seed * 0.37);
                    base *= lerp(1, (0.62 + 0.5 * smoothstep(0.0, 0.7, s)) * (0.72 + 0.36 * r), fine);
                }
                else if (pat == 12)
                {
                    // ---------------------------------------------------- lattice in front of a lit paper screen
                    float2 f = frac(uv);
                    half paper = Band(f.x, 0.09, 0.91, px.x) * Band(f.y, 0.09, 0.91, px.y);
                    half3 warm = half3(1.0, 0.72, 0.38);
                    own = warm * paper * amount * (0.35 + 0.65 * _WrNight);
                    base = lerp(base, half3(0.86, 0.78, 0.62), paper);
                }
                else if (pat == 13)
                {
                    // ---------------------------------------------------- planks along u
                    float row = floor(uv.y);
                    half board = Band(uv.y - row, 0.04, 0.96, px.y) * Band(frac(uv.x * 0.25 + Hash(float2(row, 7.0))), 0.004, 0.996, px.x * 0.25);
                    base *= (1 + (Hash(float2(row, seed)) - 0.5) * 0.22) * lerp(1, 0.45 + 0.55 * board, fine);
                    base *= 1 + 0.05 * sin(uv.x * 9.0 + row * 2.4) * fine;
                }
                else if (pat == 15)
                {
                    // ---------------------------------------------------- polished slabs with a small dark inlay where four of them meet
                    float2 c = floor(uv), f = abs(uv - c - 0.5);
                    half inlay = saturate((0.15 - (1 - f.x - f.y)) / (px.x + px.y) + 0.5) * fine;
                    half joint = 1 - Band(uv.x - c.x, 0.01, 0.99, px.x) * Band(uv.y - c.y, 0.01, 0.99, px.y);
                    base *= 1 + (Hash(c + seed) - 0.5) * 0.08 * fine;
                    base *= lerp(lerp(1, amount * 1.6, joint * 0.6 * fine), half3(0.4, 0.24, 0.3), inlay);
                }
                else if (pat == 14)
                {
                    // ---------------------------------------------------- stripes: the colour and ivory
                    half s = Band(frac(uv.x), 0.25, 0.75, px.x);
                    base = lerp(base, half3(0.93, 0.87, 0.77), s);
                }

                // ---------------------------------------------------- light, reflections, haze
                half rim = 1 - facing; rim *= rim; rim *= rim;
                half3 sky = Sky(mirrored.y + tilt);
                half3 col3 = base * light * (1 - 0.35 * metal);

                // a band of light that glides over glass while the city moves past
                float glide = frac(i.wpos.x * 0.031 + i.wpos.y * 0.021);
                half sheen = glass * smoothstep(0.0, 0.07, glide) * smoothstep(0.2, 0.09, glide);
                col3 += sky * glass * ((0.42 + tilt * 0.6) * (1 - 0.46 * _WrNight) + 0.4 * rim + 0.3 * sheen);

                half spec = pow(saturate(dot(n, halfway)), 6 + gloss * 60) * gloss * shadow;
                half solid = gloss * (1 - glass);
                sky = lerp(sky, dot(sky, half3(0.3, 0.55, 0.15)), 0.7 * metal);     // gold stays champagne, even under a pink sky
                col3 += lerp(half3(1, 1, 1), base * 1.7, metal) * (sky * solid * (0.12 + 0.5 * rim + 0.62 * metal) + sun * spec * (0.35 + 0.9 * metal));

                own += base * glow;
                col3 = col3 * saturate(1 - glow) + own;
                UNITY_APPLY_FOG(i.fogCoord, col3);
                #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                col3 = lerp(col3, unity_FogColor.rgb, i.mat.z);
                #endif
                col3 += own * (0.22 * _WrNight * (1 - i.mat.z));      // lamps shine through the haze
                return fixed4(col3, 1);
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

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { V2F_SHADOW_CASTER; };

            v2f vert (appdata v)
            {
                v2f o;
                v.vertex = FaceOn(v.vertex);
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            float4 frag (v2f i) : SV_Target { SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
}
