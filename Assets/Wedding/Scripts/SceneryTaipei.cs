using System.Collections;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Taipei by night: Taipei 101 and the towers of Xinyi above the Keelung River, the Grand Hotel on its hill, a temple and the
    /// Maokong gondola; in front of them the night market with its lanterns and the old trading houses of Dihua Street.
    /// </summary>
    public static partial class Scenery
    {
        static readonly Look[] tpGlass = { ((Look)"#22335C").To("#1B2A50"), ((Look)"#2E2B5A").To("#24224C"), ((Look)"#1F4458").To("#18364A"), ((Look)"#43345E").To("#332A52") };
        static readonly Look[] tpStone = { "#7E7494", "#94849A", "#6A6286", "#A08F98", "#77708E" };
        static readonly string[] tpLight = { "#FFDFA0", "#FFDFA0", "#FFC9B8", "#A8E8DC" };

        public static IEnumerator FarTaipei(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            k.haze = 0.3f;
            Ridge(k, ((Look)"#34356C").To("#2A2C60"), w, 32f, 8f, 15.5f, 2.2f, 2);
            k.haze = 0.14f;
            Ridge(k, ((Look)"#2C2D5C").To("#232650"), w, 23f, 4f, 10.5f, 0.7f, 3);
            for (int i = 0; i < 80; i++) k.Bulb(Champagne, Rf(r, -w / 2, w / 2), Rf(r, 2f, 6.5f), 22f, Rf(r, 0.05f, 0.09f));
            yield return null;

            float Sky(float x) => 9.5f + 2.6f * Mathf.Sin(x * 0.0698f + 2.2f) + 1.5f * Mathf.Sin(x * 0.2094f);
            k.haze = 0.34f;
            yield return Row(k, r, -w / 2, w / 2 - 2, 14f, x => Sky(x) * 1.2f, tpGlass, tpStone, tpLight, 0.36f, 0.7f, new[] { -55f, -26f });
            k.haze = 0.12f;
            yield return Row(k, r, -w / 2, w / 2 - 2, 4f, x => Sky(x + 20f) * 0.74f, tpGlass, tpStone, tpLight, 0.48f, 1.4f, new[] { -55f, -25f, -5.5f, 6.5f, 17f, 31f });
            k.haze = 0.02f;
            OldTown(k, r, w);
            yield return null;

            using (k.At(0, 0, -5f)) Taipei101(k);
            yield return null;
            using (k.At(-40f, 0, -1f)) GrandHotel(k);
            yield return null;
            using (k.At(24f, 0.5f, -9.5f)) Temple(k);
            yield return null;
            Gondola(k, new Vector3(30f, 6f, 13f), new Vector3(88f, 15f, 13f));

            // ---- the river: embankment with lamps, an arched bridge, a boat with lanterns
            k.Box(((Look)"#6A6080").Shade(0.6f).With(Pat.Bricks, 1.2f, 0.35f, 0.5f), 0, 0, -13f, w, 0.6f, 2f);
            for (float x = -w / 2 + 0.6f; x < w / 2; x += 1.5f)
            {
                k.Bulb(Champagne, x, 1.02f, -13.9f, 0.085f);
                if (r.NextDouble() < 0.5) k.Blob(((Look)"#26405A").To("#4C7480").With(Pat.Leaves, 0.42f, 0.36f, 0.6f), new Vector3(x + 0.7f, 1.3f, -12.7f), new Vector3(0.9f, 0.75f, 0.6f), 2, 0.17f, x, new Vector3(x + 0.7f, 0.8f, -12f));
                yield return null;
            }
            Water(k, "#1D2350", w, -52f, -13.9f, 0.95f, 0.012f, 4);
            using (k.At(-17f, 0, -25f)) RainbowBridge(k, 17f);
            yield return null;
            using (k.At(13f, 0, -31f)) RiverBoat(k);
            k.Halo("#E58AA0", 0.16f, 0, 1f, -3f, 170f, 14f);
            yield return k.Baking(false);
        }

        /// <summary>Low houses between the towers and the river, their windows lit.</summary>
        static void OldTown(Kit k, System.Random r, float w)
        {
            Look[] walls = { "#8C6A6E", "#7A6280", "#A07C70", "#6A5C80", "#94747C" };
            for (float x = -w / 2; x < w / 2 - 3;)
            {
                float bw = Rf(r, 2.4f, 4.2f), h = Rf(r, 1.9f, 3.8f), c = x + bw / 2;
                x += bw + Rf(r, 0f, 0.5f);
                if ((c > -6.5f && c < 7.5f) || (c > 16f && c < 32f) || (c > -49f && c < -31f)) continue;
                Look wall = Pick(r, walls);
                k.Box(wall.With(Pat.Windows, 0.62f, 0.8f, 0.6f), c, 0.5f, -8.5f, bw, h, 2.6f);
                if (r.NextDouble() < 0.6) k.Gable(((Look)"#4A3A58").With(Pat.Tiles, 0.3f, 1f), wall, c, h + 0.5f, -8.5f, bw, 2.6f, 0.8f, 0.14f);
                else { k.Box(wall.Shade(1.15f, 1.15f), c, h + 0.5f, -8.5f, bw + 0.12f, 0.14f, 2.7f); k.Cyl("#A9A6BC", c + bw * 0.2f, h + 0.64f, -8.4f, 0.28f, 0.7f, 8); }
            }
        }

        /// <summary>Taipei 101: a tapering base with the ancient-coin ornament, eight flared sections like joints of bamboo, the spire.</summary>
        static void Taipei101(Kit k)
        {
            Look glass = ((Look)"#2F6A76").To("#285A6C"), jade = ((Look)"#A6F2DE").Glow(0.95f), stone = "#8FA6B0";
            var plan = Kit.RoundRect(5.5f, 5.5f, 0.75f, 1);
            k.Box(((Look)"#8C8098").With(Pat.Bands, 0.8f, 0.62f, 0.95f), 5.6f, 0, 0.5f, 8f, 2.6f, 5f);
            k.Box(Champagne, 5.6f, 2.5f, -2.05f, 7.8f, 0.09f, 0.06f);
            k.Body(glass.With(Pat.Bands, 0.62f, 0.5f, 0.3f), plan, 0, 6.1f, 1.24f, 0.84f);
            k.Body(jade, plan, 6.1f, 6.24f, 0.86f, 0.86f);
            using (k.At(new Vector3(0, 4.7f, -2.72f), new Vector3(9.5f, 0, 0)))
            {
                k.Disc(PaleGold.Glow(0.5f), 0, 0, -0.06f, 0.95f, 24);
                k.Disc(Gold, 0, 0, -0.08f, 0.8f, 24);
                k.Box("#24505C", 0, -0.29f, -0.1f, 0.58f, 0.58f, 0.04f);
            }
            for (int i = 0; i < 8; i++)
            {
                float y = 6.24f + i * 2.02f;
                k.Body(glass.Shade(0.9f, 1.25f).With(Pat.Bands, 0.62f, 0.37f, 0.34f), plan, y, y + 1.86f, 0.78f, 0.98f);
                k.Body(stone, plan, y + 1.86f, y + 1.93f, 1.02f, 1.02f);
                k.Body(jade, plan, y + 1.93f, y + 2.02f, 1f, 1f);
                k.Disc(PaleGold.Glow(0.6f), 0, y + 1.6f, -2.72f, 0.34f, 12);
                k.Arc(Gold, 0, y + 1.6f, -2.74f, 0.4f, 0.5f, 0.08f, 20, 160, 6);
                foreach (int s in new[] { -1, 1 }) k.Box(PaleGold.Glow(0.4f), s * 2.15f, y + 1.72f, -2.5f, 0.32f, 0.3f, 0.32f);
            }
            float t = 22.4f;
            foreach (var (h, s) in new[] { (1.5f, 0.56f), (1.1f, 0.4f), (0.9f, 0.27f) })
            {
                k.Body(glass.With(Pat.Bands, 0.5f, 0.37f, 0.6f), plan, t, t + h, s * 0.94f, s);
                k.Body(jade, plan, t + h - 0.02f, t + h + 0.1f, s * 1.06f, s * 1.06f);
                t += h + 0.1f;
            }
            k.Lathe(((Look)"#CFE8E4").Glow(0.35f), 0, t, 0, 8, false, 0.34f, 0, 0.26f, 0.7f, 0.2f, 0.7f, 0.15f, 2f, 0.05f, 3.6f);
            k.Ball(((Look)"#FFE9C0").Glow(1.2f), 0, t + 3.6f, 0, 0.16f, 0, 0, 6, 4);
            k.Halo("#8FE8D4", 0.1f, 0, 14f, 3.4f, 20f, 30f);
            k.Halo("#FFE2A8", 0.34f, 0, 25.4f, -3.4f, 8f, 8f);
        }

        /// <summary>The Grand Hotel: a palace of red columns and golden roofs on its wooded hill.</summary>
        static void GrandHotel(Kit k)
        {
            Look red = ((Look)"#A3222E").To("#C2323A"), tile = ((Look)"#C98A34").To("#F2C466").Gloss(0.4f), cream = "#F2DDBC";
            k.Ball(((Look)"#1C2B48").To("#35507A").With(Pat.Leaves, 1.1f, 0.9f, 0.6f), 0, -2.5f, 6f, 18f, 7.2f, 7f, 26, 10);
            using (k.At(0, 3.4f, 0))
            {
                k.Box(cream.Shade(0.6f, 0.75f), 0, -2.4f, 0, 16.4f, 2.4f, 4.6f);
                k.Box(cream, 0, -0.05f, -0.1f, 16f, 0.16f, 4.8f);
                k.Box(red.With(Pat.Piers, 0.6f, 0.86f, 0.96f), 0, 0.1f, 0, 13.6f, 4.3f, 3.4f);
                for (int i = 1; i < 5; i++) k.Box(cream.Shade(0.9f), 0, 0.1f + i * 0.86f - 0.1f, -1.74f, 13.8f, 0.09f, 0.2f);
                k.Box(((Look)"#2C6A66"), 0, 4.4f, 0, 14f, 0.26f, 3.8f);
                k.Roof(tile, Gold, 0, 4.7f, 0, 16.4f, 5.6f, 1.5f, 11f, 0.55f, 0.36f, 7, 16, 5);
                k.Box(red.With(Pat.Piers, 0.6f, 0.9f, 0.96f), 0, 5.6f, 0.2f, 8.4f, 1.7f, 2.4f);
                k.Box(((Look)"#2C6A66"), 0, 7.2f, 0.2f, 8.8f, 0.2f, 2.7f);
                k.Roof(tile, Gold, 0, 7.4f, 0.2f, 10.8f, 4.4f, 2f, 6.4f, 0.65f, 0.36f, 7, 14, 5);
                k.Box(Gold, 0, 9.36f, 0.2f, 6.3f, 0.22f, 0.24f);
                foreach (int s in new[] { -1, 1 }) k.Lathe(Gold, s * 3.1f, 9.4f, 0.2f, 6, true, 0.2f, 0, 0.26f, 0.3f, 0.1f, 0.6f, 0f, 0.95f);
                k.Halo("#FFC98A", 0.36f, 0, 3.6f, -2.6f, 22f, 12f);
            }
        }

        /// <summary>A temple in the manner of Lungshan: glazed roofs with swallowtails and dragons, columns, lanterns, light behind the lattice.</summary>
        static void Temple(Kit k)
        {
            Look tile = ((Look)"#8E4A2C").To("#D88A42").Gloss(0.35f), jade = ((Look)"#2E8A72").Gloss(0.5f), red = "#A81F2C", stone = "#A79CA6";
            k.Box(stone.Shade(0.7f, 0.9f), 0, 0, 0, 12.4f, 0.6f, 5f);
            k.Box(((Look)"#7C1A26").With(Pat.Lattice, 0.42f, 0.44f, 0.95f), 0, 0.6f, 0.3f, 10f, 2.7f, 2.4f);
            for (int i = 0; i < 8; i++)
            {
                float x = -5f + i * 10f / 7;
                k.Cyl(i % 7 == 0 || i == 3 || i == 4 ? Gold : red.Gloss(0.4f), x, 0.6f, -1.7f, 0.17f, 2.6f, 8);
                k.Cyl(stone, x, 0.6f, -1.7f, 0.26f, 0.2f, 8);
            }
            k.Box(jade, 0, 2.95f, -1.7f, 10.6f, 0.28f, 0.34f); k.Box(Gold, 0, 3.22f, -1.75f, 10.8f, 0.1f, 0.4f);
            for (int i = 0; i < 9; i++) Lantern(k, -4.6f + i * 1.15f, 2.55f, -2.2f, 0.72f, false);
            k.Roof(tile, jade, 0, 3.5f, 0, 12.6f, 5.4f, 1.9f, 12.6f, 0.4f, 0.34f, 7, 18, 5);
            SwallowTail(k, Gold, 0, 5.5f, 0, 13f, 1.1f, 0.16f);
            SwallowTail(k, jade, 0, 5.75f, 0, 12.4f, 1.1f, 0.12f);
            k.Box(((Look)"#7C1A26").With(Pat.Lattice, 0.42f, 0.44f, 0.95f), 0, 5.5f, 0.3f, 5f, 1.4f, 1.6f);
            k.Box(Gold, 0, 6.85f, 0.2f, 5.5f, 0.14f, 2f);
            k.Roof(tile, jade, 0, 7f, 0.2f, 7.4f, 3.4f, 1.5f, 7.4f, 0.4f, 0.34f, 6, 14, 5);
            SwallowTail(k, Gold, 0, 8.6f, 0.2f, 7.8f, 1.1f, 0.15f);
            // two dragons facing the pearl
            foreach (int s in new[] { -1, 1 })
            {
                var d = new Vector3[10];
                for (int i = 0; i < 10; i++) { float t = i / 9f; d[i] = new Vector3(s * (3f - t * 2.4f), 8.9f + 0.26f * Mathf.Sin(t * 11f) + t * 0.55f, 0.2f); }
                k.Tube(jade.Glow(0.15f), 0.07f, 0.15f, 5, d);
                k.Ball(jade, s * 0.55f, 9.6f, 0.15f, 0.26f, 0.2f, 0.2f, 7, 5);
            }
            k.Ball(((Look)"#FFC46A").Glow(1.2f), 0, 9.5f, 0.2f, 0.24f, 0, 0, 8, 5);
            k.Halo("#FFB070", 0.4f, 0, 2.4f, -2.8f, 17f, 7f);
        }

        /// <summary>The cable car to the tea hills: glass cabins that glide up the slope.</summary>
        static void Gondola(Kit k, Vector3 a, Vector3 b)
        {
            Vector3 d = b - a;
            for (int i = 0; i <= 3; i++)
            {
                Vector3 q = Vector3.Lerp(a, b, i / 3f);
                k.Lathe("#8E8CA8", q.x, 0, q.z + 0.3f, 6, false, 0.3f, 0, 0.14f, q.y);
                k.Box("#8E8CA8", q.x, q.y - 0.1f, q.z + 0.2f, 0.3f, 0.2f, 1.2f);
            }
            k.Bar("#B8B4CC", a, b, 0.05f);
            const int n = 7;
            var c = k.Moving("Cabins", 0, 0, 0);
            for (int i = 0; i < n; i++)
            {
                Vector3 q = a + d * (i / (float)n);
                using (c.At(q.x, q.y, q.z))
                {
                    c.Box("#B8B4CC", 0, -0.6f, 0, 0.05f, 0.6f, 0.05f);
                    c.Body(((Look)"#D8CDE0").Gloss(0.4f), Kit.RoundRect(1.02f, 0.92f, 0.22f, 2), -1.6f, -1.3f);
                    c.Body(((Look)"#FFE6BC").Glow(0.85f), Kit.RoundRect(0.98f, 0.88f, 0.22f, 2), -1.3f, -0.86f);
                    c.Body(PaleGold, Kit.RoundRect(1.06f, 0.96f, 0.22f, 2), -0.86f, -0.72f, 1, 0.8f);
                }
            }
            c.Bake(false);
            var m = c.root.gameObject.AddComponent<Conveyor>(); m.gap = d / n; m.period = 14f;
        }

        /// <summary>The footbridge beside the Raohe night market: one sweeping arch, its lights running from rose to gold.</summary>
        static void RainbowBridge(Kit k, float w)
        {
            Look white = "#E4D8E6";
            Vector3 Deck(float t) => new Vector3((t - 0.5f) * w, 0.75f + 1.1f * Mathf.Sin(t * Mathf.PI), 0);
            Vector3 Arch(float t) => new Vector3((t - 0.5f) * w * 0.96f, 0.2f + 4.6f * Mathf.Sin(t * Mathf.PI), 0);
            const int n = 28;
            for (int i = 0; i < n; i++)
            {
                float t0 = i / (float)n, t1 = (i + 1f) / n;
                Look lamp = ((Look)Color.Lerp(Hex("#FF8FB4"), Hex("#FFD98A"), Mathf.PingPong(t0 * 2, 1))).Glow(1f);
                k.Bar(white, Deck(t0), Deck(t1), 0.26f, 1.5f);
                k.Bar(lamp, Deck(t0) + new Vector3(0, 0.14f, -0.8f), Deck(t1) + new Vector3(0, 0.14f, -0.8f), 0.07f);
                foreach (float z in new[] { -0.7f, 0.7f }) k.Bar(((Look)"#B8303E").Gloss(0.4f), Arch(t0) + Vector3.forward * z, Arch(t1) + Vector3.forward * z, 0.24f);
                k.Bar(lamp, Arch(t0) + new Vector3(0, 0.14f, -0.84f), Arch(t1) + new Vector3(0, 0.14f, -0.84f), 0.06f);
                if (i % 2 == 0 && i > 1) k.Bar(white, Deck(t0) + Vector3.back * 0.7f, new Vector3(Deck(t0).x, Arch(t0).y, -0.7f), 0.045f);
            }
            foreach (int s in new[] { -1, 1 }) k.Box("#8A7E98", s * w * 0.49f, 0, 0, 1.4f, 0.9f, 2.4f);
            k.Halo("#FFA8A8", 0.24f, 0, 2.4f, -1.4f, w * 1.3f, 8f);
        }

        /// <summary>A covered pleasure boat with a roof of tiles and a row of lanterns.</summary>
        static void RiverBoat(Kit k)
        {
            var b = k.Moving("RiverBoat", 0, 0, 0);
            Hull(b, ((Look)"#5A2A26").To("#8A4034"), 7f, 0.7f, 1.8f, 0.5f, 0.5f, Gold);
            b.Box(((Look)"#7C1A26").With(Pat.Lattice, 0.36f, 0.4f, 0.95f), 0, 0.75f, 0, 4.2f, 0.95f, 1.2f);
            b.Roof(((Look)"#B8772E").To("#EBBE62").Gloss(0.4f), Gold, 0, 1.75f, 0, 5.2f, 2.1f, 0.7f, 3.6f, 0.3f, 0.26f, 4, 10, 4);
            for (int i = 0; i < 6; i++) Lantern(b, -2.1f + i * 0.84f, 1.5f, -0.95f, 0.5f, false);
            b.Halo("#FFB878", 0.36f, 0, 1.3f, -1.3f, 9f, 3.4f);
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(-6f, 0, 0); d.period = 100f; d.bob = 0.04f;
        }

        // ------------------------------------------------------------------ the night market

        static readonly string[] stallNames = { "雞排", "珍珠奶茶", "臭豆腐", "蚵仔煎", "小籠包", "滷味", "大腸包小腸", "刈包" };

        public static IEnumerator MidTaipei(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            Paving(k, w, "#6E6274", "#43384C", "#C9A25E");
            // trading houses behind the stalls, with gaps for the river and Taipei 101
            foreach (var (x, hw, kind) in new[] { (-29.8f, 6.6f, 0), (-23f, 6.6f, 1), (15.6f, 6.6f, 2), (22.4f, 6.6f, 0), (29.2f, 6.6f, 1) }) { DihuaHouse(k, r, x, 4.6f, hw, kind); yield return null; }
            int n = 0;
            for (float x = -w / 2 + 2; x < w / 2 - 6; x += 7.2f, n++)
            {
                yield return null;
                if (n == 4) { NightMarketGate(k, x + 1.5f); x += 3f; continue; }
                Stall(k, r, x, n);
                if (n % 2 != 0) continue;
                yield return null;
                var g1 = ModelFactory.BuildGuest(p, 500 + n * 7, out _, out _, true);          // visitors in front of the stall
                g1.localPosition = new Vector3(x - 0.7f, 0, -0.9f); g1.localEulerAngles = new Vector3(0, -80, 0);
                yield return null;
                var g2 = ModelFactory.BuildGuest(p, 911 + n * 17, out _, out _, true);
                g2.localPosition = new Vector3(x + 0.9f, 0, -1.1f); g2.localEulerAngles = new Vector3(0, -100, 0);
            }
            // lanterns strung over the whole street, and fairy lights behind them
            Look cord = "#3A2A34";
            float[] posts = { -30.4f, -23.2f, -16f, -8.8f, 1.4f, 8.6f, 15.8f, 23f, 32.3f, 41.6f };      // beside the stalls, so no sign is hidden
            for (int j = 0; j + 1 < posts.Length; j++)
            {
                float x = posts[j], gap = posts[j + 1] - x;
                Vector3 a = new Vector3(x, 6.25f, -0.6f), b = new Vector3(x + gap, 6.25f, -0.6f);
                k.Tube(cord, 0.022f, 4, Kit.Hang(a, b, 0.6f, 12));
                int many = Mathf.RoundToInt(gap / 1.6f);
                for (int i = 0; i < many; i++)
                {
                    float t = (i + 0.5f) / many, y = 6.25f - 0.6f * 4 * t * (1 - t) - 0.52f, lx = x + t * gap;
                    Lantern(k, lx, y, -0.6f, 1.02f);
                    k.Halo("#FF7A48", 0.36f, lx, y, -0.2f, 2f, 2f);
                    k.Halo("#FFD08A", 0.7f, lx, y - 0.04f, -1.02f, 0.5f, 0.62f);
                }
                k.Lathe(Lacquer, x, 0, -0.6f, 8, true, 0.2f, 0, 0.2f, 0.3f, 0.11f, 0.4f, 0.09f, 6.2f);
                foreach (float y in new[] { 0.42f, 2.2f, 5.9f }) k.Lathe(Gold, x, y, -0.6f, 8, false, 0.13f, 0, 0.13f, 0.12f);
                k.Lathe(PaleGold, x, 6.2f, -0.6f, 8, true, 0.14f, 0, 0.16f, 0.1f, 0.05f, 0.24f, 0f, 0.5f);
                Vector3 c = new Vector3(x, 5.2f, 2.1f), d = new Vector3(x + gap, 5.2f, 2.1f);
                var line = Kit.Hang(c, d, 0.5f, Mathf.RoundToInt(gap / 0.7f));
                k.Tube(cord, 0.016f, 3, line);
                foreach (var q in line) k.Bulb(Champagne, q.x, q.y - 0.07f, q.z, 0.07f);
                yield return null;
            }
            yield return k.Baking(true, 0.22f);
        }

        /// <summary>A market stall of polished wood and brass with a scalloped awning, its dishes under glass.</summary>
        static void Stall(Kit k, System.Random r, float x, int n)
        {
            string name = stallNames[n % stallNames.Length];
            Look wood = (n % 3 == 0 ? ((Look)"#5A2A26").To("#7C4034") : n % 3 == 1 ? ((Look)"#3E4A44").To("#56685E") : ((Look)"#6A4630").To("#8E6242")).Gloss(0.4f);
            Look cloth = Pick(r, (Look)"#A81E36", (Look)"#B8763A", (Look)"#2E6E62", (Look)"#7A2A56");
            using (k.At(x, 0, 0.8f))
            {
                k.Box(((Look)"#2A2030"), 0, 0, 0.05f, 3.3f, 0.12f, 1.4f);
                k.Box(wood, 0, 0.12f, 0, 3.4f, 0.9f, 1.5f);
                for (int i = 0; i < 4; i++)
                {
                    float px = -1.26f + i * 0.84f;
                    k.Box(Gold, px, 0.22f, -0.76f, 0.7f, 0.66f, 0.03f);
                    k.Box(wood.Shade(1.2f, 1.2f), px, 0.26f, -0.78f, 0.62f, 0.58f, 0.03f);
                }
                k.Box(((Look)"#E8DCCB").Gloss(0.5f), 0, 1.02f, 0, 3.64f, 0.09f, 1.74f);
                k.Box(Gold, 0, 0.98f, 0, 3.6f, 0.05f, 1.7f);
                Dishes(k, r, name);
                foreach (float px in new[] { -1.66f, 1.66f })
                {
                    k.Lathe(Gold, px, 1.1f, -0.72f, 7, true, 0.075f, 0, 0.05f, 0.08f, 0.036f, 0.2f, 0.036f, 1.5f);
                    k.Box(wood, px, 1.1f, 0.62f, 0.09f, 2f, 0.09f);
                }
                k.Box(wood.Shade(0.8f, 0.9f), 0, 1.1f, 0.68f, 3.3f, 1.7f, 0.08f);                              // back wall, lit by the lamps
                k.Panel(((Look)"#C98A4A").To("#FFDCA0").Glow(0.7f), 0, 1.2f, 0.62f, 3.1f, 1.4f);
                Awning(k, cloth, true, 0, 3.02f, 0.62f, 3.9f, 0.52f, 2.0f, 9);
                for (int i = 0; i < 3; i++) Pendant(k, -1.05f + i * 1.05f, 2.24f, -0.5f, 0.35f, 0.72f, Gold);
                // the sign: ink on lit paper in a gilded frame
                Sign(k, name, 0, 3.52f, 0.2f, 2.9f, 0.74f, ((Look)"#F6D9A0").To("#FFF0CF").Glow(0.85f), "#5A1220", name.Length > 3 ? 4.1f : 5.4f, Gold);
                foreach (int s in new[] { -1, 1 }) Lantern(k, s * 1.78f, 2.0f, -1.5f, 0.62f);
                k.Halo("#FFE0A8", 0.26f, 0, 3.52f, 0.5f, 5.4f, 2.6f);
                k.Halo("#FFC873", 0.24f, 0, 1.75f, -0.3f, 4.6f, 2f);
                k.Pool("#FFBE6E", 0.5f, 0, -2.2f, 7.4f, 4.6f);
            }
        }

        static void Dishes(Kit k, System.Random r, string name)
        {
            const float y = 1.11f, z = -0.52f;
            if (name == "珍珠奶茶")
            {
                for (int i = 0; i < 8; i++)
                {
                    float x = -1.4f + i * 0.4f; Look tea = i % 3 == 1 ? ((Look)"#8FB27A").To("#D9E8BE") : i % 3 == 2 ? ((Look)"#B4707A").To("#F2C4C4") : ((Look)"#9A6238").To("#E8C89A");
                    k.Lathe(tea.Gloss(0.6f), x, y, z, 9, false, 0.1f, 0, 0.135f, 0.3f);
                    for (int j = 0; j < 4; j++) k.Ball("#2A1810", x - 0.07f + j * 0.045f, y + 0.045f, z - 0.1f, 0.026f, 0, 0, 5, 3);
                    k.Lathe(((Look)"#FFFFFF").Gloss(0.6f), x, y + 0.3f, z, 9, true, 0.145f, 0, 0.12f, 0.05f, 0.05f, 0.08f);
                    k.Bar(Pick(r, (Look)"#D8485E", (Look)"#EBCB86", (Look)"#4E9A8A"), new Vector3(x, y + 0.3f, z), new Vector3(x + 0.05f, y + 0.58f, z), 0.035f);
                }
                return;
            }
            // brass trays with golden, red and green dishes
            for (int i = 0; i < 4; i++)
            {
                float x = -1.2f + i * 0.8f;
                k.Lathe(Gold, x, y, z, 12, false, 0.3f, 0, 0.35f, 0.05f);
                Look food = (i % 4) switch { 0 => ((Look)"#A85A22").To("#F0B050"), 1 => ((Look)"#8E2A1E").To("#D8603A"), 2 => ((Look)"#4E7A38").To("#A8C86A"), _ => ((Look)"#C08A4E").To("#FBE3B4") };
                for (int j = 0; j < 6; j++) { float a = j * Mathf.PI / 3; k.Ball(food, x + Mathf.Cos(a) * 0.17f, y + 0.09f, z + Mathf.Sin(a) * 0.17f, 0.105f, 0.08f, 0.1f, 6, 4); }
                k.Ball(food.Shade(1.1f, 1.1f), x, y + 0.18f, z, 0.12f, 0.09f, 0.11f, 7, 4);
            }
            if (name == "雞排" || name == "滷味")
                for (int i = 0; i < 3; i++) { float x = -0.8f + i * 0.8f; k.Lathe(((Look)"#B87E3A").To("#E2B26A").With(Pat.Lattice, 0.09f, 0.09f, 0.02f), x, y, 0.1f, 12, false, 0.3f, 0, 0.3f, 0.2f); }
        }

        /// <summary>A trading house of Dihua Street: brick arcade with lit rooms behind it, carved upper floor and gable.</summary>
        static void DihuaHouse(Kit k, System.Random r, float x, float z, float w, int kind)
        {
            Look brick = (kind == 1 ? ((Look)"#8A6A6E").To("#A88486") : ((Look)"#8E3E38").To("#A8524A")).With(Pat.Bricks, 0.42f, 0.17f, 0.75f);
            Look stone = ((Look)"#C9B8AE").Gloss(0.15f);
            using (k.At(x, 0, z))
            {
                k.Box(brick, 0, 0, 1.9f, w, 3.6f, 1.6f);
                k.Panel(((Look)"#D8903E").To("#FFDCA0").Glow(0.75f), 0, 0.1f, 1.06f, w - 0.5f, 3.2f);
                k.Panel(((Look)"#6A2A1E").With(Pat.Lattice, 0.36f, 0.4f, 0.9f), 0, 0.1f, 1.03f, w * 0.42f, 2.6f);
                float bay = w / 3;
                for (int i = -1; i <= 1; i++) k.ArchWall(brick, i * bay, 0, 0.2f, bay, 3.5f, 0.4f, bay * 0.72f, 1.95f, 8);
                for (int i = 0; i < 4; i++)
                {
                    float px = Mathf.Clamp(-w / 2 + i * bay, -w / 2 + 0.2f, w / 2 - 0.2f);
                    k.Box(stone, px, 0, -0.04f, 0.4f, 0.5f, 0.5f);
                    k.Box(stone, px, 1.86f, -0.03f, 0.42f, 0.16f, 0.46f);
                }
                k.Box(stone, 0, 3.5f, 0.9f, w + 0.12f, 0.16f, 2.1f);
                for (int i = -1; i <= 1; i++) Lantern(k, i * bay, 2.62f, -0.2f, 0.74f);
                GrandFloor(k, r, w, 3.66f, 0.02f, 1.8f, 3, brick, stone, kind == 1, kind == 2 ? 1 : 2, 0.7f);
                k.Halo("#FFB468", 0.32f, 0, 1.6f, -0.3f, 8f, 4f);
            }
        }

        /// <summary>The gate of the night market: lacquered columns, glazed roofs in three steps and the board 夜市.</summary>
        static void NightMarketGate(Kit k, float x)
        {
            Look red = ((Look)"#8E1424").To("#B8242E").Gloss(0.6f), tile = ((Look)"#2C6A5A").To("#58A88C").Gloss(0.5f), jade = ((Look)"#1F6A68").Gloss(0.4f);
            using (k.At(x, 0, 0.4f))
            {
                foreach (int s in new[] { -1, 1 })
                {
                    k.Box(((Look)"#CFC3BC").Shade(0.8f), s * 2.6f, 0, 0, 1f, 0.5f, 1f);
                    k.Lathe(((Look)"#CFC3BC"), s * 2.6f, 0.5f, 0, 10, true, 0.46f, 0, 0.44f, 0.14f, 0.34f, 0.24f);
                    k.Cyl(red, s * 2.6f, 0.7f, 0, 0.29f, 4.6f, 14);
                    foreach (float y in new[] { 0.9f, 4.75f }) k.Lathe(Gold, s * 2.6f, y, 0, 14, false, 0.32f, 0, 0.32f, 0.2f);
                    // a gilded dragon winding up the column
                    var d = new Vector3[26];
                    for (int i = 0; i < 26; i++) { float t = i / 25f, a = t * 13f + (s > 0 ? 0 : 2f); d[i] = new Vector3(s * 2.6f + Mathf.Cos(a) * 0.35f, 1.2f + t * 3.4f, Mathf.Sin(a) * 0.35f); }
                    k.Tube(Gold, 0.05f, 0.085f, 5, d);
                    k.Bar(red, new Vector3(s * 2.6f, 4.9f, 0), new Vector3(s * 1.7f, 5.5f, 0), 0.16f);
                    Lantern(k, s * 1.75f, 4.55f, -0.35f, 1.1f);
                    k.Halo("#FF7A48", 0.4f, s * 1.75f, 4.55f, -0.8f, 2.6f, 2.6f);
                }
                k.Box(jade, 0, 5.25f, 0, 6.2f, 0.34f, 0.46f); k.Box(Gold, 0, 5.6f, 0, 6.4f, 0.09f, 0.54f);
                Sign(k, "夜市", 0, 6.36f, -0.2f, 3.4f, 1.12f, ((Look)"#7E1022").To("#A81C30").Glow(0.2f), "#FFE09A", 9f, Gold);
                foreach (int s in new[] { -1, 1 })
                {
                    k.Box(red.With(Pat.Lattice, 0.24f, 0.24f, 0.9f), s * 2.45f, 5.7f, 0, 1.3f, 0.7f, 0.3f);
                    k.Roof(tile, Gold, s * 2.6f, 6.5f, 0, 2.6f, 1.7f, 0.7f, 1.7f, 0.34f, 0.17f, 5, 10, 4);
                    k.Lathe(PaleGold, s * 2.6f, 7.2f, 0, 8, true, 0.12f, 0, 0.16f, 0.12f, 0.05f, 0.26f, 0f, 0.5f);
                }
                k.Box(red, 0, 7f, 0, 4.2f, 0.22f, 0.5f);
                k.Roof(tile, Gold, 0, 7.3f, 0, 5.4f, 2.2f, 0.95f, 3.8f, 0.46f, 0.18f, 6, 16, 5);
                SwallowTail(k, Gold, 0, 8.26f, 0, 4.1f, 0.35f, 0.08f, 10);
                k.Ball(((Look)"#FFC46A").Glow(1.2f), 0, 8.56f, 0, 0.17f, 0, 0, 8, 5);
                for (int i = 0; i < 19; i++) k.Bulb(Champagne, -2.43f + i * 0.27f, 7.2f, -1.14f, 0.05f);
                k.Halo("#FFC25A", 0.3f, 0, 6.4f, 0.8f, 12f, 7f);
                k.Pool("#FFBE6E", 0.42f, 0, -1.6f, 9f, 5f);
            }
        }

        // ------------------------------------------------------------------ the near pavement: parked scooters

        public static IEnumerator FrontTaipei(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            NearPaving(k, w, "#8C7E90", "#4E4258", "#C9A25E");
            Look[] paint = { "#8E1C34", "#E9DFD0", "#2E6E68", "#2C3A6E", "#C79A4E", "#B8607A" };
            for (float x = -w / 2 + 1; x < w / 2; x += 1.1f)
                if (r.NextDouble() >= 0.35)
                {
                    using (k.At(x, 0.05f, -0.2f, -90f + Rf(r, -4f, 4f), 0.86f)) ParkedScooter(k, Pick(r, paint).Gloss(0.8f));
                    yield return null;
                }
            yield return k.Baking(true, 0.15f, 0.4f);
        }

        /// <summary>A classic scooter; its nose points along +x.</summary>
        static void ParkedScooter(Kit k, Look paint)
        {
            Look chrome = ((Look)"#DAD8E2").Metal(0.8f), leather = ((Look)"#4A2E2A").Gloss(0.35f);
            float Bow(float u, float p) => Mathf.Pow(Mathf.Clamp01(1 - Mathf.Pow(Mathf.Abs(2 * u - 1), p)), 0.5f);
            foreach (float wx in new[] { -0.44f, 0.5f })
                foreach (int s in new[] { 0, 180 })
                    using (k.At(wx, 0.2f, 0, s)) Wheel(k, 0, 0, 0, 0.2f, 0.12f, chrome);
            Loft(k, paint, 10, 6, -0.74f, 0.08f, u => 0.24f, u => 0.34f + 0.3f * Bow(u, 4), u => 0.08f + 0.13f * Bow(u, 3), 0.6f);
            Loft(k, leather, 8, 5, -0.68f, 0.06f, u => 0.6f, u => 0.64f + 0.09f * Bow(u, 4), u => 0.13f, 0.6f);
            k.Box(((Look)"#2A2630"), 0.2f, 0.22f, 0, 0.4f, 0.05f, 0.3f);
            k.Slab(paint, new Vector3(0.44f, 0.54f, 0), new Vector3(0.06f, 0.66f, 0.38f), new Vector3(0, 0, 14));
            k.Slab(chrome, new Vector3(0.36f, 0.88f, 0), new Vector3(0.05f, 0.04f, 0.4f), new Vector3(0, 0, 14));
            Loft(k, paint, 6, 5, 0.3f, 0.72f, u => 0.28f, u => 0.3f + 0.14f * Bow(u, 3), u => 0.09f, 0.7f);
            k.Ball(paint, 0.34f, 0.96f, 0, 0.12f, 0.1f, 0.14f, 8, 5);
            k.Tube(chrome, 0.018f, 5, new Vector3(0.24f, 1f, -0.32f), new Vector3(0.33f, 0.98f, 0), new Vector3(0.24f, 1f, 0.32f));
            foreach (int s in new[] { -1, 1 })
            {
                k.Bar("#2A2630", new Vector3(0.25f, 1f, s * 0.22f), new Vector3(0.22f, 1f, s * 0.36f), 0.05f);
                k.Bar(chrome, new Vector3(0.3f, 0.99f, s * 0.2f), new Vector3(0.28f, 1.16f, s * 0.26f), 0.016f);
                k.Ball(chrome, 0.27f, 1.18f, s * 0.27f, 0.02f, 0.05f, 0.055f, 7, 4);
            }
            k.Ball(((Look)"#E8303A").Glow(0.6f), -0.75f, 0.46f, 0, 0.03f, 0.045f, 0.08f, 7, 4);
            k.Box(((Look)"#F2ECE0"), -0.75f, 0.26f, 0, 0.02f, 0.12f, 0.18f);
        }
    }
}
