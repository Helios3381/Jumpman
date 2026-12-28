using System.Collections;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// The wedding: a white chapel by a lake at dusk, between a palace and a palm house that glow from within; balloons and sky lanterns
    /// over rose-coloured hills. Along the aisle rose arches with silk, a temple of love, heart balloons and strings of lamps.
    /// </summary>
    public static partial class Scenery
    {
        static readonly Look WdWall = ((Look)"#E6D6D8").To("#FFF6EC").Glow(0.17f), WdTrim = ((Look)"#F0E4E0").To("#FFFDF8").Gloss(0.25f).Glow(0.12f), WdStone = ((Look)"#C4B1B8").To("#EFE2DE").Glow(0.08f),
                             WdSlate = ((Look)"#7C466C").To("#CC87A6").Gloss(0.3f).Glow(0.08f), WdLight = ((Look)"#FFB866").To("#FFE8BA").Glow(1f), WdLeaf = ((Look)"#2C614C").To("#88B98A"),
                             WdSilk = ((Look)"#E6D6DE").To("#FFFFFF").Glow(0.14f);
        static readonly string[] wdRoses = { "#FBE3E0", "#E98AA6", "#FFF6EF", "#F3B4C4", "#C7365E" };
        static readonly Look[] wdTrees = { ((Look)"#3A8060").To("#A2DAA0").Glow(0.12f), ((Look)"#4E9468").To("#BCE4A4").Glow(0.12f), ((Look)"#C0608A").To("#FFC6DA").Glow(0.16f), ((Look)"#3E8866").To("#A8DCA6").Glow(0.12f) };

        public static IEnumerator FarWedding(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            // ---- hills in the last light
            k.haze = 0.6f;
            Ridge(k, ((Look)"#8F7EBE").To("#D2A9CE"), w, 50f, 2f, 13f, 0.7f, 2);
            k.haze = 0.36f;
            Ridge(k, ((Look)"#73709A").To("#B797BE"), w, 38f, -1f, 9f, 2.2f, 3);
            k.haze = 0.14f;
            Ridge(k, ((Look)"#4A7A70").To("#97B094"), w, 26f, -1f, 5f, 4.1f, 3);
            k.haze = 0;
            yield return null;
            // ---- the lake and its shore
            Water(k, "#8E6FB0", w, -52f, -13.2f, 0.9f);
            k.Box(WdStone.With(Pat.Bricks, 0.9f, 0.3f, 0.5f), 0, 0, -12.9f, w, 0.6f, 0.7f);
            k.Box(WdTrim, 0, 0.6f, -12.95f, w, 0.1f, 0.9f);
            k.Ground(((Look)"#62A878").To("#9CD096"), -w / 2, w / 2, -12.5f, 28f, 0.62f);
            k.haze = -0.14f;
            using (k.At(0, 0.62f, -5f)) yield return Chapel(k, r);
            using (k.At(-53f, 0.62f, -3.4f)) yield return PalmHouse(k, r);
            using (k.At(54f, 0.62f, -2.6f)) yield return Palace(k, r);
            k.haze = 0;
            // ---- houses of the village, trees, cypresses
            foreach (var (x, z, s) in new[] { (-86f, 6f, 1.05f), (-79f, 3f, 0.95f), (-31f, 8f, 1.05f), (-25f, 4f, 0.9f), (27f, 7f, 1f), (80f, 4f, 1f), (86f, 8f, 1.1f) }) using (k.At(x, 0.6f, z, 0, s)) Cottage(k);
            yield return null;
            using (k.At(0, 0.6f, 0))
            {
                yield return Grove(k, r, -90f, -69f, -2f, 2.6f, 1.7f, wdTrees); yield return Grove(k, r, -36f, -14f, -1f, 2.6f, 1.7f, wdTrees);
                yield return Grove(k, r, 14f, 34f, -1f, 2.6f, 1.7f, wdTrees); yield return Grove(k, r, 75f, 90f, -2f, 2.6f, 1.7f, wdTrees);
                foreach (float x in new[] { -21.5f, -18.6f, -15.7f, 15.7f, 18.6f, 21.5f, -72f, -34.4f, 33.6f, 74.6f }) Cypress(k, x, -8.6f, 5.4f + 0.7f * Mathf.Sin(x), 0);
                for (float x = -89f; x < 90f; x += 5.4f)
                {
                    if (Mathf.Abs(x) < 5f) continue;
                    k.Cyl(Gold, x, 0, -12.2f, 0.05f, 1.5f, 5); k.Ball(WdLight, x, 1.68f, -12.2f, 0.17f, 0, 0, 7, 5);
                    k.Halo("#FFCF8E", 0.4f, x, 1.7f, -12.6f, 2.2f, 2.2f);
                }
            }
            yield return null;
            // ---- on the water: a fountain, swans, lilies
            Fountain(k, -11.5f, -27f, 1f); Fountain(k, 11.5f, -27f, 1f);
            yield return null;
            using (k.At(19.5f, 0, -34f)) { Swan(k, -1.72f, 0, 1.12f, 1, 0, true); Swan(k, 1.72f, 0, 1.12f, -1, 0, true); }
            Swan(k, -24f, -30f, 1.1f, 1, 11f, false); Swan(k, -27.6f, -31.6f, 0.95f, 1, 11.6f, false); Swan(k, 52f, -31f, 1.1f, -1, 23f, false); Swan(k, -62f, -34f, 1.1f, 1, 35f, false);
            yield return null;
            // ---- in the sky
            Balloon(k, -73f, 14.5f, 2f, 1.05f, "#D95C7E", false, 1f);
            Balloon(k, -36f, 17f, 6f, 1.15f, "#E9A9B8", true, 7f);
            yield return null;
            Balloon(k, 17.5f, 17.5f, 4f, 0.95f, "#D8A24A", false, 13f);
            Balloon(k, 38f, 14.2f, -2f, 0.9f, "#9C82C8", false, 19f);
            Balloon(k, 78f, 17f, 6f, 1.1f, "#D8486C", true, 25f);
            for (int g = 0; g < 3; g++)
            {
                var b = k.Moving("SkyLanterns", 0, 0, 0);
                b.all = false;
                for (int i = 0; i < 9; i++)
                {
                    float x = -w / 2 + (i + 0.15f + 0.7f * (float)r.NextDouble()) * w / 9, y = Rf(r, 9f, 26f), s = Rf(r, 0.75f, 1.15f);
                    using (b.At(x, y, Rf(r, -6f, 10f), 0, s))
                    {
                        b.Lathe(((Look)"#FF9B4C").To("#FFE6AE").Glow(1.1f), 0, 0, 0, 8, true, 0.26f, 0, 0.42f, 0.24f, 0.46f, 0.72f, 0.32f, 1f, 0f, 1.1f);
                        b.Lathe(Gold, 0, -0.04f, 0, 8, false, 0.27f, 0, 0.27f, 0.05f);
                        b.Halo("#FFC98A", 0.5f, 0, 0.5f, -0.7f, 3.2f, 3.2f);
                    }
                }
                b.Bake(false);
                foreach (var glow in MeshKit.Merge(b.root, false)) glow.gameObject.AddComponent<OwnMesh>().mesh = glow.sharedMesh;      // one picture for all the lights of a group
                var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(2.4f - g * 2.2f, 1.1f, 0); d.period = 46f + g * 13f; d.bob = 0.16f; d.phase = g * 17f;
                yield return null;
            }
            yield return k.Baking(false);
        }

        /// <summary>A lit window with a round head: panes full of candlelight, frame and sill of stone.</summary>
        static void LitArch(Kit k, float x, float y, float z, float w, float h, Look frame, float sill = 0.2f)
        {
            float q = w / 2;
            k.Panel(WdLight, x, y, z, w, h);
            k.Arc(((Look)"#FFE8BA").Glow(1f), x, y + h, z, 0.01f, q, 0.01f, 0, 180, 8);
            k.Arc(frame, x, y + h, z - 0.05f, q, q + 0.12f, 0.14f, 0, 180, 9);
            foreach (int s in new[] { -1, 1 }) k.Box(frame, x + s * (q + 0.06f), y, z - 0.05f, 0.12f, h, 0.14f);
            k.Box(frame, x, y, z - 0.03f, 0.06f, h + q, 0.05f);
            k.Box(frame, x, y + h * 0.5f, z - 0.03f, w, 0.06f, 0.05f);
            if (sill > 0) k.Box(frame, x, y - 0.12f, z - 0.08f, w + 2 * sill, 0.12f, 0.24f);
        }

        /// <summary>
        /// The chapel: a steep white gable with a rose window and a portal in three orders hung with roses, low aisles, a slender bell tower
        /// with a heart on its spire, all on a terrace with steps down to the lake.
        /// </summary>
        static IEnumerator Chapel(Kit k, System.Random r)
        {
            Look slate = WdSlate.With(Pat.Tiles, 0.42f, 0.5f);
            const float ground = 1.14f, W = 7.4f, H = 5.2f, G = 4.8f, zf = -2.4f;
            k.Box(WdStone.With(Pat.Bricks, 1f, 0.36f, 0.5f), 0, 0, 0.6f, 26f, 1f, 9f);
            k.Box(WdTrim, 0, 1f, 0.6f, 26.4f, 0.14f, 9.3f);
            for (int i = 0; i < 5; i++) k.Box(WdTrim.Shade(0.82f + i * 0.045f), 0, i * 0.225f, -4.1f - (4 - i) * 0.42f, 6.4f + (4 - i) * 0.5f, 0.235f, 0.46f);
            using (k.At(0, ground, 0))
            {
                yield return Balustrade(k, -12.9f, -3.7f, -3.7f, WdTrim, 0.8f, 3f, 0.66f); yield return Balustrade(k, 3.7f, 12.9f, -3.7f, WdTrim, 0.8f, 3f, 0.66f);
                foreach (int s in new[] { -1, 1 }) Urn(k, r, s * 3.7f, 0.9f, -3.72f, 0.95f, WdTrim, WdLeaf, wdRoses);
                yield return null;
                // ---- nave
                k.Box(WdWall, 0, 0, zf + 3.4f, W, H, 6.4f);
                k.Plate(WdWall.Shade(1.06f, 1.02f), 0, H, zf + 0.3f, 0.2f, 0, 0, -W / 2, 0, 0, G, W / 2, 0);
                float slope = G / (W / 2), ex = W / 2 + 0.36f, ey = H - 0.36f * slope + 0.16f, top = H + G + 0.16f;
                foreach (int s in new[] { -1, 1 })
                {
                    Vector3 e0 = new Vector3(s * ex, ey, zf - 0.1f), e1 = new Vector3(s * ex, ey, zf + 7f), r0 = new Vector3(0, top, zf - 0.1f), r1 = new Vector3(0, top, zf + 7f);
                    if (s > 0) k.Quad(slate, e0, r0, r1, e1); else k.Quad(slate, e1, r1, r0, e0);
                    k.Bar(WdTrim, e0 + Vector3.up * 0.02f, r0 + Vector3.up * 0.02f, 0.34f, 0.5f);
                    k.Bar(Gold, e0 + new Vector3(s * 0.12f, 0.2f, -0.02f), r0 + new Vector3(0, 0.26f, -0.02f), 0.08f, 0.56f);
                    k.Box(WdTrim.Shade(0.94f, 1f), s * W / 2, 0, zf + 0.1f, 0.72f, H + 0.5f, 0.9f);
                    k.Box(WdTrim, s * W / 2, H + 0.5f, zf + 0.1f, 0.86f, 0.14f, 1.04f); k.Box(Gold, s * W / 2, H + 0.64f, zf + 0.1f, 0.78f, 0.05f, 0.96f);
                    k.Lathe(WdTrim, s * W / 2, H + 0.69f, zf + 0.1f, 8, false, 0.34f, 0, 0.3f, 0.34f, 0.03f, 1.9f);
                    k.Ball(Gold, s * W / 2, H + 2.66f, zf + 0.1f, 0.11f, 0, 0, 7, 5);
                    LitArch(k, s * 2.42f, 1.05f, zf + 0.16f, 0.7f, 1.9f, WdTrim);
                }
                k.Lathe(Gold, 0, top + 0.1f, zf + 0.1f, 8, true, 0.09f, 0, 0.17f, 0.16f, 0.06f, 0.32f, 0.12f, 0.46f, 0f, 0.95f);
                k.Box(WdTrim, 0, 4.08f, zf + 0.14f, W - 0.7f, 0.16f, 0.24f); k.Box(Gold, 0, 4.24f, zf + 0.14f, W - 0.7f, 0.04f, 0.2f);
                yield return null;
                // ---- portal in three orders, roses round the outermost
                k.Panel(WdLight, 0, 0, zf + 0.17f, 1.9f, 2.15f); k.Arc(((Look)"#FFE8BA").Glow(1f), 0, 2.15f, zf + 0.17f, 0.01f, 0.95f, 0.01f, 0, 180, 12);
                foreach (int s in new[] { -1, 1 }) { k.Panel(((Look)"#6A3040").To("#A25266").Gloss(0.4f), s * 0.72f, 0, zf + 0.15f, 0.46f, 2.1f); k.Box(Gold, s * 0.56f, 1f, zf + 0.13f, 0.05f, 0.24f, 0.03f); }
                for (int o = 0; o < 3; o++)
                {
                    float q = 0.95f + o * 0.2f; Look l = WdTrim.Shade(0.8f + o * 0.1f, 0.86f + o * 0.07f);
                    k.Arc(l, 0, 2.15f, zf + 0.12f - o * 0.12f, q, q + 0.21f, 0.2f, 0, 180, 16);
                    foreach (int s in new[] { -1, 1 }) k.Box(l, s * (q + 0.105f), 0, zf + 0.12f - o * 0.12f, 0.21f, 2.15f, 0.2f);
                }
                for (int i = 0; i <= 26; i++)
                {
                    float t = i / 26f, a = Mathf.PI * (1 - Mathf.Clamp01((t - 0.27f) / 0.46f)), x = t < 0.27f ? -1.66f : t > 0.73f ? 1.66f : Mathf.Cos(a) * 1.66f, y = t < 0.27f ? t / 0.27f * 2.15f : t > 0.73f ? (1 - t) / 0.27f * 2.15f : 2.15f + Mathf.Sin(a) * 1.66f;
                    k.Ball(((Look)wdRoses[i % 5]).Shade(0.84f).Glow(0.3f).With(Pat.Rose, 1, 1), x, y, zf - 0.28f, 0.2f, 0, 0, 8, 5);
                    if (i % 2 == 0) k.Ball(WdLeaf, x * 1.09f, y + 0.08f, zf - 0.16f, 0.21f, 0, 0, 6, 4);
                }
                yield return null;
                // ---- rose window: twelve petals of glass round a heart of light
                const float yr = 6.15f, zr = zf + 0.14f;
                k.Disc(((Look)"#FFB866").To("#FFDFA2").Glow(1f), 0, yr, zr, 1.3f, 30);
                string[] glass = { "#F07A98", "#FFD48C", "#C78BE0", "#FFB0A0" };
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                    k.Disc(((Look)glass[i % 4]).Glow(0.95f), cs * 0.97f, yr + sn * 0.97f, zr - 0.02f, 0.21f, 10);
                    k.Arc(WdTrim, cs * 0.97f, yr + sn * 0.97f, zr - 0.05f, 0.2f, 0.25f, 0.06f, 0, 360, 10);
                    k.Bar(WdTrim, new Vector3(cs * 0.36f, yr + sn * 0.36f, zr - 0.05f), new Vector3(cs * 0.76f, yr + sn * 0.76f, zr - 0.05f), 0.05f);
                }
                k.Disc(((Look)"#F07A98").Glow(1f), 0, yr, zr - 0.02f, 0.32f, 14); k.Arc(Gold, 0, yr, zr - 0.06f, 0.31f, 0.38f, 0.08f, 0, 360, 16);
                k.Arc(WdTrim, 0, yr, zr - 0.08f, 1.26f, 1.52f, 0.2f, 0, 360, 30); k.Arc(Gold, 0, yr, zr - 0.12f, 1.5f, 1.57f, 0.16f, 0, 360, 30);
                k.Halo("#FFC98A", 0.5f, 0, yr, zf - 0.9f, 7f, 7f); k.Halo("#FFC98A", 0.45f, 0, 1.6f, zf - 1.2f, 6f, 5f);
                yield return null;
                // ---- aisles
                foreach (int s in new[] { -1, 1 })
                {
                    float c = s * 5.5f, za = zf + 1.1f;
                    k.Box(WdWall, c, 0, za + 2.5f, 3.6f, 2.9f, 5f);
                    k.Box(WdTrim, c, 2.9f, za + 2.4f, 3.8f, 0.14f, 5.2f); k.Box(Gold, c, 3.04f, za + 2.4f, 3.7f, 0.04f, 5.1f);
                    Vector3 hi0 = new Vector3(s * 3.7f, 4.7f, za - 0.1f), lo0 = new Vector3(s * 7.55f, 2.95f, za - 0.1f), dz = Vector3.forward * 5.2f;
                    if (s > 0) { k.Quad(slate, lo0, hi0, hi0 + dz, lo0 + dz); k.Plate(WdWall, 0, 0, za, 0.02f, 3.7f, 3f, 3.7f, 4.66f, 7.4f, 3f); }
                    else { k.Quad(slate, lo0 + dz, hi0 + dz, hi0, lo0); k.Plate(WdWall, 0, 0, za, 0.02f, -3.7f, 3f, -7.4f, 3f, -3.7f, 4.66f); }
                    k.Bar(WdTrim, lo0, hi0, 0.2f, 0.3f);
                    foreach (float dx in new[] { -0.85f, 0.85f }) LitArch(k, c + dx, 0.85f, za - 0.03f, 0.62f, 1.2f, WdTrim);
                    foreach (float dx in new[] { -1.75f, 0f, 1.75f }) k.Box(WdTrim.Shade(0.93f, 0.98f), c + dx, 0, za - 0.06f, 0.26f, 2.9f, 0.24f);
                }
                yield return null;
                using (k.At(-9.1f, 0, zf + 1.4f)) BellTower(k, slate);
                yield return null;
                // an oleander arbour on the other side keeps the balance
                foreach (float x in new[] { 9.2f, 11.4f }) Cypress(k, x, -0.6f, 4.6f + (x - 9f) * 0.3f, 0);
                Blossoms(k, r, new Vector3(10.3f, 0.5f, -2.2f), new Vector3(1.9f, 0.7f, 0.7f), 26, 0.17f, WdLeaf, wdRoses);
                Blossoms(k, r, new Vector3(-12f, 0.45f, -2.2f), new Vector3(1f, 0.6f, 0.6f), 16, 0.17f, WdLeaf, wdRoses);
            }
        }

        /// <summary>Slender bell tower: clock, belfry with a golden bell, a slate spire ribbed with gold and a glowing heart at its tip.</summary>
        static void BellTower(Kit k, Look slate)
        {
            const float b = 2.9f, zf = -b / 2;
            k.Box(WdWall, 0, 0, 0, b, 7.5f, b);
            foreach (int s in new[] { -1, 1 }) k.Box(WdTrim.Shade(0.94f, 1f), s * (b / 2 - 0.17f), 0, -0.03f, 0.44f, 7.5f, b + 0.1f);
            foreach (float y in new[] { 2.9f, 5.1f, 7.5f }) { k.Box(WdTrim, 0, y, 0, b + 0.36f, 0.18f, b + 0.36f); k.Box(Gold, 0, y + 0.18f, 0, b + 0.26f, 0.05f, b + 0.26f); }
            LitArch(k, 0, 0.8f, zf - 0.02f, 0.8f, 1.2f, WdTrim);
            LitArch(k, 0, 3.5f, zf - 0.02f, 0.66f, 0.9f, WdTrim);
            k.Disc(WdTrim, 0, 6.42f, zf - 0.05f, 0.88f, 22); k.Disc(((Look)"#FFE7BE").To("#FFF8E6").Glow(0.75f), 0, 6.42f, zf - 0.07f, 0.72f, 22); k.Arc(Gold, 0, 6.42f, zf - 0.08f, 0.7f, 0.8f, 0.06f, 0, 360, 22);
            k.Bar("#5A3444", new Vector3(0, 6.42f, zf - 0.1f), new Vector3(-0.28f, 6.66f, zf - 0.1f), 0.07f, 0.02f); k.Bar("#5A3444", new Vector3(0, 6.42f, zf - 0.1f), new Vector3(0.34f, 6.84f, zf - 0.1f), 0.05f, 0.02f);
            using (k.At(0, 7.73f, 0))
            {
                k.Panel(((Look)"#E8904A").To("#FFD9A0").Glow(0.9f), 0, 0, 0.2f, b - 0.5f, 2.3f);
                k.Lathe(Gold, 0, 0.75f, -0.35f, 12, true, 0.46f, 0, 0.36f, 0.16f, 0.27f, 0.55f, 0.13f, 0.74f, 0f, 0.8f); k.Ball(Gold, 0, 0.7f, -0.35f, 0.09f);
                k.ArchWall(WdWall, 0, 0, zf + 0.16f, b - 0.2f, 2.3f, 0.3f, 1.4f, 1.1f, 12);
                k.Arc(WdTrim, 0, 1.1f, zf - 0.02f, 0.7f, 0.84f, 0.12f, 0, 180, 12);
                foreach (int s in new[] { -1, 1 }) k.Box(WdWall, s * (b / 2 - 0.25f), 0, 0.1f, 0.3f, 2.3f, b - 0.4f);
                k.Box(WdTrim, 0, 2.3f, 0, b + 0.4f, 0.2f, b + 0.4f); k.Box(Gold, 0, 2.5f, 0, b + 0.3f, 0.05f, b + 0.3f);
                foreach (int s in new[] { -1, 1 }) { k.Lathe(WdTrim, s * 1.3f, 2.55f, zf + 0.15f, 6, false, 0.2f, 0, 0.17f, 0.24f, 0.02f, 1.25f); k.Ball(Gold, s * 1.3f, 3.84f, zf + 0.15f, 0.07f, 0, 0, 6, 4); }
                k.Lathe(slate, 0, 2.55f, 0, 8, false, 1.62f, 0, 1.24f, 0.6f, 0.05f, 5.3f);
                foreach (int a in new[] { -135, -90, -45, 0, 180 }) { float t = a * Mathf.Deg2Rad; k.Bar(Gold, new Vector3(Mathf.Cos(t) * 1.25f, 3.15f, Mathf.Sin(t) * 1.25f), new Vector3(0, 7.85f, 0), 0.07f); }
                k.Lathe(Gold, 0, 7.75f, 0, 9, true, 0.07f, 0, 0.2f, 0.16f, 0.08f, 0.32f);
                SolidHeart(k, ((Look)"#F0557E").To("#FF7C9C").Gloss(0.7f).Glow(0.45f), 0, 9.02f, 0, 0.92f, 0.56f, 0.12f, 32);
                k.Halo("#FF9AB4", 0.5f, 0, 9f, -0.8f, 4.6f, 4.6f);
            }
        }

        /// <summary>One bay of the palm house: a wall of glass that curves over into the roof, white ribs, dark leaves before warm light.</summary>
        static void GlassVault(Kit k, System.Random r, float x, float z, float w, float h, float c, float depth, float bay, bool plants = true)
        {
            Look inside = ((Look)"#FFC37A").To("#EDB6AC").Glow(0.8f), rib = ((Look)"#EFE4E6").To("#FFFFFF").Gloss(0.5f);
            Vector3 P(float a, float v, float inset)
            {
                if (v < 0.42f) return new Vector3(a, h * v / 0.42f, -depth / 2 + inset);
                float t = (v - 0.42f) / 0.58f * Mathf.PI / 2;
                return new Vector3(a, h + (c - inset) * Mathf.Sin(t), -depth / 2 + inset + (depth / 2 - inset) * (1 - Mathf.Cos(t)));
            }
            using (k.At(x, 0, z))
            {
                k.Grid(inside, 1, 9, (u, v) => P((u - 0.5f) * w, v, 0.5f));
                foreach (int s in new[] { -1, 1 })
                {
                    // end walls
                    k.Grid(inside, 8, 1, (u, v) => { float t = (s > 0 ? u : 1 - u) * Mathf.PI / 2; return new Vector3(s * (w / 2 - 0.05f), v * (h + c * Mathf.Sin(t)), -depth / 2 + depth / 2 * (1 - Mathf.Cos(t))); });
                }
                // palms and ferns inside
                for (float q = -w / 2 + 0.7f; plants && q < w / 2 - 0.5f; q += Rf(r, 0.9f, 1.5f))
                {
                    float t = Rf(r, 0.45f, 1.02f) * h; Look leaf = ((Look)"#1E4C3C").To("#4E8A62");
                    k.Bar(leaf, new Vector3(q, 0, -depth / 2 + 0.3f), new Vector3(q, t, -depth / 2 + 0.3f), 0.08f);
                    for (int i = 0; i < 6; i++) { float a = (15 + i * 30) * Mathf.Deg2Rad; Vector3 o = new Vector3(q, t, -depth / 2 + 0.28f), m = o + new Vector3(Mathf.Cos(a) * 0.5f, Mathf.Sin(a) * 0.42f, 0), e = o + new Vector3(Mathf.Cos(a) * 0.85f, Mathf.Sin(a) * 0.42f - 0.22f, 0); k.Bar(leaf, o, m, 0.13f, 0.02f); k.Bar(leaf, m, e, 0.08f, 0.02f); }
                    k.Blob(leaf.With(Pat.Leaves, 0.2f, 0.17f, 0.6f), new Vector3(q + 0.4f, 0.35f, -depth / 2 + 0.3f), new Vector3(0.6f, 0.5f, 0.16f), 1, 0.15f, q, new Vector3(q, 0, 0));
                }
                int n = Mathf.RoundToInt(w / bay);
                for (int i = 0; i <= n; i++)
                {
                    var path = new Vector3[10];
                    for (int j = 0; j < 10; j++) path[j] = P(-w / 2 + i * w / n, j / 9f, 0);
                    k.Tube(rib, i % 2 == 0 ? 0.07f : 0.045f, 4, path);
                }
                foreach (float v in new[] { 0.21f, 0.42f, 0.62f, 0.82f }) { Vector3 a = P(-w / 2, v, 0), b = P(w / 2, v, 0); k.Bar(v == 0.42f ? Gold : rib, a, b, v == 0.42f ? 0.12f : 0.05f); }
                k.Box(rib, 0, h + c - 0.04f, 0, w + 0.1f, 0.12f, 0.5f);
                for (float q = -w / 2; q <= w / 2 + 0.01f; q += w / Mathf.Max(2, Mathf.RoundToInt(w / 0.8f))) k.Lathe(Gold, q, h + c + 0.06f, 0, 5, true, 0.05f, 0, 0.08f, 0.12f, 0f, 0.34f);
            }
        }

        /// <summary>The palm house: iron and glass in three vaults, glowing like a lantern.</summary>
        static IEnumerator PalmHouse(Kit k, System.Random r)
        {
            k.Box(WdStone.With(Pat.Bricks, 1f, 0.36f, 0.5f), 0, 0, 0, 29f, 0.8f, 7.6f);
            k.Box(WdTrim, 0, 0.8f, 0, 29.4f, 0.12f, 7.9f);
            using (k.At(0, 0.92f, 0))
            {
                foreach (int s in new[] { -1, 1 }) { GlassVault(k, r, s * 9.2f, 0.6f, 9f, 2.9f, 2.5f, 5.4f, 1f); k.Box(WdWall, s * 14f, 0, 0.4f, 0.8f, 3.6f, 5.6f); k.Box(WdTrim, s * 14f, 3.6f, 0.4f, 1f, 0.16f, 5.8f); k.Ball(WdTrim, s * 14f, 4.05f, -2f, 0.3f); k.Box(WdWall, s * 4.75f, 0, -0.2f, 0.7f, 4.7f, 6.4f); k.Box(WdTrim, s * 4.75f, 4.7f, -0.2f, 0.9f, 0.16f, 6.6f); }
                yield return null;
                GlassVault(k, r, 0, -0.2f, 8.8f, 4.3f, 3.4f, 6.6f, 0.98f);
                yield return null;
                using (k.At(0, 7.7f, -0.2f)) { k.Box(WdTrim, 0, -0.1f, 0, 4.4f, 0.2f, 2.4f); GlassVault(k, r, 0, 0, 4f, 0.8f, 1.1f, 2.2f, 0.8f, false); }
                // entrance
                k.Box(WdTrim, 0, 0, -3.65f, 2.6f, 2.9f, 0.5f);
                LitArch(k, 0, 0, -3.92f, 1.4f, 1.6f, WdTrim.Shade(0.95f), 0);
                k.Plate(WdTrim, 0, 2.9f, -3.65f, 0.5f, 0, 0, -1.5f, 0, 0, 0.8f, 1.5f, 0); k.Disc(Gold, 0, 3.2f, -3.92f, 0.18f, 12);
                for (int i = 0; i < 3; i++) k.Box(WdTrim.Shade(0.86f + 0.05f * i), 0, -0.92f + i * 0.3f, -4.3f - (2 - i) * 0.36f, 3.4f + (2 - i) * 0.3f, 0.31f, 0.4f);
                foreach (int s in new[] { -1, 1 }) foreach (float x in new[] { 2.1f, 6.2f, 10.6f, 13.6f }) { k.Box(WdTrim, s * x, 0, -3.5f, 0.6f, 0.5f, 0.6f); k.Ball(WdLeaf.With(Pat.Leaves, 0.2f, 0.17f, 0.6f), s * x, 0.95f, -3.5f, 0.5f, 0, 0, 10, 7); }
                k.Halo("#FFC98A", 0.4f, 0, 3.4f, -4.4f, 14f, 9f); foreach (int s in new[] { -1, 1 }) k.Halo("#FFC98A", 0.32f, s * 9.2f, 2.2f, -3.6f, 12f, 7f);
            }
        }

        /// <summary>The palace: a centre with a pediment, two wings and pavilions under slate mansards, every window lit for the ball.</summary>
        static IEnumerator Palace(Kit k, System.Random r)
        {
            Look slate = WdSlate.With(Pat.Tiles, 0.4f, 0.4f);
            void Block(float x, float zf, float w, float d, float lower, float upper, float mansard, float taper, int dormers)
            {
                using (k.At(x, 0, zf + d / 2))
                {
                    k.Box(WdStone, 0, 0, 0, w + 0.3f, 0.5f, d + 0.3f);
                    k.Box(WdWall.With(Pat.Arches, 1.3f, lower, 0.92f), 0, 0.5f, 0, w, lower, d);
                    k.Box(WdTrim, 0, 0.5f + lower, 0, w + 0.24f, 0.18f, d + 0.24f); k.Box(Gold, 0, 0.68f + lower, 0, w + 0.16f, 0.04f, d + 0.16f);
                    k.Box(WdWall.With(Pat.Windows, 1.3f, upper, 0.84f), 0, 0.72f + lower, 0, w, upper, d);
                    float y = 0.72f + lower + upper;
                    int n = Mathf.RoundToInt(w / 1.3f);
                    for (int i = 0; i <= n; i++) k.Box(WdTrim.Shade(0.95f, 1.02f), -w / 2 + i * w / n, 0.5f, -d / 2 - 0.05f, 0.2f, y - 0.5f, 0.12f);
                    k.Box(WdTrim, 0, y, 0, w + 0.4f, 0.24f, d + 0.4f); k.Box(Gold, 0, y + 0.24f, 0, w + 0.3f, 0.05f, d + 0.3f);
                    k.Body(slate, Kit.Rect(w, d), y + 0.29f, y + 0.29f + mansard, 1, taper);
                    k.Box(Gold, 0, y + 0.29f + mansard, 0, w * taper + 0.1f, 0.12f, d * taper + 0.1f);
                    for (float q = -w * taper / 2; q <= w * taper / 2 + 0.01f; q += w * taper / Mathf.Max(2, Mathf.RoundToInt(w * taper / 0.7f))) k.Lathe(Gold, q, y + 0.4f + mansard, -d * taper / 2, 4, false, 0.05f, 0, 0f, 0.34f);
                    for (int i = 0; i < dormers; i++)
                    {
                        float q = (i - (dormers - 1) / 2f) * w / dormers;
                        k.Box(WdTrim, q, y + 0.4f, -d / 2 + 0.4f, 0.9f, 1f, 0.9f); k.Arc(WdTrim, q, y + 1.4f, -d / 2 + 0.4f, 0.01f, 0.45f, 0.9f, 0, 180, 10);
                        LitArch(k, q, y + 0.55f, -d / 2 - 0.07f, 0.44f, 0.66f, WdTrim.Shade(0.94f), 0);
                    }
                }
            }
            k.Box(WdStone.With(Pat.Bricks, 1f, 0.3f, 0.5f), 0, 0, 0.4f, 39f, 0.6f, 8.4f); k.Box(WdTrim, 0, 0.6f, 0.4f, 39.4f, 0.1f, 8.6f);
            using (k.At(0, 0.7f, 0))
            {
                foreach (int s in new[] { -1, 1 }) Block(s * 9.4f, -1.6f, 9.6f, 5f, 2.7f, 2.1f, 1.7f, 0.8f, 4);
                yield return null;
                foreach (int s in new[] { -1, 1 }) Block(s * 16.6f, -2.6f, 5.2f, 6.4f, 2.7f, 2.4f, 3.4f, 0.42f, 1);
                Block(0, -3f, 9.1f, 7f, 3f, 2.6f, 2.7f, 0.62f, 0);
                yield return null;
                // the centre: columns, pediment with the initials' heart, balcony, steps
                float y = 6.32f, zf = -3.3f;
                for (int i = 0; i < 6; i++) { float x = -3.9f + i * 1.56f; k.Cyl(WdTrim, x, 0.5f, zf - 0.3f, 0.2f, 5.5f, 10, 0.17f); k.Box(Gold, x, 5.9f, zf - 0.3f, 0.44f, 0.12f, 0.44f); k.Box(WdTrim, x, 0.3f, zf - 0.3f, 0.52f, 0.24f, 0.52f); }
                k.Box(WdTrim, 0, 6.02f, zf - 0.2f, 9.6f, 0.36f, 0.9f);
                k.Plate(WdWall, 0, y + 0.06f, zf - 0.2f, 0.8f, 0, 0, -4.8f, 0, 0, 1.9f, 4.8f, 0);
                foreach (int s in new[] { -1, 1 }) { k.Bar(WdTrim, new Vector3(s * 4.95f, y + 0.08f, zf - 0.25f), new Vector3(0, y + 2.04f, zf - 0.25f), 0.24f, 1f); k.Bar(Gold, new Vector3(s * 4.95f, y + 0.24f, zf - 0.27f), new Vector3(0, y + 2.2f, zf - 0.27f), 0.06f, 1f); }
                SolidHeart(k, Gold, 0, y + 0.86f, zf - 0.62f, 0.5f, 0.22f, 0.07f, 24);
                foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) k.Ball(Gold, s * (0.8f + i * 0.42f), y + 0.62f - i * 0.1f, zf - 0.62f, 0.17f - i * 0.02f, 0.09f, 0.05f, 7, 4);
                for (int i = 0; i < 4; i++) k.Box(WdTrim.Shade(0.84f + 0.05f * i), 0, -0.6f + i * 0.27f, zf - 0.9f - (3 - i) * 0.4f, 6f + (3 - i) * 0.5f, 0.28f, 0.44f);
                yield return Balustrade(k, -19.2f, -3.6f, -3.6f, WdTrim, 0.7f, 3.1f, 0.7f); yield return Balustrade(k, 3.6f, 19.2f, -3.6f, WdTrim, 0.7f, 3.1f, 0.7f);
                foreach (float x in new[] { -16.6f, 16.6f }) { k.Lathe(Gold, x, 9.2f, 0.6f, 7, true, 0.1f, 0, 0.2f, 0.2f, 0.05f, 0.4f, 0.05f, 1f, 0f, 1.6f); }
                k.Cyl(WdTrim, 0, 9.3f, 0.5f, 0.05f, 2.6f, 5); k.Grid(((Look)"#D8486C").To("#F08FA8").Glow(0.15f), 6, 1, (u, v) => new Vector3(0.05f + u * 1.5f, 11.1f + v * 0.7f - 0.1f * u + 0.06f * Mathf.Sin(u * 6f), 0.5f));
                foreach (float x in new[] { -13f, -7f, 7f, 13f }) Cypress(k, x, -4.6f, 2.5f, 0.5f);
                k.Halo("#FFC98A", 0.4f, 0, 2.6f, -4.6f, 13f, 8f); foreach (int s in new[] { -1, 1 }) k.Halo("#FFC98A", 0.3f, s * 12f, 2.4f, -4.4f, 15f, 6.5f);
            }
        }

        /// <summary>A little house with a steep roof and light in its windows.</summary>
        static void Cottage(Kit k)
        {
            k.Box(WdStone, 0, 0, 0, 3.4f, 0.4f, 2.6f);
            k.Box(WdWall, 0, 0.4f, 0, 3.3f, 1.8f, 2.5f);
            k.Gable(WdSlate.With(Pat.Tiles, 0.36f, 0.4f), WdWall, 0, 2.2f, 0, 3.4f, 2.6f, 1.9f, 0.24f);
            k.Panel(WdLight, 0, 0.4f, -1.27f, 0.6f, 1.1f);
            foreach (int s in new[] { -1, 1 }) { k.Panel(WdLight, s * 1f, 0.95f, -1.27f, 0.6f, 0.7f); k.Box(WdTrim, s * 1f, 0.95f, -1.29f, 0.05f, 0.7f, 0.03f); k.Box(WdTrim, s * 1f, 0.86f, -1.3f, 0.8f, 0.08f, 0.1f); }
            k.Box(WdStone, 1.1f, 2.6f, 0.3f, 0.4f, 1.8f, 0.4f);
            k.Halo("#FFC98A", 0.35f, 0, 1.2f, -1.8f, 5f, 3.4f);
        }

        /// <summary>A cypress, tall and slim; tone 0 … 1 = lighter green.</summary>
        static void Cypress(Kit k, float x, float z, float h, float tone)
            => k.Lathe(((Look)"#286650").To(Kit.Mix("#7CC08C", "#A8D89A", tone)).Glow(0.08f).With(Pat.Leaves, 0.24f, 0.3f, 0.6f), x, 0, z, 9, true, 0.06f, 0, 0.1f * h, h * 0.06f, 0.125f * h, h * 0.24f, 0.115f * h, h * 0.45f, 0.08f * h, h * 0.7f, 0.035f * h, h * 0.9f, 0f, h);

        /// <summary>A fountain in the lake: one high jet, a crown of low ones, lit from below.</summary>
        static void Fountain(Kit k, float x, float z, float s)
        {
            using (k.At(x, 0, z, 0, s))
            {
                Look water = ((Look)"#F4DCEC").To("#FFFFFF").Glow(0.7f);
                k.Lathe(((Look)"#FFFFFF").Glow(0.4f), 0, 0.02f, 0, 20, false, 1.9f, 0, 1.5f, 0.02f);
                k.Lathe(water, 0, 0, 0, 8, true, 0.09f, 0, 0.06f, 1.7f, 0.11f, 2.7f, 0.17f, 3.1f, 0.12f, 3.4f, 0f, 3.6f);
                for (int i = 0; i < 14; i++)
                {
                    float a = (i + 0.5f) * Mathf.PI / 7, far = i % 2 == 0 ? 1.55f : 1.05f, high = i % 2 == 0 ? 1.5f : 1.9f; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                    var jet = new Vector3[8];
                    for (int j = 0; j < 8; j++) { float t = j / 7f; jet[j] = d * (0.12f + far * t) + Vector3.up * (high * 4 * t * (1 - t) + 0.03f); }
                    k.Tube(water, 0.022f, 0.055f, 4, jet);
                    for (int j = 5; j < 8; j++) k.Bulb(water, jet[j].x * 1.04f, jet[j].y - 0.1f, jet[j].z, 0.05f);
                }
                k.Halo("#FFDCE8", 0.5f, 0, 1.6f, -1.6f, 5f, 5.4f);
            }
        }

        /// <summary>A swan; dir = where it looks (-1 left, 1 right). A pair with bowed heads draws a heart.</summary>
        static void Swan(Kit k, float x, float z, float s, int dir, float phase, bool bowed)
        {
            var b = k.Moving("Swan", x, 0, z);
            b.all = false;
            using (b.At(Vector3.zero, Vector3.zero, new Vector3(s * dir, s, s)))
            {
                Look white = ((Look)"#DCCEDC").To("#FFFFFF").Gloss(0.3f).Glow(0.15f);
                b.Ball(white, 0, 0.27f, 0, 0.98f, 0.38f, 0.42f, 14, 8);
                b.Ball(white.Shade(0.94f), -0.24f, 0.5f, -0.2f, 0.78f, 0.3f, 0.2f, 12, 6);
                b.Ball(white, -0.86f, 0.52f, 0, 0.34f, 0.17f, 0.16f, 8, 5);
                Vector3[] neck = bowed ? new[] { new Vector3(0.7f, 0.38f, 0), new Vector3(0.96f, 0.72f, 0), new Vector3(0.94f, 1.16f, 0), new Vector3(0.98f, 1.5f, 0), new Vector3(1.2f, 1.68f, 0), new Vector3(1.42f, 1.56f, 0), new Vector3(1.5f, 1.38f, 0) }
                                       : new[] { new Vector3(0.7f, 0.38f, 0), new Vector3(0.98f, 0.76f, 0), new Vector3(0.88f, 1.16f, 0), new Vector3(0.88f, 1.5f, 0), new Vector3(1.04f, 1.68f, 0), new Vector3(1.2f, 1.64f, 0) };
                b.Tube(white, 0.14f, 0.085f, 7, neck);
                Vector3 h = neck[neck.Length - 1];
                b.Ball(white, h.x, h.y, 0, 0.14f, 0.12f, 0.11f, 8, 6);
                b.Ball(((Look)"#E88A32"), h.x + (bowed ? 0.06f : 0.18f), h.y - (bowed ? 0.16f : 0.05f), 0, bowed ? 0.05f : 0.13f, bowed ? 0.12f : 0.045f, 0.05f, 7, 5);
                b.Ball("#2A2028", h.x + 0.05f, h.y + 0.03f, -0.1f, 0.022f, 0, 0, 5, 4);
            }
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(bowed ? 0 : 5f, 0, 0); d.period = 84f; d.bob = 0.035f; d.phase = phase;
        }

        /// <summary>A hot-air balloon of silk with golden bands: a classic one in stripes, or a heart.</summary>
        static void Balloon(Kit k, float x, float y, float z, float s, string silk, bool heart, float phase)
        {
            var b = k.Moving("Balloon", x, y, z);
            b.all = false;
            Look cloth = ((Look)silk).Shade(0.84f, 1.14f).Gloss(0.35f).Glow(0.16f);
            using (b.At(0, 0, 0, 0, s))
            {
                float foot;
                if (heart)
                {
                    SolidHeart(b, cloth, 0, 0, 0, 3f, 2.6f, 0.6f, 44);
                    var seam = new Vector3[33]; for (int i = 0; i < 33; i++) seam[i] = HeartLine(i / 32f) * 3.02f + Vector3.back * 0.68f;
                    b.Tube(Gold, 0.07f, 5, seam);
                    foot = -2.75f;
                }
                else
                {
                    b.Lathe(cloth.With(Pat.Stripes, 2.04f, 100f), 0, -3.4f, 0, 24, true, 0.46f, 0, 1.12f, 1f, 1.95f, 2.1f, 2.48f, 3.4f, 2.6f, 4.5f, 2.34f, 5.6f, 1.6f, 6.5f, 0.7f, 6.98f, 0f, 7.1f);
                    b.Lathe(Gold, 0, -0.1f, 0, 24, true, 2.5f, 0, 2.6f, 0.36f, 2.63f, 0.75f);
                    for (int i = 0; i < 12; i++) { float a = Mathf.PI + (i + 0.5f) * Mathf.PI / 12; b.Ball(((Look)wdRoses[i % 5]).With(Pat.Rose, 1, 1), Mathf.Cos(a) * 2.62f, 0.3f, Mathf.Sin(a) * 2.62f, 0.2f, 0, 0, 7, 4); }
                    b.Lathe(Gold, 0, -3.44f, 0, 12, false, 0.48f, 0, 0.48f, 0.1f);
                    foot = -3.4f;
                }
                foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) b.Bar("#F2E4DC", new Vector3(sx * (heart ? 0.7f : 0.42f), foot + (heart ? 0.7f : 0f), sz * 0.3f), new Vector3(sx * 0.4f, foot - 1.1f, sz * 0.34f), 0.035f);
                b.Box(((Look)"#7A4A32").To("#B98058").With(Pat.Bricks, 0.2f, 0.1f, 0.6f), 0, foot - 1.75f, 0, 0.92f, 0.66f, 0.8f);
                b.Box(Gold, 0, foot - 1.12f, 0, 1f, 0.07f, 0.88f); b.Box(Gold, 0, foot - 1.79f, 0, 0.96f, 0.06f, 0.84f);
                b.Lathe(((Look)"#FFB04A").To("#FFF4C8").Glow(1.2f), 0, foot - 0.75f, 0, 6, true, 0.05f, 0, 0.12f, 0.14f, 0f, 0.5f);
                b.Halo("#FFCB86", 0.5f, 0, foot - 0.3f, -0.9f, 3.4f, 3.4f);
            }
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(2.6f, 0.7f, 0); d.period = 74f; d.bob = 0.2f; d.phase = phase;
        }

        // ------------------------------------------------------------------ along the aisle

        public static IEnumerator MidWedding(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            Paving(k, w, "#F1E6DE", "#D9A6AC", "#E3BE7A", Pat.Inlay, 1.5f, -6f, -2.3f);
            // mown lawn in stripes, a ribbon of roses along the marble
            for (float x = -w / 2; x < w / 2; x += 3f) k.Ground(((Look)(Mathf.RoundToInt(x / 3f) % 2 == 0 ? "#6BAA76" : "#80BC84")).With(Pat.Leaves, 0.3f, 0.2f, 0.3f), x, x + 3f, -2.3f, 9f, 0.016f);
            float a = 2 * Mathf.PI / w;
            k.Grid(((Look)"#B9587A").To("#F6C3CF").With(Pat.Leaves, 0.17f, 0.15f, 0.8f), 108, 4, (u, v) => { float x = (u - 0.5f) * w; return new Vector3(x, 0.02f + 0.26f * Mathf.Sin(v * Mathf.PI) * (0.8f + 0.2f * Mathf.Sin(x * a * 23)), -2.35f + v * 0.62f); }, 1, 1, true, (u, v) => new Vector2(u * w / 0.17f, v * 5f));
            // the terrace above the lake
            yield return Balustrade(k, -w / 2, w / 2, 7.3f, WdTrim, 0.92f, 3f, 0.42f);
            for (float x = -w / 2 + 3; x < w / 2; x += 12f) { Urn(k, r, x, 0.96f, 7.2f, 0.9f, WdTrim, WdLeaf, wdRoses); Hedge(k, r, WdLeaf, x + 6f, 0, 5.6f, 7f, 0.62f, 0.7f); yield return null; }
            int n = 0;
            for (float x = -w / 2; x < w / 2; x += 12f, n++)
            {
                if (n % 3 == 1) yield return LoveTemple(k, r, x, 1.3f); else yield return RoseArch(k, r, x, 0.8f, 2.3f, 2.5f);
                HeartBalloons(k, r, x + 6.9f, 0.2f, n);
                yield return null;
                foreach (float dx in new[] { 3.9f, 8.6f }) Topiary(k, r, x + dx, 1.7f, dx > 5f);
                yield return null;
                foreach (float dx in new[] { 2.95f, 9.2f }) for (int i = 0; i < 3; i++) { float cx = x + dx + (i - 1) * 0.34f; Candle(k, cx, 0.01f, -2.75f - (i % 2) * 0.24f, 0.2f + 0.13f * ((i + n) % 3)); }
                // lamps on ropes from post to post
                float px = x + 6f;
                k.Lathe(Gold, px, 0, 2.5f, 9, true, 0.2f, 0, 0.17f, 0.12f, 0.08f, 0.3f, 0.055f, 0.5f, 0.045f, 6.5f);
                k.Lathe(Gold, px, 6.5f, 2.5f, 9, true, 0.05f, 0, 0.13f, 0.12f, 0.1f, 0.24f, 0f, 0.5f);
                Garland(k, r, new Vector3(px - 0.05f, 5.7f, 2.38f), new Vector3(px + 0.05f, 6.45f, 2.38f), 0, 3, 0.17f, WdLeaf, wdRoses);
                Vector3 q0 = new Vector3(px, 6.45f, 2.5f), q1 = new Vector3(px + 12f, 6.45f, 2.5f);
                if (px + 12f > w / 2 + 0.1f) { q1 = new Vector3(w / 2, 5.25f, 2.5f); LampRope(k, q0, new Vector3(px + 12f, 6.45f, 2.5f), 0, 0.5f); LampRope(k, q0 - Vector3.right * w, q1 = new Vector3(px + 12f - w, 6.45f, 2.5f), 0.5f, 1f); }
                else LampRope(k, q0, q1, 0, 1);
                yield return null;
            }
            yield return k.Baking(true, 0.2f);
        }

        /// <summary>Lamps on a sagging rope; only the part from t0 to t1 is built, so a rope can run across the end of a strip.</summary>
        static void LampRope(Kit k, Vector3 a, Vector3 b, float t0, float t1)
        {
            Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (1.15f * 4 * t * (1 - t));
            int n = Mathf.RoundToInt((t1 - t0) * 16);
            var rope = new Vector3[n + 1];
            for (int i = 0; i <= n; i++) rope[i] = P(Mathf.Lerp(t0, t1, i / (float)n));
            k.Tube("#6A4454", 0.018f, 4, rope);
            for (int i = 0; i < n; i++)
            {
                Vector3 c = P(Mathf.Lerp(t0, t1, (i + 0.5f) / n)) + Vector3.down * 0.13f;
                k.Cyl(Gold, c.x, c.y + 0.07f, c.z, 0.035f, 0.07f, 5);
                k.Ball(((Look)"#FFD78E").To("#FFF6DA").Glow(1.15f), c.x, c.y, c.z, 0.095f, 0.11f, 0.095f, 8, 6);
                if (i % 2 == 0) k.Halo("#FFD79A", 0.5f, c.x, c.y, c.z - 0.2f, 1.5f, 1.5f);
            }
        }

        /// <summary>A rose arch: a gilded frame, garlands from foot to foot, silk drawn to both sides, a small chandelier.</summary>
        static IEnumerator RoseArch(Kit k, System.Random r, float x, float z, float q, float h)
        {
            using (k.At(x, 0, z))
            {
                Vector3 On(float t, float m, float zz)          // t: 0 = left foot, 1 = right foot
                {
                    float side = h / (2 * h + Mathf.PI * q);
                    if (t < side) return new Vector3(-m, t / side * h, zz);
                    if (t > 1 - side) return new Vector3(m, (1 - t) / side * h, zz);
                    float b = Mathf.PI * (1 - (t - side) / (1 - 2 * side));
                    return new Vector3(Mathf.Cos(b) * m, h + Mathf.Sin(b) * m, zz);
                }
                foreach (float zz in new[] { -0.36f, 0.36f }) { var e = new Vector3[25]; for (int i = 0; i < 25; i++) e[i] = On(i / 24f, q, zz); k.Tube(Gold, 0.05f, 6, e); }
                for (int i = 0; i <= 14; i++) k.Bar(Gold, On(i / 14f, q, -0.36f), On(i / 14f, q, 0.36f), 0.035f);
                // silk
                foreach (int s in new[] { -1, 1 })
                    k.Grid(WdSilk, 9, 14, (u, v) =>
                    {
                        const float tie = 0.42f; float yt = 1.55f, a = s > 0 ? u : 1 - u, xi, xo, y;     // a: 0 = inner edge, 1 = outer edge
                        if (v > tie)
                        {
                            float f = (v - tie) / (1 - tie);
                            xi = Mathf.Lerp(q - 0.5f, 0.02f, Mathf.Pow(f, 1.8f)); xo = q - 0.12f;
                            float px = Mathf.Lerp(xi, xo, a), roof = h + Mathf.Sqrt(Mathf.Max(0, (q - 0.05f) * (q - 0.05f) - px * px));
                            y = Mathf.Lerp(yt, roof, f);
                            return new Vector3(s * px, y, 0.1f + 0.05f * Mathf.Sin(a * 17f) * (0.5f + 0.5f * f));
                        }
                        float g = v / tie; xi = Mathf.Lerp(q - 0.86f, q - 0.5f, g); xo = Mathf.Lerp(q + 0.02f, q - 0.12f, g);
                        return new Vector3(s * Mathf.Lerp(xi, xo, a), 0.04f + g * (yt - 0.04f), 0.06f + 0.06f * Mathf.Sin(a * 17f) * (1.2f - g));
                    });
                foreach (int s in new[] { -1, 1 }) Blossoms(k, r, new Vector3(s * (q - 0.31f), 1.58f, -0.02f), new Vector3(0.27f, 0.2f, 0.2f), 9, 0.095f, WdLeaf, wdRoses);
                yield return null;
                // roses all along the frame, fuller at the crown and at the feet
                for (int i = 0; i <= 17; i++)
                {
                    float t = i / 17f, full = 0.31f + 0.1f * Mathf.Abs(Mathf.Cos(t * 3 * Mathf.PI));
                    Vector3 c = On(t, q + 0.04f, -0.2f);
                    Blossoms(k, r, c + new Vector3(0, i == 0 || i == 17 ? 0.16f : 0, 0), new Vector3(full, full, 0.34f) * (i == 0 || i == 17 ? 1.35f : 1), i == 0 || i == 17 ? 16 : 11, 0.125f, WdLeaf, wdRoses);
                    if (i % 6 == 5) yield return null;
                }
                Chandelier(k, 0, h + q - 1.15f, 0.05f, 0.62f, 0.8f);
                k.Pool("#FFD9A0", 0.35f, 0, -0.6f, 5.4f, 3f);
            }
        }

        /// <summary>A small chandelier: a golden ring with candles and strings of crystal; drop = length of its chain.</summary>
        static void Chandelier(Kit k, float x, float y, float z, float s, float drop)
        {
            using (k.At(x, y, z, 0, s))
            {
                k.Bar(Gold, new Vector3(0, 0.3f, 0), new Vector3(0, 0.3f + drop / s, 0), 0.03f);
                k.Lathe(Gold, 0, 0, 0, 14, true, 0.5f, 0, 0.55f, 0.04f, 0.5f, 0.09f);
                k.Lathe(Gold, 0, -0.1f, 0, 9, true, 0f, 0, 0.13f, 0.1f, 0.05f, 0.28f, 0.1f, 0.42f, 0.03f, 0.55f);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 4 + 0.2f, cx = Mathf.Cos(a) * 0.52f, cz = Mathf.Sin(a) * 0.52f;
                    k.Bar(((Look)"#F6E6F0").To("#FFFFFF").Glow(0.45f), new Vector3(cx, 0.05f, cz), new Vector3(0, 0.45f, 0), 0.022f);
                    k.Cyl(((Look)"#FFF2DE").Glow(0.4f), cx, 0.08f, cz, 0.035f, 0.13f, 6);
                    k.Bulb(((Look)"#FFE3A6").Glow(1.3f), cx, 0.27f, cz, 0.06f);
                    k.Bulb(((Look)"#F9EDF6").Glow(0.7f), cx * 0.8f, -0.12f, cz * 0.8f, 0.05f);
                }
                k.Bulb(((Look)"#FFFFFF").Glow(0.8f), 0, -0.2f, 0, 0.08f);
                k.Halo("#FFD79A", 0.6f, 0, 0.12f, -0.7f, 3.4f, 3f);
            }
        }

        /// <summary>The temple of love: eight columns round a marble floor, a ribbed dome with a golden heart, roses and candlelight.</summary>
        static IEnumerator LoveTemple(Kit k, System.Random r, float x, float z)
        {
            using (k.At(x, 0, z))
            {
                k.Lathe(WdTrim.Shade(0.86f), 0, 0, 0, 30, false, 3.05f, 0, 3.05f, 0.17f);
                k.Lathe(WdTrim.Shade(0.95f), 0, 0.17f, 0, 30, false, 2.75f, 0, 2.75f, 0.17f);
                k.Lathe(Gold, 0, 0.26f, 0, 30, false, 2.77f, 0, 2.77f, 0.045f);
                for (int i = 0; i < 16; i++)        // a star of rose marble and gold in the floor
                {
                    float a = i * Mathf.PI / 8, far = i % 2 == 0 ? 1.95f : 1.2f; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), e = new Vector3(-d.z, 0, d.x), y0 = Vector3.up * (i % 2 == 0 ? 0.35f : 0.354f);
                    k.Quad(i % 2 == 0 ? ((Look)"#DDA0AC").Gloss(0.4f) : Gold, y0, y0 + d * far * 0.42f + e * 0.17f, y0 + d * far, y0 + d * far * 0.42f - e * 0.17f);
                }
                const float cr = 2.25f, foot = 0.34f, ch = 3.25f;
                for (int i = 0; i < 8; i++)
                {
                    float a = (i * 45f + 22.5f) * Mathf.Deg2Rad, cx = Mathf.Cos(a) * cr, cz = Mathf.Sin(a) * cr; bool front = cz < 0;
                    k.Lathe(WdTrim, cx, foot, cz, front ? 12 : 8, true, 0.28f, 0, 0.29f, 0.08f, 0.2f, 0.14f, 0.21f, 0.2f, 0.17f, 0.26f, 0.15f, ch - 0.24f);
                    k.Lathe(Gold, cx, foot + ch - 0.26f, cz, 9, true, 0.16f, 0, 0.2f, 0.08f, 0.17f, 0.12f, 0.27f, 0.22f);
                    k.Box(WdTrim, cx, foot + ch - 0.05f, cz, 0.54f, 0.1f, 0.54f);
                    if (!front) continue;
                    for (int j = 0; j < 9; j++) { float b = -2.6f + j * 0.42f + i, yy = foot + 0.3f + j * 0.3f, sn = Mathf.Sin(b); if (sn > 0.2f) sn = -sn; k.Ball(((Look)wdRoses[(j + i) % 5]).Shade(0.84f).With(Pat.Rose, 1, 1), cx + Mathf.Cos(b) * 0.2f, yy, cz + sn * 0.2f, 0.095f, 0, 0, 7, 4); if (j % 2 == 0) k.Ball(WdLeaf, cx + Mathf.Cos(b + 0.6f) * 0.19f, yy + 0.12f, cz - 0.15f, 0.085f, 0, 0, 5, 4); }
                }
                yield return null;
                using (k.At(0, foot + ch, 0))
                {
                    k.Lathe(WdTrim, 0, 0.05f, 0, 32, false, 2.52f, 0, 2.52f, 0.36f, 2.7f, 0.42f, 2.7f, 0.52f, 2.46f, 0.54f);
                    k.Lathe(Gold, 0, 0.2f, 0, 32, false, 2.54f, 0, 2.54f, 0.07f);
                    float[] dome = { 2.4f, 0.58f, 2.36f, 0.95f, 2.12f, 1.45f, 1.66f, 1.92f, 1.02f, 2.26f, 0.42f, 2.42f };
                    k.Lathe(((Look)"#E2CBD2").To("#FFF6F0").Gloss(0.3f), 0, 0, 0, 32, true, dome);
                    for (int i = 0; i <= 8; i++)
                    {
                        float a = Mathf.PI + i * Mathf.PI / 8; var rib = new Vector3[6];
                        for (int j = 0; j < 6; j++) rib[j] = new Vector3(Mathf.Cos(a) * (dome[2 * j] + 0.02f), dome[2 * j + 1], Mathf.Sin(a) * (dome[2 * j] + 0.02f));
                        k.Tube(Gold, 0.035f, 5, rib);
                    }
                    k.Lathe(WdTrim, 0, 2.38f, 0, 14, true, 0.42f, 0, 0.36f, 0.08f, 0.32f, 0.4f, 0.42f, 0.46f, 0.36f, 0.54f, 0.1f, 0.74f);
                    k.Lathe(Gold, 0, 3.08f, 0, 8, true, 0.08f, 0, 0.14f, 0.1f, 0.05f, 0.24f);
                    SolidHeart(k, ((Look)"#D9AE58").To("#FBE3A8").Metal(0.8f), 0, 3.72f, 0, 0.5f, 0.3f, 0.08f, 30);
                    k.Halo("#FFD79A", 0.35f, 0, 3.7f, -0.6f, 2.8f, 2.8f);
                    yield return null;
                    // garlands between the capitals and a chandelier under the dome
                    for (int i = 4; i < 8; i++)
                    {
                        float a = (i * 45f + 22.5f) * Mathf.Deg2Rad, b = a - Mathf.PI / 4;
                        if (i > 4) Garland(k, r, new Vector3(Mathf.Cos(b) * 2.5f, 0, Mathf.Sin(b) * 2.5f), new Vector3(Mathf.Cos(a) * 2.5f, 0, Mathf.Sin(a) * 2.5f), 0.42f, 10, 0.12f, WdLeaf, wdRoses);
                    }
                    Chandelier(k, 0, -0.95f, 0, 0.9f, 0.7f);
                }
                foreach (int s in new[] { -1, 1 }) Blossoms(k, r, new Vector3(s * 1.95f, 0.5f, -2.2f), new Vector3(0.5f, 0.36f, 0.36f), 16, 0.125f, WdLeaf, wdRoses);
                k.Pool("#FFD9A0", 0.4f, 0, -1.6f, 6.4f, 3.6f);
            }
        }

        /// <summary>Three heart balloons on silk ribbons, tied to a basket of roses.</summary>
        static void HeartBalloons(Kit k, System.Random r, float x, float z, int n)
        {
            // no deep red among them: that is the colour of the hearts to collect
            Look[] foil = { ((Look)"#D98F74").To("#FFDCC6").Gloss(0.95f), ((Look)"#D3A452").To("#F8DF9E").Metal(0.9f), ((Look)"#E9D8DA").To("#FFFFFF").Gloss(0.95f), ((Look)"#8E72C0").To("#CDB6EC").Gloss(0.95f), ((Look)"#E27C9A").To("#FFC2D0").Gloss(0.95f) };
            k.Lathe(((Look)"#B98058").To("#E2B488").With(Pat.Bricks, 0.1f, 0.06f, 0.6f), x, 0, z, 12, true, 0.26f, 0, 0.36f, 0.34f); k.Lathe(Gold, x, 0.32f, z, 12, false, 0.38f, 0, 0.38f, 0.05f);
            Blossoms(k, r, new Vector3(x, 0.5f, z), new Vector3(0.44f, 0.27f, 0.36f), 16, 0.11f, WdLeaf, wdRoses);
            var b = k.Moving("HeartBalloons", x, 0, z);
            b.all = false;
            for (int i = 0; i < 3; i++)
            {
                float bx = (i - 1) * 0.95f, by = i == 1 ? 5.2f : 4.35f - (i == 2 ? 0.2f : 0), s = i == 1 ? 0.74f : 0.66f;
                using (b.At(new Vector3(bx, by, i == 1 ? 0.2f : -0.1f), new Vector3(0, 0, (1 - i) * 9f), Vector3.one * s))
                {
                    SolidHeart(b, foil[(n + i) % 5], 0, 0, 0, 1f, 0.7f, 0.16f, 36);
                    b.Lathe(foil[(n + i) % 5], 0, -1.06f, 0, 6, false, 0.1f, 0, 0.03f, 0.13f);
                }
                b.Tube(((Look)"#F3D9C2").Gloss(0.4f), 0.012f, 4, new Vector3(bx + (1 - i) * -0.13f * s, by - 1.05f * s, 0), new Vector3(bx * 0.62f, by * 0.5f, -0.05f), new Vector3(bx * 0.2f, 1.4f, -0.05f), new Vector3(0, 0.55f, 0));
            }
            b.Ball(((Look)"#FFFFFF").With(Pat.Rose, 1, 1), 0, 1.36f, -0.08f, 0.11f, 0.09f, 0.07f, 9, 5);
            b.Bake(true);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(0.05f, 0, 0); d.period = 7f; d.bob = 0.05f; d.phase = n * 2.3f;
        }

        /// <summary>Clipped box in an ivory planter: a slim cone, or two balls on a stem, dotted with white roses.</summary>
        static void Topiary(Kit k, System.Random r, float x, float z, bool balls)
        {
            Look leaf = WdLeaf.With(Pat.Leaves, 0.17f, 0.14f, 0.65f);
            using (k.At(x, 0, z))
            {
                k.Box(WdTrim, 0, 0, 0, 0.72f, 0.58f, 0.72f); k.Box(WdTrim.Shade(1.04f, 1.04f), 0, 0.58f, 0, 0.82f, 0.08f, 0.82f); k.Box(Gold, 0, 0.5f, 0, 0.75f, 0.035f, 0.75f);
                k.Box(WdTrim.Shade(0.88f, 0.94f), 0, 0.12f, -0.365f, 0.48f, 0.3f, 0.02f); k.Disc(Gold, 0, 0.27f, -0.38f, 0.07f, 10);
                if (balls)
                {
                    k.Cyl(Bark, 0, 0.62f, 0, 0.05f, 1.3f, 6);
                    k.Blob(leaf, new Vector3(0, 1.22f, 0), new Vector3(0.46f, 0.42f, 0.46f), 2, 0.03f, x, new Vector3(0, 0.9f, 0));
                    k.Blob(leaf, new Vector3(0, 2.02f, 0), new Vector3(0.33f, 0.31f, 0.33f), 2, 0.03f, x + 1, new Vector3(0, 1.7f, 0));
                }
                else k.Lathe(leaf, 0, 0.62f, 0, 14, true, 0.12f, 0, 0.44f, 0.1f, 0.42f, 0.4f, 0.26f, 1.1f, 0.08f, 1.75f, 0f, 1.88f);
                for (int i = 0; i < 12; i++)
                {
                    float a = -Rf(r, 0.3f, 2.85f), t = (i + 0.5f) / 12, y = 0.8f + t * 1.5f, q = balls ? (y < 1.62f ? 0.46f * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow((y - 1.22f) / 0.42f, 2))) : 0.33f * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow((y - 2.02f) / 0.31f, 2)))) : Mathf.Lerp(0.44f, 0.06f, t);
                    if (q < 0.05f) continue;
                    k.Ball(((Look)(i % 3 == 0 ? "#F3B4C4" : "#FFF6EF")).With(Pat.Rose, 1, 1), Mathf.Cos(a) * q, y, Mathf.Sin(a) * q, 0.052f, 0, 0, 6, 4);
                }
            }
        }

        public static IEnumerator FrontWedding(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            NearPaving(k, w, "#F3EAE2", "#D9A6AC", "#E3BE7A");
            for (float x = -w / 2; x < w / 2; x += 4f)
            {
                using (k.At(x, 0.055f, 0.2f))
                {
                    // gilded stand with a dome of roses
                    k.Lathe(Gold, 0, 0, 0, 12, true, 0.17f, 0, 0.16f, 0.03f, 0.05f, 0.08f, 0.026f, 0.16f, 0.022f, 0.4f, 0.055f, 0.46f, 0.03f, 0.5f, 0.12f, 0.58f);
                    Blossoms(k, r, new Vector3(0, 0.7f, 0), new Vector3(0.25f, 0.2f, 0.24f), 20, 0.072f, WdLeaf, wdRoses);
                    // silk from stand to stand, a small rosette in the middle
                    k.Grid(WdSilk, 16, 3, (u, v) => { float t = 4 * u * (1 - u); return new Vector3(0.1f + u * 3.8f, 0.6f - 0.23f * t - (1 - v) * (0.07f + 0.13f * t), -0.02f + 0.018f * Mathf.Sin(v * 9f + u * 5f)); });
                    k.Ball(((Look)"#F3B4C4").With(Pat.Rose, 1, 1), 2f, 0.3f, -0.06f, 0.075f, 0.07f, 0.05f, 9, 5);
                }
                // candle in a glass
                using (k.At(x + 2f, 0.055f, -0.75f))
                {
                    k.Lathe(Gold, 0, 0, 0, 12, true, 0.14f, 0, 0.15f, 0.02f, 0.11f, 0.05f);
                    k.Cyl(((Look)"#FFE2B8").To("#FFF6E4").Glow(0.75f), 0, 0.05f, 0, 0.062f, 0.2f, 9);
                    k.Lathe(((Look)"#FFC46A").To("#FFF6D2").Glow(1.3f), 0, 0.27f, 0, 6, true, 0.01f, 0, 0.03f, 0.04f, 0f, 0.13f);
                    k.Lathe(((Look)"#FFFFFF").Glow(0.35f), 0, 0.46f, 0, 14, false, 0.118f, 0, 0.118f, 0.014f);
                    foreach (int s in new[] { -1, 1 }) k.Bar(((Look)"#FFFFFF").Glow(0.3f), new Vector3(s * 0.112f, 0.06f, 0), new Vector3(s * 0.117f, 0.46f, 0), 0.007f);
                    k.Halo("#FFD08E", 0.42f, 0, 0.3f, -0.2f, 1.4f, 1.3f);
                    k.Pool("#FFD9A0", 0.32f, 0, 0, 1.8f, 1f);
                }
                yield return null;
            }
            Petals(k, r, -w / 2, w / 2, -2.6f, -0.2f, 170, 0.06f, 0.075f, "#C7365E", "#E98AA6", "#FBE3E0", "#F3B4C4", "#A81E44");
            yield return k.Baking(true, 0.12f, 0.4f);
        }

        /// <summary>A candle in a glass; h = height of the wax.</summary>
        static void Candle(Kit k, float x, float y, float z, float h)
        {
            k.Cyl(Gold, x, y, z, 0.13f, 0.03f, 10);
            k.Cyl(((Look)"#FFE2B8").To("#FFF4DE").Glow(0.7f), x, y + 0.03f, z, 0.075f, h, 8);
            k.Lathe(((Look)"#FFC46A").To("#FFF3C8").Glow(1.2f), x, y + h + 0.04f, z, 6, true, 0.012f, 0, 0.034f, 0.045f, 0f, 0.14f);
            k.Halo("#FFC98A", 0.42f, x, y + h + 0.1f, z - 0.1f, 0.95f, 0.95f);
        }
    }
}
