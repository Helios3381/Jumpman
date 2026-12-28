using System.Collections;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>What the streets of every city share: trees and flowers, lamps, benches, balustrades, awnings, signs, grand upper floors.</summary>
    public static partial class Scenery
    {
        static readonly Look Leaf = ((Look)"#2C5A48").To("#6FA873"), Bark = ((Look)"#5A4238").To("#7A5C4A"), Ivory = ((Look)"#EFE4D2").Gloss(0.2f), Walnut = ((Look)"#5A3626").Gloss(0.3f),
                             Lacquer = ((Look)"#7A1428").Gloss(0.6f), WarmRoom = ((Look)"#E9A860").To("#FFE3AE").Glow(0.9f), DarkRoom = ((Look)"#2E3258").To("#565C92").Gloss(0.95f);

        // ------------------------------------------------------------------ plants

        /// <summary>A tree about 4.5 m high: a forked trunk, a domed crown of billows in two rings, single leaves or blossoms all over it.</summary>
        static void Tree(Kit k, System.Random r, float x, float z, float s, Look bark, Look leaf, Look bloom, int tufts = 12, float width = 1, string lamps = null)
        {
            using (k.At(x, 0, z, 0, s))
            {
                float lean = Rf(r, -0.16f, 0.16f), turn = Rf(r, 0, 6f);
                Vector3 fork = new Vector3(lean, 1.75f, 0), heart = new Vector3(lean, 2.9f, 0);
                k.Tube(bark, 0.2f, 0.12f, 7, new Vector3(0, -0.02f, 0), new Vector3(lean * 0.2f, 0.8f, 0), fork);
                k.Cyl(bark.Shade(0.85f, 1), 0, 0, 0, 0.32f, 0.24f, 7, 0.18f);
                for (int i = 0; i < 10; i++)
                {
                    // 0-5 the wide lower ring, 6-8 the upper one, 9 the top
                    float a = turn + (i < 6 ? i * Mathf.PI / 3 : i * 2 * Mathf.PI / 3), ring = i < 6 ? 1.1f : i < 9 ? 0.6f : 0;
                    var c = new Vector3(lean + Mathf.Cos(a) * ring * width, (i < 6 ? 2.62f : i < 9 ? 3.3f : 3.78f) + Rf(r, -0.08f, 0.14f), Mathf.Sin(a) * ring * 0.62f);
                    float q = (i < 6 ? 0.8f : 0.84f) * Rf(r, 0.92f, 1.1f);
                    if (i < 6 && i % 2 == 1) k.Tube(bark, 0.09f, 0.04f, 5, fork + Vector3.down * 0.15f, Vector3.Lerp(fork, c, 0.55f) + Vector3.down * 0.1f, c);
                    var size = new Vector3(q * Mathf.Sqrt(width), q * 0.84f, q * 0.9f);
                    k.Blob(leaf.Shade(0.5f + 0.13f * c.y, 0.62f + 0.12f * c.y).With(Pat.Leaves, 0.3f, 0.26f, 0.55f), c, size, 2, 0.07f, i * 1.7f + x, heart);
                    k.Tufts(bloom, c, size, tufts, 0.115f, r);
                    if (lamps == null) continue;
                    for (int j = 0; j < 9; j++)
                    {
                        float b = Rf(r, 0.1f, Mathf.PI - 0.1f), y = Rf(r, -0.6f, 0.9f), m = Mathf.Sqrt(1 - y * y);
                        k.Bulb(((Look)lamps).Glow(), c.x + Mathf.Cos(b) * m * size.x * 1.03f, c.y + y * size.y * 1.03f, c.z - Mathf.Sin(b) * m * size.z * 1.05f, 0.034f);
                    }
                }
            }
        }

        /// <summary>A mound of leaves with roses spread evenly over the side that faces the road.</summary>
        static void Blossoms(Kit k, System.Random r, Vector3 c, Vector3 q, int n, float size, Look leaf, params string[] petals)
        {
            k.Blob(leaf.With(Pat.Leaves, size * 1.9f, size * 1.7f, 0.6f), c, q * 0.94f, q.x > 0.35f ? 2 : 1, 0.1f, c.x * 3 + c.z, c);
            k.Tufts(leaf.Shade(1.1f, 1.2f), c, q, n, size * 1.15f, r);
            for (int i = 0; i < n; i++)
            {
                float a = i * 2.399963f + c.x, y = 1 - 1.5f * (i + 0.5f) / n, m = Mathf.Sqrt(Mathf.Max(0, 1 - y * y));
                Look p = petals[i % petals.Length];
                k.Bloom(p.Shade(0.82f).With(Pat.Rose, 1, 1, 0.5f, i % 9 + 1), c.x + Mathf.Cos(a) * m * q.x, c.y + y * q.y, c.z - Mathf.Abs(Mathf.Sin(a)) * m * q.z, size * Rf(r, 0.86f, 1.22f));
            }
        }

        /// <summary>A stone vase on a foot, full of flowers; about 1.25 m high at s = 1.</summary>
        static void Urn(Kit k, System.Random r, float x, float y, float z, float s, Look stone, Look leaf, params string[] petals)
        {
            using (k.At(x, y, z, 0, s))
            {
                k.Lathe(stone.Shade(0.8f), 0, 0, 0, 12, true, 0.27f, 0, 0.27f, 0.08f, 0.11f, 0.14f, 0.1f, 0.24f, 0.3f, 0.4f, 0.36f, 0.6f, 0.33f, 0.66f, 0.43f, 0.73f, 0.43f, 0.8f);
                k.Lathe(Gold, 0, 0.17f, 0, 10, true, 0.12f, 0, 0.15f, 0.04f, 0.12f, 0.08f);
                k.Lathe(Gold, 0, 0.615f, 0, 12, false, 0.365f, 0, 0.36f, 0.05f);
                Blossoms(k, r, new Vector3(0, 0.95f, 0), new Vector3(0.47f, 0.32f, 0.42f), 15, 0.115f, leaf, petals);
            }
        }

        /// <summary>A clipped hedge with rounded edges.</summary>
        static void Hedge(Kit k, System.Random r, Look leaf, float x, float y, float z, float w, float h, float d)
        {
            int n = Mathf.Max(4, Mathf.RoundToInt(w / 0.4f));
            Vector3 F(float u, float v)
            {
                float t = v * Mathf.PI * 0.75f, e = Mathf.Pow(Mathf.Clamp01(1 - Mathf.Pow(Mathf.Abs(2 * u - 1), 14)), 0.5f);
                float cs = Mathf.Cos(t), sn = Mathf.Sin(t);
                return new Vector3(x + (u - 0.5f) * w, y + h * Mathf.Pow(Mathf.Abs(sn), 0.4f) * (0.9f + 0.1f * e), z - d / 2 * Mathf.Sign(cs) * Mathf.Pow(Mathf.Abs(cs), 0.4f) * (0.8f + 0.2f * e));
            }
            k.Grid(leaf.With(Pat.Leaves, 0.2f, 0.17f, 0.62f), n, 7, F, 1, 1, true, (u, v) => new Vector2(u * w / 0.2f, v * (h + d) / 0.17f));
            foreach (int s in new[] { -1, 1 }) k.Blob(leaf.With(Pat.Leaves, 0.2f, 0.17f, 0.62f), new Vector3(x + s * (w / 2 - 0.06f), y + h * 0.5f, z), new Vector3(0.12f, h * 0.5f, d * 0.46f), 1, 0.06f, x, new Vector3(x, y, z));
            k.Tufts(leaf.Shade(1, 1.15f), new Vector3(x, y + h * 0.62f, z), new Vector3(w * 0.5f, h * 0.42f, d * 0.5f), Mathf.RoundToInt(w * 5), 0.07f, r);
        }

        /// <summary>A garland of roses and leaves along a hanging rope.</summary>
        static void Garland(Kit k, System.Random r, Vector3 a, Vector3 b, float sag, int n, float size, Look leaf, params string[] petals)
        {
            var rope = Kit.Hang(a, b, sag, n);
            for (int i = 0; i <= n; i++)
            {
                Look p = petals[i % petals.Length];
                k.Tufts(leaf, rope[i], Vector3.one * size, 3, size * 1.1f, r);
                k.Bloom(p.Shade(0.82f).With(Pat.Rose, 1, 1, 0.5f, i % 9 + 1), rope[i].x, rope[i].y, rope[i].z, size * Rf(r, 0.88f, 1.18f));
            }
        }

        /// <summary>A silk lantern with ribs, gilded caps and a tassel; y = its middle.</summary>
        static void Lantern(Kit k, float x, float y, float z, float s, bool tassel = true, string silk = "#E0242C")
        {
            Look body = ((Look)silk).To(Kit.Mix(silk, "#FFB45E", 0.55f)).Glow(1.45f).With(Pat.Tiles, 0.2f * s, 1000f);
            k.Lathe(body, x, y - 0.36f * s, z, 12, true, 0.16f * s, 0, 0.29f * s, 0.12f * s, 0.34f * s, 0.32f * s, 0.29f * s, 0.55f * s, 0.16f * s, 0.7f * s);
            k.Lathe(Gold, x, y + 0.33f * s, z, 8, false, 0.17f * s, 0, 0.17f * s, 0.07f * s, 0.05f * s, 0.12f * s, 0.02f * s, 0.24f * s);
            k.Lathe(Gold, x, y - 0.44f * s, z, 8, false, 0.11f * s, 0, 0.17f * s, 0.03f * s, 0.17f * s, 0.09f * s);
            if (!tassel) return;
            k.Box("#C8202A", x, y - 0.56f * s, z, 0.03f * s, 0.14f * s, 0.03f * s);
            k.Lathe(((Look)"#E8A84A").To("#C8202A"), x, y - 0.86f * s, z, 6, false, 0.075f * s, 0, 0.05f * s, 0.24f * s, 0.03f * s, 0.3f * s);
        }

        /// <summary>Glazed ridge that rises into two swallowtails at its ends (southern Chinese temples and houses).</summary>
        static void SwallowTail(Kit k, Look l, float x, float y, float z, float w, float rise, float thick, int n = 14)
        {
            var p = new Vector3[n + 1];
            for (int i = 0; i <= n; i++) { float t = i * 2f / n - 1; p[i] = new Vector3(x + t * w / 2, y + rise * Mathf.Pow(Mathf.Abs(t), 3.4f), z); }
            k.Tube(l, thick, 6, p);
        }

        // ------------------------------------------------------------------ street furniture

        /// <summary>Cast-iron lamp with one to three globes of frosted glass, and its light on the ground.</summary>
        static void StreetLamp(Kit k, float x, float z, float h, int globes, Look iron, string light)
        {
            using (k.At(x, 0, z))
            {
                k.Lathe(iron, 0, 0, 0, 8, true, 0.3f, 0, 0.29f, 0.16f, 0.19f, 0.26f, 0.16f, 0.6f, 0.21f, 0.7f, 0.12f, 0.84f, 0.085f, 1.15f, 0.062f, h - 0.55f, 0.05f, h - 0.3f);
                k.Lathe(Gold, 0, 0.62f, 0, 8, true, 0.17f, 0, 0.23f, 0.06f, 0.17f, 0.12f);
                k.Lathe(Gold, 0, h - 1.05f, 0, 8, true, 0.07f, 0, 0.12f, 0.06f, 0.07f, 0.12f);
                Look globe = ((Look)light).To("#FFF7E6").Glow(1.05f);
                void Globe(float gx, float gy, float gr)
                {
                    k.Lathe(Gold, gx, gy - gr * 1.5f, 0, 8, true, 0.03f, 0, 0.1f, gr * 0.35f, 0.12f, gr * 0.6f);
                    k.Ball(globe, gx, gy, 0, gr, 0, 0, 12, 8);
                    k.Lathe(Gold, gx, gy + gr * 0.86f, 0, 8, true, 0.1f, 0, 0.05f, 0.05f, 0.02f, 0.16f, 0f, 0.2f);
                }
                if (globes != 2) Globe(0, h + 0.05f, 0.27f);
                else k.Lathe(Gold, 0, h - 0.32f, 0, 8, true, 0.05f, 0, 0.09f, 0.07f, 0.03f, 0.16f, 0f, 0.42f);
                if (globes > 1)
                    foreach (int s in new[] { -1, 1 })
                    {
                        k.Tube(iron, 0.035f, 5, new Vector3(0, h - 1f, 0), new Vector3(s * 0.26f, h - 0.86f, 0), new Vector3(s * 0.5f, h - 0.95f, 0), new Vector3(s * 0.66f, h - 0.8f, 0), new Vector3(s * 0.66f, h - 0.56f, 0));
                        k.Tube(iron, 0.024f, 5, new Vector3(s * 0.05f, h - 0.62f, 0), new Vector3(s * 0.3f, h - 0.6f, 0), new Vector3(s * 0.4f, h - 0.76f, 0), new Vector3(s * 0.28f, h - 0.86f, 0));
                        Globe(s * 0.66f, h - 0.28f, 0.23f);
                    }
                float w = globes > 1 ? 4f : 3f;
                k.Halo(light, 0.5f, 0, h - 0.1f, -0.4f, w, 2.9f);
                k.Pool(light, 0.42f, 0, -0.8f, 6.6f, 4.8f);
            }
        }

        /// <summary>Park bench: cast-iron ends with gilded knobs, wooden slats.</summary>
        static void Bench(Kit k, float x, float z, Look wood, float w = 1.8f)
        {
            using (k.At(x, 0, z))
            {
                foreach (int s in new[] { -1, 1 })
                {
                    float e = s * w * 0.44f;
                    k.Tube(Iron, 0.038f, 5, new Vector3(e, 0, -0.26f), new Vector3(e, 0.2f, -0.2f), new Vector3(e, 0.43f, -0.22f), new Vector3(e, 0.44f, 0.14f), new Vector3(e, 0.98f, 0.3f));
                    k.Tube(Iron, 0.038f, 5, new Vector3(e, 0.42f, 0.12f), new Vector3(e, 0.2f, 0.16f), new Vector3(e, 0, 0.3f));
                    k.Tube(Iron, 0.032f, 5, new Vector3(e, 0.42f, -0.24f), new Vector3(e, 0.66f, -0.28f), new Vector3(e, 0.7f, 0.2f));
                    k.Ball(Gold, e, 0.68f, -0.29f, 0.06f, 0, 0, 6, 4);
                }
                for (int i = 0; i < 3; i++)
                {
                    k.Box(wood, 0, 0.43f, -0.2f + i * 0.16f, w, 0.05f, 0.13f);
                    k.Slab(wood, new Vector3(0, 0.6f + i * 0.155f, 0.17f + i * 0.045f), new Vector3(w, 0.12f, 0.04f), new Vector3(16, 0, 0));
                }
            }
        }

        /// <summary>Stone balustrade: turned balusters between piers.</summary>
        static IEnumerator Balustrade(Kit k, float x0, float x1, float z, Look stone, float h = 0.95f, float span = 3f, float gap = 0.34f)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / span));
            float step = (x1 - x0) / n, mid = (x0 + x1) / 2;
            k.Box(stone.Shade(0.8f, 0.9f), mid, 0, z, x1 - x0, 0.15f, 0.36f);
            k.Box(stone, mid, h - 0.13f, z, x1 - x0, 0.13f, 0.34f);
            for (int i = 0; i <= n; i++)
            {
                float x = x0 + i * step;
                k.Box(stone.Shade(0.85f), x, 0, z - 0.02f, 0.44f, h + 0.03f, 0.44f);
                k.Box(stone.Shade(1.06f, 1.06f), x, h + 0.03f, z - 0.02f, 0.54f, 0.09f, 0.54f);
                if (i == n) break;
                int m = Mathf.RoundToInt((step - 0.44f) / gap);
                for (int j = 0; j < m; j++)
                    k.Lathe(stone.Shade(0.86f), x + 0.22f + (j + 0.5f) * (step - 0.44f) / m, 0.15f, z, 7, true, 0.09f, 0, 0.05f, 0.07f, 0.1f, 0.24f, 0.05f, 0.46f, 0.045f, 0.56f, 0.08f, h - 0.28f);
                yield return null;
            }
        }

        /// <summary>Iron railing with a gilded handrail.</summary>
        static void Railing(Kit k, float x0, float x1, float y, float z, float h, float gap, Look iron, Look rail, float bar = 0.04f)
        {
            float mid = (x0 + x1) / 2, w = x1 - x0;
            int n = Mathf.RoundToInt(w / gap);
            k.Box(rail, mid, y + h - 0.06f, z, w + 0.06f, 0.06f, 0.08f);
            k.Box(iron, mid, y + 0.06f, z, w, 0.05f, 0.05f);
            for (int i = 0; i <= n; i++) k.Box(iron, x0 + i * w / n, y + 0.06f, z, bar, h - 0.12f, bar);
        }

        /// <summary>Cloth awning with a scalloped, gold-edged border; y and z = where it leaves the wall.</summary>
        static void Awning(Kit k, Look cloth, bool striped, float x, float y, float z, float w, float drop, float depth, int scallops)
        {
            Look c = striped ? cloth.With(Pat.Stripes, 1, 1) : cloth;
            float yf = y - drop, zf = z - depth;
            k.Grid(c, scallops, 3, (u, v) => new Vector3(x + (u - 0.5f) * w, yf + drop * Mathf.Pow(v, 1.25f), zf + depth * v), scallops, 1);
            float Edge(float u) => 0.12f + 0.11f * Mathf.Abs(Mathf.Sin(u * Mathf.PI * scallops));
            k.Grid(c.Shade(0.85f, 0.95f), scallops * 5, 1, (u, v) => new Vector3(x + (u - 0.5f) * w, yf - Edge(u) * (1 - v), zf), scallops, 1, false);
            k.Grid(PaleGold.Plain().Glow(0.25f), scallops * 5, 1, (u, v) => new Vector3(x + (u - 0.5f) * w, yf - Edge(u) - 0.035f * (1 - v), zf - 0.01f), 1, 1, false);
            foreach (int s in new[] { -1, 1 })
            {
                Vector3 a = new Vector3(x + s * w / 2, yf, zf), b = new Vector3(x + s * w / 2, y, z), d = new Vector3(x + s * w / 2, yf, z);
                if (s > 0) k.Quad(cloth.Shade(0.75f), a, b, b, d); else k.Quad(cloth.Shade(0.75f), d, b, b, a);
            }
        }

        /// <summary>A board in a gilded frame with raised letters; x, y = its middle.</summary>
        static void Sign(Kit k, string text, float x, float y, float z, float w, float h, Look board, string letters, float size, Look frame)
        {
            k.Box(frame, x, y - h / 2 - 0.07f, z + 0.02f, w + 0.14f, h + 0.14f, 0.12f);
            k.Box(board, x, y - h / 2, z - 0.03f, w, h, 0.1f);
            if (!string.IsNullOrEmpty(text)) k.Text(text, Hex(letters), x, y, z - 0.1f, size);
        }

        /// <summary>A little lamp on a cord.</summary>
        static void Pendant(Kit k, float x, float y, float z, float cord, float s, Look shade)
        {
            k.Box(Iron, x, y, z, 0.025f, cord, 0.025f);
            k.Lathe(shade, x, y - 0.2f * s, z, 10, true, 0.26f * s, 0, 0.22f * s, 0.08f * s, 0.07f * s, 0.19f * s, 0.03f * s, 0.24f * s);
            k.Ball(Champagne, x, y - 0.2f * s, z, 0.11f * s, 0, 0, 8, 5);
        }

        // ------------------------------------------------------------------ paving

        /// <summary>The street behind the kerb: polished slabs, a dark border and a thin line of brass between them.</summary>
        static void Paving(Kit k, float w, Look slabs, Look border, string brass, Pat pattern = Pat.Inlay, float cell = 1.5f, float z0 = -6f, float z1 = 9f)
        {
            const float b = 0.9f;
            k.Ground(border.Gloss(0.3f).With(Pat.Slabs, 0.9f, 0.9f, 0.5f), -w / 2, w / 2, z0, z0 + b, 0.012f);
            k.Ground(((Look)brass).Metal(0.5f), -w / 2, w / 2, z0 + b, z0 + b + 0.1f, 0.013f);
            k.Ground(slabs.Gloss(0.25f).With(pattern, cell, cell, 0.45f), -w / 2, w / 2, z0 + b + 0.1f, z1, 0.012f);
        }

        /// <summary>How far the pavement in front reaches towards the camera: to the lower edge of an upright phone.</summary>
        const float Nearest = -29f;

        /// <summary>The same on the near pavement and on the far one, right behind the road (both move with the runners).</summary>
        static void NearPaving(Kit k, float w, Look slabs, Look border, string brass, Pat pattern = Pat.Inlay, float cell = 1.5f)
        {
            k.Ground(border.Gloss(0.3f).With(Pat.Slabs, 1.5f, 0.75f, 0.52f), -w / 2, w / 2, 0.2f, 0.88f, 0.056f);
            k.Ground(((Look)brass).Metal(0.5f), -w / 2, w / 2, 0.14f, 0.2f, 0.057f);
            k.Ground(slabs.Gloss(0.25f).With(pattern, cell, cell, 0.5f), -w / 2, w / 2, Nearest, 0.14f, 0.055f);
            k.Ground(slabs.Gloss(0.2f).With(Pat.Slabs, cell, 1.1f, 0.6f), -w / 2, w / 2, 7.1f, 9.3f, 0.124f);
        }

        // ------------------------------------------------------------------ houses

        /// <summary>A tall window with glazing bars; h = height of its straight sides, with round = an arch above them.</summary>
        static void Window(Kit k, float x, float y, float z, float w, float h, bool round, bool lit, Look frame, string curtain = "#F7D9AE")
        {
            float top = round ? h + w / 2 : h;
            k.Panel(lit ? WarmRoom : DarkRoom, x, y, z, w, top);
            if (lit)
                foreach (int s in new[] { -1, 1 })
                    k.Panel(((Look)curtain).Shade(0.7f, 1).Glow(0.55f), x + s * w * 0.39f, y, z - 0.01f, w * 0.24f, top);
            k.Box(frame, x, y, z - 0.03f, 0.055f, top, 0.05f);
            k.Box(frame, x, y + h * 0.45f, z - 0.03f, w, 0.05f, 0.05f);
            if (round) k.Box(frame, x, y + h - 0.03f, z - 0.03f, w, 0.07f, 0.06f);
        }

        /// <summary>
        /// An upper storey (2.8 m) in the style of the old trading houses: arched French windows, pilasters with gilded capitals,
        /// a cornice and a parapet. crest: 0 plain, 1 round pediment, 2 stepped gable with a medallion.
        /// </summary>
        static void GrandFloor(Kit k, System.Random r, float w, float y, float zf, float depth, int bays, Look wall, Look stone, bool balcony, int crest, float lit)
        {
            const float H = 2.8f;
            float bay = w / bays, ow = Mathf.Min(1.25f, bay * 0.6f), side = 2.05f - ow / 2;
            Look plain = wall.Plain();
            k.Box(wall, 0, y, zf + 0.3f + depth / 2, w, H, depth);
            for (int i = 0; i < bays; i++)
            {
                float bx = (i - (bays - 1) / 2f) * bay;
                k.ArchWall(wall, bx, y, zf + 0.15f, bay, H, 0.3f, ow, side, 8);
                Window(k, bx, y, zf + 0.28f, ow, side, true, r.NextDouble() < lit, stone);
                k.Arc(stone, bx, y + side, zf - 0.02f, ow / 2, ow / 2 + 0.13f, 0.1f, 0, 180, 10);
                foreach (int s in new[] { -1, 1 }) k.Box(stone, bx + s * (ow / 2 + 0.065f), y, zf - 0.02f, 0.13f, side, 0.1f);
                k.Box(stone.Shade(1.05f, 1.05f), bx, y + side + ow / 2 - 0.02f, zf - 0.05f, 0.2f, 0.28f, 0.16f);
            }
            for (int i = 0; i <= bays; i++)
            {
                float px = Mathf.Clamp(-w / 2 + i * bay, -w / 2 + 0.14f, w / 2 - 0.14f);
                k.Box(stone, px, y, zf - 0.081f, 0.28f, H, 0.158f);
                k.Box(stone.Shade(0.92f, 0.92f), px, y, zf - 0.09f, 0.38f, 0.22f, 0.24f);
                k.Box(Gold, px, y + H - 0.32f, zf - 0.1f, 0.38f, 0.14f, 0.24f);
            }
            if (balcony)
            {
                k.Box(stone, 0, y - 0.12f, zf - 0.36f, w - 0.2f, 0.14f, 0.74f);
                Railing(k, -w / 2 + 0.16f, w / 2 - 0.16f, y + 0.02f, zf - 0.68f, 0.82f, 0.19f, Iron, Gold);
            }
            // cornice with a row of teeth, parapet
            k.Box(stone.Shade(0.95f, 0.95f), 0, y + H, zf + depth / 2, w + 0.12f, 0.16f, depth + 0.3f);
            int teeth = Mathf.RoundToInt(w / 0.26f);
            for (int i = 0; i < teeth; i++) k.Box(stone, -w / 2 + (i + 0.5f) * w / teeth, y + H + 0.16f, zf - 0.17f, 0.13f, 0.13f, 0.14f);
            k.Box(stone.Shade(1.05f, 1.05f), 0, y + H + 0.29f, zf + depth / 2, w + 0.44f, 0.15f, depth + 0.6f);
            float py = y + H + 0.44f;
            k.Box(plain, 0, py, zf + 0.12f, w - 0.02f, 0.62f, 0.22f);
            k.Box(stone, 0, py + 0.62f, zf + 0.12f, w + 0.12f, 0.09f, 0.34f);
            for (int i = 0; i <= bays; i++)
            {
                float px = Mathf.Clamp(-w / 2 + i * bay, -w / 2 + 0.16f, w / 2 - 0.16f);
                k.Box(stone, px, py, zf + 0.08f, 0.32f, 0.78f, 0.34f);
                k.Lathe(PaleGold, px, py + 0.78f, zf + 0.08f, 8, true, 0.12f, 0, 0.05f, 0.06f, 0.13f, 0.2f, 0.1f, 0.32f, 0f, 0.46f);
            }
            if (crest == 0) return;
            float cw = w * 0.2f;
            if (crest == 1)
            {
                k.Arc(stone, 0, py + 0.62f, zf + 0.06f, cw - 0.12f, cw + 0.04f, 0.4f, 0, 180, 14);
                k.Arc(plain, 0, py + 0.62f, zf + 0.12f, 0.01f, cw - 0.1f, 0.2f, 0, 180, 14);
                k.Disc(Gold, 0, py + 0.62f + cw * 0.42f, zf - 0.02f, cw * 0.3f, 14);
                k.Disc(plain.Shade(0.9f, 0.9f), 0, py + 0.62f + cw * 0.42f, zf - 0.03f, cw * 0.19f, 14);
            }
            else
            {
                k.Plate(plain, 0, py + 0.62f, zf + 0.12f, 0.24f, 0, 0, -cw * 1.25f, 0, -cw * 1.2f, 0.26f, -cw * 0.8f, 0.36f, -cw * 0.66f, 0.8f, -cw * 0.3f, 1.02f, 0, 1.1f, cw * 0.3f, 1.02f, cw * 0.66f, 0.8f, cw * 0.8f, 0.36f, cw * 1.2f, 0.26f, cw * 1.25f, 0);
                k.Tube(stone, 0.06f, 5, new Vector3(-cw * 1.28f, py + 0.72f, zf), new Vector3(-cw * 1.2f, py + 0.9f, zf), new Vector3(-cw * 0.8f, py + 1f, zf), new Vector3(-cw * 0.66f, py + 1.44f, zf), new Vector3(-cw * 0.3f, py + 1.66f, zf), new Vector3(0, py + 1.74f, zf),
                    new Vector3(cw * 0.3f, py + 1.66f, zf), new Vector3(cw * 0.66f, py + 1.44f, zf), new Vector3(cw * 0.8f, py + 1f, zf), new Vector3(cw * 1.2f, py + 0.9f, zf), new Vector3(cw * 1.28f, py + 0.72f, zf));
                k.Disc(Gold, 0, py + 1.16f, zf - 0.02f, 0.26f, 14, 0.17f);
                k.Disc(Lacquer, 0, py + 1.16f, zf - 0.015f, 0.18f, 14);
            }
        }

        // ------------------------------------------------------------------ rounded bodies (cars, trams, scooters)

        /// <summary>
        /// A body with softly rounded edges along x, from xa to xb: top and bottom give its outline seen from the side,
        /// half its half-width; boxy = 1 … 0.2 from round to square.
        /// </summary>
        static void Loft(Kit k, Look l, int nu, int nv, float xa, float xb, System.Func<float, float> bottom, System.Func<float, float> top, System.Func<float, float> half, float boxy, float z = 0, float cu = 1, float cv = 1)
            => k.Grid(l, nu, nv, (u, v) =>
            {
                float a = v * Mathf.PI * 0.62f, x = Mathf.Lerp(xa, xb, u), c = Mathf.Cos(a), s = Mathf.Sin(a), lo = bottom(u), hi = top(u);
                return new Vector3(x, lo + (hi - lo) * Mathf.Pow(Mathf.Abs(s), boxy), z - half(u) * Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), boxy));
            }, cu, cv);

        /// <summary>Wheel seen from the side: tyre, bright rim and hub.</summary>
        static void Wheel(Kit k, float x, float y, float z, float r, float d, Look rim)
        {
            k.Arc(((Look)"#1D1B22").Gloss(0.25f), x, y, z, r * 0.62f, r, d, 0, 360, 18);
            k.Disc(rim, x, y, z - d * 0.42f, r * 0.64f, 16);
            k.Disc(rim.Shade(0.6f, 0.75f), x, y, z - d * 0.44f, r * 0.46f, 12, r * 0.2f);
            k.Disc(PaleGold, x, y, z - d * 0.46f, r * 0.17f, 10);
        }
    }
}
