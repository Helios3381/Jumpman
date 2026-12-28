using System.Collections;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Kinmen, her home island: a turquoise sea with green islands, the bridge, Juguang Tower and the rock of Mount Taiwu; in the village the
    /// brick houses of southern Fujian under swallowtail ridges, a merchant's mansion from Nanyang times, wind lions and a memorial arch.
    /// The engagement (文定) takes place in the same village, dressed in red silk and gold.
    /// </summary>
    public static partial class Scenery
    {
        static readonly Look KmGranite = ((Look)"#CFC6B6").To("#ECE5D8"), KmCream = ((Look)"#D5C4A6").To("#F5EBD8"), KmBrick = ((Look)"#94382A").To("#BC5540"), KmPanel = ((Look)"#C2452C").To("#E67350"),
                             KmTile = ((Look)"#A03A2A").To("#D66A4E").Gloss(0.12f), KmRidge = ((Look)"#8E3626").To("#B0503A"), KmLime = ((Look)"#C9C3B9").To("#F6F2EA"), KmViolet = ((Look)"#7C6C9A").To("#A596C0"),
                             KmCobalt = ((Look)"#2C5AA0").Gloss(0.7f), KmJade = ((Look)"#2F8C78").Gloss(0.7f), KmCoral = ((Look)"#E08A6C").Gloss(0.6f),
                             KmIvory = ((Look)"#F4E9D4").Gloss(0.3f), Silk = ((Look)"#A81226").To("#D42A38").Gloss(0.4f);
        static readonly Look[] kmGreen = { ((Look)"#2F6E48").To("#7DB56C"), ((Look)"#3C7C48").To("#96C274"), ((Look)"#285F48").To("#669E70") };

        public static IEnumerator FarKinmen(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            // ---- the horizon: Lieyu and the hills of the mainland
            k.haze = 0.6f;
            Ridge(k, ((Look)"#6FA6B8").To("#8FC0C8"), w, 48f, -1.5f, 7f, 0.9f, 2);
            k.haze = 0.36f;
            Ridge(k, ((Look)"#5E9C86").To("#90C6A2"), w, 38f, -4f, 6f, 2.4f, 3);
            k.haze = 0;
            Water(k, "#23A2B8", w, -52f, 56f, 0.2f, Sea, 2);
            yield return null;
            KinmenBridge(k, w, 20f, 3f);
            yield return null;

            // ---- Mount Taiwu: woods, granite and the rock 毋忘在莒
            Island(k, -56f, 4f, 34f, 14f, 1.4f, 1.3f);
            yield return Massif(k, r, -56f, 6f, 60f, 10.4f, 95, 30, 0.569f);
            // ---- the headland with Juguang Tower
            Island(k, 0, -3f, 23f, 11f, 1.5f, 3.1f);
            k.haze = -0.14f;
            yield return null;
            using (k.At(0, 0.3f, -4.5f)) JuguangTower(k);
            k.haze = 0;
            yield return null;
            // ---- the village across the bay, its roofs climbing up a wooded slope
            Island(k, 58f, 3f, 31f, 13f, 1.4f, 4.4f);
            yield return Massif(k, r, 58f, 9f, 56f, 7.6f, 70, 16, -1);
            foreach (var (row, y, z, x0, x1) in new[] { (0f, 0.6f, -5.4f, 33.5f, 82f), (1f, 1.7f, -2.4f, 37f, 78f), (2f, 2.9f, 0.6f, 42f, 72f) })
                for (float x = x0; x < x1; x += Rf(r, 4.3f, 5.4f))
                {
                    using (k.At(x, y, z, 0, Rf(r, 0.92f, 1.12f))) VillageHouse(k, r.NextDouble() < 0.75, row > 0);
                    yield return null;
                }
            foreach (float x in new[] { -82f, -76.4f, -71f, -39f, -33.6f })
            {
                using (k.At(x, 0.75f, -6.6f)) VillageHouse(k, x < -72f || x > -38f, false);
                yield return null;
            }
            yield return Grove(k, r, -68f, -42f, -6.8f, 2f, 1.05f, kmGreen);
            yield return Grove(k, r, -18f, -9.5f, -5.6f, 1.8f, 1.3f, kmGreen);
            yield return Grove(k, r, 9.5f, 17f, -5.6f, 1.8f, 1.3f, kmGreen);
            yield return Grove(k, r, 30f, 34f, -5.4f, 1.8f, 1.2f, kmGreen); yield return Grove(k, r, 82f, 86f, -5.4f, 1.8f, 1.2f, kmGreen);
            // the old landing obstacles in the surf, now washed by the tide
            foreach (var (x0, x1, z) in new[] { (-76f, -38f, -13f), (-15f, 14f, -15f), (38f, 78f, -12.6f) })
            {
                int n = 0;
                for (float x = x0; x < x1; x += 1.7f, n++)
                {
                    float bend = (x - (x0 + x1) / 2) / ((x1 - x0) / 2), zz = z + 3.4f * bend * bend;
                    k.Bar(((Look)"#6E5A52").To("#9A8478"), new Vector3(x, -0.1f, zz + 0.4f), new Vector3(x + (n % 2 == 0 ? 0.18f : -0.18f), 1.1f, zz - 0.5f), 0.13f);
                }
            }
            yield return null;
            using (k.At(-29f, 0, -31f)) FishingBoat(k, "#2E6FA0", 0f);
            using (k.At(24f, 0, -27f)) FishingBoat(k, "#B8344A", 6f);
            using (k.At(66f, 0, -36f)) FishingBoat(k, "#2F8C78", 11f);
            yield return null;
            using (k.At(-16f, 0, 4f)) SailBoat(k, 4.6f, 5.6f, 3f);
            Gulls(k, r, -20f, 15f, -14f, 6);
            Gulls(k, r, 44f, 17f, -12f, 5);
            yield return k.Baking(false);
        }

        /// <summary>An island: surf, a ring of sand, a wooded mound h high.</summary>
        static void Island(Kit k, float x, float z, float rx, float rz, float h, float turn)
        {
            float Rim(float a) => 1 + 0.045f * Mathf.Sin(a * 3 + turn) + 0.03f * Mathf.Sin(a * 7 + turn * 2);
            Vector3 P(float u, float q, float y) { float a = (u * 2 - 1) * Mathf.PI, m = Rim(a) * q; return new Vector3(x + Mathf.Cos(a) * rx * m, y, z + Mathf.Sin(a) * rz * m); }
            k.Grid(((Look)"#62C9CC").To("#A8E8E2"), 48, 1, (u, v) => P(u, Mathf.Lerp(1.09f, 1.015f, v), 0.02f));
            k.Grid(((Look)"#FFFFFF"), 48, 1, (u, v) => P(u, Mathf.Lerp(1.02f, 0.99f, v), 0.03f));
            k.Grid(((Look)"#EFDDB4").To("#F8ECCC"), 48, 2, (u, v) => P(u, Mathf.Lerp(0.995f, 0.88f, v), 0.03f + 0.3f * v));
            k.Grid(((Look)"#5E9E66").To("#9CCB84").With(Pat.Leaves, 0.9f, 0.7f, 0.5f), 48, 7, (u, v) =>
            {
                float a = (u * 2 - 1) * Mathf.PI, q = 0.9f * (1 - v), bump = 1 + 0.16f * Mathf.Sin(a * 4 + turn) * v * (1 - v) * 4;
                return P(u, q, 0.28f + h * Mathf.Pow(Mathf.Clamp01(1 - q * q / 0.81f), 0.9f) * bump);
            }, 1, 1, true, (u, v) => new Vector2(u * (rx + rz) * 3.1f / 0.9f, v * (rz + h) / 0.7f));
        }

        /// <summary>The Kinmen Bridge: twin pylons shaped like ears of sorghum, fans of white cables, a long deck over the sea.</summary>
        static void KinmenBridge(Kit k, float w, float z, float deck)
        {
            Look white = ((Look)"#DFE6EC").To("#FFFFFF").Gloss(0.35f), under = "#A9BCC8";
            k.haze = 0.1f;
            k.Box(white, 0, deck, z, w, 0.4f, 1.6f);
            k.Box(under, 0, deck - 0.22f, z, w, 0.22f, 1.2f);
            k.Box(((Look)"#C9D4DC"), 0, deck + 0.62f, z - 0.8f, w, 0.05f, 0.05f);
            for (float x = -w / 2 + 6; x < w / 2; x += 12f) k.Body(under, Kit.Rect(1.1f, 0.8f), 0, deck - 0.2f, 0.7f, 1f);
            for (float x = -w / 2 + 6; x < w / 2; x += 12f) using (k.At(x, 0, z)) k.Body(((Look)"#B4C4CE").To("#D6E0E6"), Kit.Rect(1.1f, 0.8f), 0, deck - 0.2f, 0.7f, 1f);
            foreach (float px in new[] { -30f, 30f })
                using (k.At(px, 0, z))
                {
                    foreach (int s in new[] { -1, 1 })
                    {
                        k.Tube(white, 0.36f, 0.2f, 8, new Vector3(s * 1.05f, 0, 0), new Vector3(s * 0.95f, deck + 1f, 0), new Vector3(s * 0.72f, 9f, 0), new Vector3(s * 0.8f, 13.6f, 0), new Vector3(s * 1.1f, 16.4f, 0));
                        k.Ball(((Look)"#D8A23C").To("#F6D486").Gloss(0.6f), s * 1.14f, 16.9f, 0, 0.3f, 0.75f, 0.3f, 9, 6);
                    }
                    k.Box(white, 0, deck - 0.4f, 0, 2.6f, 0.34f, 0.6f);
                    k.Box(white, 0, 9.4f, 0, 1.6f, 0.3f, 0.4f);
                    k.Box(white, 0, 13.4f, 0, 1.6f, 0.26f, 0.4f);
                    for (int i = 0; i < 8; i++)
                        foreach (int s in new[] { -1, 1 })
                            k.Bar(white, new Vector3(s * 0.8f, 15.2f - i * 0.62f, -0.2f), new Vector3(s * (19f - i * 2.1f), deck + 0.4f, -0.5f), 0.05f);
                }
            k.haze = 0;
        }

        /// <summary>莒光樓: three storeys with red columns under golden glazed roofs, on a terrace of granite.</summary>
        static void JuguangTower(Kit k)
        {
            Look stone = ((Look)"#C9BFAE").To("#EEE6D8"), wall = ((Look)"#F1E3CB").To("#FFF6E6"), red = ((Look)"#94241F").To("#C24638").Gloss(0.45f), tile = ((Look)"#B26A24").To("#F2BE62").Gloss(0.45f), trim = ((Look)"#E9CB8E").Gloss(0.4f);
            k.Box(stone.With(Pat.Bricks, 1f, 0.45f, 0.5f), 0, 0, 0, 15f, 2f, 8.4f);
            k.Box(stone.Shade(1.08f, 1.06f), 0, 2f, 0, 15.4f, 0.16f, 8.8f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Arc(stone.Shade(1.05f, 1.05f), s * 4.9f, 0.8f, -4.2f, 0.62f, 0.84f, 0.2f, 0, 180, 12);
                k.Panel("#5E4A44", s * 4.9f, 0, -4.23f, 1.24f, 0.8f); k.Arc("#5E4A44", s * 4.9f, 0.8f, -4.2f, 0.01f, 0.62f, 0.06f, 0, 180, 10);
                for (float x = 2.6f; x <= 7.4f; x += 0.8f) k.Box(KmIvory, s * x, 2.16f, -4.25f, 0.16f, 0.62f, 0.16f);
                k.Box(KmIvory, s * 5f, 2.62f, -4.25f, 5f, 0.1f, 0.14f);
                k.Box(KmIvory, s * 5f, 2.3f, -4.25f, 5f, 0.07f, 0.1f);
            }
            for (int i = 0; i < 6; i++) k.Box(stone.Shade(0.9f + i * 0.03f, 1f), 0, i * 0.34f, -4.3f - (5 - i) * 0.34f, 4.6f, 0.35f, 0.4f);
            float[] W = { 10.4f, 7.8f, 5.4f }, D = { 6f, 4.6f, 3.4f }, H = { 2.8f, 2.3f, 2.1f };
            float y = 2.16f;
            for (int f = 0; f < 3; f++)
            {
                float w = W[f], d = D[f], h = H[f], zf = -d / 2;
                k.Box(wall, 0, y, 0.3f, w - 0.8f, h, d - 0.9f);
                int n = f == 0 ? 6 : 4;
                for (int i = 0; i < n - 1; i++)
                {
                    float x = -w / 2 + 0.3f + (i + 0.5f) * (w - 0.6f) / (n - 1), pw = (w - 0.6f) / (n - 1) * 0.6f;
                    bool door = i == (n - 2) / 2 && n % 2 == 0;
                    k.Panel(red.Shade(0.7f, 0.8f), x, y + (door ? 0 : 0.7f), zf + 0.72f, pw, h - (door ? 0.5f : 1.2f));
                    k.Panel(red.Shade(0.55f, 0.6f).With(Pat.Lattice, 0.24f, 0.24f, 0.2f), x, y + (door ? 0.6f : 0.76f), zf + 0.7f, pw * 0.86f, h - (door ? 1.2f : 1.32f));
                }
                k.Box(KmJade.Plain(), 0, y + h - 0.42f, zf + 0.12f, w, 0.3f, 0.2f);
                k.Box(Gold, 0, y + h - 0.47f, zf + 0.08f, w, 0.06f, 0.2f);
                k.Box(Gold, 0, y + h - 0.13f, zf + 0.08f, w, 0.06f, 0.2f);
                for (int i = 0; i < n; i++)
                {
                    float x = -w / 2 + 0.3f + i * (w - 0.6f) / (n - 1);
                    k.Cyl(red, x, y, zf + 0.1f, 0.2f, h - 0.4f, 10);
                    k.Cyl(stone, x, y, zf + 0.1f, 0.29f, 0.18f, 10);
                    k.Cyl(Gold, x, y + h - 0.62f, zf + 0.1f, 0.25f, 0.18f, 10);
                }
                if (f > 0) { k.Box(KmIvory, 0, y + 0.46f, zf - 0.02f, w, 0.08f, 0.1f); for (float x = -w / 2 + 0.3f; x < w / 2; x += 0.42f) k.Box(KmIvory, x, y, zf - 0.02f, 0.08f, 0.46f, 0.08f); }
                y += h;
                if (f < 2) { SkirtRoof(k, tile, trim, y, w + 2.8f, d + 2.6f, W[f + 1] - 0.2f, D[f + 1], 0.95f, 0.8f, 0.32f, 4); y += 0.86f; }
                else
                {
                    k.Roof(tile, trim, 0, y, 0, w + 2.8f, d + 2.6f, 2f, w * 0.66f, 0.85f, 0.32f, 6, 14, 5);
                    SwallowTail(k, tile.Shade(0.75f, 0.9f), 0, y + 2.06f, 0, w * 0.98f, 0.8f, 0.15f);
                    k.Lathe(Gold, 0, y + 2.1f, 0, 8, true, 0.1f, 0, 0.3f, 0.2f, 0.12f, 0.46f, 0.2f, 0.66f, 0f, 1.05f);
                }
            }
        }

        /// <summary>
        /// A hill of granite under dense woods. rocks: boulders that break through the green; motto: where along the ridge (0 … 1) the
        /// rock with the inscription lies, below 0 = none.
        /// </summary>
        static IEnumerator Massif(Kit k, System.Random r, float cx, float cz, float w, float h, int trees, int rocks, float motto)
        {
            const float D = 15f;
            float turn = cx * 0.7f;
            Vector3 S(float u, float v)
            {
                float e = Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Abs(2 * u - 1), 2.4f)), 0.75f);
                float crest = h * e * (0.84f + 0.13f * Mathf.Sin(u * 7.4f + turn) + 0.07f * Mathf.Sin(u * 19f + turn));
                float fold = (1 - Mathf.Abs(Mathf.Sin(u * 17f + 0.8f * Mathf.Sin(v * 4f)))) * 4 * v * (1 - v);
                return new Vector3(cx + (u - 0.5f) * w, 0.3f + crest * Mathf.Pow(v, 1.12f) - 0.6f * fold, cz - D / 2 + D * v + 1.6f * fold);
            }
            k.Grid(((Look)"#2F6E48").To("#6FA866").With(Pat.Leaves, 1.1f, 0.8f, 0.45f), 60, 9, S, 1, 1, true, (u, v) => new Vector2(u * w / 1.1f, v * 20f));
            yield return null;
            for (int i = 0; i < trees; i++)
            {
                Vector3 p = S(Rf(r, 0.05f, 0.95f), Mathf.Pow((float)r.NextDouble(), 0.8f) * 0.96f); float s = Rf(r, 0.9f, 1.7f);
                k.Blob(Pick(r, kmGreen).With(Pat.Leaves, 0.5f, 0.42f, 0.5f), p + new Vector3(0, s * 0.3f, -0.3f), new Vector3(s * 1.1f, s * 0.8f, s * 0.8f), 1, 0.16f, i * 1.7f, p + new Vector3(0, -s, 0.6f));
                if (i % 8 == 7) yield return null;
            }
            Look rock = ((Look)"#A39C90").To("#EAE4D8");
            for (int i = 0; i < rocks; i++)
            {
                Vector3 p = S(Rf(r, 0.14f, 0.86f), Rf(r, 0.45f, 0.99f)); float s = Rf(r, 0.7f, 1.7f);
                k.Blob(rock, p + new Vector3(0, 0.25f, -0.9f), new Vector3(s * 1.2f, s * 0.62f, s * 0.8f), 1, 0.2f, i * 2.3f, p + new Vector3(0, -s, 0.8f));
                if (i % 8 == 7) yield return null;
            }
            if (motto < 0) yield break;
            Vector3 q = S(motto, 0.74f);
            k.Blob(rock, q + new Vector3(0, 0, -1f), new Vector3(7.6f, 2.9f, 1.8f), 2, 0.1f, 2f, q + new Vector3(0, -1.5f, 3f));
            k.Plate(((Look)"#D2CABC").To("#F3EDE1"), q.x, q.y, q.z - 2.9f, 0.7f, -5.6f, -1.5f, -5.9f, 0.5f, -5.2f, 1.7f, -1.5f, 1.95f, 2.6f, 1.8f, 5.3f, 1.55f, 5.8f, 0.1f, 5.3f, -1.6f, 0.5f, -1.8f);
            k.Text("毋忘在莒", Hex("#B3152A"), q.x, q.y, q.z - 3.35f, 13f);
        }

        /// <summary>A small house of the village across the bay; high = it stands above another row, so only its upper half shows.</summary>
        static void VillageHouse(Kit k, bool swallow, bool high)
        {
            if (!high) k.Box(KmCream, 0, -0.4f, 0, 3.5f, 0.95f, 2.2f);
            k.Box(KmPanel, 0, high ? -0.6f : 0.55f, 0, 3.5f, high ? 2.5f : 1.35f, 2.2f);
            k.Box(KmCream, 0, 1.78f, -0.02f, 3.6f, 0.16f, 2.24f);
            if (!high) k.Panel("#4A2622", 0, 0, -1.12f, 0.6f, 1.35f);
            foreach (int s in new[] { -1, 1 }) { k.Panel(KmCream, s * 1.08f, 0.78f, -1.12f, 0.56f, 0.7f); k.Panel("#5A4440", s * 1.08f, 0.86f, -1.16f, 0.38f, 0.54f); }
            MinnanRoof(k, KmTile, 0, 1.94f, 0, 4.1f, 3f, 1.05f, 0.26f, 8, 3);
            SwallowRidge(k, 0, 2.96f, 0, 4.1f, 0.26f, 0.2f, swallow ? 0.62f : 0.06f, false, 12);
        }

        /// <summary>A wooden fishing boat with a painted hull.</summary>
        static void FishingBoat(Kit k, string paint, float phase)
        {
            var b = k.Moving("FishingBoat", 0, 0, 0);
            b.all = false;
            Look white = ((Look)"#F7F2E8").Gloss(0.4f);
            Hull(b, ((Look)paint).Shade(0.75f, 1.1f).Gloss(0.5f), 5.4f, 0.75f, 1.7f, 0.5f, 0.7f, white);
            b.Box(white, -0.9f, 0.7f, 0, 1.7f, 1f, 1.1f);
            b.Panel(((Look)"#3E5A78").Gloss(0.9f), -0.9f, 1.1f, -0.57f, 1.3f, 0.4f);
            b.Box(((Look)paint), -0.9f, 1.7f, 0, 2f, 0.12f, 1.3f);
            b.Cyl(Walnut, 0.7f, 0.7f, 0, 0.05f, 2.5f, 6, 0.035f);
            b.Bar(Walnut, new Vector3(0.7f, 1.2f, 0), new Vector3(2.2f, 2.5f, 0), 0.05f);
            b.Bar("#EDE3D2", new Vector3(0.7f, 3.1f, 0), new Vector3(2.7f, 1.3f, 0), 0.02f);
            b.Grid(((Look)"#C8283C").Gloss(0.2f), 5, 2, (u, v) => new Vector3(0.7f + u * 0.8f, 2.7f + v * 0.42f + 0.05f * Mathf.Sin(u * 6f), -0.03f));
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(5f, 0, 0); d.period = 90f + phase * 3; d.bob = 0.07f; d.phase = phase * 5;
        }

        /// <summary>A few gulls gliding over the bay.</summary>
        static void Gulls(Kit k, System.Random r, float x, float y, float z, int n)
        {
            var b = k.Moving("Gulls", x, y, z);
            Look white = ((Look)"#F4F8FA").To("#FFFFFF").Glow(0.35f), tip = "#6E7C8A";
            for (int i = 0; i < n; i++)
                using (b.At(Rf(r, -7f, 7f), Rf(r, -1.8f, 1.8f), 0, 0, Rf(r, 0.42f, 0.7f)))
                {
                    b.Ball(white, 0, 0, 0, 0.34f, 0.12f, 0.12f, 6, 4);
                    foreach (int s in new[] { -1, 1 })
                    {
                        Vector3 a = new Vector3(-0.1f, 0.05f, 0), c = new Vector3(0.18f, 0.05f, 0), e = new Vector3(s * 0.72f, 0.42f, 0), f = new Vector3(s * 1.3f, 0.24f, 0);
                        b.Bar(white, (a + c) / 2, e, 0.14f, 0.02f);
                        b.Bar(white, e, Vector3.Lerp(e, f, 0.6f), 0.1f, 0.02f);
                        b.Bar(tip, Vector3.Lerp(e, f, 0.6f), f, 0.06f, 0.02f);
                    }
                }
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(16f, 1.2f, 0); d.period = 70f; d.bob = 0.35f; d.phase = x;
        }

        // ------------------------------------------------------------------ the village

        public static IEnumerator MidKinmen(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            VillageGround(k, r, w);
            yield return null;
            yield return Village(k, r, -28.1f, "穎川衍派", true, false, false);
            WindLion(k, -19.4f, -1.7f);
            yield return null;
            yield return WhiteMansion(k, r, -9.2f, 1.9f);
            foreach (var (x, z, s) in new[] { (-18.5f, 0.9f, 1.25f), (0.5f, 2.2f, 1.3f) }) Palm(k, r, x, 0, z, s, ((Look)"#3C7A3A").To("#A6CC66"), ((Look)"#8A7862").To("#B8A88E"));
            yield return null;
            MemorialArch(k, 3.9f, 0.4f);
            yield return null;
            Casuarina(k, r, 7.2f, 4.4f, 1.05f);
            KaoliangBottle(k, r, 9.6f, 1.4f);
            yield return null;
            GunTower(k, 31f, 6.2f);
            FlowerWall(k, r, 12.3f, 0.7f, 2.2f);
            yield return null;
            yield return Village(k, r, 21.1f, "西河衍派", false, false, true);
            WindLion(k, 29.9f, -1.7f);
            yield return null;
            Banyan(k, r, 33f, 2.2f);
            yield return null;
            Bougainvillea(k, r, -20.3f, 2f, 1.2f, 0.9f);
            yield return null;
            Bougainvillea(k, r, 12.9f, 2.1f, 0.4f, 0.8f);
            yield return k.Baking(true, 0.22f);
        }

        /// <summary>Granite slabs along the kerb with a brick border, warm sand behind the houses, the surf at the edge of the bay.</summary>
        static void VillageGround(Kit k, System.Random r, float w)
        {
            Paving(k, w, "#E2D2B8", "#B0604A", "#D8B874", Pat.Slabs, 1.2f, -6f, 3.6f);
            k.Ground(((Look)"#EBD9B0").With(Pat.Leaves, 0.5f, 0.36f, 0.18f), -w / 2, w / 2, 3.6f, 9f, 0.012f);
            float a = 2 * Mathf.PI / w;
            k.Grid(((Look)"#F6EACB"), 48, 1, (u, v) => { float x = (u - 0.5f) * w; return new Vector3(x, 0.02f, 8f + 0.25f * Mathf.Sin(x * a * 5) + v); });
            k.Grid(((Look)"#FFFFFF"), 72, 1, (u, v) => { float x = (u - 0.5f) * w; return new Vector3(x, 0.028f, 8.65f + 0.2f * Mathf.Sin(x * a * 5 + 1) + 0.09f * Mathf.Sin(x * a * 17) + v * 0.4f); });
            for (float x = -w / 2 + 1; x < w / 2 - 1; x += Rf(r, 1.8f, 3.6f))
                Blossoms(k, r, new Vector3(x, 0.06f, Rf(r, 4.4f, 7f)), new Vector3(Rf(r, 0.3f, 0.55f), 0.16f, 0.26f), 6, 0.06f, ((Look)"#5E8A4A").To("#A8C878"), "#D878B4", "#F4E6F0");      // beach morning glory
        }

        /// <summary>Window of pale granite with upright stone bars and a small carved plate above it.</summary>
        static void StoneWindow(Kit k, float x, float y, float z, float w, float h, bool plate = true)
        {
            k.Box(KmCream.Shade(0.95f, 0.98f), x, y, z, w, h, 0.14f);
            k.Panel(((Look)"#3E2C26").To("#5E463A"), x, y + 0.12f, z - 0.075f, w - 0.24f, h - 0.24f);
            int n = Mathf.Max(3, Mathf.RoundToInt((w - 0.24f) / 0.125f));
            for (int i = 0; i < n; i++) k.Box(KmCream, x - (w - 0.24f) / 2 + (i + 0.5f) * (w - 0.24f) / n, y + 0.12f, z - 0.1f, 0.066f, h - 0.24f, 0.05f);
            k.Box(KmCream.Shade(1.04f, 1.04f), x, y + h, z - 0.03f, w + 0.12f, 0.07f, 0.2f);
            if (!plate) return;
            k.Box(KmCream, x, y + h + 0.13f, z, w * 0.86f, 0.24f, 0.12f);
            k.Panel(KmCream.Shade(0.74f, 0.8f), x, y + h + 0.165f, z - 0.065f, w * 0.76f, 0.17f);
            for (int i = -1; i <= 1; i++) k.Disc(i == 0 ? KmCobalt : KmCoral, x + i * w * 0.2f, y + h + 0.25f, z - 0.075f, 0.05f, 8);
        }

        /// <summary>
        /// Roof of a Minnan house: the slope of red tiles hangs like a cloth, lowest in the middle and rising to both gables, with bands of
        /// lime plaster along its ends. y = eaves in the middle, h = height of the ridge above them, sag = how far the ends rise.
        /// </summary>
        static void MinnanRoof(Kit k, Look tile, float x, float y, float z, float w, float d, float h, float sag, int nu = 16, int nv = 6)
        {
            const float tw = 0.27f;
            Vector3 F(float u, float v)
            {
                float t = 2 * u - 1;
                return new Vector3(x + t * w / 2, y + h * (0.5f * v + 0.5f * v * v) + sag * Mathf.Pow(Mathf.Abs(t), 2.3f) * (0.35f + 0.65f * v), z - d / 2 * (1 - v));
            }
            k.Grid(tile.With(Pat.Tiles, tw, 1), nu, nv, F, 1, 1, true, (u, v) => new Vector2(u * w / tw + 50, v * d / 0.62f));
            k.Grid(KmLime.Shade(0.95f), nu, 1, (u, v) => F(u, 0) + new Vector3(0, -0.13f * (1 - v), 0.005f), 1, 1, false);
            k.Grid(((Look)"#6A3A2E"), nu, 1, (u, v) => F(u, 0) + new Vector3(0, -0.13f, Mathf.Min(1.1f, d * 0.24f) * (1 - v)), 1, 1, false);
            foreach (int s in new[] { -1, 1 })
            {
                var band = new Vector3[nv + 1]; var edge = new Vector3[nv + 1];
                for (int j = 0; j <= nv; j++) { Vector3 q = F(s < 0 ? 0 : 1, 1 - j / (float)nv); band[j] = q + new Vector3(-s * 0.1f, 0.06f, 0); edge[j] = q + new Vector3(s * 0.05f, 0, 0); }
                k.Tube(KmLime, 0.11f, 6, band);
                k.Tube(KmRidge, 0.075f, 5, edge);
                // wall under the end of the roof
                k.Grid(KmBrick.With(Pat.Bricks, 0.34f, 0.12f, 0.7f), 8, 1, (u, v) =>
                {
                    float t = (2 * u - 1) * s, q = 1 - Mathf.Abs(t) * 0.9f;
                    return new Vector3(x + s * (w / 2 - 0.28f), y - 0.2f + v * (h * (0.5f * q + 0.5f * q * q) + sag * (0.35f + 0.65f * q) + 0.16f), z + t * d / 2 * 0.9f);
                }, d / 0.34f, h / 0.12f, false);
            }
        }

        /// <summary>
        /// The ridge of a Minnan roof, in lime plaster: it follows the sagging line of the roof, grows towards the gables and leaps up into
        /// two slender points, the swallow's tail (燕尾脊). ornate: a frieze of cut porcelain in cobalt with flowers.
        /// </summary>
        static void SwallowRidge(Kit k, float x, float y, float z, float roof, float sag, float band, float over, bool ornate, int n = 26)
        {
            float half = roof / 2, qm = 1 + over / half, a = sag + (over > 0.2f ? 0.24f : 0.02f) * Mathf.Min(1, roof / 7f), th = Mathf.Min(0.13f, band * 0.4f);
            float Top(float q) => y + band + a * q * q * q;
            float tip = Top(qm);
            // beyond the roof the ridge thins out quickly into a slender point
            float Low(float q) => q <= 1 ? y + sag * Mathf.Pow(q, 2.3f) : Top(q) - (Top(1) - y - sag) * Mathf.Pow(1 - (q - 1) / (qm - 1), 1.7f) - 0.03f;
            k.Grid(KmLime, n, 1, (u, v) => { float s = 2 * u - 1, q = Mathf.Abs(s) * qm; return new Vector3(x + s * qm * half, Mathf.Lerp(Low(q), Top(q), v), z - th); });
            Vector3[] Line(System.Func<float, float> h, float from, float to, float dy, float zz, int m) { var p = new Vector3[m + 1]; for (int i = 0; i <= m; i++) { float s = Mathf.Lerp(from, to, i / (float)m); p[i] = new Vector3(x + s * half, h(Mathf.Abs(s)) + dy, z + zz); } return p; }
            k.Tube(KmLime.Shade(0.92f, 0.92f), th * 0.62f, 6, Line(Top, -1f, 1f, 0, 0, n / 2 + 4));
            k.Tube(KmRidge, th * 0.5f, 5, Line(Low, -1f, 1f, 0.02f, -th * 0.7f, n / 2 + 4));
            if (over < 0.2f)
            {
                foreach (int s in new[] { -1, 1 }) { k.Ball(KmLime, x + s * half, Top(1) - band * 0.4f, z, band * 0.55f, band * 0.62f, th * 1.4f, 9, 6); if (ornate) k.Disc(KmCobalt, x + s * half, Top(1) - band * 0.4f, z - th * 1.5f, band * 0.3f, 12); }
            }
            else
                foreach (int s in new[] { -1, 1 })
                {
                    k.Tube(KmLime.Shade(0.9f), th * 0.66f, 0.018f, 5, Line(Top, s, s * qm, 0, -th * 0.5f, 6));
                    k.Tube(KmLime.Shade(0.8f, 0.95f), th * 0.6f, 0.018f, 5, Line(q => Top(q) - 0.17f * (q - 1) / (qm - 1), s, s * (1 + (qm - 1) * 0.9f), 0, th * 1.3f, 6));
                }
            if (!ornate) return;
            Vector3 On(float s, float v) { float q = Mathf.Abs(s); return new Vector3(x + s * half, Mathf.Lerp(Low(q), Top(q), v), z - th - 0.015f); }
            k.Grid(KmCobalt.Shade(0.85f, 1.1f), 20, 1, (u, v) => On((2 * u - 1) * 0.93f, 0.26f + 0.5f * v));
            k.Tube(Gold, 0.014f, 4, Line(q => Mathf.Lerp(Low(q), Top(q), 0.24f), -0.93f, 0.93f, 0, -th - 0.02f, 16)); k.Tube(Gold, 0.014f, 4, Line(q => Mathf.Lerp(Low(q), Top(q), 0.78f), -0.93f, 0.93f, 0, -th - 0.02f, 16));
            for (int i = -8; i <= 8; i++)
            {
                Vector3 c = On(i / 8f * 0.86f, 0.51f) + Vector3.back * 0.012f; float g = 0.05f + 0.03f * Mathf.Abs(i) / 8f;
                if (i % 2 == 0) { for (int j = 0; j < 5; j++) { float b = j * 1.2566f + 0.3f; k.Disc(i % 4 == 0 ? KmIvory : KmCoral, c.x + Mathf.Cos(b) * g, c.y + Mathf.Sin(b) * g, c.z, g * 0.72f, 7); } k.Disc(Gold, c.x, c.y, c.z - 0.01f, g * 0.5f, 7); }
                else { k.Disc(KmJade, c.x - g * 0.8f, c.y, c.z, g * 0.7f, 6); k.Disc(KmJade, c.x + g * 0.8f, c.y, c.z, g * 0.7f, 6); }
            }
        }

        /// <summary>A flat band that follows an outline from left to right, d0 to d1 below it.</summary>
        static void Ribbon(Kit k, Look l, Vector2[] line, float d0, float d1, float z)
        {
            int n = line.Length - 1;
            k.Grid(l, n, 1, (u, v) =>
            {
                int i = Mathf.Clamp(Mathf.FloorToInt(u * n), 0, n - 1);
                Vector2 N(int j) { Vector2 t = (line[Mathf.Min(n, j + 1)] - line[Mathf.Max(0, j - 1)]).normalized; return new Vector2(t.y, -t.x); }
                float d = Mathf.Lerp(d1, d0, v), f = u * n - i;
                Vector2 p = Vector2.Lerp(line[i] + N(i) * d, line[i + 1] + N(i + 1) * d, f);
                return new Vector3(p.x, p.y, z);
            });
        }

        static readonly float[] kmHorseback = { 1.74f, 2.62f, 1.5f, 2.68f, 1.24f, 2.82f, 1f, 3.05f, 0.8f, 3.34f, 0.62f, 3.63f, 0.42f, 3.84f, 0.2f, 3.94f, 0f, 3.96f };

        /// <summary>
        /// A wing that turns its horseback gable (馬背) to the street: brick on a plinth of granite, and round the curve bands of tile, violet
        /// and lime plaster. wall: the brick, or the painted stucco of the little tower room.
        /// </summary>
        static void GableWing(Kit k, Look wall, bool plinth, float depth)
        {
            float zf = -depth / 2;
            var line = new Vector2[17];
            for (int i = 0; i < 9; i++) { line[i] = new Vector2(-kmHorseback[2 * i], kmHorseback[2 * i + 1]); line[16 - i] = new Vector2(kmHorseback[2 * i], kmHorseback[2 * i + 1]); }
            float foot = plinth ? 0.15f : 0f;
            if (plinth)
            {
                k.Box(KmCream.Shade(0.9f), 0, 0.15f, 0, 3.14f, 0.16f, depth + 0.12f);
                k.Box(KmCream.With(Pat.Slabs, 0.8f, 0.42f, 0.55f), 0, 0.31f, 0, 3.02f, 0.76f, depth);
                k.Box(KmCream.Shade(1.04f, 1.04f), 0, 1.07f, 0, 3.1f, 0.07f, depth + 0.06f);
                foot = 1.14f;
            }
            k.Box(wall, 0, foot, 0.02f, 3f, 2.62f - foot, depth);
            var shape = new float[17 * 2 + 6];
            shape[0] = 0; shape[1] = 2.4f; shape[2] = -1.5f; shape[3] = 2.4f;
            for (int i = 0; i < 17; i++) { shape[4 + 2 * i] = line[i].x * 0.93f; shape[5 + 2 * i] = line[i].y - 0.06f; }
            shape[38] = 1.5f; shape[39] = 2.4f;
            k.Plate(wall, 0, 0, zf + 0.1f, 0.2f, shape);
            Ribbon(k, KmLime.Shade(1.08f), line, 0.15f, 0.36f, zf - 0.03f);
            Ribbon(k, KmViolet, line, 0.05f, 0.16f, zf - 0.045f);
            var edge = new Vector3[17];
            for (int i = 0; i < 17; i++) edge[i] = new Vector3(line[i].x, line[i].y, zf - 0.02f);
            k.Tube(KmRidge.Shade(1.1f, 1.1f), 0.085f, 6, edge);
            for (int i = 0; i < 16; i++)
            {
                Vector3 a = new Vector3(line[i].x, line[i].y, zf), b = new Vector3(line[i + 1].x, line[i + 1].y, zf), back = Vector3.forward * depth;
                k.Quad(KmTile.With(Pat.Tiles, 0.27f, 0.5f), a, a + back, b + back, b, 1, 8);
            }
        }

        /// <summary>A house of the rows behind: its roof stands above the one in front, its walls run down behind it. h = height of the roof.</summary>
        static void BackHouse(Kit k, float x, float z, float eave, float w, float h, bool swallow, bool ornate)
        {
            // it stands on a terrace of granite, so its brick walls are no higher than those of the houses in front
            float foot = eave - 2.5f;
            k.Box(KmCream.Shade(0.84f, 0.94f).With(Pat.Bricks, 0.95f, 0.42f, 0.5f), x, 0, z, w - 0.3f, foot, 3.6f);
            k.Box(KmCream.Shade(1.02f, 1.02f), x, foot, z, w - 0.2f, 0.09f, 3.7f);
            k.Box(KmBrick.With(Pat.Bricks, 0.34f, 0.12f, 0.7f), x, foot + 0.09f, z, w - 0.5f, 2.2f, 3.4f);
            k.Box(KmCream, x, eave - 0.3f, z, w - 0.4f, 0.34f, 3.5f);
            k.Panel(KmCobalt, x, eave - 0.21f, z - 1.77f, w - 0.9f, 0.13f);
            MinnanRoof(k, KmTile, x, eave, z, w, 4.2f, h, 0.42f, 14, 5);
            SwallowRidge(k, x, eave + h - 0.03f, z, w, 0.42f, ornate ? 0.38f : 0.3f, swallow ? 1.05f : 0.08f, ornate, 20);
        }

        /// <summary>
        /// A compound of a Kinmen village after the photographs of 山后, always seen straight from the front: the great hall with its
        /// swallowtail ridge between two gabled wings, behind it on the same axis two more halls, each a step higher up the slope, lower
        /// houses on both sides, and dark woods with boulders of granite. loft: the little painted tower room.
        /// </summary>
        static IEnumerator Village(Kit street, System.Random r, float x, string plaque, bool swallow, bool festive, bool loft)
        {
            var k = street.Moving("Village", x, 0, 1.6f);
            k.all = false;
            MinnanHall(k, r, plaque, swallow, festive);
            yield return null;
            if (festive) SilkCarpet(k, 0, 1.05f, -6.7f, -1.4f);
            Look brick = KmBrick.With(Pat.Bricks, 0.34f, 0.12f, 0.7f);
            foreach (int s in new[] { -1, 1 })
                using (k.At(s * 5.72f, 0, -0.35f))
                {
                    GableWing(k, brick, true, 2.9f);
                    StoneWindow(k, 0, 1.42f, -1.48f, 0.78f, 0.92f, false);
                    k.Box(KmLime, 0, 2.38f, -1.52f, 1.06f, 0.09f, 0.26f);
                    k.Disc(KmLime, 0, 3.12f, -1.47f, 0.27f, 16);
                    for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; k.Disc(i % 2 == 0 ? KmCobalt : KmCoral, Mathf.Cos(a) * 0.15f, 3.12f + Mathf.Sin(a) * 0.15f, -1.485f, 0.08f, 8); }
                    k.Disc(Gold, 0, 3.12f, -1.5f, 0.07f, 10);
                    yield return null;
                }
            // ---- lower houses on both sides, the painted tower room above one of them
            k.haze = 0.05f;
            foreach (int s in new[] { -1, 1 }) BackHouse(k, s * 7.1f, 4f, 4.45f, 4.5f, 1.35f, false, false);
            yield return null;
            if (loft)
                using (k.At(5.9f, 4.1f, 5.4f, 0, 1.02f))
                {
                    k.Box(brick, 0, -4f, 0, 3f, 4f, 2.7f);
                    GableWing(k, ((Look)"#B87C9C").To("#E9B4C8"), false, 2.7f);
                    k.Box(KmLime, 0, 0.55f, 0, 3.2f, 0.12f, 2.9f);
                    foreach (int s in new[] { -1, 1 }) { k.Box(((Look)"#D0703E"), s * 0.62f, 1.1f, -1.36f, 0.62f, 0.94f, 0.08f); StoneWindow(k, s * 0.62f, 1.17f, -1.4f, 0.48f, 0.8f, false); }
                }
            // ---- the halls behind, one above the other on the axis of the house
            BackHouse(k, 0, 5f, 5.9f, 9.3f, 1.6f, true, true);
            k.haze = 0.1f;
            BackHouse(k, 0, 9.9f, 7.75f, 9f, 1.6f, true, false);
            yield return null;
            // ---- the wooded slope with its boulders
            k.haze = 0.13f;
            Vector3 heart = new Vector3(0, 2f, 16f);
            for (int i = 0; i < 26; i++)
            {
                float t = i / 25f * 2 - 1, top = 10.7f - 4.1f * t * t + 0.5f * Mathf.Sin(i * 2.6f), s = 1.15f + 0.24f * Mathf.Sin(i * 1.9f);
                foreach (int row in new[] { 0, 1, 2 })
                    k.Blob(kmGreen[(i + row) % 3].Shade(0.66f + 0.13f * row, 0.74f + 0.14f * row).With(Pat.Leaves, 0.3f, 0.25f, 0.62f), new Vector3(t * 9.2f + (row - 1) * 0.35f, top - 2.9f + row * 1.15f, 12f + row), new Vector3(s * 1.15f, s * 0.86f, s * 0.7f), row == 2 ? 2 : 1, 0.17f, i * 1.3f + x + row, heart);
                if (i % 6 == 5) yield return null;
            }
            foreach (var (dx, y, s) in new[] { (-8f, 7.7f, 1.05f), (-6.9f, 7.5f, 0.6f), (7.4f, 7.9f, 0.95f), (8.6f, 7.2f, 0.6f) })
                k.Blob(((Look)"#8E887C").To("#D9D2C2"), new Vector3(dx, y, 11.9f), new Vector3(s * 1.2f, s * 0.66f, 0.8f), 2, 0.22f, dx * 3, new Vector3(dx, y - 1, 13f));
            k.haze = 0.05f;
            yield return null;
            // ---- trees at both ends of the lanes between the houses
            foreach (int s in new[] { -1, 1 })
                foreach (var (dx, y, z, q) in new[] { (8.6f, 1f, 2.6f, 1.05f), (9.4f, 2.6f, 6.4f, 1.25f), (9.3f, 4.5f, 7.6f, 1.3f), (8.6f, 5.9f, 8.8f, 1.35f) })
                    k.Blob(kmGreen[(int)(dx * 10) % 3].Shade(0.6f + y * 0.08f, 0.72f + y * 0.06f).With(Pat.Leaves, 0.3f, 0.25f, 0.62f), new Vector3(s * dx, y, z), new Vector3(q * 0.86f, q, q * 0.9f), 2, 0.13f, dx * 7 * s, new Vector3(s * 7.6f, 1f, z + 2f));
            using (k.At(swallow ? 9.1f : -9.1f, 0, 7.2f)) Palm(k, r, 0, 0, 0, 2.35f, ((Look)"#3C7A3A").To("#A6CC66"), ((Look)"#8A7862").To("#B8A88E"));
            yield return k.Baking(true, 0.22f);
            FaceOn.Add(k.root, -1.72f);
        }

        /// <summary>
        /// The front hall: walls of square red bricks over pale granite, a recessed porch with lacquered doors and painted panels, a carved
        /// frieze under the eaves, and the great hanging roof.
        /// </summary>
        static void MinnanHall(Kit k, System.Random r, string plaque, bool swallow, bool festive)
        {
            Look brick = KmBrick.With(Pat.Bricks, 0.34f, 0.12f, 0.7f), wood = ((Look)"#5A2A20").To("#7E3E2C").Gloss(0.35f);
            Look[] glaze = { KmCobalt, KmJade, KmCoral, KmIvory };
            k.Box(KmCream.Shade(0.8f, 0.92f).With(Pat.Slabs, 1.2f, 0.6f, 0.6f), 0, 0, -0.35f, 15f, 0.15f, 4.8f);
            foreach (int s in new[] { -1, 1 })
            {
                float c = s * 2.72f;
                k.Box(KmCream.Shade(0.9f), c, 0.15f, 0, 2.86f, 0.2f, 3.52f);
                foreach (float q in new[] { -1.05f, 0, 1.05f }) k.Lathe(KmCream.Shade(0.82f, 0.95f), c + q, 0.15f, -1.72f, 8, true, 0.2f, 0, 0.17f, 0.1f, 0.08f, 0.17f);     // carved feet of the plinth
                k.Box(KmCream.With(Pat.Slabs, 0.92f, 0.46f, 0.55f), c, 0.35f, 0, 2.74f, 0.92f, 3.4f);
                k.Box(KmCream.Shade(1.04f, 1.04f), c, 1.27f, 0, 2.82f, 0.07f, 3.46f);
                k.Box(brick, c, 1.34f, 0, 2.74f, 2.2f, 3.4f);
                // the panel of square bricks with a frame of pale stone
                k.Box(KmCream, c, 1.45f, -1.71f, 2.46f, 2f, 0.04f);
                k.Quad(KmPanel.With(Pat.Slabs, 0.3f, 0.3f, 1.5f), new Vector3(c - 1.18f, 1.5f, -1.735f), new Vector3(c - 1.18f, 3.4f, -1.735f), new Vector3(c + 1.18f, 3.4f, -1.735f), new Vector3(c + 1.18f, 1.5f, -1.735f));
                StoneWindow(k, c, 1.62f, -1.76f, 0.98f, 1.22f);
            }
            // ---- the porch
            k.Box(KmCream.With(Pat.Slabs, 0.6f, 0.6f, 0.5f), 0, 0.15f, -1.3f, 2.7f, 0.06f, 1.2f);
            k.Box(((Look)"#7E3428").To("#9C4A36"), 0, 0.15f, 0.6f, 2.7f, 3.6f, 2.6f);
            foreach (int s in new[] { -1, 1 })
            {
                // painted panel: peonies on ivory
                k.Box(KmCream, s * 1.12f, 0.95f, -0.72f, 0.44f, 1.8f, 0.05f);
                k.Panel(((Look)"#F0E2C4").To("#FFF6E0"), s * 1.12f, 1.02f, -0.75f, 0.35f, 1.66f);
                foreach (var (dy, q) in new[] { (0.42f, 0.09f), (0.86f, 0.11f), (1.3f, 0.08f) }) { k.Disc("#5E8C62", s * 1.12f - q * 0.8f, 1.02f + dy - q, -0.757f, q * 0.7f, 7); k.Disc("#5E8C62", s * 1.12f + q * 0.9f, 1.02f + dy - q * 0.6f, -0.757f, q * 0.6f, 7); k.Disc("#D8506C", s * 1.12f, 1.02f + dy, -0.763f, q, 9); k.Disc("#F4A8B4", s * 1.12f, 1.02f + dy + q * 0.15f, -0.768f, q * 0.55f, 8); }
                k.Box(KmCream, s * 0.8f, 0.15f, -0.76f, 0.24f, 2.6f, 0.2f);
                k.Panel(((Look)"#A8162A").To("#D0303A"), s * 0.8f, 0.7f, -0.87f, 0.17f, 1.8f);                                            // couplets on red paper
                // lacquered doors with a gilded medallion and a ring
                k.Box(((Look)"#8E1A24").To("#B62C30").Gloss(0.6f), s * 0.335f, 0.2f, -0.76f, 0.64f, 2.3f, 0.08f);
                k.Box(Gold, s * 0.335f, 0.34f, -0.81f, 0.5f, 0.03f, 0.02f); k.Box(Gold, s * 0.335f, 2.34f, -0.81f, 0.5f, 0.03f, 0.02f);
                k.Box(Gold, s * 0.1f, 0.34f, -0.81f, 0.025f, 2f, 0.02f); k.Box(Gold, s * 0.57f, 0.34f, -0.81f, 0.025f, 2f, 0.02f);
                if (!festive) { k.Disc(Gold, s * 0.335f, 1.82f, -0.82f, 0.2f, 14, 0.14f); k.Disc(KmCobalt, s * 0.335f, 1.82f, -0.815f, 0.15f, 12); k.Disc(Gold, s * 0.335f, 1.82f, -0.825f, 0.07f, 8); }
                k.Arc(Gold, s * 0.14f, 1.2f, -0.84f, 0.05f, 0.075f, 0.03f, 0, 360, 10);
                k.Arc(KmCream.Shade(1.04f, 1.04f), s * 1.16f, 0.42f, -1.4f, 0.01f, 0.2f, 0.22f, 0, 360, 14); k.Box(KmCream, s * 1.16f, 0.15f, -1.4f, 0.4f, 0.14f, 0.34f);    // drum stones
                k.Cyl(wood, s * 1.12f, 0.5f, -1.35f, 0.1f, 2.7f, 10);
                k.Cyl(Gold, s * 1.12f, 2.9f, -1.35f, 0.13f, 0.14f, 10);
            }
            k.Box(KmCream, 0, 2.62f, -0.765f, 1.84f, 0.24f, 0.2f);
            k.Box(wood, 0, 2.98f, -1.52f, 2.72f, 0.62f, 0.24f);
            k.Box(Gold, 0, 3f, -1.65f, 2.6f, 0.04f, 0.03f);
            if (!string.IsNullOrEmpty(plaque)) Sign(k, plaque, 0, 3.32f, -1.74f, 1.9f, 0.5f, ((Look)"#2A1614").Gloss(0.5f), "#F4C86A", 2.2f, Gold);
            foreach (int s in new[] { -1, 1 }) Lantern(k, s * 1.32f, 2.5f, -2.05f, 0.82f);
            // ---- carved frieze (水車堵) with glazed figures, scrolls at both ends of the porch
            foreach (int s in new[] { -1, 1 })
            {
                float c = s * 2.72f;
                k.Box(KmCream, c, 3.54f, -0.02f, 2.84f, 0.42f, 3.5f);
                k.Panel(((Look)"#8A6E58").To("#B89A7C"), c, 3.61f, -1.785f, 2.6f, 0.28f);
                k.Box(Gold, c, 3.575f, -1.78f, 2.7f, 0.025f, 0.03f); k.Box(Gold, c, 3.905f, -1.78f, 2.7f, 0.025f, 0.03f);
                for (int i = -5; i <= 5; i++)
                {
                    float q = c + i * 0.23f; Look g = glaze[(i + 8) % 4];
                    k.Ball(g, q, 3.7f, -1.8f, 0.07f, 0.09f, 0.035f, 7, 5);
                    k.Ball(KmIvory, q + 0.02f, 3.82f, -1.81f, 0.036f, 0.036f, 0.03f, 6, 4);
                }
                k.Ball(KmLime, s * 1.3f, 3.6f, -1.86f, 0.16f, 0.2f, 0.12f, 9, 6); k.Disc(KmCobalt, s * 1.3f, 3.62f, -1.985f, 0.075f, 9);
                k.Ball(KmLime, s * 4.12f, 3.6f, -1.86f, 0.14f, 0.2f, 0.12f, 9, 6); k.Disc(KmCobalt, s * 4.12f, 3.62f, -1.985f, 0.07f, 9);
            }
            for (float q = -4f; q <= 4.01f; q += 0.4f) k.Box(wood, q, 3.96f, -2f, 0.1f, 0.12f, 0.55f);
            if (festive)
            {
                foreach (int s in new[] { -1, 1 })
                {
                    k.Plate(((Look)"#C81A2C").Glow(0.15f), s * 0.335f, 1.74f, -0.84f, 0, 0, -0.27f, -0.27f, 0, 0, 0.27f, 0.27f, 0);
                    k.Text("囍", Hex("#FFD27A"), s * 0.335f, 1.74f, -0.86f, 2.4f);
                    k.Text("囍", Hex("#FFE2A0"), s * 1.32f, 2.5f, -2.36f, 1.6f);
                }
                EightImmortals(k, 0, 3.3f, -2.02f, 5.6f, 0.56f);
                SilkSwag(k, -4f, -2.5f, 3.6f, -2f); SilkSwag(k, 2.5f, 4f, 3.6f, -2f);
            }
            // ---- the great roof
            const float yr = 4.08f, hr = 1.72f, wr = 9f, sag = 0.5f;
            MinnanRoof(k, KmTile, 0, yr, 0, wr, 4.9f, hr, sag, 18, 7);
            SwallowRidge(k, 0, yr + hr - 0.05f, 0, wr, sag, 0.42f, swallow ? 1.25f : 0.1f, true);
            // a gourd for good fortune in the middle of the ridge
            k.Lathe(KmCobalt, 0, yr + hr + 0.38f, 0, 10, true, 0.09f, 0, 0.2f, 0.14f, 0.09f, 0.3f, 0.14f, 0.42f, 0.03f, 0.56f);
            k.Lathe(Gold, 0, yr + hr + 0.92f, 0, 8, true, 0.05f, 0, 0.02f, 0.1f, 0f, 0.2f);
        }

        /// <summary>Red silk with golden borders, laid from the kerb to a door.</summary>
        static void SilkCarpet(Kit k, float x, float half, float z0, float z1)
        {
            k.Ground(((Look)"#A8142A").Gloss(0.15f), x - half, x + half, z0, z1, 0.022f);
            foreach (int s in new[] { -1, 1 }) { k.Ground(((Look)"#E3B75E").Metal(0.4f), x + s * (half - 0.14f) - 0.03f, x + s * (half - 0.14f) + 0.03f, z0, z1, 0.026f); k.Ground(((Look)"#E3B75E").Metal(0.4f), x + s * (half - 0.03f) - 0.03f, x + s * (half - 0.03f) + 0.03f, z0, z1, 0.026f); }
        }

        /// <summary>The silk banner of the Eight Immortals (八仙彩) that hangs over the door on days of joy.</summary>
        static void EightImmortals(Kit k, float x, float y, float z, float w, float h)
        {
            k.Grid(Silk, 16, 1, (u, v) => new Vector3(x + (u - 0.5f) * w, y + v * h, z + 0.025f * Mathf.Sin(u * 50f)));
            k.Box(Gold, x, y + h - 0.05f, z - 0.02f, w + 0.1f, 0.07f, 0.07f);
            k.Box(PaleGold.Plain().Glow(0.2f), x, y + 0.03f, z - 0.03f, w, 0.03f, 0.02f);
            Look[] robe = { "#2F7D62", "#35609E", "#D9A441", "#D98AA0", "#6F55A0", "#D0714A", "#2A8C8C", "#EFE6D6" };
            float step = w / 8, s = Mathf.Min(step / 0.25f, h / 0.8f);
            Look skin = ((Look)"#EFC6A4").To("#FCE2C8"), hair = "#2A2028", white = ((Look)"#E9E2DA").To("#FFFFFF"), jade = ((Look)"#5FA88C").To("#A8DCC2"), pink = ((Look)"#EE7FA0").To("#FFC2D4");
            for (int i = 0; i < 8; i++)
                using (k.At(new Vector3(x - w / 2 + (i + 0.5f) * step, y + 0.075f * h / 0.8f, z - 0.035f), Vector3.zero, new Vector3(s, s, s * 0.6f)))
                {
                    Look r = robe[i], dark = r.Shade(0.72f, 0.95f), light = r.Shade(1.1f, 1.3f);
                    k.Disc(Gold, 0, 0.468f, 0.03f, 0.083f, 16, 0.068f);
                    k.Lathe(r.Shade(0.78f, 1.1f), 0, 0, 0, 10, true, 0.094f, 0, 0.078f, 0.09f, 0.05f, 0.24f, 0.062f, 0.33f, 0.052f, 0.385f, 0.02f, 0.42f);
                    k.Lathe(Gold, 0, 0.225f, 0, 10, false, 0.056f, 0, 0.054f, 0.026f);
                    foreach (int e in new[] { -1, 1 })
                    {
                        using (k.At(new Vector3(e * 0.058f, 0.3f, -0.03f), new Vector3(0, 0, e * 24))) k.Lathe(light, 0, -0.095f, 0, 8, true, 0.043f, 0, 0.03f, 0.07f, 0.022f, 0.12f);
                        k.Ball(skin, e * 0.093f, 0.212f, -0.045f, 0.016f, 0, 0, 7, 5);
                    }
                    k.Box(white, 0, 0.345f, -0.062f, 0.024f, 0.055f, 0.02f);
                    k.Ball(skin, 0, 0.462f, -0.012f, 0.047f, 0.05f, 0.05f, 12, 8);
                    // hair and hats
                    if (i == 3 || i == 5) { k.Ball(hair, 0, 0.486f, 0.012f, 0.053f, 0.045f, 0.05f, 10, 6); foreach (int e in new[] { -1, 1 }) k.Ball(hair, e * 0.03f, 0.535f, 0, 0.022f, 0, 0, 8, 5); }
                    else if (i == 1 || i == 6) { k.Box(hair, 0, 0.492f, 0, 0.088f, 0.034f, 0.07f); k.Box(hair, 0, 0.522f, 0.01f, 0.056f, 0.036f, 0.05f); foreach (int e in new[] { -1, 1 }) k.Box(hair, e * 0.075f, 0.5f, 0.01f, 0.062f, 0.012f, 0.02f); }
                    else { k.Ball(i == 7 ? white : hair, 0, 0.484f, 0.008f, 0.05f, 0.042f, 0.05f, 10, 6); k.Ball(i == 7 ? white : hair, 0, 0.533f, 0, 0.02f, 0, 0, 8, 5); k.Ball(Gold, 0, 0.517f, -0.004f, 0.013f, 0, 0, 6, 4); }
                    if (i == 0 || i == 2 || i == 7) k.Lathe(i == 7 ? white : hair, 0, 0.35f, -0.055f, 7, true, 0.004f, 0, 0.022f, 0.045f, 0.028f, 0.085f);
                    // fan, sword, gourd, lotus, basket, flute, castanets, drum
                    float hx = i % 2 == 0 ? 0.095f : -0.095f;
                    if (i == 0) { k.Bar(Gold, new Vector3(hx, 0.2f, -0.06f), new Vector3(hx, 0.29f, -0.06f), 0.008f); k.Ball(white, hx, 0.325f, -0.06f, 0.036f, 0.045f, 0.01f, 10, 6); }
                    else if (i == 1) k.Bar(((Look)"#C9CEDA").To("#FFFFFF"), new Vector3(hx + 0.012f, 0.13f, -0.06f), new Vector3(hx - 0.018f, 0.41f, -0.06f), 0.011f);
                    else if (i == 2) { k.Bar(dark, new Vector3(hx, 0.02f, -0.06f), new Vector3(hx, 0.36f, -0.06f), 0.009f); k.Ball(Gold, hx, 0.385f, -0.06f, 0.026f, 0, 0, 9, 6); k.Ball(Gold, hx, 0.423f, -0.06f, 0.017f, 0, 0, 8, 5); }
                    else if (i == 3) { k.Bar(jade, new Vector3(hx, 0.13f, -0.06f), new Vector3(hx, 0.32f, -0.06f), 0.008f); k.Bloom(pink, hx, 0.345f, -0.05f, 0.036f); }
                    else if (i == 4) { k.Lathe(Gold, hx, 0.135f, -0.06f, 9, false, 0.022f, 0, 0.034f, 0.045f); for (int f = 0; f < 3; f++) k.Bloom(f == 1 ? white : pink, hx + (f - 1) * 0.024f, 0.196f + (f == 1 ? 0.014f : 0), -0.055f, 0.02f); }
                    else if (i == 5) k.Bar(jade, new Vector3(-0.115f, 0.24f, -0.085f), new Vector3(0.085f, 0.3f, -0.085f), 0.012f);
                    else if (i == 6) foreach (int e in new[] { -1, 1 }) k.Slab(white, new Vector3(hx + e * 0.012f, 0.27f, -0.06f), new Vector3(0.016f, 0.1f, 0.012f), new Vector3(0, 0, e * -9));
                    else { k.Bar(Gold, new Vector3(hx, 0.17f, -0.07f), new Vector3(hx * 0.8f, 0.36f, -0.07f), 0.026f); k.Ball("#B8232F", hx * 0.78f, 0.375f, -0.07f, 0.024f, 0, 0, 8, 5); }
                }
            int n = Mathf.RoundToInt(w / 0.09f);
            for (int i = 0; i < n; i++) k.Box(((Look)"#D9A03C").To("#F4D488"), x - w / 2 + (i + 0.5f) * w / n, y - 0.15f, z - 0.01f, 0.045f, 0.16f, 0.02f);
        }

        /// <summary>A swag of red silk between two rosettes.</summary>
        static void SilkSwag(Kit k, float x0, float x1, float y, float z)
        {
            float w = x1 - x0;
            k.Grid(Silk.Shade(0.9f, 1.05f), 12, 4, (u, v) =>
            {
                float s = 4 * u * (1 - u), top = y - 0.12f * s, low = y - 0.18f - 0.42f * s;
                return new Vector3(x0 + u * w, Mathf.Lerp(low, top, v), z - 0.05f - 0.05f * Mathf.Sin(v * 12f) * s);
            });
            foreach (float x in new[] { x0, x1 })
            {
                k.Ball(Silk.Shade(1.05f, 1.15f).With(Pat.Rose, 1, 1), x, y - 0.06f, z - 0.1f, 0.17f, 0.17f, 0.09f, 12, 6);
                foreach (int s in new[] { -1, 1 }) k.Quad(Silk.Shade(0.85f, 1f), new Vector3(x + s * 0.12f - 0.06f, y - 0.62f, z - 0.05f), new Vector3(x - 0.05f, y - 0.1f, z - 0.05f), new Vector3(x + 0.05f, y - 0.1f, z - 0.05f), new Vector3(x + s * 0.12f + 0.06f, y - 0.58f, z - 0.05f));
                k.Ball(Gold, x, y - 0.06f, z - 0.2f, 0.04f, 0, 0, 7, 5);
            }
        }

        /// <summary>
        /// Wind lion (風獅爺): the stone guardian of a Kinmen village, upright in a cape of red silk, a gilded bell on its chest
        /// and the banner 令 in its paw.
        /// </summary>
        static void WindLion(Kit k, float x, float z)
        {
            Look stone = ((Look)"#A89C8A").To("#E2D9C8"), light = ((Look)"#C9BFAE").To("#F2EADB"), dark = ((Look)"#8C7F70").To("#BDB1A0"), white = ((Look)"#FFFDF6").Glow(0.15f), ink = ((Look)"#241C22").Gloss(0.7f);
            using (k.At(x, 0, z))
            {
                // plinth and incense bowl
                k.Box(KmGranite.Shade(0.86f, 0.95f), 0, 0, 0, 1.6f, 0.2f, 1.5f);
                k.Box(KmGranite, 0, 0.2f, 0, 1.36f, 0.34f, 1.24f);
                k.Box(KmGranite.Shade(1.08f, 1.08f), 0, 0.54f, 0, 1.46f, 0.12f, 1.34f);
                k.Disc(Gold, 0, 0.37f, -0.63f, 0.11f, 12);
                k.Lathe(Gold, 0, 0.2f, -0.98f, 12, true, 0.12f, 0, 0.21f, 0.1f, 0.2f, 0.22f, 0.24f, 0.27f);
                for (int i = -1; i <= 1; i++) { k.Bar("#8A3A2A", new Vector3(i * 0.05f, 0.42f, -0.98f), new Vector3(i * 0.09f, 0.82f, -0.98f), 0.018f); k.Bulb(((Look)"#FF9A4A").Glow(), i * 0.09f, 0.84f, -0.98f, 0.022f); }
                using (k.At(0, 0.66f, 0))
                {
                    foreach (int s in new[] { -1, 1 })
                    {
                        k.Lathe(stone, s * 0.22f, 0, 0, 10, true, 0.17f, 0, 0.18f, 0.2f, 0.24f, 0.5f, 0.2f, 0.7f);
                        k.Ball(light, s * 0.24f, 0.09f, -0.16f, 0.2f, 0.12f, 0.26f, 9, 6);
                        for (int i = -1; i <= 1; i++) k.Ball(light, s * 0.24f + i * 0.1f, 0.06f, -0.38f, 0.06f, 0.06f, 0.07f, 6, 4);
                    }
                    k.Lathe(stone, 0, 0.42f, 0, 14, true, 0.36f, 0, 0.46f, 0.26f, 0.44f, 0.6f, 0.36f, 0.9f, 0.26f, 1.05f);
                    k.Ball(light, 0, 0.92f, -0.2f, 0.31f, 0.4f, 0.3f, 12, 8);
                    // cape and collar
                    k.Grid(Silk, 14, 5, (u, v) =>
                    {
                        float a = Mathf.Lerp(-0.42f, 1.42f, u) * Mathf.PI, q = Mathf.Lerp(0.72f, 0.36f, v) + 0.035f * Mathf.Sin(u * 34f) * (1 - v);
                        return new Vector3(-Mathf.Cos(a) * q, Mathf.Lerp(0.42f, 1.5f, v), Mathf.Sin(a) * q * 0.86f + 0.02f);
                    });
                    k.Lathe(Silk.Shade(1.05f, 1.1f), 0, 1.4f, -0.02f, 14, true, 0.38f, 0, 0.42f, 0.07f, 0.34f, 0.14f);
                    k.Ball(Silk.With(Pat.Rose, 1, 1), 0, 1.42f, -0.42f, 0.13f, 0.12f, 0.08f, 10, 5);
                    k.Ball(Gold, 0, 1.2f, -0.52f, 0.1f, 0.1f, 0.1f, 10, 7);
                    // paws: one on the chest, one raised with the banner
                    k.Tube(stone, 0.13f, 0.11f, 7, new Vector3(-0.38f, 1.3f, -0.05f), new Vector3(-0.46f, 1.04f, -0.22f), new Vector3(-0.24f, 0.98f, -0.46f));
                    k.Ball(light, -0.2f, 0.98f, -0.5f, 0.12f, 0.1f, 0.1f, 8, 5);
                    k.Tube(stone, 0.13f, 0.11f, 7, new Vector3(0.38f, 1.3f, -0.05f), new Vector3(0.56f, 1.24f, -0.16f), new Vector3(0.66f, 1.44f, -0.28f));
                    k.Ball(light, 0.67f, 1.48f, -0.3f, 0.12f, 0.12f, 0.1f, 8, 5);
                    k.Cyl(((Look)"#5A3626").Gloss(0.4f), 0.67f, 0.9f, -0.3f, 0.026f, 1.75f, 6);
                    k.Lathe(Gold, 0.67f, 2.62f, -0.3f, 7, true, 0.03f, 0, 0.06f, 0.05f, 0f, 0.18f);
                    k.Grid(Silk.Shade(0.95f, 1.1f), 5, 3, (u, v) => new Vector3(0.69f + u * 0.52f, 1.98f + v * 0.54f - 0.05f * u, -0.3f - 0.03f * Mathf.Sin(u * 6f)));
                    k.Text("令", Hex("#FFD27A"), 0.95f, 2.23f, -0.36f, 2.6f);
                    // head: a mane of curls, great brows and eyes, a grin
                    using (k.At(0, 1.92f, -0.04f))
                    {
                        for (int i = 0; i < 14; i++) { float a = (12 + i * 25.7f) * Mathf.Deg2Rad; k.Ball(dark.With(Pat.Rose, 1, 1), Mathf.Cos(a) * 0.56f, Mathf.Sin(a) * 0.49f, 0.1f, 0.17f, 0.17f, 0.15f, 8, 5); }
                        for (int i = 0; i < 9; i++) { float a = (i * 40f) * Mathf.Deg2Rad; k.Ball(dark.Shade(1.1f, 1.1f).With(Pat.Rose, 1, 1), Mathf.Cos(a) * 0.42f, Mathf.Sin(a) * 0.36f + 0.06f, -0.12f, 0.13f, 0.13f, 0.13f, 8, 5); }
                        k.Ball(stone, 0, 0, -0.04f, 0.5f, 0.44f, 0.44f, 16, 10);
                        foreach (int s in new[] { -1, 1 })
                        {
                            k.Ball(light, s * 0.23f, -0.12f, -0.38f, 0.2f, 0.16f, 0.13f, 10, 6);
                            k.Tube(dark, 0.055f, 0.04f, 6, new Vector3(s * 0.06f, 0.24f, -0.44f), new Vector3(s * 0.16f, 0.31f, -0.43f), new Vector3(s * 0.27f, 0.29f, -0.4f), new Vector3(s * 0.36f, 0.19f, -0.34f));
                            k.Ball(white, s * 0.19f, 0.12f, -0.4f, 0.125f, 0.115f, 0.09f, 10, 7);
                            k.Ball(ink, s * 0.18f, 0.11f, -0.475f, 0.055f, 0.06f, 0.035f, 8, 5);
                            k.Ball(dark, s * 0.42f, 0.36f, -0.06f, 0.1f, 0.13f, 0.06f, 8, 5);
                            k.Lathe(white, s * 0.17f, -0.36f, -0.52f, 5, false, 0.026f, 0, 0f, 0.1f);
                        }
                        k.Ball(light.Shade(1.05f, 1.05f), 0, -0.02f, -0.48f, 0.14f, 0.1f, 0.1f, 9, 6);
                        k.Plate(((Look)"#8E2434"), 0, -0.24f, -0.49f, 0.05f, 0, 0, -0.27f, 0.07f, 0.27f, 0.07f, 0.22f, -0.06f, 0.12f, -0.14f, 0, -0.17f, -0.12f, -0.14f, -0.22f, -0.06f, -0.27f, 0.07f);   // a wide grin
                        for (int i = -2; i <= 2; i++) k.Box(white, i * 0.08f, -0.255f + 0.012f * i * i, -0.525f, 0.066f, 0.055f, 0.02f);
                        k.Ball(light, 0, -0.42f, -0.34f, 0.24f, 0.09f, 0.14f, 9, 5);
                    }
                }
            }
        }

        /// <summary>Casuarina (木麻黃), the feathery wind-break tree along the roads of Kinmen.</summary>
        static void Casuarina(Kit k, System.Random r, float x, float z, float s)
        {
            using (k.At(x, 0, z, 0, s))
            {
                k.Tube(Bark, 0.17f, 0.05f, 7, new Vector3(0, 0, 0), new Vector3(0.08f, 2f, 0), new Vector3(-0.04f, 4f, 0), new Vector3(0.05f, 6.2f, 0));
                Look leaf = ((Look)"#2F6650").To("#8CB88C");
                for (int i = 0; i < 9; i++)
                {
                    float t = i / 8f, a = i * 2.4f, q = Mathf.Lerp(1.02f, 0.34f, t);
                    var c = new Vector3(Mathf.Cos(a) * 0.42f * (1 - t * 0.8f), 2.7f + t * 4.1f, Mathf.Sin(a) * 0.3f);
                    k.Blob(leaf.Shade(0.72f + 0.05f * c.y, 0.8f + 0.04f * c.y).With(Pat.Leaves, 0.22f, 0.34f, 0.7f), c, new Vector3(q, q * 0.74f, q * 0.85f), 2, 0.13f, i * 2f + x, new Vector3(0, c.y - 0.5f, 0));
                    k.Tufts(leaf.Shade(1, 1.1f), c, new Vector3(q, q * 0.74f, q * 0.85f), 16, 0.15f, r);
                }
            }
        }

        /// <summary>The banyan (榕樹) of the village square: a trunk of grown-together roots, a great crown, a bench of granite around it.</summary>
        static void Banyan(Kit k, System.Random r, float x, float z)
        {
            using (k.At(x, 0, z))
            {
                k.Lathe(KmGranite, 0, 0, 0, 20, false, 1.75f, 0, 1.75f, 0.34f, 1.9f, 0.36f, 1.9f, 0.48f);
                Look bark = ((Look)"#6A5648").To("#947C68");
                for (int i = 0; i < 7; i++)
                {
                    float a = i * 0.898f + 0.3f; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a) * 0.7f);
                    k.Tube(bark, 0.24f, 0.17f, 6, d * 0.72f + Vector3.up * 0.3f, d * 0.34f + Vector3.up * 1.2f, d * 0.4f + Vector3.up * 2f, d * 1.5f + Vector3.up * 3.2f);
                }
                k.Grid(Silk, 14, 1, (u, v) => { float a = (u * 2 - 1) * Mathf.PI; return new Vector3(Mathf.Cos(a) * 0.62f, 1.3f + v * 0.3f, Mathf.Sin(a) * 0.5f); });
                Look leaf = ((Look)"#2E6348").To("#7DB074");
                var heart = new Vector3(0, 3.2f, 0.4f);
                foreach (var (dx, y, dz, q) in new[] { (-2.5f, 3.35f, -0.1f, 1.12f), (2.6f, 3.4f, -0.1f, 1.15f), (-1.4f, 3.1f, -0.9f, 1.02f), (0.2f, 3.2f, -1.1f, 1.08f), (1.6f, 3.1f, -0.9f, 1.02f), (-1.7f, 4.25f, 0, 1.18f), (1.75f, 4.3f, 0, 1.2f), (0, 4.15f, -0.5f, 1.2f), (-0.7f, 5.1f, 0.1f, 1.08f), (0.8f, 5.15f, 0.1f, 1.05f) })
                {
                    var c = new Vector3(dx, y, dz); var size = new Vector3(q * 1.12f, q * 0.76f, q * 0.9f);
                    k.Blob(leaf.Shade(0.38f + 0.145f * y, 0.52f + 0.115f * y).With(Pat.Leaves, 0.3f, 0.25f, 0.62f), c, size, 2, 0.09f, dx * 3 + x, heart);
                    k.Tufts(leaf.Shade(1.05f, 1.2f), c, size, 13, 0.12f, r);
                }
                for (int i = 0; i < 12; i++)
                {
                    float dx = -2.9f + i * 0.53f + Rf(r, -0.12f, 0.12f);
                    if (Mathf.Abs(dx) < 0.6f) continue;
                    k.Bar(((Look)"#A08A72").To("#7A6654"), new Vector3(dx, 2.7f - Rf(r, 0.6f, 1.7f), -0.9f), new Vector3(dx + 0.04f, 3f, -0.8f), 0.03f);
                }
            }
        }

        /// <summary>Bougainvillea spilling over a wall: papery blossoms from magenta to rose.</summary>
        static void Bougainvillea(Kit k, System.Random r, float x, float y, float z, float s)
        {
            Look bloom = ((Look)"#B02474").To("#F478B4"), leaf = ((Look)"#2E6348").To("#7DB074");
            foreach (var (dx, dy, q) in new[] { (-0.55f, 0.1f, 0.6f), (0.35f, 0.2f, 0.68f), (0.95f, -0.25f, 0.5f), (-0.15f, -0.42f, 0.5f), (0.5f, -0.75f, 0.38f), (-0.75f, -0.5f, 0.34f) })
            {
                var c = new Vector3(x + dx * s, y + dy * s, z - 0.25f * s); var size = new Vector3(q, q * 0.8f, q * 0.7f) * s;
                k.Blob(bloom.Shade(0.95f + dy * 0.2f, 1).With(Pat.Leaves, 0.17f, 0.15f, 0.85f), c, size, 2, 0.12f, dx * 5 + x, new Vector3(x, y - 0.4f, z + 0.4f));
                k.Tufts(((Look)"#D8408E").To("#FFB4DA"), c, size, 26, 0.09f, r);
                k.Tufts(leaf, c, size, 9, 0.1f, r);
            }
        }

        /// <summary>Gun tower (銃樓) beside the mansion: white stucco, quoins of granite, green shutters, battlements.</summary>
        static void GunTower(Kit k, float x, float z)
        {
            Look wall = ((Look)"#E6DAC8").To("#FBF4E8"), stone = KmGranite.Shade(0.95f, 1f), green = ((Look)"#2C7466").To("#4E9C88").Gloss(0.3f), slit = "#3A2C2C";
            using (k.At(x, 0, z))
            {
                k.Box(stone.With(Pat.Bricks, 0.7f, 0.4f, 0.5f), 0, 0, 0, 2.7f, 1.8f, 2.7f);
                k.Box(stone.Shade(1.06f, 1.06f), 0, 1.8f, 0, 2.8f, 0.14f, 2.8f);
                k.Box(wall, 0, 1.94f, 0, 2.4f, 6.1f, 2.4f);
                for (int i = 0; i < 15; i++)
                    foreach (int s in new[] { -1, 1 }) k.Box(stone, s * (1.21f - (i % 2) * 0.05f - 0.13f), 1.94f + i * 0.4f, -1.1f, 0.36f - (i % 2) * 0.1f, 0.37f, 0.26f);
                for (int f = 0; f < 3; f++)
                {
                    foreach (float dx in new[] { -0.5f, 0.5f }) { k.Box(stone, dx, 2.56f + f * 1.5f, -1.22f, 0.3f, 0.66f, 0.08f); k.Panel(slit, dx, 2.64f + f * 1.5f, -1.27f, 0.12f, 0.5f); }
                    if (f < 2) k.Box(stone, 0, 3.62f + f * 1.5f, -1.2f, 2.46f, 0.09f, 0.12f);
                }
                k.Box(stone, 0, 6.9f, -1.21f, 0.94f, 1f, 0.1f);
                foreach (int s in new[] { -1, 1 }) k.Panel(green.With(Pat.Planks, 1f, 0.09f), s * 0.19f, 6.98f, -1.27f, 0.36f, 0.84f);
                k.Box(stone.Shade(1.05f, 1.05f), 0, 8.04f, 0, 2.9f, 0.18f, 2.9f);
                for (int i = 0; i < 10; i++) k.Box(stone, -1.26f + i * 0.28f, 7.88f, -1.28f, 0.14f, 0.16f, 0.16f);
                k.Box(wall, 0, 8.22f, 0, 2.66f, 0.3f, 2.66f);
                for (int i = 0; i < 4; i++) { k.Box(wall, -1.08f + i * 0.72f, 8.52f, -1.2f, 0.44f, 0.46f, 0.3f); k.Box(stone, -1.08f + i * 0.72f, 8.98f, -1.2f, 0.52f, 0.09f, 0.38f); }
                k.Cyl(ShipWhite, 0, 8.5f, 0.4f, 0.045f, 2.2f, 6);
                k.Ball(Gold, 0, 10.75f, 0.4f, 0.09f, 0, 0, 7, 5);
            }
        }

        /// <summary>
        /// The white mansion (洋樓) of a merchant who came home from overseas, after the front view of the great house of 陳景蘭: seven bays of
        /// arcades on two storeys (wide, wide, narrow, middle, narrow, wide, wide), flat arches of cut stones between double piers with raised
        /// panels, turned balusters, blue shutters in the shade, a parapet with urns, a gable in three lobes, and steps that spread out towards
        /// the street. Always seen straight from the front.
        /// </summary>
        static IEnumerator WhiteMansion(Kit street, System.Random r, float x, float z)
        {
            var k = street.Moving("Mansion", x, 0, z);
            k.all = false;
            Look wall = ((Look)"#DCCFB9").To("#FBF3E2"), trim = ((Look)"#E9DECA").To("#FFFAEE").Gloss(0.1f), relief = trim.Shade(1.05f, 1.05f), groove = trim.Shade(0.84f, 0.88f);
            Look room = ((Look)"#B4A793").To("#645C55"), dark = ((Look)"#282A32").To("#3A3D47").Gloss(0.5f), blue = ((Look)"#2C74AC").To("#64B0DE").Gloss(0.3f);
            Look step = ((Look)"#C9AE92").To("#E8D2B8"), grey = ((Look)"#77767A").To("#A5A4A6");
            const float y1 = 1f, floor = 3.46f, spring = 2.12f, pier = 0.94f;
            float[] bay = { 2.42f, 2.58f, 1.72f, 2.66f, 1.72f, 2.58f, 2.42f };
            float total = 0; foreach (float q in bay) total += q;
            var px = new float[8]; px[0] = -total / 2; for (int i = 0; i < 7; i++) px[i + 1] = px[i] + bay[i];
            float W = total + pier, roofY = y1 + 2 * floor;

            void Balusters(float xc, float y, float zz, float w, int n, float h)
            {
                k.Box(trim, xc, y, zz, w, 0.12f, 0.26f);
                k.Box(relief, xc, y + h - 0.13f, zz, w, 0.13f, 0.3f);
                for (int i = 0; i < n; i++) k.Lathe(trim.Shade(0.9f, 1.02f), xc - w / 2 + (i + 0.5f) * w / n, y + 0.12f, zz, 7, true, 0.075f, 0, 0.04f, 0.05f, 0.095f, (h - 0.25f) * 0.4f, 0.042f, (h - 0.25f) * 0.76f, 0.075f, h - 0.25f);
            }
            // a raised panel with a long lozenge in it
            void Field(float c, float y, float zz, float w, float h)
            {
                k.Box(groove, c, y, zz, w, h, 0.03f);
                k.Box(relief, c, y + 0.045f, zz - 0.015f, w - 0.09f, h - 0.09f, 0.03f);
                k.Box(groove, c, y + 0.12f, zz - 0.02f, w - 0.23f, h - 0.24f, 0.03f);
                k.Box(relief, c, y + 0.14f, zz - 0.03f, w - 0.27f, h - 0.28f, 0.03f);
            }
            void Lattice(float c, float y, float zz, float w, float h)
            {
                k.Panel(dark, c, y, zz, w, h);
                Look white = ((Look)"#D8D6D0"); int n = Mathf.Max(2, Mathf.RoundToInt(w / h * 1.5f));
                for (int i = 0; i < n; i++)
                {
                    float a = c - w / 2 + 0.04f + i * (w - 0.08f) / n, b2 = a + (w - 0.08f) / n;
                    k.Bar(white, new Vector3(a, y + 0.05f, zz - 0.02f), new Vector3(b2, y + h - 0.05f, zz - 0.02f), 0.022f, 0.01f);
                    k.Bar(white, new Vector3(a, y + h - 0.05f, zz - 0.02f), new Vector3(b2, y + 0.05f, zz - 0.02f), 0.022f, 0.01f);
                }
            }

            for (int f = 0; f < 2; f++)
            {
                float y = y1 + f * floor;
                // ---- the arcade
                for (int i = 0; i < 7; i++)
                {
                    float c = (px[i] + px[i + 1]) / 2, ow = bay[i] - pier, flat = ow > 1.2f ? 0.5f : 0.78f, crown = spring + ow / 2 * flat;
                    k.ArchWall(wall, c, y, 0.17f, bay[i], 3.12f, 0.34f, ow, spring, 12, flat);
                    int n = ow > 1.2f ? 9 : 5;      // the stones of the arch, long and short by turns
                    using (k.At(new Vector3(c, y + spring, -0.03f), Vector3.zero, new Vector3(1, flat, 1)))
                        for (int j = 0; j < n; j++) { float a = 180f / n; k.Arc(j % 2 == 0 ? relief : trim, 0, 0, 0, ow / 2, ow / 2 + (j % 2 == 0 ? 0.44f : 0.3f) / (ow > 1.2f ? 1 : 1.25f), 0.08f, j * a + 1.2f, (j + 1) * a - 1.2f, 2); }
                    // keystone with a leaf
                    k.Plate(relief, c, y + crown - 0.02f, -0.1f, 0.12f, 0, 0, -0.08f, 0, -0.13f, 0.36f, 0.13f, 0.36f, 0.08f, 0);
                    k.Ball(relief, c, y + crown + 0.33f, -0.17f, 0.1f, 0.07f, 0.06f, 8, 5); k.Ball(relief, c, y + crown + 0.18f, -0.17f, 0.055f, 0.12f, 0.05f, 7, 5);
                    foreach (int s in new[] { -1, 1 }) k.Ball(relief, c + s * 0.12f, y + crown + 0.3f, -0.15f, 0.06f, 0.05f, 0.05f, 7, 4);
                    if (f == 1 || i != 3) Balusters(c, y, 0.12f, ow, ow > 1.2f ? 7 : 3, 0.8f);
                    yield return null;
                }
                // ---- double piers
                for (int i = 0; i < 8; i++)
                {
                    float c = px[i]; bool corner = i == 0 || i == 7;
                    k.Box(wall.Shade(0.97f, 0.98f), c, y, 0.14f, pier + 0.012f, spring - 0.3f, 0.34f);
                    k.Box(trim, c, y, -0.04f, 0.8f, 0.1f, 0.3f);
                    k.Box(trim.Shade(0.96f, 1f), c, y + 0.1f, -0.03f, 0.7f, 0.62f, 0.24f);
                    if (f == 0) k.Slab(relief, new Vector3(c, y + 0.41f, -0.16f), new Vector3(0.27f, 0.27f, 0.05f), new Vector3(0, 0, 45));
                    else { k.Arc(relief, c, y + 0.41f, -0.165f, 0.15f, 0.2f, 0.04f, 0, 360, 16); k.Disc(relief, c, y + 0.41f, -0.165f, 0.09f, 6); }
                    k.Box(relief, c, y + 0.72f, -0.03f, 0.82f, 0.08f, 0.34f);
                    k.Box(trim, c, y + 0.8f, -0.01f, 0.62f, 1.02f, 0.2f);
                    if (corner && f == 0) for (int j = 0; j < 4; j++) k.Box(j % 2 == 0 ? relief : trim, c, y + 0.83f + j * 0.245f, -0.12f, j % 2 == 0 ? 0.68f : 0.6f, 0.215f, 0.06f);
                    else Field(c, y + 0.9f, -0.115f, 0.42f, 0.82f);
                    // capital: a neck, then three mouldings that spread out under the springing of the arches
                    foreach (var (dy, h, w, q) in new[] { (1.82f, 0.05f, 0.7f, 0.05f), (1.94f, 0.06f, 0.74f, 0.07f), (2f, 0.06f, 0.84f, 0.11f), (2.06f, 0.07f, 0.96f, 0.16f) })
                    {
                        k.Box(dy > 2.03f ? relief : trim, c, y + dy, -0.02f - q / 2, w, h, 0.24f + q);
                        k.Box(trim, c, y + dy, 0.14f - q / 4, w + 0.26f, h, 0.36f + q / 2);
                    }
                    k.Box(wall, c, y + 1.86f, 0, 0.62f, 0.1f, 0.22f);
                    k.Box(trim, c, y + spring + 0.01f, 0.004f, 0.58f, 0.9f, 0.16f);
                    if (corner && f == 0) for (int j = 0; j < 4; j++) k.Box(j % 2 == 0 ? relief : trim, c, y + spring + 0.04f + j * 0.22f, -0.08f, j % 2 == 0 ? 0.64f : 0.56f, 0.19f, 0.06f);
                    else Field(c, y + spring + 0.1f, -0.075f, 0.36f, 0.72f);
                    yield return null;
                }
                // ---- entablature: little brackets, then a cornice that steps forward over every pier
                float yc = y + 3.02f, far = f == 1 ? 1.5f : 1f;
                k.Box(trim.Shade(0.95f), 0, yc, 0.12f, W + 0.02f, 0.44f, 0.42f);
                int m = Mathf.RoundToInt(W / 0.23f);
                for (int i = 0; i < m; i++) k.Box(relief, -W / 2 + (i + 0.5f) * W / m, yc + 0.02f, -0.12f * far, 0.1f, 0.12f, 0.12f * far);
                foreach (var (dy, h, q) in new[] { (0.14f, 0.08f, 0.12f), (0.22f, 0.08f, 0.2f), (0.3f, 0.14f, 0.3f) })
                {
                    k.Box(dy > 0.28f ? relief : trim, 0, yc + dy, 0.1f - q * far / 2, W + 2 * q * far * 0.8f, h, 0.4f + q * far);
                    foreach (float c in px) k.Box(dy > 0.28f ? relief : trim, c, yc + dy, 0.04f - q * far / 2, 0.68f + q, h + 0.005f, 0.46f + q * far);
                }

                yield return null;

                // ---- in the shade behind: doors with latticed fanlights, blue shutters
                const float back = 1.72f;
                k.Panel(room, 0, y, back, 14.56f, 3.1f);
                k.Box(((Look)"#8E8274"), 0, y - 0.13f, 0.95f, W - 0.3f, 0.12f, 1.7f);
                k.Box(((Look)"#3E342E"), 0, y + 2.94f, 1f, W - 0.3f, 0.12f, 1.6f);
                foreach (int s in new[] { -1, 1 })
                {
                    foreach (int i in new[] { 1, 2 })
                    {
                        float c = s * (px[7 - i] + px[6 - i]) / 2, o = i == 1 ? 0.6f : 0.16f;       // shutters towards the corner of the house
                        k.Box(dark, c + s * o, y, back - 0.03f, 0.62f, 2.3f, 0.08f);
                        Lattice(c + s * o, y + 1.8f, back - 0.08f, 0.5f, 0.42f);
                        k.Panel(blue, c + s * o, y + 0.04f, back - 0.08f, 0.5f, 1.72f);
                        k.Panel(blue.Shade(0.72f, 0.72f).With(Pat.Planks, 1f, 0.075f), c + s * o, y + 0.62f, back - 0.09f, 0.34f, 0.98f);
                        k.Panel(blue.Shade(0.8f, 0.8f), c + s * o, y + 0.14f, back - 0.09f, 0.34f, 0.36f);
                        if (i == 2) continue;
                        k.Box(dark, c - s * 0.42f, y, back - 0.03f, 1.02f, 2.36f, 0.08f);
                        Lattice(c - s * 0.42f, y + 1.84f, back - 0.08f, 0.86f, 0.44f);
                        k.Panel(((Look)"#15161B").To("#22242B"), c - s * 0.42f, y, back - 0.08f, 0.8f, 1.78f);
                    }
                    // the side arcade seen through the outermost bay
                    using (k.At(s * (total / 2 - 0.1f), y, 0, s * 90f))
                        foreach (float q in new[] { 1.12f, 2.62f, 4.12f }) k.ArchWall(wall.Shade(0.9f, 0.84f), -s * q, 0, 0.1f, 1.5f, 3f, 0.24f, 0.98f, spring, 8, 0.6f);
                    k.Box(wall.Shade(0.8f, 0.86f), s * (total / 2 - 0.06f), y, 2.6f, 0.16f, 0.72f, 4.6f);
                    k.Box(relief.Shade(0.94f, 0.94f), s * (total / 2 - 0.08f), y + 0.72f, 2.6f, 0.26f, 0.1f, 4.6f);
                    k.Box(((Look)"#4A4038"), s * (total / 2 - 1.2f), y + 2.9f, 2.6f, 2.4f, 0.16f, 4.8f);
                    k.Panel(room.Shade(1.06f, 1f), s * 7.9f, y, 4.92f, 1.8f, 3.1f);
                    k.Box(dark, s * 7.62f, y, 1.66f, 0.1f, 3f, 0.1f);
                    yield return null;
                }
                k.Box(dark, 0, y, back - 0.03f, 1.2f, 2.42f, 0.08f);
                Lattice(0, y + 1.86f, back - 0.08f, 1.02f, 0.46f);
                k.Panel(((Look)"#15161B").To("#22242B"), 0, y, back - 0.08f, 0.98f, 1.8f);
                if (f == 0)
                {
                    foreach (int s in new[] { -1, 1 }) { k.Box(((Look)"#8E1F1C").To("#B8332A"), s * 0.76f, y + 1.12f, back - 0.06f, 0.17f, 1.2f, 0.05f); for (int j = 0; j < 5; j++) k.Box(Gold, s * 0.76f, y + 1.2f + j * 0.22f, back - 0.09f, 0.075f, 0.12f, 0.01f); }
                    k.Box(((Look)"#8E1F1C").To("#B8332A"), 0, y + 2.46f, back - 0.06f, 0.94f, 0.17f, 0.05f);
                    for (int j = 0; j < 4; j++) k.Box(Gold, -0.3f + j * 0.2f, y + 2.5f, back - 0.09f, 0.11f, 0.09f, 0.01f);
                }
                else foreach (int s in new[] { -1, 1 }) foreach (float dy in new[] { 0.92f, 1.4f }) { k.Box(trim, s * 0.74f, y + dy, back - 0.05f, 0.26f, 0.4f, 0.04f); k.Panel(((Look)"#4A3A34"), s * 0.74f, y + dy + 0.05f, back - 0.08f, 0.18f, 0.3f); }
            }
            k.Box(room.Shade(0.7f, 0.7f), 0, y1, 3.9f, W - 4.6f, 2 * floor - 0.2f, 3.4f);
            k.Box(trim, 0, roofY - 0.3f, 2.9f, W - 0.3f, 0.3f, 5.4f);

            yield return null;

            // ---- the base, hedges, steps spreading out between low walls
            k.Box(((Look)"#A79A8A").To("#CFC3B1"), 0, 0, 0.3f, W - 0.06f, y1 - 0.12f, 0.8f);
            k.Box(trim, 0, y1 - 0.12f, 0.24f, W + 0.16f, 0.12f, 0.9f);
            foreach (float c in px) for (int j = -2; j <= 2; j++) k.Box(trim.Shade(0.86f, 0.94f), c + j * 0.14f, 0, -0.12f, 0.09f, y1 - 0.12f, 0.06f);
            Look hedge = ((Look)"#6E9430").To("#C2D45E");
            foreach (int s in new[] { -1, 1 }) Hedge(k, r, hedge, s * 5.75f, 0, -0.62f, 5.6f, 0.52f, 0.66f);
            const int steps = 7;
            for (int i = 0; i < steps; i++)
            {
                float q = (steps - 1 - i) / (float)(steps - 1), w = Mathf.Lerp(2.1f, 4.1f, q * (0.7f + 0.3f * q));
                k.Box(step.Shade(0.93f + 0.012f * i, 1f), 0, 0, -0.2f - q * 1.95f, w, (i + 1) * y1 / steps, 0.4f);
                k.Box(step.Shade(1.06f, 1.06f), 0, (i + 1) * y1 / steps - 0.035f, -0.22f - q * 1.95f, w + 0.03f, 0.04f, 0.4f);
            }
            foreach (int s in new[] { -1, 1 })
            {
                // the low granite wall sweeps outwards, on it a short balustrade down to the newel post
                Vector3[] sweep = { new Vector3(s * 1.12f, y1, -0.2f), new Vector3(s * 1.32f, 0.86f, -0.75f), new Vector3(s * 1.62f, 0.66f, -1.3f), new Vector3(s * 2.06f, 0.42f, -1.8f), new Vector3(s * 2.5f, 0.24f, -2.2f) };
                Cheek(k, ((Look)"#8B8986").To("#BDBAB3"), trim, sweep, 0.13f);
                k.Tube(relief, 0.075f, 6, new Vector3(s * 1.02f, y1 + 0.76f, -0.2f), new Vector3(s * 1.16f, y1 + 0.74f, -0.5f), new Vector3(s * 1.36f, y1 + 0.58f, -0.86f), new Vector3(s * 1.55f, y1 + 0.4f, -1.14f));
                for (int i = 0; i < 4; i++) { float q = (i + 0.7f) / 4.6f; Vector3 a = Kit.Curve(sweep, q * 0.5f); k.Cyl(trim, a.x, a.y - 0.03f, a.z, 0.06f, y1 + 0.76f - 0.36f * q - a.y, 6); }
                k.Box(trim, s * 1.62f, 0, -1.26f, 0.38f, 1.32f, 0.38f);
                k.Box(grey, s * 1.62f, 0.52f, -1.46f, 0.24f, 0.62f, 0.03f);
                k.Box(relief, s * 1.62f, 1.32f, -1.26f, 0.48f, 0.09f, 0.48f); k.Box(trim, s * 1.62f, 1.41f, -1.26f, 0.36f, 0.1f, 0.36f);
                k.Lathe(relief, s * 1.62f, 1.51f, -1.26f, 9, true, 0.13f, 0, 0.17f, 0.08f, 0.09f, 0.2f, 0f, 0.27f);
            }

            yield return null;

            // ---- parapet: turned balusters over the outer bays, carved panels in the middle, urns
            float yp = roofY - 0.02f;
            k.Box(trim, 0, yp, 0.12f, W - 0.1f, 0.1f, 0.34f);
            for (int i = 0; i < 7; i++)
            {
                float c = (px[i] + px[i + 1]) / 2, w = bay[i] - 0.56f;
                if (i < 2 || i > 4)
                {
                    for (int j = 0; j < 8; j++) k.Lathe(trim.Shade(0.9f, 1f), c - w / 2 + (j + 0.5f) * w / 8, yp + 0.1f, 0.12f, 6, true, 0.05f, 0, 0.09f, 0.14f, 0.045f, 0.3f, 0.06f, 0.42f);
                }
                else { k.Box(wall, c, yp + 0.1f, 0.12f, w + 0.02f, 0.42f, 0.26f); k.Box(groove, c, yp + 0.14f, -0.02f, w - 0.08f, 0.34f, 0.03f); k.Box(relief, c, yp + 0.17f, -0.03f, w - 0.15f, 0.28f, 0.03f); }
            }
            foreach (float c in px)
            {
                k.Box(trim, c, yp + 0.1f, 0.1f, 0.58f, 0.42f, 0.34f);
                for (int j = 0; j < 4; j++) { float a = j * Mathf.PI / 2 + Mathf.PI / 4; k.Disc(relief, c + Mathf.Cos(a) * 0.085f, yp + 0.31f + Mathf.Sin(a) * 0.085f, -0.085f, 0.075f, 8); }
                k.Disc(groove, c, yp + 0.31f, -0.09f, 0.035f, 7);
                if (Mathf.Abs(c) < 1.6f) continue;
                k.Lathe(relief, c, yp + 0.66f, 0.12f, 10, true, 0.2f, 0, 0.12f, 0.05f, 0.1f, 0.14f, 0.19f, 0.26f, 0.18f, 0.36f, 0.08f, 0.42f, 0.05f, 0.46f, 0f, 0.5f);
            }
            k.Box(relief, 0, yp + 0.52f, 0.08f, W + 0.1f, 0.13f, 0.5f);
            string[] name = { "莊", "山", "蘭", "景" };       // read from the right: 景蘭山莊
            for (int i = 0; i < 4; i++) k.Text(name[i], Hex("#8E7C62"), -0.66f + i * 0.44f, yp + 0.31f, -0.06f, 2.5f);

            yield return null;

            // ---- the gable in three lobes with a shell in relief
            float yg = yp + 0.65f;
            float[] line = { -2.95f, 0.22f, -2.6f, 0.25f, -2.14f, 0.38f, -1.74f, 0.6f, -1.4f, 0.71f, -1.1f, 0.66f, -1.08f, 0.88f, -0.86f, 1.04f, -0.5f, 1.08f, -0.47f, 1.2f, -0.26f, 1.36f, 0f, 1.4f };
            var shape = new System.Collections.Generic.List<float> { 0, 0, -2.95f, 0 };
            for (int i = 0; i < 12; i++) { shape.Add(line[2 * i]); shape.Add(line[2 * i + 1]); }
            for (int i = 10; i >= 0; i--) { shape.Add(-line[2 * i]); shape.Add(line[2 * i + 1]); }
            shape.Add(2.95f); shape.Add(0);
            k.Plate(wall, 0, yg, 0.12f, 0.3f, shape.ToArray());
            foreach (int s in new[] { -1, 1 })
                foreach (var (from, to) in new[] { (0f, 5f), (6f, 8f) })
                {
                    int n = (int)(to - from) + 1; var rim = new Vector3[n]; for (int i = 0; i < n; i++) rim[i] = new Vector3(s * line[2 * ((int)from + i)], yg + line[2 * ((int)from + i) + 1], -0.02f);
                    var smooth = new Vector3[n * 3]; for (int i = 0; i < smooth.Length; i++) smooth[i] = Kit.Curve(rim, i / (smooth.Length - 1f));
                    k.Tube(relief, 0.085f, 6, smooth);
                }
            {
                var rim = new[] { new Vector3(-0.47f, 1.2f, 0), new Vector3(-0.26f, 1.36f, 0), new Vector3(0, 1.4f, 0), new Vector3(0.26f, 1.36f, 0), new Vector3(0.47f, 1.2f, 0) };
                var smooth = new Vector3[13]; for (int i = 0; i < 13; i++) smooth[i] = Kit.Curve(rim, i / 12f) + new Vector3(0, yg, -0.02f);
                k.Tube(relief, 0.085f, 6, smooth);
            }
            for (int i = 0; i < 11; i++)
            {
                float a = (8f + i * 16.4f) * Mathf.Deg2Rad, far = i % 2 == 0 ? 0.86f : 0.7f; Vector3 d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0), o = new Vector3(0, yg + 0.16f, -0.05f);
                k.Bar(i % 2 == 0 ? relief : groove, o + d * 0.16f, o + d * far, 0.075f, 0.05f);
                if (i % 2 == 0) k.Ball(relief, o.x + d.x * far, o.y + d.y * far, -0.07f, 0.06f, 0, 0.04f, 7, 4);
            }
            k.Ball(relief, 0, yg + 0.2f, -0.08f, 0.2f, 0.16f, 0.08f, 12, 6);
            foreach (int s in new[] { -1, 1 })
                for (int i = 0; i < 5; i++) k.Ball(i % 2 == 0 ? relief : trim, s * (1.05f + i * 0.3f), yg + 0.3f - i * 0.04f, -0.06f, 0.2f - i * 0.02f, 0.12f - i * 0.012f, 0.05f, 9, 5);
            yield return k.Baking(true, 0.16f);
            FaceOn.Add(k.root, -0.1f);
        }

        /// <summary>A low wall beside steps: follows a curve downwards and outwards, with a pale coping.</summary>
        static void Cheek(Kit k, Look stone, Look cap, Vector3[] path, float half)
        {
            const int n = 14;
            Vector3 Side(float t, float w) { Vector3 d = Kit.Curve(path, Mathf.Min(1, t + 0.02f)) - Kit.Curve(path, Mathf.Max(0, t - 0.02f)); d.y = 0; d.Normalize(); return Kit.Curve(path, t) + new Vector3(d.z, 0, -d.x) * w; }
            Vector3 Up(Vector3 p, float y) => new Vector3(p.x, y, p.z);
            for (int i = 0; i < n; i++)
            {
                float t0 = i / (float)n, t1 = (i + 1f) / n;
                Vector3 a0 = Side(t0, half), a1 = Side(t1, half), b0 = Side(t0, -half), b1 = Side(t1, -half);
                k.Quad(stone, Up(a0, 0), a0, a1, Up(a1, 0)); k.Quad(stone, Up(b1, 0), b1, b0, Up(b0, 0));
                a0 = Side(t0, half * 1.3f); a1 = Side(t1, half * 1.3f); b0 = Side(t0, -half * 1.3f); b1 = Side(t1, -half * 1.3f);
                Vector3 h = new Vector3(0, 0.06f, 0);
                k.Quad(cap, b0 + h, b1 + h, a1 + h, a0 + h); k.Quad(cap, a0, a0 + h, a1 + h, a1); k.Quad(cap, b1, b1 + h, b0 + h, b0);
            }
            Vector3 e = Side(1, half), f = Side(1, -half);
            k.Quad(stone, Up(e, 0), e, f, Up(f, 0));
            e = Side(1, half * 1.3f); f = Side(1, -half * 1.3f); k.Quad(cap, e, e + new Vector3(0, 0.06f, 0), f + new Vector3(0, 0.06f, 0), f);
        }

        /// <summary>Courtyard wall with flowers of roof tiles (瓦花) set into round openings.</summary>
        static void FlowerWall(Kit k, System.Random r, float x, float z, float len)
        {
            Look brick = KmBrick.With(Pat.Bricks, 0.36f, 0.12f, 0.8f);
            k.Box(KmGranite.With(Pat.Bricks, 0.8f, 0.3f, 0.5f), x, 0, z, len, 0.6f, 0.44f);
            k.Box(KmGranite.Shade(1.05f, 1.05f), x, 0.6f, z, len + 0.06f, 0.07f, 0.5f);
            k.Box(brick, x, 0.67f, z, len, 1.36f, 0.36f);
            k.Gable(KmTile.With(Pat.Tiles, 0.24f, 0.3f), KmBrick, x, 2.03f, z, len + 0.1f, 0.44f, 0.16f, 0.12f);
            k.Tube(KmRidge, 0.06f, 6, new Vector3(x - len / 2 - 0.2f, 2.24f, z), new Vector3(x + len / 2 + 0.2f, 2.24f, z));
            int n = Mathf.Max(1, Mathf.RoundToInt(len / 1.1f));
            for (int i = 0; i < n; i++)
            {
                float c = x - len / 2 + (i + 0.5f) * len / n, cy = 1.35f, zf = z - 0.19f;
                k.Disc(KmIvory, c, cy, zf - 0.005f, 0.44f, 20);
                k.Disc(((Look)"#5B2A22"), c, cy, zf - 0.015f, 0.37f, 18);
                for (int j = 0; j < 4; j++) { float a = (45 + j * 90) * Mathf.Deg2Rad; k.Arc(KmTile.Shade(1.1f, 1.05f), c + Mathf.Cos(a) * 0.17f, cy + Mathf.Sin(a) * 0.17f, zf - 0.05f, 0.13f, 0.18f, 0.08f, 0, 360, 14); }
                k.Disc(Gold, c, cy, zf - 0.1f, 0.06f, 8);
            }
        }

        /// <summary>Memorial arch (牌坊) of pale granite: four pillars, carved lintels, three small roofs, the inscription 節孝.</summary>
        static void MemorialArch(Kit k, float x, float z)
        {
            Look st = ((Look)"#C2B49E").To("#F0E6D4"), carved = ((Look)"#DACDB6").To("#FBF4E6"), roof = ((Look)"#A08E7A").To("#DCCDB6");
            using (k.At(x, 0, z))
            {
                k.Box(st.Shade(0.86f), 0, 0, 0, 6.6f, 0.14f, 1.7f);
                foreach (float px in new[] { -2.7f, -0.95f, 0.95f, 2.7f })
                {
                    float h = Mathf.Abs(px) > 2f ? 3.75f : 4.85f;
                    k.Box(st, px, 0.14f, 0, 0.46f, h - 0.14f, 0.46f);
                    k.Box(st.Shade(0.9f), px, 0.14f, 0, 0.78f, 0.4f, 1.1f);
                    k.Arc(carved, px, 0.82f, -0.42f, 0.01f, 0.3f, 0.26f, 0, 360, 18); k.Arc(st.Shade(0.8f), px, 0.82f, -0.56f, 0.17f, 0.22f, 0.02f, 0, 360, 16); k.Disc(Gold, px, 0.82f, -0.57f, 0.09f, 10);      // drum stones
                    foreach (int s in new[] { -1, 1 }) k.Box(Gold, px, 1.35f, -0.24f, 0.26f, 0.03f, 0.02f);
                    k.Box(Gold, px, 2.7f, -0.24f, 0.26f, 0.03f, 0.02f);
                }
                void Panels(float c, float y, float w, float h, int n)
                {
                    k.Box(carved, c, y, -0.02f, w, h, 0.34f);
                    for (int i = 0; i < n; i++)
                    {
                        float px = c - w / 2 + (i + 0.5f) * w / n;
                        k.Box(st.Shade(0.72f, 0.78f), px, y + h * 0.16f, -0.2f, w / n * 0.8f, h * 0.68f, 0.02f);
                        for (int j = -1; j <= 1; j++) k.Ball(carved, px + j * w / n * 0.23f, y + h * 0.5f, -0.21f, w / n * 0.13f, h * 0.2f, 0.05f, 8, 5);
                    }
                }
                foreach (int s in new[] { -1, 1 })
                {
                    float c = s * 1.825f;
                    k.Box(st, c, 2.62f, 0, 1.6f, 0.26f, 0.4f);
                    k.Plate(carved, c - 0.6f, 2.36f, 0, 0.24f, -0.2f, 0.26f, 0.34f, 0.26f, -0.2f, -0.2f); k.Plate(carved, c + 0.6f, 2.36f, 0, 0.24f, 0.2f, 0.26f, 0.2f, -0.2f, -0.34f, 0.26f);
                    Panels(c, 2.88f, 1.44f, 0.44f, 2);
                    k.Box(st, c, 3.32f, 0, 1.86f, 0.22f, 0.44f);
                    using (k.At(c, 3.6f, 0)) { k.Roof(roof, carved, 0, 0, 0, 2.3f, 1.2f, 0.48f, 1.7f, 0.2f, 0.2f, 4, 10, 4); SwallowTail(k, roof.Shade(0.9f, 0.95f), 0, 0.5f, 0, 1.9f, 0.3f, 0.07f, 10); }
                }
                k.Box(st, 0, 3.12f, 0, 1.5f, 0.26f, 0.42f);
                k.Plate(carved, -0.52f, 2.86f, 0, 0.24f, -0.2f, 0.26f, 0.36f, 0.26f, -0.2f, -0.24f); k.Plate(carved, 0.52f, 2.86f, 0, 0.24f, 0.2f, 0.26f, 0.2f, -0.24f, -0.36f, 0.26f);
                k.Box(carved, 0, 3.38f, -0.02f, 1.5f, 0.94f, 0.32f);
                k.Box(Gold, 0, 3.46f, -0.2f, 1.36f, 0.78f, 0.04f);
                k.Box(((Look)"#5C2A26").Gloss(0.4f), 0, 3.51f, -0.225f, 1.26f, 0.68f, 0.03f);
                k.Text("節孝", Hex("#FFD98A"), 0, 3.85f, -0.26f, 3.2f);
                k.Box(st, 0, 4.32f, 0, 2.1f, 0.24f, 0.48f);
                Panels(0, 4.56f, 1.5f, 0.32f, 3);
                using (k.At(0, 5f, 0)) { k.Roof(roof, carved, 0, 0, 0, 3f, 1.4f, 0.62f, 2.1f, 0.26f, 0.2f, 4, 12, 4); SwallowTail(k, roof.Shade(0.9f, 0.95f), 0, 0.64f, 0, 2.5f, 0.42f, 0.08f, 12); k.Lathe(Gold, 0, 0.64f, 0, 8, true, 0.06f, 0, 0.13f, 0.1f, 0.06f, 0.22f, 0.09f, 0.32f, 0f, 0.5f); }
            }
        }

        /// <summary>A giant bottle of Kaoliang in white porcelain with gilded bands, sheaves of sorghum at its foot.</summary>
        static void KaoliangBottle(Kit k, System.Random r, float x, float z)
        {
            Look porcelain = ((Look)"#E9E6E2").To("#FFFFFF").Gloss(0.9f), label = ((Look)"#9E1226").To("#C8202E").Gloss(0.35f);
            using (k.At(x, 0, z))
            {
                k.Lathe(KmGranite.Shade(0.88f), 0, 0, 0, 24, false, 1.75f, 0, 1.75f, 0.3f);
                k.Lathe(KmGranite, 0, 0.3f, 0, 24, false, 1.45f, 0, 1.45f, 0.44f);
                k.Lathe(Gold, 0, 0.7f, 0, 24, false, 1.48f, 0, 1.48f, 0.06f);
                k.Lathe(porcelain, 0, 0.76f, 0, 26, true, 0.84f, 0, 0.94f, 0.12f, 0.98f, 1.4f, 0.97f, 2.9f, 0.86f, 3.4f, 0.5f, 3.9f, 0.3f, 4.2f, 0.27f, 4.9f);
                foreach (var (y, q) in new[] { (0.98f, 0.965f), (3.72f, 0.985f), (4.86f, 0.36f) }) k.Lathe(Gold, 0, y, 0, 24, false, q, 0, q, 0.06f);
                k.Lathe(((Look)"#A81226").To("#D42A38").Gloss(0.6f), 0, 5.62f, 0, 16, true, 0.31f, 0, 0.33f, 0.08f, 0.33f, 0.36f, 0.27f, 0.44f, 0f, 0.46f);
                k.Lathe(Gold, 0, 5.6f, 0, 16, false, 0.35f, 0, 0.35f, 0.05f);
                // label with a golden frame, wrapped round the body
                Vector3 On(float u, float v, float q) { float a = (u - 0.5f) * 1.24f; return new Vector3(Mathf.Sin(a) * q, 1.55f + v * 1.9f, -Mathf.Cos(a) * q); }
                k.Grid(Gold, 8, 1, (u, v) => On(u, v, 0.992f));
                k.Grid(label, 8, 1, (u, v) => On(0.05f + u * 0.9f, 0.03f + v * 0.94f, 1f));
                var t = k.Text("金門\n高粱", Hex("#FFD98A"), 0, 2.5f, -1.02f, 3.4f);
                t.lineSpacing = -15;
                // ribbon of silk at the neck
                k.Lathe(Silk, 0, 4.72f, 0, 16, true, 0.42f, 0, 0.4f, 0.09f, 0.34f, 0.16f);
                k.Ball(Silk.With(Pat.Rose, 1, 1), 0, 4.8f, -0.42f, 0.16f, 0.15f, 0.09f, 12, 6);
                foreach (int s in new[] { -1, 1 }) k.Quad(Silk.Shade(0.9f, 1f), new Vector3(s * 0.2f - 0.07f, 4.1f, -0.62f), new Vector3(-0.05f, 4.76f, -0.46f), new Vector3(0.05f, 4.76f, -0.46f), new Vector3(s * 0.2f + 0.07f, 4.16f, -0.62f));
                for (int i = 0; i < 12; i++) { int s = i % 2 * 2 - 1; Sorghum(k, r, s * Rf(r, 1.1f, 1.62f), 0.72f - (i / 2 % 2) * 0.4f, -0.5f + Rf(r, -0.45f, 0.45f), Rf(r, 1f, 1.5f)); }
            }
        }

        /// <summary>A stalk of sorghum (高粱) with its heavy russet ear.</summary>
        static void Sorghum(Kit k, System.Random r, float x, float y, float z, float h)
        {
            float lean = Rf(r, -0.12f, 0.12f) * h; Look green = ((Look)"#6E8C48").To("#A8BC68");
            Vector3 foot = new Vector3(x, y, z), top = new Vector3(x + lean, y + h * 0.78f, z);
            k.Bar(green, foot, top, 0.03f);
            for (int i = 0; i < 4; i++)
            {
                float s = i % 2 * 2 - 1, t = 0.22f + i * 0.16f; Vector3 a = Vector3.Lerp(foot, top, t), m = a + new Vector3(s * 0.17f, 0.15f, -0.02f) * (0.6f + h * 0.4f), e = a + new Vector3(s * 0.36f, 0.02f, -0.04f) * (0.6f + h * 0.4f);
                Vector3 up = Vector3.up * 0.032f;
                if (s > 0) { k.Quad(green, a - up, a + up, m + up, m - up); k.Quad(green, m - up, m + up, e, e); } else { k.Quad(green, m - up, m + up, a + up, a - up); k.Quad(green, e, e, m + up, m - up); }
            }
            float e1 = 0.24f + 0.08f * h;
            k.Lathe(((Look)"#8A2A1C").To("#D67A46").With(Pat.Leaves, 0.045f, 0.045f, 0.9f), top.x + lean * 0.05f, top.y - 0.03f, z, 7, true, 0.012f, 0, 0.05f, e1 * 0.22f, 0.066f, e1 * 0.5f, 0.045f, e1 * 0.8f, 0f, e1);
        }

        public static IEnumerator FrontKinmen(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            NearPaving(k, w, "#B8664E", "#CDBFA8", "#D8B874", Pat.Bricks, 0.6f);
            for (float x = -w / 2; x < w / 2; x += 6f)
            {
                // low wall of granite with a brick band, flowers along its foot
                k.Box(KmGranite.With(Pat.Bricks, 0.75f, 0.2f, 0.5f), x + 1.5f, 0.05f, 0.24f, 3f, 0.4f, 0.42f);
                k.Box(KmBrick.With(Pat.Bricks, 0.3f, 0.08f, 0.8f), x + 1.5f, 0.45f, 0.24f, 2.94f, 0.12f, 0.36f);
                k.Box(KmGranite.Shade(0.9f, 0.86f), x + 1.5f, 0.57f, 0.24f, 3.12f, 0.08f, 0.52f);
                for (int i = 0; i < 9; i++) Sorghum(k, r, x + 3.42f + i * 0.27f + Rf(r, -0.06f, 0.06f), 0.05f, -0.75f + Rf(r, -0.3f, 0.3f), Rf(r, 0.74f, 0.94f));
                k.Tufts(((Look)"#5E8A44").To("#A8C46E"), new Vector3(x + 4.5f, 0.06f, -0.75f), new Vector3(1.3f, 0.22f, 0.4f), 40, 0.16f, r);
                Blossoms(k, r, new Vector3(x + 0.45f, 0.18f, -0.2f), new Vector3(0.42f, 0.2f, 0.24f), 10, 0.07f, kmGreen[1], "#F6F2E4", "#F4C85A", "#E86A9E");
                Blossoms(k, r, new Vector3(x + 2.5f, 0.16f, -0.16f), new Vector3(0.36f, 0.17f, 0.2f), 8, 0.065f, kmGreen[0], "#E86A9E", "#F6F2E4");
                yield return null;
            }
            yield return k.Baking(true, 0.14f, 0.4f);
        }

        // ------------------------------------------------------------------ 文定, the engagement at her family's home

        public static IEnumerator MidEngagement(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            VillageGround(k, r, w);
            yield return null;
            yield return Village(k, r, -24f, null, true, true, false);
            GiftTable(k, r, -12.6f, -0.6f);
            yield return null;
            yield return Relatives(p, r, -16.4f, -8.8f, 3100);
            FlowerWall(k, r, -4.6f, 0.4f, 3.2f);
            yield return null;
            WindLion(k, 0.4f, -1.5f);
            yield return null;
            Casuarina(k, r, 3.4f, 0.9f, 1f);
            yield return null;
            yield return Village(k, r, 14f, null, false, true, true);
            GiftTable(k, r, 25.8f, -0.6f);
            yield return null;
            yield return Relatives(p, r, 22f, 30f, 3300);
            Banyan(k, r, 33.2f, 1.8f);
            yield return null;
            Bougainvillea(k, r, -6f, 2.2f, 0.2f, 1f);
            yield return null;
            Bougainvillea(k, r, 5.9f, 1.4f, 0.8f, 0.9f);
            yield return null;
            foreach (float x in new[] { -15.6f, -9.4f, 22.7f, 28.9f }) Urn(k, r, x, 0, -1.7f, 0.82f, KmIvory, Leaf, "#C8283C", "#F6D9B0", "#E0567C");
            yield return null;
            // red silk lanterns on ropes between slender lacquered posts
            float[] posts = { -36f, -16.4f, -7.6f, 6.4f, 21.6f, 36f };
            for (int i = 0; i + 1 < posts.Length; i++)
            {
                float a = posts[i], b = posts[i + 1]; int n = Mathf.RoundToInt((b - a) / 1.85f);
                Vector3 q0 = new Vector3(a, 6.1f, -2.4f), q1 = new Vector3(b, 6.1f, -2.4f);
                float sag = (b - a) * 0.028f;
                k.Tube("#5A2A22", 0.022f, 4, Kit.Hang(q0, q1, sag, n * 2));
                for (int j = 0; j < n; j++)
                {
                    float t = (j + 0.5f) / n, y = 6.1f - sag * 4 * t * (1 - t);
                    if (j % 2 == 0) Lantern(k, Mathf.Lerp(a, b, t), y - 0.5f, -2.4f, 0.82f);
                    else k.Ball(Silk.Shade(1.05f, 1.1f).With(Pat.Rose, 1, 1), Mathf.Lerp(a, b, t), y - 0.1f, -2.44f, 0.15f, 0.14f, 0.09f, 9, 5);
                }
                yield return null;
                if (a <= -w / 2) continue;
                k.Cyl(Lacquer, a, 0, -2.4f, 0.07f, 6.1f, 9);
                k.Lathe(Gold, a, 0, -2.4f, 9, true, 0.17f, 0, 0.14f, 0.12f, 0.09f, 0.22f);
                k.Lathe(Gold, a, 6.1f, -2.4f, 8, true, 0.05f, 0, 0.12f, 0.1f, 0.1f, 0.2f, 0f, 0.4f);
            }
            k.Cyl(Lacquer, -w / 2 + 0.01f, 0, -2.4f, 0.07f, 6.1f, 9);
            k.Lathe(Gold, -w / 2 + 0.01f, 6.1f, -2.4f, 8, true, 0.05f, 0, 0.12f, 0.1f, 0.1f, 0.2f, 0f, 0.4f);
            yield return k.Baking(true, 0.22f);
        }

        /// <summary>Family and relatives waiting in the courtyard, facing the couple.</summary>
        static IEnumerator Relatives(Transform p, System.Random r, float x0, float x1, int seed)
        {
            int n = 0;
            for (float x = x0; x < x1; x += Rf(r, 1.3f, 1.9f), n++)
            {
                if (Mathf.Abs(x - (x0 + x1) / 2) < 1.9f && n % 2 == 0) continue;   // room for the gift table
                var pr = ModelFactory.BuildPerson(p, seed + n * 17, false, n % 3 != 1);
                pr.root.localPosition = new Vector3(x, 0, Rf(r, 0.3f, 1.0f));
                pr.root.localEulerAngles = new Vector3(0, 90f + Rf(r, -25f, 25f), 0);
                pr.armL.localEulerAngles = new Vector3(0, 0, n % 2 == 0 ? 40f : 0f);
                pr.armR.localEulerAngles = new Vector3(0, 0, n % 2 == 0 ? 40f : 15f);
                pr.folk.Settle();
                yield return null;
            }
        }

        /// <summary>The betrothal gifts on a table under red silk: cake boxes, gold, sweet tea, Kaoliang, oranges, a pair of candles.</summary>
        static void GiftTable(Kit k, System.Random r, float x, float z)
        {
            using (k.At(x, 0, z))
            {
                // cloth with folds and a gilded hem
                k.Box(Silk, 0, 0.84f, 0, 3.36f, 0.06f, 1.16f);
                k.Grid(Silk.Shade(0.72f, 1f), 40, 2, (u, v) => new Vector3((u - 0.5f) * 3.36f, 0.08f + v * 0.76f, -0.58f - (1 - v) * (0.05f + 0.045f * Mathf.Sin(u * 75f))));
                foreach (int s in new[] { -1, 1 }) k.Box(Silk.Shade(0.7f, 0.9f), s * 1.66f, 0.08f, 0, 0.04f, 0.78f, 1.14f);
                k.Grid(PaleGold.Plain().Glow(0.15f), 40, 1, (u, v) => new Vector3((u - 0.5f) * 3.38f, 0.1f + v * 0.05f, -0.64f - 0.045f * Mathf.Sin(u * 75f)));
                k.Box(Gold, 0, 0.8f, -0.6f, 3.38f, 0.035f, 0.02f);
                k.Disc(Gold, 0, 0.5f, -0.7f, 0.29f, 20, 0.25f);
                k.Text("囍", Hex("#FFD98A"), 0, 0.5f, -0.72f, 3.4f);
                // cake boxes tied with golden cord
                for (int i = 0; i < 4; i++)
                    using (k.At(new Vector3(-1.05f + (i % 2) * 0.04f, 0.9f + i * 0.17f, 0.1f), new Vector3(0, i * 5f - 6f, 0)))
                    {
                        k.Box(((Look)(i % 2 == 0 ? "#B81A2C" : "#8E1222")).Gloss(0.4f), 0, 0, 0, 0.62f, 0.15f, 0.46f);
                        k.Box(Gold, 0, 0.05f, 0, 0.64f, 0.03f, 0.48f);
                        k.Box(Gold, 0, 0, 0, 0.05f, 0.16f, 0.48f);
                    }
                k.Ball(Silk.With(Pat.Rose, 1, 1), -1.03f, 1.63f, -0.02f, 0.12f, 0.09f, 0.1f, 10, 5);
                // gold jewellery on a lacquer tray
                k.Lathe(Lacquer, -0.36f, 0.9f, -0.16f, 18, true, 0.27f, 0, 0.29f, 0.05f);
                k.Lathe(Gold, -0.36f, 0.945f, -0.16f, 18, false, 0.295f, 0, 0.295f, 0.012f);
                foreach (var (dx, dz, q) in new[] { (-0.46f, -0.14f, 0.07f), (-0.25f, -0.14f, 0.07f), (-0.36f, -0.24f, 0.1f) }) k.Arc(Gold, dx, 0.98f + q * 0.8f, dz, q * 0.72f, q, 0.03f, 0, 360, 14);
                // sweet tea in thin cups
                k.Lathe(Lacquer, 0.3f, 0.9f, -0.18f, 18, true, 0.26f, 0, 0.28f, 0.04f);
                foreach (var (dx, dz) in new[] { (0.17f, -0.2f), (0.3f, -0.28f), (0.43f, -0.2f) }) { k.Lathe(KmIvory.Gloss(0.8f), dx, 0.94f, dz, 10, true, 0.035f, 0, 0.06f, 0.05f, 0.066f, 0.09f); k.Cyl(((Look)"#B4702E").Gloss(0.8f), dx, 1f, dz, 0.055f, 0.012f, 10); }
                // two bottles of Kaoliang
                foreach (float dx in new[] { 0.78f, 1f })
                {
                    k.Lathe(((Look)"#F4F1EC").Gloss(0.9f), dx, 0.9f, 0.22f, 12, true, 0.088f, 0, 0.095f, 0.03f, 0.095f, 0.28f, 0.035f, 0.4f, 0.03f, 0.47f);
                    k.Cyl(Silk, dx, 1.36f, 0.22f, 0.038f, 0.07f, 8);
                    k.Panel(Silk, dx, 0.99f, 0.12f, 0.12f, 0.15f);
                }
                // oranges
                k.Lathe(Gold, 1.24f, 0.9f, -0.18f, 14, true, 0.1f, 0, 0.24f, 0.06f);
                foreach (var (dx, dy, dz) in new[] { (-0.11f, 0f, -0.06f), (0.11f, 0f, -0.06f), (0f, 0f, 0.1f), (0f, 0.13f, -0.02f) }) k.Ball(((Look)"#E07A1C").To("#FFB24A").Gloss(0.4f), 1.24f + dx, 1.02f + dy, -0.18f + dz, 0.085f, 0, 0, 9, 6);
                // dragon and phoenix candles
                foreach (float dx in new[] { -1.52f, 1.52f })
                {
                    k.Lathe(Gold, dx, 0.9f, -0.32f, 10, true, 0.1f, 0, 0.09f, 0.03f, 0.03f, 0.07f, 0.075f, 0.12f);
                    k.Cyl(((Look)"#A81226").To("#E03A40").Gloss(0.5f), dx, 1.02f, -0.32f, 0.055f, 0.46f, 9);
                    k.Tube(Gold, 0.012f, 4, new Vector3(dx - 0.055f, 1.08f, -0.36f), new Vector3(dx + 0.03f, 1.18f, -0.38f), new Vector3(dx + 0.055f, 1.28f, -0.35f), new Vector3(dx - 0.03f, 1.36f, -0.38f), new Vector3(dx - 0.05f, 1.44f, -0.36f));
                    k.Lathe(((Look)"#FFB84A").To("#FFF6D0").Glow(1f), dx, 1.49f, -0.32f, 7, true, 0.012f, 0, 0.036f, 0.05f, 0f, 0.16f);
                    k.Halo("#FFC873", 0.4f, dx, 1.56f, -0.45f, 0.8f, 0.8f);
                }
            }
        }

        public static IEnumerator FrontEngagement(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            NearPaving(k, w, "#D9C8AE", "#B0604A", "#D8B874", Pat.Slabs, 1.2f);
            Look brick = KmBrick.With(Pat.Bricks, 0.3f, 0.1f, 0.8f), pot = ((Look)"#EFEAE4").To("#FFFFFF").Gloss(0.9f), leaf = ((Look)"#2A6048").To("#7AB07A");
            for (float x = -w / 2; x < w / 2; x += 6f)
            {
                k.Box(KmGranite.With(Pat.Bricks, 0.75f, 0.2f, 0.5f), x + 1.5f, 0.05f, 0.24f, 3f, 0.24f, 0.44f);
                k.Box(brick, x + 1.5f, 0.29f, 0.24f, 2.94f, 0.3f, 0.38f);
                k.Gable(KmTile.With(Pat.Tiles, 0.2f, 0.2f), KmBrick, x + 1.5f, 0.59f, 0.24f, 3f, 0.44f, 0.1f, 0.06f);
                foreach (float dx in new[] { 0.6f, 1.5f, 2.4f }) { k.Disc(KmIvory, x + dx, 0.44f, 0.04f, 0.11f, 12); k.Disc(KmCobalt, x + dx, 0.44f, 0.03f, 0.075f, 10); k.Disc(Gold, x + dx, 0.44f, 0.02f, 0.03f, 6); }
                // kumquat for luck in a porcelain bowl
                using (k.At(x + 4.4f, 0.05f, -0.9f))
                {
                    k.Lathe(pot, 0, 0, 0, 16, true, 0.2f, 0, 0.28f, 0.08f, 0.33f, 0.24f, 0.31f, 0.33f, 0.36f, 0.36f);
                    k.Lathe(KmCobalt, 0, 0.1f, 0, 16, true, 0.295f, 0, 0.332f, 0.1f);
                    k.Lathe(Gold, 0, 0.335f, 0, 16, false, 0.365f, 0, 0.365f, 0.03f);
                    var c = new Vector3(0, 0.66f, 0); var q = new Vector3(0.44f, 0.32f, 0.4f);
                    k.Blob(leaf.With(Pat.Leaves, 0.14f, 0.12f, 0.7f), c, q, 2, 0.07f, x, c + new Vector3(0, -0.2f, 0.1f));
                    k.Tufts(leaf.Shade(1.05f, 1.2f), c, q, 26, 0.08f, r);
                    for (int i = 0; i < 17; i++)
                    {
                        float a = i * 2.4f, y = 0.86f - 1.5f * (i + 0.5f) / 17, m = Mathf.Sqrt(1 - y * y);
                        k.Ball(((Look)"#E07A1C").To("#FFB84E").Gloss(0.5f), c.x + Mathf.Cos(a) * m * q.x, c.y + y * q.y, c.z - Mathf.Abs(Mathf.Sin(a)) * m * q.z, 0.05f, 0, 0, 7, 5);
                    }
                    foreach (int s in new[] { -1, 1 }) { k.Panel(((Look)"#B81A2C").To("#D8323C"), s * 0.2f, 0.5f, -0.4f, 0.1f, 0.17f); k.Disc(Gold, s * 0.2f, 0.6f, -0.41f, 0.025f, 7); }
                }
                yield return null;
            }
            // red paper of firecrackers
            Petals(k, r, -w / 2, w / 2, -2.6f, -0.1f, 150, 0.06f, 0.075f, "#C8202E", "#E0404A", "#A81226", "#E9B45A");
            yield return k.Baking(true, 0.14f, 0.4f);
        }
    }
}
