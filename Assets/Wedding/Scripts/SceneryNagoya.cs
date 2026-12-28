using System.Collections;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Nagoya in cherry-blossom time: the castle above its moat, MIRAI TOWER and Oasis 21, the towers at the station; along the road
    /// cherry trees, a torii, tea houses and stone lanterns.
    /// </summary>
    public static partial class Scenery
    {
        static readonly Look[] ngGlass = { ((Look)"#5F8FC4").To("#86B4DE"), ((Look)"#7286C0").To("#9DB0E0"), ((Look)"#5F9DB8").To("#8CC4D6") };
        static readonly Look[] ngStone = { "#EFDFCB", "#D9CDE0", "#E6C9B4", "#C6CEE6", "#F3E9DC", "#D8B9B4" };
        static readonly string[] ngLight = { "#F6E3BC", "#FFFFFF" };
        static readonly Look sakuraA = ((Look)"#EE93B0").To("#FFDCE7"), sakuraB = ((Look)"#F4A9C0").To("#FFF0F5");

        public static IEnumerator FarNagoya(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            k.haze = 0.62f;
            Ridge(k, ((Look)"#8FA6C6").To("#A9BEDA"), w, 34f, 8f, 14f, 1.2f, 2);
            k.haze = 0.36f;
            Ridge(k, ((Look)"#7FAE98").To("#A8CDB0"), w, 24f, 2.5f, 6.5f, 2.9f, 3);
            yield return null;

            float Sky(float x) => 7.4f + 1.8f * Mathf.Sin(x * 0.0698f + 0.4f) + 1.1f * Mathf.Sin(x * 0.2443f);
            k.haze = 0.36f;
            yield return Row(k, r, -w / 2, w / 2 - 2, 15f, x => Sky(x) * 1.25f, ngGlass, ngStone, ngLight, 0.3f, 0.6f, new[] { -42f, 12f });
            k.haze = 0.06f;
            yield return Row(k, r, -w / 2, w / 2 - 2, 4f, x => Sky(x + 15f) * 0.72f, ngGlass, ngStone, ngLight, 0.3f, 1.8f, new[] { -39f, -18f, -14f, 46f });
            k.haze = 0.06f;
            using (k.At(-27f, 0, 12f, 0, 0.84f)) StationTowers(k);
            yield return null;
            using (k.At(-13.8f, 0, 10f, 0, 0.84f)) SpiralTowers(k);
            k.haze = 0;
            yield return null;
            using (k.At(20f, 0, -3f)) MiraiTower(k);
            yield return null;
            using (k.At(30.8f, 0, -6f, 0, 1.3f)) Oasis21(k);
            yield return null;
            using (k.At(41f, 0, -1f))
            {
                k.Box(((Look)"#E9E2DA").With(Pat.Windows, 0.7f, 0.9f, 0.4f), 0, 0, 0, 7.4f, 8f, 4.6f);
                k.Box(((Look)"#E9E2DA").With(Pat.Arches, 1.05f, 1.7f, 0.9f), 0, 0, -0.2f, 7.8f, 1.7f, 4.8f);
                k.Box(PaleGold, 0, 8f, 0, 7.7f, 0.2f, 4.9f);
                FerrisWheel(k, 0.6f, 3f, -3.4f, 3.6f, 24, 12, ((Look)"#FFF6F4").Gloss(0.4f), new[] { "#E8577E", "#F6C7D4", "#E9C77E" }, ((Look)"#F4B6C6").Gloss(0.6f), "#FFFFFF");
            }
            k.haze = 0;
            yield return null;
            using (k.At(0, 0, -5.5f, 0, 0.94f)) yield return NagoyaCastle(k);

            // ---- the castle park: moat, pines, cherry trees, a lawn with ribbons of flowers
            Look wall = ((Look)"#9C9288").To("#C9BFB0").With(Pat.Bricks, 1f, 0.42f, 0.55f), pine = ((Look)"#2F6152").To("#6BA57F");
            k.Ground(((Look)"#8FC48F").With(Pat.Leaves, 0.7f, 0.5f, 0.4f), -w / 2, w / 2, -52f, 12f, 0.008f);
            Water(k, "#5E9CBC", 46f, -18.6f, -14.6f, 0.1f, 0.02f, 3);
            k.Box(wall, 0, 0, -14.4f, 46f, 0.9f, 0.7f);
            k.Box("#D9D0C2", 0, 0, -18.8f, 46f, 0.14f, 0.4f);
            foreach (float x in new[] { -19f, -15.4f, 14.8f, 17.6f }) { Pine(k, r, x, -12.4f, 1.15f, pine); yield return null; }
            yield return Grove(k, r, -14f, -6.4f, -13.2f, 1.7f, 1.05f, sakuraA, sakuraB);
            yield return Grove(k, r, 7f, 13.4f, -13.2f, 1.7f, 1.05f, sakuraA, sakuraB);
            yield return Grove(k, r, -w / 2 + 1, -23f, -10f, 2.4f, 1.35f, sakuraA, sakuraB, ((Look)"#5E9E78").To("#A5D09A"), sakuraA);
            yield return Grove(k, r, 23f, w / 2 - 1.5f, -12f, 2.4f, 1.35f, sakuraA, sakuraB, ((Look)"#5E9E78").To("#A5D09A"), sakuraB);
            FlowerField(k, w, -27f, 2.6f, 5f, "#E886A8", "#FFD6E4", 0.3f);
            yield return null;
            FlowerField(k, w, -39f, 3.4f, 6f, "#C9A0D6", "#F6E2F2", 2.6f);
            yield return k.Baking(false);
        }

        /// <summary>A winding ribbon of flowers across a lawn, seamless at the ends of the strip.</summary>
        static void FlowerField(Kit k, float w, float z, float swing, float depth, string low, string high, float turn)
        {
            float a = 4 * Mathf.PI / w;
            k.Grid(((Look)low).To(high).With(Pat.Leaves, 0.6f, 0.5f, 0.55f), 90, 4, (u, v) =>
            {
                float x = (u - 0.5f) * w, c = z + swing * Mathf.Sin(x * a + turn) + 0.8f * Mathf.Sin(x * a * 2 + turn * 2);
                return new Vector3(x, 0.02f + 0.75f * Mathf.Sin(v * Mathf.PI) * (0.7f + 0.3f * Mathf.Sin(x * a * 5 + turn)), c + (v - 0.5f) * depth * (1.1f + 0.5f * Mathf.Sin(x * a * 3 + turn)));
            }, 1, 1, true, (u, v) => new Vector2(u * w / 0.6f, v * depth / 0.5f));
        }

        /// <summary>A garden pine: bent trunk, its needles in flat clouds.</summary>
        static void Pine(Kit k, System.Random r, float x, float z, float s, Look leaf)
        {
            using (k.At(x, 0, z, 0, s))
            {
                float b = Rf(r, -0.5f, 0.5f);
                k.Tube(((Look)"#5E4438").To("#8A6852"), 0.2f, 0.09f, 6, new Vector3(0, 0, 0), new Vector3(b * 0.5f, 0.9f, 0), new Vector3(-b * 0.4f, 1.9f, 0), new Vector3(b * 0.3f, 2.9f, 0));
                foreach (var (dx, y, q) in new[] { (-1f, 1.7f, 0.95f), (0.9f, 2.15f, 0.9f), (-0.5f, 2.75f, 0.85f), (0.25f, 3.35f, 0.75f) })
                    k.Blob(leaf.With(Pat.Leaves, 0.22f, 0.2f, 0.7f), new Vector3(dx + b * 0.2f, y, 0), new Vector3(q, q * 0.36f, q * 0.7f), 2, 0.1f, dx + x, new Vector3(dx, y - 0.3f, 0.3f));
            }
        }

        // ------------------------------------------------------------------ castle roofs

        /// <summary>Roof around a storey: rises in a curve from the eaves (w × d) to the wall of the next storey (w2 × d2), corners swept up.</summary>
        static void SkirtRoof(Kit k, Look tiles, Look trim, float y, float w, float d, float w2, float d2, float h, float lift, float tile, int rows)
        {
            float Y(float t, float v) => y + h * (0.5f * v + 0.5f * v * v) + lift * Mathf.Pow(Mathf.Abs(t), 3.2f) * (1 - v) * (1 - v);
            Vector3 Front(float u, float v) { float t = 2 * u - 1; return new Vector3(t * Mathf.Lerp(w, w2, v) / 2, Y(t, v), -Mathf.Lerp(d, d2, v) / 2); }
            Look l = tiles.With(Pat.Tiles, tile, 1);
            k.Grid(l, 14, 3, Front, 1, 1, true, (u, v) => new Vector2((2 * u - 1) * Mathf.Lerp(w, w2, v) / 2 / tile + 100, v * rows));
            foreach (int s in new[] { -1, 1 })
            {
                k.Grid(l, 2, 3, (u, v) => { float t = (2 * u - 1) * s; return new Vector3(s * Mathf.Lerp(w, w2, v) / 2, Y(1, v), t * Mathf.Lerp(d, d2, v) / 2); }, 1, 1, true, (u, v) => new Vector2((2 * u - 1) * d / 2 / tile + 100, v * rows));
                k.Tube(tiles.Shade(1.1f, 1.1f), tile * 0.3f, 5, Front(s < 0 ? 0 : 1, 1), Front(s < 0 ? 0 : 1, 0.66f), Front(s < 0 ? 0 : 1, 0.33f), Front(s < 0 ? 0 : 1, 0));
            }
            k.Grid(trim, 14, 1, (u, v) => Front(u, 0) + Vector3.down * (0.15f * (1 - v)), 1, 1, false);
            k.Grid(trim.Shade(0.62f, 0.5f), 14, 1, (u, v) => Front(u, 0) + new Vector3(0, -0.15f, 0.9f * (1 - v)), 1, 1, false);
        }

        /// <summary>Triangular gable on a roof, facing the road: curved slopes, white bargeboards, a gilded pendant. round = the undulating karahafu.</summary>
        static void Dormer(Kit k, Look tiles, Look trim, Look wall, float x, float y, float z, float w, float h, float depth, bool round = false)
        {
            float H(float v) => round ? h * Mathf.SmoothStep(0, 1, v) : h * (0.62f * v + 0.38f * v * v);
            foreach (int s in new[] { -1, 1 })
            {
                k.Grid(tiles.With(Pat.Tiles, 1, 1), 1, 6, (u, v) => new Vector3(x + s * w / 2 * (1 - v), y + H(v), s < 0 ? z + depth * (1 - u) : z + depth * u), depth / 0.26f, 5);
                var edge = new Vector3[7];
                for (int i = 0; i <= 6; i++) edge[i] = new Vector3(x + s * w / 2 * (1 - i / 6f), y + H(i / 6f) + 0.02f, z);
                k.Tube(trim, 0.085f, 5, edge);
            }
            var xy = new float[26];
            for (int i = 0; i < 13; i++) { float t = i / 6f - 1; xy[2 * i] = t * w / 2 * 0.94f; xy[2 * i + 1] = H(1 - Mathf.Abs(t)) * 0.94f; }
            // start at the middle of the foot, so the whole outline can be seen from the first point
            var fan = new float[28]; fan[0] = 0; fan[1] = 0;
            System.Array.Copy(xy, 0, fan, 2, 26);
            k.Plate(wall, x, y, z + 0.14f, 0, fan);
            k.Disc(Gold, x, y + h * 0.62f, z + 0.02f, h * 0.13f, 8);
        }

        /// <summary>
        /// Nagoya Castle: a curved base of great stones, five white storeys under roofs of green copper with gables on every level, the golden
        /// shachihoko on the ridge, and the small keep beside it.
        /// </summary>
        static IEnumerator NagoyaCastle(Kit k)
        {
            Look stone = ((Look)"#8E857C").To("#C4BAAC").With(Pat.Bricks, 1.05f, 0.55f, 0.5f), plaster = ((Look)"#EFEAE4").To("#FFFDF8"), copper = ((Look)"#3F8A78").To("#86C6B0").Gloss(0.4f), trim = "#FBF8F2";
            void Base(float w, float d, float h)
            {
                float[] y = { 0, 0.28f, 0.6f, 1f }, s = { 1.3f, 1.15f, 1.06f, 1.01f };
                for (int i = 0; i < 3; i++) k.Body(stone, Kit.Rect(w, d), y[i] * h, y[i + 1] * h, s[i], s[i + 1]);
            }
            void Storey(float w, float d, float y, float h)
            {
                k.Box(plaster, 0, y, 0, w, h, d);
                k.Box("#4E5A62", 0, y + 0.02f, 0, w + 0.04f, 0.16f, d + 0.04f);
                int n = Mathf.RoundToInt(w / 0.92f);
                for (int i = 0; i < n; i++) k.Panel(((Look)"#3E4A5A").To("#6A7C90").Gloss(0.8f), -w / 2 + (i + 0.5f) * w / n, y + h * 0.36f, -d / 2 - 0.02f, 0.34f, h * 0.4f);
            }
            const float D = 0.8f;
            Base(12f, 10f, 3.8f);
            float[] width = { 10.8f, 9.4f, 8f, 6.5f, 5f };
            float top = 3.8f;
            for (int i = 0; i < 5; i++)
            {
                float w = width[i], h = i == 4 ? 1.75f : 1.5f, d = w * D;
                Storey(w, d, top, h);
                top += h;
                if (i == 4) break;
                SkirtRoof(k, copper, trim, top, w + 2f, d + 2f, width[i + 1], width[i + 1] * D, 1f, 0.38f, 0.26f, 5);
                float zf = -d / 2 - 0.86f;
                if (i == 0) foreach (int s in new[] { -1, 1 }) Dormer(k, copper, trim, plaster, s * 2.7f, top + 0.1f, zf, 3.5f, 1.6f, 1.6f);
                if (i == 1) Dormer(k, copper, trim, plaster, 0, top + 0.1f, zf, 4.6f, 1.9f, 1.8f);
                if (i == 2) Dormer(k, copper, trim, plaster, 0, top + 0.12f, zf, 3.4f, 1f, 1.5f, true);
                if (i == 3) Dormer(k, copper, trim, plaster, 0, top + 0.1f, zf, 2.6f, 1.15f, 1.2f);
                top += 0.92f;
                yield return null;
            }
            k.Roof(copper, trim, 0, top, 0, width[4] + 2.2f, width[4] * D + 2.2f, 2.5f, width[4] * 0.8f, 0.45f, 0.26f, 7, 14, 5);
            k.Box(copper.Shade(1.05f, 1.1f), 0, top + 2.42f, 0, width[4] * 0.82f, 0.28f, 0.34f);
            foreach (int s in new[] { -1, 1 })
            {
                // golden shachihoko: head down on the ridge, tail in the air
                float x = s * width[4] * 0.38f, y = top + 2.66f; Look gold = ((Look)"#E0A93C").To("#FFE08A").Metal(0.7f).Glow(0.3f);
                k.Tube(gold, 0.24f, 0.07f, 7, new Vector3(x + s * 0.12f, y, 0), new Vector3(x + s * 0.24f, y + 0.34f, 0), new Vector3(x + s * 0.16f, y + 0.72f, 0), new Vector3(x - s * 0.08f, y + 1f, 0));
                k.Ball(gold, x + s * 0.06f, y + 0.02f, -0.05f, 0.27f, 0.2f, 0.24f, 8, 5);
                k.Bar(gold, new Vector3(x - s * 0.06f, y + 0.98f, 0), new Vector3(x - s * 0.42f, y + 1.22f, 0), 0.16f, 0.07f);
                k.Bar(gold, new Vector3(x - s * 0.06f, y + 0.98f, 0), new Vector3(x + s * 0.2f, y + 1.36f, 0), 0.16f, 0.07f);
            }
            yield return null;
            // the small keep and the passage between them
            using (k.At(-12.6f, 0, 1.2f))
            {
                Base(7f, 6f, 2.8f);
                Storey(6f, 5f, 2.8f, 1.35f);
                SkirtRoof(k, copper, trim, 4.15f, 7.8f, 6.8f, 4.5f, 3.8f, 0.95f, 0.34f, 0.26f, 5);
                Dormer(k, copper, trim, plaster, 0, 4.26f, -3.3f, 2.6f, 1.2f, 1.4f);
                Storey(4.5f, 3.8f, 5.05f, 1.4f);
                k.Roof(copper, trim, 0, 6.45f, 0, 6.5f, 5.8f, 2f, 3.4f, 0.42f, 0.26f, 6, 12, 5);
            }
            k.Box(stone, -7.4f, 0, 1f, 5f, 2.9f, 3f);
            k.Box(plaster, -7.4f, 2.9f, 1f, 5f, 0.9f, 2.4f);
            k.Gable(copper.With(Pat.Tiles, 0.26f, 0.3f), plaster, -7.4f, 3.8f, 1f, 5f, 2.8f, 0.7f, 0.3f);
        }

        // ------------------------------------------------------------------ the modern city

        /// <summary>MIRAI TOWER (180 m, 1954): four curved legs tied by arches, a lattice shaft, the observation deck at 90 m, the balcony at 100 m, the mast.</summary>
        static void MiraiTower(Kit k)
        {
            Look steel = ((Look)"#D6D3DC").Gloss(0.45f), brace = ((Look)"#B7B6C6").Gloss(0.3f), stone = "#EDE6DC", glass = ((Look)"#5A7090").To("#8AA4C2").Gloss(0.95f);
            const float u = 22f / 180f, yJoin = 30 * u, yDeck = 90 * u, yBalcony = 100 * u, yTop = 140 * u, foot = 3.5f, join = 1.15f, deck = 0.72f;
            for (int i = 0; i < 4; i++)
            {
                Vector3 before = Corner(foot, 0, i);
                for (int n = 1; n <= 7; n++)
                {
                    float q = n / 7f;
                    Vector3 now = Corner(Mathf.Lerp(foot, join, 1 - (1 - q) * (1 - q)), yJoin * q, i);
                    k.Bar(steel, before, now, 0.32f);
                    if (n > 1 && i < 2) k.Bar(brace, new Vector3(-before.x, before.y, before.z), now, 0.1f);
                    before = now;
                }
                k.Box(stone, Corner(foot, 0, i).x, 0, Corner(foot, 0, i).z, 1f, 0.5f, 1f);
            }
            k.Arc(steel, 0, 0.4f, -foot + 0.25f, 2.35f, 2.65f, 0.2f, 0, 180, 18);
            k.Box(steel, 0, yJoin, 0, join * 2 + 1f, 0.2f, join * 2 + 1f);
            k.Box(glass, 0, yJoin + 0.2f, 0, join * 2 + 0.7f, 0.5f, join * 2 + 0.7f);
            k.Box(PaleGold, 0, yJoin + 0.7f, 0, join * 2 + 0.9f, 0.1f, join * 2 + 0.9f);
            Lattice(k, yJoin + 0.8f, yDeck - 0.5f, join, deck, 6, 0.17f, steel, brace);
            const float dw = deck * 2 + 1.6f;
            k.Body(steel, Kit.Rect(dw, dw), yDeck - 0.8f, yDeck - 0.45f, 0.62f, 1f);
            k.Box(glass, 0, yDeck - 0.45f, 0, dw, 0.95f, dw);
            for (int i = 0; i <= 6; i++) k.Box(steel, -dw / 2 + i * dw / 6, yDeck - 0.45f, -dw / 2, 0.07f, 0.95f, 0.06f);
            k.Box(PaleGold, 0, yDeck + 0.5f, 0, dw + 0.24f, 0.16f, dw + 0.24f);
            k.Box(((Look)"#E9E6EE").With(Pat.Lattice, 0.2f, 0.2f, 0.05f), 0, yBalcony, 0, dw - 0.3f, 0.7f, dw - 0.3f);
            Lattice(k, yBalcony + 0.7f, yTop, deck * 0.9f, 0.32f, 5, 0.13f, steel, brace);
            k.Box(steel, 0, yTop, 0, 0.5f, 1.8f, 0.5f);
            k.Cyl(steel, 0, yTop + 1.8f, 0, 0.12f, 22f - yTop - 1.8f, 6, 0.04f);
            k.Ball(((Look)"#F2606E").Glow(0.8f), 0, 22f, 0, 0.17f, 0, 0, 7, 5);
        }

        /// <summary>Oasis 21, the "spaceship Aqua": an oval roof of glass filled with water, floating over the green on slanted columns.</summary>
        static void Oasis21(Kit k)
        {
            Look white = ((Look)"#F7F4F2").Gloss(0.4f);
            using (k.At(Vector3.zero, Vector3.zero, new Vector3(1, 1, 0.6f)))
            {
                k.Lathe(((Look)"#7FBE92").To("#A9D8A4").With(Pat.Leaves, 0.5f, 0.4f, 0.4f), 0, 0, 0, 28, true, 7.4f, 0, 6.6f, 0.34f, 4.4f, 0.6f);
                k.Lathe(((Look)"#5C6C8C").Gloss(0.6f), 0, 0.35f, 0, 24, false, 3.9f, 0, 3.9f, 0.3f);
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                    k.Bar(white, d * 2.8f + Vector3.up * 0.4f, d * 4.5f + Vector3.up * 2.1f, 0.15f);
                }
                k.Lathe(((Look)"#A9D4E8").Gloss(1f), 0, 2.05f, 0, 32, true, 4.6f, 0, 5.5f, 0.2f, 5.7f, 0.42f);
                k.Lathe(white, 0, 2.46f, 0, 32, false, 5.78f, 0, 5.78f, 0.1f);
                k.Lathe(((Look)"#6FC3E2").To("#A8E2F2").Gloss(0.9f), 0, 2.5f, 0, 32, false, 4.7f, 0, 4.7f, 0.1f);
                for (int i = 0; i < 30; i++) { float a = i * Mathf.PI / 15; k.Bulb(((Look)"#FFF3D0").Glow(0.8f), Mathf.Cos(a) * 5.4f, 2.72f, Mathf.Sin(a) * 5.4f, 0.1f); }
            }
        }

        /// <summary>
        /// The towers at Nagoya Station: JR Central Towers (offices and the round hotel) on the station building, Midland Square with its
        /// sloping crown, the slim curved Lucent Tower, and the Dai Nagoya Building with its famous name.
        /// </summary>
        static void StationTowers(Kit k)
        {
            const float u = 22f / 180f;
            Look stone = "#EDE4DA", glassA = ((Look)"#4F82BC").To("#86B2E0"), glassB = ((Look)"#8FAED2").To("#C4D8EC"), band = ((Look)"#FFFFFF").Gloss(0.4f);
            k.Box(stone.With(Pat.Bands, 0.8f, 0.9f, 0.5f), 0, 0, 0, 17.4f, 7.2f, 7f);
            k.Box(stone.With(Pat.Arches, 1.4f, 2.4f, 0.9f), 0, 0, -0.3f, 17.8f, 2.4f, 7f);
            k.Box(PaleGold, 0, 7.2f, 0, 17.7f, 0.22f, 7.3f);
            float office = 245f * u, hotel = 226f * u;
            var plan = Kit.RoundRect(5.2f, 4.8f, 1f, 1);
            using (k.At(3.7f, 0, 0))
            {
                k.Body(glassA.With(Pat.Piers, 0.44f, 0.6f, 0.5f), plan, 7.4f, office);
                for (float y = 11f; y < office - 1; y += 4.4f) k.Body(band, plan, y, y + 0.16f, 1.012f, 1.012f);
                k.Body(PaleGold, plan, office, office + 0.3f, 1.03f, 1.03f);
                k.Body(glassA.Shade(0.8f), plan, office + 0.3f, office + 1.2f, 0.7f, 0.66f);
            }
            k.Lathe(glassB.With(Pat.Bands, 0.7f, 0.62f, 0.4f), -3.7f, 7.4f, 0, 22, false, 2.45f, 0, 2.45f, hotel - 7.4f);
            k.Lathe(PaleGold, -3.7f, hotel, 0, 22, false, 2.55f, 0, 2.55f, 0.26f);
            k.Lathe(glassB.Shade(0.86f), -3.7f, hotel + 0.26f, 0, 18, false, 1.9f, 0, 1.8f, 0.7f);
            using (k.At(13.4f, 0, 2.5f))
            {
                float top = 247f * u;
                k.Plate(((Look)"#4A6CAC").To("#86A6DA").With(Pat.Glass, 0.44f, 0.6f, 0.4f), 0, 0, 0, 4f, -2.3f, 0, -2.3f, top - 2.8f, 2.2f, top, 2.3f, 0);
                k.Bar(PaleGold, new Vector3(-2.3f, top - 2.8f, -2.04f), new Vector3(2.2f, top, -2.04f), 0.18f);
                foreach (float x in new[] { -0.8f, 0.8f }) k.Box(band, x, 0, -2.03f, 0.1f, top - 2f, 0.05f);
            }
            using (k.At(-13.4f, 0, 3f))
            {
                k.Grid(((Look)"#62AEB8").To("#A6DAD8").With(Pat.Glass, 1, 1, 0.3f), 12, 10, (a, v) => { float t = a * 2 - 1; return new Vector3(t * 1.7f * (1 - 0.12f * v), v * 180f * u, -1.5f * Mathf.Sqrt(1 - t * t * 0.96f)); }, 10, 34);
                k.Ball(band, 0, 180f * u, 0, 1.5f, 0.5f, 1.4f, 14, 6);
            }
            using (k.At(9f, 0, -5.4f))
            {
                float top = 175f * u;
                k.Box(((Look)"#5E90CC").To("#96C0EA").With(Pat.Glass, 0.5f, 0.6f, 0.4f), 0, 0, 0, 5.6f, top, 3.6f);
                k.Box(PaleGold, 0, top, 0, 5.8f, 0.24f, 3.8f);
                k.Box(stone, 0, 0, -0.2f, 5.9f, 4.5f, 3.8f);
                k.Box(PaleGold, 0, 4.5f, -0.2f, 6f, 0.12f, 3.9f);
                k.Text("大名古屋ビルヂング", Hex("#4A3A44"), 0, 3.8f, -2.2f, 3.2f);
            }
        }

        /// <summary>Mode Gakuen Spiral Towers (170 m): three wings of glass that wind upwards around the core.</summary>
        static void SpiralTowers(Kit k)
        {
            const float H = 170f * 22f / 180f, twist = 2.7f;
            float R(float v) => 2.9f * Mathf.Lerp(1f, 0.4f, Mathf.Pow(v, 1.5f));
            Vector3 P(float a, float v) { float q = R(v) * (0.76f + 0.24f * Mathf.Cos(3 * (a - v * twist))); return new Vector3(Mathf.Cos(a) * q, v * H, Mathf.Sin(a) * q); }
            k.Grid(((Look)"#4C80BC").To("#A2CCEE").With(Pat.Glass, 1, 1, 0.3f), 34, 26, (u, v) => P(Mathf.PI * (1 + u), v), 20, 38);
            Look rib = ((Look)"#FFFFFF").Gloss(0.4f);
            for (int j = 0; j < 3; j++)
            {
                var line = new Vector3[25];
                for (int i = 0; i <= 24; i++) { float v = i / 24f; line[i] = P(v * twist + j * 2 * Mathf.PI / 3, v) * 1f; line[i].x *= 1.02f; line[i].z *= 1.02f; }
                k.Tube(rib, 0.14f, 0.07f, 5, line);
            }
            k.Cyl(rib, 0, H - 0.2f, 0, 0.1f, 2.6f, 5, 0.03f);
        }

        // ------------------------------------------------------------------ along the road

        public static IEnumerator MidNagoya(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            // a stone path along the kerb, then the garden
            Paving(k, w, "#E9E1DA", "#B9AEA8", "#D8B874", Pat.Slabs, 1.2f, -6f, -1.6f);
            k.Ground(((Look)"#9CCB8C").With(Pat.Leaves, 0.34f, 0.24f, 0.5f), -w / 2, w / 2, -1.6f, 9f, 0.012f);
            k.Box("#D3CAC0", 0, 0, -1.6f, w, 0.1f, 0.16f);
            int n = 0;
            for (float x = -w / 2; x < w / 2; x += 8f, n++)
            {
                Sakura(k, r, x, Mathf.Abs(x - 4f) < 1 ? 2.9f : Rf(r, 0.3f, 1.8f), Rf(r, 0.98f, 1.12f));      // the tree at the torii stands behind it
                if (n % 3 == 1) StoneLantern(k, x + 4f, -1.1f, 1.05f);
                else if (n % 3 == 2) VendingMachine(k, x + 4f, -0.8f);
                yield return null;
            }
            TeaHouse(k, r, -8f, 3.6f, "#7A1C34");
            yield return null;
            TeaHouse(k, r, 16f, 3.6f, "#2E3F6E");
            yield return null;
            Parasol(k, -32f, 0.2f);
            Torii(k, 2.5f, -0.6f);
            yield return null;
            // clipped azaleas between the trees
            foreach (float x in new[] { -25.6f, -17.8f, -2f, 10.4f, 21.6f, 26.4f, 34f }) Hedge(k, r, ((Look)"#4E8A5E").To("#E98AAE"), x, 0, 2.4f, 3.2f, 0.75f, 0.9f);
            yield return null;
            Petals(k, r, -w / 2, w / 2, -5.6f, 1.5f, 170, 0.075f, 0.03f, "#FFC4D6", "#FFE6EE", "#F6A8C0");
            yield return k.Baking(true, 0.16f);
        }

        /// <summary>Petals lying on the ground.</summary>
        static void Petals(Kit k, System.Random r, float x0, float x1, float z0, float z1, int n, float size, float y, params string[] colours)
        {
            for (int i = 0; i < n; i++)
            {
                float x = Rf(r, x0 + size, x1 - size), z = Rf(r, z0, z1), a = Rf(r, 0, 6.28f), s = size * Rf(r, 0.7f, 1.3f);
                Vector3 e = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * s, f = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)) * s * 0.6f, c = new Vector3(x, y, z);
                k.Quad(colours[i % colours.Length], c - e, c + f, c + e, c - f);
            }
        }

        /// <summary>A cherry tree in full bloom: spreading boughs under clouds of blossom.</summary>
        static void Sakura(Kit k, System.Random r, float x, float z, float s)
        {
            using (k.At(x, 0, z, 0, s))
            {
                Look bark = ((Look)"#4E3832").To("#7E5E52");
                float lean = Rf(r, -0.25f, 0.25f), turn = Rf(r, 0, 6f);
                Vector3 fork = new Vector3(lean * 0.6f, 1.45f, 0), heart = new Vector3(lean, 3.1f, 0.2f);
                k.Tube(bark, 0.25f, 0.15f, 7, new Vector3(0, -0.02f, 0), new Vector3(-lean * 0.3f, 0.7f, 0), fork);
                k.Cyl(bark.Shade(0.85f, 1), 0, 0, 0, 0.4f, 0.26f, 7, 0.22f);
                for (int i = 0; i < 11; i++)
                {
                    // 0-5 the wide lower ring on its boughs, 6-9 the upper one, 10 the top
                    float a = turn + (i < 6 ? i * Mathf.PI / 3 : i * Mathf.PI / 2), ring = i < 6 ? 1.55f : i < 10 ? 0.85f : 0;
                    var c = new Vector3(lean + Mathf.Cos(a) * ring, (i < 6 ? 2.95f : i < 10 ? 3.75f : 4.3f) + Rf(r, -0.14f, 0.16f), Mathf.Sin(a) * ring * 0.55f);
                    float q = (i < 6 ? 0.84f : 0.86f) * Rf(r, 0.9f, 1.12f);
                    if (i < 6) k.Tube(bark, 0.1f, 0.035f, 5, fork + Vector3.down * 0.1f, Vector3.Lerp(fork, c, 0.5f) + Vector3.up * 0.12f, c);
                    var size = new Vector3(q * 1.12f, q * 0.76f, q * 0.86f);
                    Look bloom = (i % 2 == 0 ? sakuraA : sakuraB).Shade(0.62f + 0.095f * c.y, 0.7f + 0.075f * c.y);
                    k.Blob(bloom.With(Pat.Leaves, 0.24f, 0.21f, 0.6f), c, size, 2, 0.09f, i * 1.7f + x, heart);
                    k.Tufts(((Look)"#F7A9C2").To("#FFF6F9"), c, size, 16, 0.085f, r);
                    if (i >= 10) continue;
                    float b = a + Rf(r, 0.3f, 0.7f), q2 = Rf(r, 0.3f, 0.44f);
                    var c2 = new Vector3(lean + Mathf.Cos(b) * (ring + 0.62f), c.y + Rf(r, -0.32f, 0.42f), Mathf.Sin(b) * (ring + 0.5f) * 0.6f);
                    k.Blob(bloom.Shade(1.04f, 1.04f).With(Pat.Leaves, 0.24f, 0.21f, 0.6f), c2, new Vector3(q2, q2 * 0.8f, q2 * 0.8f), 1, 0.12f, i * 2.3f + x, heart);
                    k.Tufts(((Look)"#F7A9C2").To("#FFF6F9"), c2, new Vector3(q2, q2 * 0.8f, q2 * 0.8f), 7, 0.08f, r);
                }
            }
        }

        /// <summary>A Kasuga lantern of granite, lit inside.</summary>
        static void StoneLantern(Kit k, float x, float z, float s)
        {
            Look g = ((Look)"#A39C96").To("#CFC8BF");
            using (k.At(x, 0, z, 0, s))
            {
                k.Lathe(g, 0, 0, 0, 6, false, 0.56f, 0, 0.56f, 0.14f, 0.4f, 0.24f, 0.3f, 0.34f);
                k.Lathe(g, 0, 0.32f, 0, 10, true, 0.2f, 0, 0.16f, 0.3f, 0.2f, 0.48f, 0.16f, 0.66f, 0.2f, 0.98f);
                k.Lathe(g, 0, 1.28f, 0, 6, false, 0.24f, 0, 0.5f, 0.16f, 0.5f, 0.26f);
                k.Lathe(((Look)"#FFDFA6").Glow(0.9f), 0, 1.54f, 0, 6, false, 0.28f, 0, 0.28f, 0.42f);
                for (int i = 0; i < 6; i++) { float a = (i * 60 - 90) * Mathf.Deg2Rad; k.Box(g, Mathf.Cos(a) * 0.3f, 1.54f, Mathf.Sin(a) * 0.3f, 0.11f, 0.42f, 0.11f); }
                k.Lathe(g.Shade(1, 1.05f), 0, 1.96f, 0, 6, false, 0.34f, 0, 0.74f, 0.05f, 0.7f, 0.15f, 0.4f, 0.32f, 0.14f, 0.46f);
                for (int i = 0; i < 6; i++) { float a = (i * 60 - 90) * Mathf.Deg2Rad; k.Ball(g, Mathf.Cos(a) * 0.72f, 2.1f, Mathf.Sin(a) * 0.72f, 0.08f, 0.1f, 0.08f, 6, 4); }
                k.Lathe(g, 0, 2.42f, 0, 8, true, 0.08f, 0, 0.15f, 0.1f, 0.13f, 0.2f, 0f, 0.38f);
            }
        }

        /// <summary>A vending machine in a frame of dark cedar, its bottles behind lit glass.</summary>
        static void VendingMachine(Kit k, float x, float z)
        {
            Look cedar = ((Look)"#4E3428").To("#6E4C3A").Gloss(0.3f);
            using (k.At(x, 0, z))
            {
                k.Box("#C9C0B6", 0, 0, 0, 1.6f, 0.1f, 1.1f);
                k.Box(cedar, 0, 0.1f, 0, 1.36f, 2.1f, 0.86f);
                k.Box(PaleGold, 0, 0.92f, -0.42f, 1.14f, 1.12f, 0.06f);
                k.Panel(((Look)"#E8F1F6").To("#FFFDF4").Glow(0.75f), 0, 0.97f, -0.46f, 1.04f, 1.02f);
                string[] drink = { "#B8263E", "#2F7A5E", "#E3B04A", "#35518E", "#D98AA2", "#F2EDE4" };
                for (int row = 0; row < 3; row++)
                {
                    k.Box("#CBB899", 0, 1f + row * 0.33f, -0.48f, 1.02f, 0.03f, 0.06f);
                    for (int i = 0; i < 6; i++) k.Lathe(((Look)drink[(i + row * 2) % 6]).Gloss(0.6f), -0.42f + i * 0.168f, 1.03f + row * 0.33f, -0.49f, 7, true, 0.05f, 0, 0.055f, 0.15f, 0.025f, 0.2f, 0.025f, 0.24f);
                }
                k.Box(((Look)"#2A2028").Gloss(0.5f), -0.1f, 0.3f, -0.44f, 0.8f, 0.26f, 0.03f);
                k.Box(PaleGold, 0.46f, 0.56f, -0.44f, 0.16f, 0.26f, 0.04f);
                k.Gable(((Look)"#5E667A").To("#8C95A8").With(Pat.Tiles, 0.16f, 0.2f), cedar, 0, 2.2f, 0, 1.36f, 0.9f, 0.34f, 0.16f);
            }
        }

        /// <summary>A tea house: cedar lattice, white plaster, tiled roofs, a cloth over the door and paper lanterns.</summary>
        static void TeaHouse(Kit k, System.Random r, float x, float z, Look cloth)
        {
            Look cedar = ((Look)"#4A3026").To("#6E4A38").Gloss(0.2f), plaster = ((Look)"#EFE6D8").To("#FCF7EE"), tile = ((Look)"#4E586E").To("#8E99AE").Gloss(0.35f), edge = ((Look)"#5E687E").Gloss(0.3f);
            using (k.At(x, 0, z))
            {
                k.Box("#BDB3A8", 0, 0, -0.3f, 6.2f, 0.2f, 3.6f);
                k.Box(plaster, 0, 0.2f, 0.4f, 5.6f, 2.7f, 2.4f);
                const float zf = -0.82f;
                k.Panel(((Look)"#3A2620").To("#8A5A34").Glow(0.2f), 0, 0.2f, zf - 0.01f, 1.7f, 2.2f);
                foreach (int s in new[] { -1, 1 })
                {
                    k.Box(cedar, s * 1.86f, 0.2f, zf - 0.02f, 1.72f, 0.42f, 0.1f);
                    k.Panel(cedar.With(Pat.Lattice, 0.17f, 0.42f, 0.95f), s * 1.86f, 0.62f, zf - 0.03f, 1.66f, 1.7f);
                    k.Box(cedar, s * 1.86f, 2.3f, zf - 0.03f, 1.76f, 0.12f, 0.12f);
                    k.Box(cedar, s * 0.94f, 0.2f, zf - 0.05f, 0.15f, 2.4f, 0.16f);
                    k.Box(cedar, s * 2.74f, 0.2f, zf - 0.05f, 0.15f, 2.4f, 0.16f);
                    Lantern(k, s * 1.16f, 1.86f, zf - 0.5f, 0.62f, false, "#F6E2BE");
                }
                for (int i = 0; i < 4; i++) k.Panel(cloth.Shade(0.85f, 1.05f), -0.62f + i * 0.414f, 1.56f, zf - 0.22f, 0.39f, 0.82f);          // noren
                k.Box(cedar, 0, 2.36f, zf - 0.22f, 1.86f, 0.05f, 0.05f);
                k.Roof(tile, edge, 0, 2.5f, -0.5f, 6.6f, 2.2f, 0.75f, 6.6f, 0.08f, 0.24f, 5, 10, 3);
                k.Box(plaster, 0, 3f, 0.7f, 5.2f, 1f, 1.7f);
                k.Panel(((Look)"#E9DFCF").With(Pat.Piers, 0.16f, 1f, 0.1f), 0, 3.2f, -0.16f, 3.6f, 0.62f);
                k.Roof(tile, edge, 0, 3.96f, 0.7f, 6.4f, 3.2f, 1.35f, 6.4f, 0.14f, 0.24f, 7, 10, 4);
                k.Box(edge, 0, 5.24f, 0.7f, 6.5f, 0.2f, 0.26f);
                foreach (int s in new[] { -1, 1 }) k.Disc(edge.Shade(1.2f, 1.2f), s * 3.2f, 5.3f, 0.55f, 0.18f, 10);
                // a bench with red felt
                k.Box(cedar, -1.9f, 0.2f, -1.7f, 1.5f, 0.3f, 0.5f);
                k.Box(((Look)"#A81C34"), -1.9f, 0.48f, -1.7f, 1.6f, 0.06f, 0.62f);
            }
        }

        /// <summary>A bench with red felt under a great paper parasol.</summary>
        static void Parasol(Kit k, float x, float z)
        {
            using (k.At(x, 0, z))
            {
                k.Box(((Look)"#4A3026"), 0, 0, 0, 2.2f, 0.36f, 0.9f);
                k.Box(((Look)"#A81C34"), 0, 0.36f, 0, 2.4f, 0.07f, 1.05f);
                k.Cyl(((Look)"#3A2620").Gloss(0.4f), 1.3f, 0, 0.3f, 0.05f, 3f, 7);
                using (k.At(new Vector3(1.15f, 2.55f, 0.1f), new Vector3(-8, 0, 7)))
                {
                    k.Lathe(((Look)"#B01E36").To("#E0504E").With(Pat.Tiles, 0.42f, 50f), 0, 0, 0, 20, true, 1.85f, 0, 1.2f, 0.36f, 0.5f, 0.62f, 0.05f, 0.72f);
                    k.Lathe(PaleGold, 0, -0.03f, 0, 20, false, 1.88f, 0, 1.84f, 0.05f);
                    k.Ball(PaleGold, 0, 0.76f, 0, 0.08f, 0.12f, 0.08f, 7, 5);
                }
            }
        }

        /// <summary>A vermilion torii with a sacred rope and paper streamers.</summary>
        static void Torii(Kit k, float x, float z)
        {
            Look red = ((Look)"#C2331F").To("#E8553A").Gloss(0.45f), black = ((Look)"#2A2230").Gloss(0.5f), straw = ((Look)"#C9A868").To("#EFDDAE");
            using (k.At(x, 0, z))
            {
                foreach (int s in new[] { -1, 1 })
                {
                    k.Lathe("#C6BDB2", s * 2.1f, 0, 0, 12, false, 0.56f, 0, 0.56f, 0.16f, 0.46f, 0.26f);
                    k.Cyl(black, s * 2.1f, 0.2f, 0, 0.32f, 0.42f, 14);
                    using (k.At(new Vector3(s * 2.1f, 0.5f, 0), new Vector3(0, 0, s * 1.6f))) k.Cyl(red, 0, 0, 0, 0.27f, 5.2f, 14, 0.23f);
                    k.Box(PaleGold, s * 1.98f, 4.5f, -0.3f, 0.3f, 0.3f, 0.1f);
                    k.Box(red.Shade(0.8f), s * 2.35f, 4.5f, 0, 0.12f, 0.4f, 0.26f);
                }
                k.Box(red, 0, 4.48f, 0, 5.5f, 0.36f, 0.34f);
                System.Func<float, Vector3> Line(float y, float half) => u => new Vector3((2 * u - 1) * half, y + 0.34f * Mathf.Pow(Mathf.Abs(2 * u - 1), 2.6f), 0);
                Beam(k, red, 16, Line(5.5f, 3.4f), 0.36f, 0.42f);
                Beam(k, black, 16, Line(5.86f, 3.56f), 0.24f, 0.6f);
                Beam(k, PaleGold, 16, Line(5.83f, 3.5f), 0.04f, 0.5f);
                k.Box(red, 0, 4.84f, 0, 0.3f, 0.72f, 0.26f);
                k.Box(Gold, 0, 4.72f, -0.2f, 0.72f, 0.94f, 0.08f);
                k.Box(((Look)"#2A3A5E").Gloss(0.4f), 0, 4.8f, -0.25f, 0.54f, 0.78f, 0.04f);
                k.Tube(straw, 0.1f, 6, Kit.Hang(new Vector3(-1.9f, 4.3f, -0.2f), new Vector3(1.9f, 4.3f, -0.2f), 0.26f, 14));
                for (int i = 0; i < 5; i++)
                {
                    float t = (i + 0.5f) / 5, px = -1.9f + 3.8f * t, py = 4.22f - 0.26f * 4 * t * (1 - t);
                    for (int j = 0; j < 3; j++) k.Panel("#FFFDF6", px + (j % 2 == 0 ? -0.05f : 0.05f), py - 0.2f - j * 0.17f, -0.24f, 0.15f, 0.18f);
                }
            }
        }

        public static IEnumerator FrontNagoya(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            NearPaving(k, w, "#E9E1DC", "#B5A9AE", "#D8B874", Pat.Slabs, 1.2f);
            Look stone = ((Look)"#E6DED4").Gloss(0.2f);
            for (float x = -w / 2; x < w / 2; x += 8f)
            {
                // a planter of pale stone with roses, tulips and trailing leaves
                using (k.At(x + 2f, 0.05f, 0))
                {
                    k.Box(stone.Shade(0.8f, 0.95f), 0, 0, 0, 3.6f, 0.34f, 0.9f);
                    k.Box(stone.Shade(1.04f, 1.04f), 0, 0.34f, 0, 3.72f, 0.06f, 1.02f);
                    k.Box(Gold, 0, 0.16f, -0.46f, 3.3f, 0.03f, 0.03f);
                    k.Box("#5E4034", 0, 0.38f, 0, 3.4f, 0.05f, 0.76f);
                    for (int i = 0; i < 4; i++)
                        Blossoms(k, r, new Vector3(-1.32f + i * 0.88f, 0.46f, 0), new Vector3(0.52f, 0.24f, 0.36f), 13, 0.095f, ((Look)"#4E8A5E").To("#9CCB86"), i % 2 == 0 ? "#F28DAE" : "#C9A6EA", i % 2 == 0 ? "#FFC6D8" : "#E6D2F6", i % 2 == 0 ? "#E0688F" : "#FFF3E2");
                }
                yield return null;
            }
            Petals(k, r, -w / 2, w / 2, -2.6f, 0.7f, 90, 0.07f, 0.075f, "#FFC4D6", "#FFE6EE", "#F6A8C0");
            yield return k.Baking(true, 0.12f, 0.4f);
        }
    }
}
