using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// The scenery of every stage, built with <see cref="Kit"/>. Far = skyline (z about 70, moves slowly), Mid = the street behind
    /// the pavement (z about 11), Front = the near pavement (z about -4.3, kept under about a metre so it never hides the lane).
    /// This file holds what the cities share: high-rises, hills, trees, lamps, railings, boats, Ferris wheels.
    /// The builders are iterators: at every "yield" the game may draw a frame, so WorldEnvironment can put a stage together little by little
    /// while the couple is still running through the one before.
    /// </summary>
    public static partial class Scenery
    {
        static float Rf(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);
        static T Pick<T>(System.Random r, params T[] a) => a[r.Next(a.Length)];
        static Color Hex(string h) => Kit.Hex(h);

        // the materials that hold the cities together
        static readonly Look Gold = ((Look)"#DDB565").Metal(0.72f), PaleGold = ((Look)"#EFD8A2").Metal(0.7f), Bronze = ((Look)"#74563A").Metal(0.55f),
                             Iron = ((Look)"#2B2836").Gloss(0.45f), Marble = ((Look)"#F1EBE2").Gloss(0.35f), Stone = "#CFC6BA", Champagne = ((Look)"#FFE0A6").Glow();

        // ------------------------------------------------------------------ high-rises

        /// <summary>
        /// A tower with a base, a shaft and a crown. style: 0 glass with cut corners, 1 stone with bays, 2 stepped with slender piers,
        /// 3 long window bands beside a lift core, 4 rounded glass, 5 glass with a sloping top.
        /// </summary>
        static void Tower(Kit k, System.Random r, float x, float z, float w, float d, float h, int style, Look wall, Look stone, string light, float lit)
        {
            Look glow = ((Look)light).Glow(0.95f), dark = Kit.Dim(wall.low, 0.62f);
            using (k.At(x, 0, z))
                switch (style)
                {
                    case 0:
                    {
                        var plan = Kit.RoundRect(w, d, Mathf.Min(w, d) * 0.15f, 1);
                        Look g = wall.With(Pat.Glass, 0.42f, 0.54f, lit);
                        k.Box(stone.With(Pat.Bands, 0.7f, 0.7f, 0.85f), 0, 0, 0, w * 1.14f, 1.5f, d * 1.1f);
                        k.Body(g, plan, 1.5f, h * 0.86f);
                        k.Body(glow, plan, h * 0.86f, h * 0.86f + 0.16f, 0.93f, 0.93f);
                        k.Body(g, plan, h * 0.86f + 0.16f, h, 0.95f, 0.95f);
                        k.Body(dark, plan, h, h + 0.5f, 0.6f, 0.56f);
                        foreach (int s in new[] { -1, 1 }) k.Box(glow, s * w * 0.37f, 1.6f, -d / 2 - 0.03f, 0.07f, h * 0.86f - 1.6f, 0.05f);
                        k.Cyl(dark, w * 0.12f, h + 0.4f, 0, 0.05f, 1.7f, 4);
                        break;
                    }
                    case 1:
                    {
                        Look s0 = stone.With(Pat.Windows, 0.52f, 0.68f, lit);
                        k.Box(stone.Shade(0.92f).With(Pat.Arches, 0.95f, 1.5f, 0.95f), 0, 0, -0.15f, w * 1.04f, 1.5f, d);
                        k.Box(s0, 0, 1.5f, 0, w, h - 1.5f, d);
                        for (int i = -1; i <= 1; i += 2) k.Box(s0, i * w * 0.29f, 1.5f, -0.22f, w * 0.27f, h - 2.4f, d);
                        k.Box(stone.Shade(1.12f, 1.12f), 0, 1.5f, -0.2f, w * 1.06f, 0.14f, d);
                        k.Box(stone.Shade(1.12f, 1.12f), 0, h, 0, w * 1.05f, 0.2f, d * 1.05f);
                        k.Box(glow, 0, h - 0.18f, -d / 2 - 0.05f, w * 0.96f, 0.07f, 0.06f);
                        k.Box(stone.Shade(0.8f, 0.85f), Rf(r, -0.2f, 0.2f) * w, h + 0.2f, 0.2f, w * 0.42f, 0.9f, d * 0.5f);
                        break;
                    }
                    case 2:
                    {
                        float[] top = { 0.62f, 0.82f, 0.94f }, s = { 1f, 0.78f, 0.52f };
                        float y = 0;
                        for (int i = 0; i < 3; i++)
                        {
                            k.Body(stone.With(Pat.Piers, 0.42f, 0.62f, lit), Kit.Rect(w, d), y, h * top[i], s[i], s[i]);
                            k.Body(stone.Shade(1.15f, 1.2f), Kit.Rect(w, d), h * top[i], h * top[i] + 0.16f, s[i] * 1.05f, s[i] * 1.05f);
                            k.Box(glow, 0, h * top[i] + 0.16f, -d * s[i] * 0.42f, w * s[i] * 0.86f, 0.08f, 0.05f);
                            y = h * top[i] + 0.16f;
                        }
                        k.Body(((Look)light).Glow(0.35f), Kit.Rect(w, d), y, h * 0.94f + 1.5f, 0.42f, 0.05f);
                        k.Cyl(PaleGold, 0, h * 0.94f + 1.4f, 0, 0.05f, 1.6f, 4, 0.01f);
                        break;
                    }
                    case 3:
                    {
                        float core = w * 0.24f;
                        k.Box(wall.With(Pat.Bands, 0.7f, 0.56f, lit), core / 2, 0, 0, w - core, h, d);
                        k.Box(stone.Shade(0.9f, 1.05f), -w / 2 + core / 2, 0, 0.1f, core, h + 0.9f, d);
                        k.Box(glow, -w / 2 + core * 0.62f, 1f, -d / 2 + 0.06f, 0.1f, h - 0.6f, 0.05f);
                        k.Box(stone, core / 2, h, 0, w - core + 0.14f, 0.18f, d + 0.14f);
                        k.Box(dark, core * 0.7f, h + 0.18f, 0.3f, w * 0.4f, 0.7f, d * 0.4f);
                        break;
                    }
                    case 4:
                    {
                        var plan = Kit.RoundRect(w, d, Mathf.Min(w, d) * 0.46f, 4);
                        k.Body(stone.With(Pat.Bands, 0.7f, 0.75f, 0.85f), plan, 0, 1.5f, 1.08f, 1.08f, true);
                        k.Body(wall.With(Pat.Glass, 0.42f, 0.56f, lit), plan, 1.5f, h * 0.93f, 1, 1, true);
                        k.Body(glow, plan, h * 0.93f, h * 0.93f + 0.14f, 1.02f, 1.02f, true);
                        k.Body(wall.With(Pat.Piers, 0.4f, 1.2f, 0.2f), plan, h * 0.93f + 0.14f, h, 0.92f, 0.82f, true);
                        k.Cyl(dark, 0, h, 0, 0.05f, 1.4f, 4);
                        break;
                    }
                    default:
                    {
                        float cut = h * 0.12f, side = r.Next(2) * 2 - 1, a = side > 0 ? h : h - cut, b = side > 0 ? h - cut : h;
                        k.Box(stone.With(Pat.Bands, 0.7f, 0.7f, 0.85f), 0, 0, 0, w * 1.1f, 1.4f, d * 1.1f);
                        k.Plate(wall.With(Pat.Glass, 0.42f, 0.54f, lit), 0, 0, 0, d, -w / 2, 1.4f, -w / 2, a, w / 2, b, w / 2, 1.4f);
                        k.Bar(glow, new Vector3(-w / 2, a, -d / 2 - 0.03f), new Vector3(w / 2, b, -d / 2 - 0.03f), 0.09f);
                        k.Box(glow, -side * w * 0.485f, 1.5f, -d / 2 - 0.03f, 0.07f, Mathf.Max(a, b) - 1.7f, 0.05f);
                        break;
                    }
                }
        }

        /// <summary>A row of different towers between x0 and x1; <paramref name="skyline"/> gives the height at x.</summary>
        static IEnumerator Row(Kit k, System.Random r, float x0, float x1, float z, System.Func<float, float> skyline, Look[] glass, Look[] stone, string[] light, float lit, float gap = 0.5f, float[] keepFree = null)
        {
            for (float x = x0; x < x1;)
            {
                float w = Rf(r, 2.9f, 5.2f), c = x + w / 2;
                bool free = false;
                if (keepFree != null) for (int i = 0; i < keepFree.Length; i += 2) if (c + w / 2 > keepFree[i] && c - w / 2 < keepFree[i + 1]) { x = keepFree[i + 1]; free = true; }
                if (free) continue;
                float h = skyline(c) * Rf(r, 0.78f, 1.18f), d = Rf(r, 2.6f, 3.8f);
                int style = r.Next(6);
                if (h < 7 && (style == 2 || style == 4)) style = 1;
                Tower(k, r, c, z + Rf(r, -1.6f, 1.6f), w, d, h, style, Pick(r, glass), Pick(r, stone), Pick(r, light), lit * Rf(r, 0.6f, 1.3f));
                x += w + Rf(r, 0.15f, 1f) * gap * 2;
                yield return null;
            }
        }

        // ------------------------------------------------------------------ hills

        /// <summary>A mountain ridge across the strip, seamless at both ends. low/high of the look: colour at the foot and on the crest.</summary>
        static void Ridge(Kit k, Look l, float w, float z, float low, float high, float turn, int waves, float depth = 14f, int steps = 90)
        {
            float H(float x)
            {
                float a = x / w * 2 * Mathf.PI, n = 0.5f + 0.27f * Mathf.Sin(a * waves + turn) + 0.15f * Mathf.Sin(a * (waves * 2 + 1) + turn * 2.7f) + 0.06f * Mathf.Sin(a * (waves * 5 + 2) + turn * 1.3f) + 0.03f * Mathf.Sin(a * (waves * 11 + 3) + turn);
                return Mathf.Lerp(low, high, Mathf.Clamp01(n));
            }
            k.Grid(l.With(Pat.Leaves, 1.5f, 1.1f, 0.42f), steps, 4, (u, v) =>
            {
                float x = (u - 0.5f) * w, h = H(x), s = 1 - (1 - v) * (1 - v);
                return new Vector3(x, h * Mathf.Lerp(v, s, 0.55f), z + depth * v);
            }, 1, 1, true, (u, v) => new Vector2(u * w / 1.5f, v * H((u - 0.5f) * w) / 1.1f));
        }

        /// <summary>A row of distant round trees.</summary>
        static IEnumerator Grove(Kit k, System.Random r, float x0, float x1, float z, float gap, float size, params Look[] leaf)
        {
            for (float x = x0; x < x1; x += gap * Rf(r, 0.7f, 1.3f))
            {
                float s = size * Rf(r, 0.78f, 1.2f), d = z + Rf(r, -0.7f, 0.7f);
                Look l = Pick(r, leaf).With(Pat.Leaves, 0.26f * size + 0.16f, 0.22f * size + 0.14f, 0.55f);
                Vector3 heart = new Vector3(x + 0.2f * s, s * 0.5f, d + 0.5f);
                k.Blob(l, new Vector3(x, s * 0.95f, d), new Vector3(s, s * 0.85f, s * 0.7f), 2, 0.12f, x, heart);
                k.Blob(l, new Vector3(x + s * 0.7f, s * 0.62f, d - 0.25f), new Vector3(s * 0.66f, s * 0.55f, s * 0.5f), 1, 0.12f, x + 2, heart);
                yield return null;
            }
        }

        // ------------------------------------------------------------------ water

        /// <summary>The level of the sea: clearly below the pavement that reaches over its edge and below the moonlight on it,
        /// clearly above the ground under it — two surfaces at one height flicker on a phone.</summary>
        const float Sea = -0.012f;

        /// <summary>Water with ripples, the light of the horizon and, at night, the long streaks of the city lights (amount).</summary>
        static void Water(Kit k, Look l, float w, float z0, float z1, float lights, float y = Sea, int seed = 1)
            => k.Ground(l.With(Pat.Water, 1, 1, lights, seed), -w / 2, w / 2, z0, z1, y);

        // ------------------------------------------------------------------ curved beams and hearts

        /// <summary>A beam that follows a line in the x-y plane (bridge decks, the lintel of a torii): h high above the line, d deep.</summary>
        static void Beam(Kit k, Look l, int n, System.Func<float, Vector3> line, float h, float d)
        {
            Vector3 up = Vector3.up * h, f = Vector3.back * d / 2, a = line(0), b = line(1);
            k.Grid(l, n, 1, (u, v) => line(u) + f + up * v);
            k.Grid(l.Shade(1.06f, 1.06f), n, 1, (u, v) => line(u) + up + f * (1 - 2 * v));
            k.Grid(l.Shade(0.6f, 0.6f), n, 1, (u, v) => line(u) - f * (1 - 2 * v));
            k.Quad(l.Shade(0.8f, 0.8f), a - f, a - f + up, a + f + up, a + f);
            k.Quad(l.Shade(0.8f, 0.8f), b + f, b + f + up, b - f + up, b - f);
        }

        /// <summary>Outline of a heart, half width 1: from the dip at the top to the right and round (t = 0 … 1).</summary>
        static Vector3 HeartLine(float t)
        {
            float a = t * 2 * Mathf.PI, s = Mathf.Sin(a);
            return new Vector3(s * s * s, (13 * Mathf.Cos(a) - 5 * Mathf.Cos(2 * a) - 2 * Mathf.Cos(3 * a) - Mathf.Cos(4 * a)) / 16f + 0.12f, 0);
        }

        /// <summary>
        /// A heart cut out of a thick plate, as they all are in this game: flat in front, straight sides.
        /// r = half its width, d = its depth, soft = how far the edge is rounded off.
        /// </summary>
        static void SolidHeart(Kit k, Look l, float x, float y, float z, float r, float d, float soft, int seg = 56)
        {
            Vector3 c = new Vector3(x, y, z), f = Vector3.back * d / 2;
            k.Grid(l, seg, 1, (u, v) => c + f + HeartLine(u) * ((r - soft) * v));
            k.Grid(l.Shade(1.12f, 1.12f), seg, 3, (u, v) =>
            {
                float a = v * Mathf.PI * 0.5f;
                return c + HeartLine(u) * (r - soft * (1 - Mathf.Sin(a))) + Vector3.back * (d / 2 - soft * (1 - Mathf.Cos(a)));
            });
            k.Grid(l.Shade(0.72f, 0.72f), seg, 1, (u, v) => c + HeartLine(u) * r + Vector3.back * Mathf.Lerp(d / 2 - soft, -d / 2, v));
            if (k.all) k.Grid(l.Shade(0.72f, 0.72f), seg, 1, (u, v) => c - f + HeartLine(1 - u) * (r * v));
        }

        // ------------------------------------------------------------------ steel lattice

        static Vector3 Corner(float half, float y, int i) => new Vector3(i == 0 || i == 3 ? -half : half, y, i < 2 ? -half : half);

        /// <summary>A square lattice mast: corner posts, rings and crossed braces; half-width h0 at y0, h1 at y1.</summary>
        static void Lattice(Kit k, float y0, float y1, float h0, float h1, int parts, float thick, Look post, Look brace)
        {
            for (int n = 0; n < parts; n++)
            {
                float a = n / (float)parts, b = (n + 1f) / parts, ya = Mathf.Lerp(y0, y1, a), yb = Mathf.Lerp(y0, y1, b), ha = Mathf.Lerp(h0, h1, a), hb = Mathf.Lerp(h0, h1, b);
                for (int i = 0; i < 4; i++)
                {
                    int j = (i + 1) % 4;
                    k.Bar(post, Corner(ha, ya, i), Corner(hb, yb, i), thick);
                    k.Bar(brace, Corner(hb, yb, i), Corner(hb, yb, j), thick * 0.7f);
                    k.Bar(brace, Corner(ha, ya, i), Corner(hb, yb, j), thick * 0.5f);
                    k.Bar(brace, Corner(ha, ya, j), Corner(hb, yb, i), thick * 0.5f);
                }
            }
        }

        // ------------------------------------------------------------------ Ferris wheel

        /// <summary>A Ferris wheel that really turns: rim of lamps, spokes and round glass cabins on a pair of legs.</summary>
        static void FerrisWheel(Kit k, float x, float y, float z, float radius, int cabins, int spokes, Look steel, string[] lamps, Look cabin, string halo, bool shadows = false)
        {
            float hub = radius + 1f;
            using (k.At(x, y, z))
            {
                float leg = radius * 0.5f, t = Mathf.Max(0.12f, radius * 0.035f);
                foreach (float zz in new[] { 0.5f, -0.5f })
                {
                    k.Bar(steel, new Vector3(-leg, 0, zz * 1.5f), new Vector3(0, hub, zz), t);
                    k.Bar(steel, new Vector3(leg, 0, zz * 1.5f), new Vector3(0, hub, zz), t);
                }
                k.Box(steel.Shade(0.8f), 0, 0, 0, leg * 2.5f, 0.35f, 2.2f);
                k.Halo(halo, 0.3f, 0, hub, 1.5f, radius * 3f, radius * 3f);
                var w = k.Moving("Wheel", 0, hub, 0);
                Vector3[] Circle(float r, float zz)
                {
                    var p = new Vector3[49];
                    for (int i = 0; i <= 48; i++) p[i] = new Vector3(Mathf.Cos(i * Mathf.PI / 24) * r, Mathf.Sin(i * Mathf.PI / 24) * r, zz);
                    return p;
                }
                float thin = Mathf.Max(0.05f, radius * 0.014f);
                w.Tube(steel, thin, 4, Circle(radius, -0.35f));
                w.Tube(steel, thin, 4, Circle(radius, 0.35f));
                w.Tube(steel, thin * 0.8f, 4, Circle(radius * 0.86f, 0));
                for (int i = 0; i < spokes; i++)
                {
                    float a = i * 2 * Mathf.PI / spokes; var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a));
                    w.Bar(steel, d * 0.2f, d * radius, thin * 0.75f);
                }
                w.Disc(((Look)"#FFE6B8").Glow(0.55f), 0, 0, -0.5f, radius * 0.075f, 14);
                if (radius > 6f)        // strings of lamps along the spokes of the great wheels
                    for (int i = 0; i < spokes; i++)
                        for (int j = 1; j <= 5; j++) { float a = i * 2 * Mathf.PI / spokes, q = radius * (0.13f + j * 0.13f); w.Bulb(((Look)lamps[(i + j) % lamps.Length]).Glow(0.9f), Mathf.Cos(a) * q, Mathf.Sin(a) * q, -0.2f, radius * 0.011f); }
                for (int i = 0; i < cabins; i++)
                {
                    float a = i * 2 * Mathf.PI / cabins;
                    w.Ball(cabin, Mathf.Cos(a) * (radius + thin * 2), Mathf.Sin(a) * (radius + thin * 2), 0, radius * 0.05f, 0, 0, 6, 4);
                }
                int bulbs = cabins * 2;
                for (int i = 0; i < bulbs; i++)
                {
                    float a = (i + 0.5f) * 2 * Mathf.PI / bulbs;
                    w.Bulb(((Look)lamps[i * lamps.Length / bulbs % lamps.Length]).Glow(), Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, -0.42f, radius * 0.024f);
                    if (i % 2 == 0) w.Bulb(((Look)lamps[(i * lamps.Length / bulbs + 1) % lamps.Length]).Glow(), Mathf.Cos(a) * radius * 0.86f, Mathf.Sin(a) * radius * 0.86f, -0.1f, radius * 0.018f);
                }
                w.Bake(shadows);
                w.root.gameObject.AddComponent<Spinner>().speed = -3f;
            }
        }
    }
}
