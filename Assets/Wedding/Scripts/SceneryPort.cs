using System.Collections;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Garden Pier in the Port of Nagoya at night, where he proposed: the Port Building like a ship under sail, the icebreaker Fuji dressed with
    /// lights, the aquarium, the great wheel, the three cable-stayed Meiko Triton bridges; in front of them a marina and the pink heart on the pier.
    /// </summary>
    public static partial class Scenery
    {
        static readonly Look[] ptGlass = { ((Look)"#28356E").To("#212B5E"), ((Look)"#3A3470").To("#2C2A60"), ((Look)"#23446C").To("#1C385E") };
        static readonly Look[] ptStone = { "#8C80AC", "#A394B8", "#746A9C", "#B5A4BA" };
        static readonly string[] ptLight = { "#FFE0A6", "#FFE0A6", "#FFD0C8", "#D9C6FF" };
        static readonly Look ShipWhite = ((Look)"#FBF6F4").Gloss(0.35f), BrassRope = "#EDE3D2";

        public static IEnumerator FarPort(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            // ---- across the harbour: the Suzuka mountains, the low lights of the other shore
            k.haze = 0.42f;
            Ridge(k, ((Look)"#4A4488").To("#3A3878"), w, 46f, 4.5f, 10f, 0.6f, 2);
            k.haze = 0.4f;
            float Sky(float x) => 4.6f + 1.4f * Mathf.Sin(x * 0.0698f + 2f) + 0.8f * Mathf.Sin(x * 0.2443f);
            yield return Row(k, r, -w / 2, w / 2 - 2, 30f, x => Sky(x) * 1.2f, ptGlass, ptStone, ptLight, 0.42f, 1f);
            Water(k, "#1D3070", w, 2f, 26f, 0.6f, 0.011f, 9);
            yield return null;

            // ---- the three bridges, red, white and blue
            k.haze = 0.16f;
            const float tz = 22f, deck = 4f;
            Look road = ((Look)"#D9D0E2").Shade(0.8f, 1f);
            k.Box(road, 0, deck, tz, w, 0.42f, 1.4f);
            for (float x = -w / 2 + 1f; x < w / 2; x += 2f) k.Bulb(Champagne, x, deck + 0.62f, tz - 0.8f, 0.11f);
            for (float x = -w / 2 + 6; x < w / 2; x += 12f) k.Box(road.Shade(0.62f, 0.75f), x, 0, tz, 0.7f, deck, 0.7f);
            foreach (var (x, h, paint) in new[] { (-70f, 13.5f, "#C23A52"), (-50f, 13.5f, "#C23A52"), (-13f, 18f, "#F4EEF6"), (13f, 18f, "#F4EEF6"), (45f, 14f, "#5A7CD0"), (65f, 14f, "#5A7CD0") })
                using (k.At(x, 0, tz)) BridgeTower(k, h, deck, ((Look)paint).Shade(0.72f, 1.05f));
            yield return null;

            // ---- Garden Pier
            k.haze = 0.05f;
            yield return Row(k, r, 12f, 47f, 1f, x => 7f + 1.6f * Mathf.Sin(x * 0.4f), ptGlass, ptStone, ptLight, 0.5f, 1.2f);
            yield return Row(k, r, 74f, w / 2 - 2, 0f, x => 6.6f, ptGlass, ptStone, ptLight, 0.5f, 1.2f);
            yield return Row(k, r, -w / 2, -58f, 0f, x => 6.2f + 1.4f * Mathf.Sin(x * 0.3f), ptGlass, ptStone, ptLight, 0.5f, 1.4f);
            FerrisWheel(k, -27.5f, 0.6f, -3f, 8.4f, 42, 21, ((Look)"#F4F0F8").Gloss(0.4f), new[] { "#FFE0A6", "#FFC4D8", "#FFF4E2", "#D9C6FF" }, ((Look)"#F2E9F6").Glow(0.45f), "#E6C4FF");
            k.haze = 0;
            yield return null;
            using (k.At(-46f, 0.6f, -7f)) Aquarium(k);
            yield return null;
            using (k.At(2.5f, 0.6f, -8f)) PortBuilding(k);
            yield return null;
            foreach (var (x, tone, n) in new[] { (15.4f, "#9A5148", 5), (21.6f, "#A85E4E", 3), (27.8f, "#8E4A48", 1) }) using (k.At(x, 0.6f, -8.4f)) Warehouse(k, tone, n);
            yield return null;
            using (k.At(38f, 0.6f, -7.4f)) HarbourHotel(k);
            yield return null;
            foreach (float x in new[] { 52f, 61f, 70f }) using (k.At(x, 0.6f, -4f)) GantryCrane(k, x);
            yield return null;

            // ---- the quay: stone wall, lamps, palms and low hedges
            k.Box(((Look)"#8C80A4").Shade(0.55f, 1f).With(Pat.Bricks, 1.2f, 0.32f, 0.5f), 0, 0, -12.4f, w, 0.65f, 3f);
            k.Box(((Look)"#CFC4D2"), 0, 0.65f, -13.8f, w, 0.09f, 0.34f);
            for (float x = -w / 2 + 0.75f; x < w / 2; x += 1.5f) k.Bulb(Champagne, x, 1.2f, -13.7f, 0.085f);
            int n2 = 0;
            for (float x = -w / 2 + 2; x < w / 2 - 1; x += 4f, n2++)
            {
                if (x > -5f && x < 10f) continue;
                yield return null;
                if (n2 % 2 == 0) Palm(k, r, x, 0.65f, -12.6f, 0.95f);
                else k.Blob(((Look)"#2C4A62").To("#6888A0").With(Pat.Leaves, 0.42f, 0.36f, 0.6f), new Vector3(x, 1.15f, -12.6f), new Vector3(1.2f, 0.6f, 0.6f), 2, 0.15f, x, new Vector3(x, 0.6f, -12f));
            }

            // ---- the harbour and its ships
            Water(k, "#1D3378", w, -52f, -13.9f, 0.9f, 0.012f, 7);
            yield return null;
            using (k.At(-13f, 0, -21f)) Fuji(k);
            yield return null;
            using (k.At(33f, 0, -30f)) SailBoat(k, 5.6f, 7.2f, 0f);
            using (k.At(48f, 0, -24f)) SailBoat(k, 4.8f, 6f, 9f);
            using (k.At(-58f, 0, -27f)) SailBoat(k, 5.2f, 6.6f, 4f);
            k.Halo("#FFC9A8", 0.13f, 0, 1f, -4f, 170f, 12f);
            yield return k.Baking(false);
        }

        /// <summary>Tower of a cable-stayed bridge: two legs that join into one pylon, fans of lit cables.</summary>
        static void BridgeTower(Kit k, float h, float deck, Look paint)
        {
            float join = h * 0.6f;
            foreach (int s in new[] { -1, 1 })
            {
                k.Bar(paint, new Vector3(s * 1.5f, 0, 0), new Vector3(s * 1.7f, deck, 0), 0.46f);
                k.Bar(paint, new Vector3(s * 1.7f, deck, 0), new Vector3(s * 0.16f, join, 0), 0.4f);
            }
            k.Box(paint, 0, deck - 0.5f, 0, 3.6f, 0.36f, 0.6f);
            k.Box(paint, 0, join - 0.3f, 0, 0.62f, h - join + 0.3f, 0.5f);
            k.Box(Champagne, 0, h, 0, 0.4f, 0.16f, 0.4f);
            k.Ball(((Look)"#FF6A78").Glow(), 0, h + 0.42f, 0, 0.2f, 0, 0, 7, 5);
            Look cable = ((Look)"#FFEBC8").Glow(0.62f);
            for (int i = 0; i < 9; i++)
                foreach (int s in new[] { -1, 1 })
                    k.Bar(cable, new Vector3(0, h - 0.3f - i * (h - join - 0.6f) / 9f, -0.3f), new Vector3(s * (11.5f - i * 1.15f), deck + 0.42f, -0.5f), 0.045f);
            k.Halo("#FFE3BC", 0.14f, 0, h * 0.62f, -1f, 20f, h * 1.1f);
        }

        /// <summary>The Port Building: a ship's hull of glass decks, two white sails, the observation deck 53 m above the water and the mast at 63 m.</summary>
        static void PortBuilding(Kit k)
        {
            Look white = ShipWhite.Shade(0.86f, 1f), deckGlass = ((Look)"#EFE6EC").With(Pat.Bands, 0.7f, 1.12f, 0.95f), night = ((Look)"#33508E").To("#22376E");
            Vector2[] hull = { new Vector2(-7f, -3f), new Vector2(5.2f, -3f), new Vector2(7.4f, -1.6f), new Vector2(8.6f, 0), new Vector2(7.4f, 1.6f), new Vector2(5.2f, 3f), new Vector2(-7f, 3f) };
            for (int i = 0; i < 2; i++)
            {
                float y = i * 1.42f, s = 1 - i * 0.14f;
                k.Body(deckGlass, hull, y, y + 1.12f, s * 0.97f, s * 0.97f);
                k.Body(white, hull, y + 1.12f, y + 1.42f, s * 1.02f, s * 1.04f);
                k.Body(Champagne, hull, y + 1.08f, y + 1.13f, s, s);
            }
            // the shaft between the sails
            k.Box(night.With(Pat.Glass, 0.44f, 0.5f, 0.72f), 0, 2.8f, 0, 2.3f, 7.4f, 2.6f);
            foreach (int s in new[] { -1, 1 }) k.Box(white, s * 1.34f, 2.8f, -0.1f, 0.42f, 7.6f, 2.9f);
            // sails, lit from below
            Look sail = ((Look)"#FFF6EA").To("#CFC2E2").Glow(0.3f);
            Vector3 Right(float u, float v)
            {
                float y = Mathf.Lerp(2.9f, 10.2f, v), far = 1.5f + 4.6f * Mathf.Pow(1 - v, 0.72f);
                return new Vector3(Mathf.Lerp(1.5f, far, u), y - 0.5f * u * (1 - v), -1.5f - 0.75f * Mathf.Sin(u * Mathf.PI) * (1 - 0.6f * v));
            }
            Vector3 Left(float u, float v)
            {
                float y = Mathf.Lerp(2.9f, 9.4f, v), far = 1.5f + 3.1f * Mathf.Pow(1 - v, 0.72f);
                return new Vector3(-Mathf.Lerp(far, 1.5f, u), y - 0.4f * (1 - u) * (1 - v), -1.5f - 0.6f * Mathf.Sin(u * Mathf.PI) * (1 - 0.6f * v));
            }
            k.Grid(sail.With(Pat.Slabs, 1, 1, 0.52f), 10, 10, Right, 1, 7);
            k.Grid(sail.With(Pat.Slabs, 1, 1, 0.52f), 8, 10, Left, 1, 6);
            Vector3[] Edge(System.Func<float, float, Vector3> f, float u) { var e = new Vector3[11]; for (int i = 0; i <= 10; i++) e[i] = f(u, i / 10f); return e; }
            k.Tube(white, 0.09f, 5, Edge(Right, 1)); k.Tube(white, 0.09f, 5, Edge(Left, 0));
            // observation deck
            var top = Kit.RoundRect(5.2f, 4f, 0.8f, 2);
            k.Body(white.Shade(0.8f, 1f), top, 9.7f, 10.3f, 0.6f, 1f);
            k.Body(night.With(Pat.Glass, 0.52f, 1.05f, 0.98f), top, 10.3f, 11.35f);
            k.Body(white, top, 11.35f, 11.62f, 1.05f, 1.07f);
            k.Body(Champagne, top, 10.24f, 10.32f, 1.02f, 1.02f);
            k.Body(white.Shade(0.9f), top, 11.62f, 12.2f, 0.6f, 0.52f);
            k.Cyl(white, 0, 12.2f, 0, 0.12f, 3f, 6, 0.05f);
            k.Bar(white, new Vector3(-0.8f, 13.6f, 0), new Vector3(0.8f, 13.6f, 0), 0.08f);
            foreach (float x in new[] { -0.8f, 0.8f }) k.Bar(white, new Vector3(x, 13.6f, 0), new Vector3(0, 14.6f, 0), 0.04f);
            k.Ball(((Look)"#FF6A78").Glow(), 0, 15.3f, 0, 0.17f, 0, 0, 7, 5);
            k.Halo("#FFE2B4", 0.3f, 0, 10.8f, -2.6f, 11f, 6f);
            k.Halo("#FFD9B0", 0.22f, 0, 2.4f, -3.6f, 22f, 7f);
        }

        /// <summary>The aquarium: titanium dome, a roof like a wave, glass halls that glow in the blue of the tanks.</summary>
        static void Aquarium(Kit k)
        {
            Look white = ShipWhite.Shade(0.8f, 1f), titanium = ((Look)"#8E90B6").To("#C6C4DE").Metal(0.5f);
            k.Box(white, 0, 0, 0, 17f, 0.4f, 7f);
            k.Panel(((Look)"#2E7FC6").To("#8FE0F2").Glow(0.85f), 0, 0.4f, -3.1f, 15.6f, 1.9f);
            for (int i = 0; i <= 12; i++) k.Box(white, -7.8f + i * 1.3f, 0.4f, -3.2f, 0.2f, 1.9f, 0.3f);
            k.Box(white, 0, 2.3f, 0, 17f, 0.34f, 7.2f);
            k.Box(Champagne, 0, 2.28f, -3.62f, 16.8f, 0.05f, 0.05f);
            k.Lathe(titanium.With(Pat.Slabs, 0.8f, 0.7f, 0.42f), -3.4f, 2.6f, 0.2f, 22, true, 4.1f, 0, 3.9f, 0.9f, 3.2f, 1.8f, 2f, 2.5f, 0.6f, 2.86f, 0f, 2.9f);
            k.Grid(white.Gloss(0.4f), 16, 4, (u, v) => new Vector3(1.4f + u * 7f, 2.6f + 1.6f * Mathf.Sin(u * Mathf.PI) * Mathf.Sin((0.15f + v * 0.85f) * Mathf.PI / 2) + 0.5f * u * v, -3f + 4.4f * v));
            k.Halo("#7FD4FF", 0.3f, 0, 1.4f, -3.8f, 20f, 5f);
        }

        /// <summary>Brick warehouse of the old harbour with a stone-edged gable and arched windows, now shops and restaurants.</summary>
        static void Warehouse(Kit k, string brick, int seed)
        {
            Look wall = ((Look)brick).Shade(0.86f, 1f), trim = "#E6D8D6";
            const float w = 5.9f, h = 3.5f, top = 5.2f;
            k.Plate(wall.With(Pat.Bricks, 0.5f, 0.2f, 0.62f), 0, 0, 0, 3.4f, 0, 0, -w / 2, 0, -w / 2, h, 0, top, w / 2, h, w / 2, 0);
            k.Panel(wall.With(Pat.Arches, 0.98f, 1.6f, 0.95f, seed), 0, 0.12f, -1.73f, w * 0.94f, 1.6f);
            k.Panel(wall.With(Pat.Arches, 0.98f, 1.35f, 0.7f, seed + 9), 0, 1.98f, -1.73f, w * 0.94f, 1.35f);
            k.Box(trim, 0, 1.76f, -1.74f, w, 0.13f, 0.14f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Bar(trim, new Vector3(s * (w / 2 + 0.12f), h - 0.04f, -1.7f), new Vector3(0, top + 0.05f, -1.7f), 0.2f, 0.3f);
                k.Box(trim, s * (w / 2 - 0.1f), 0, -1.74f, 0.2f, h, 0.14f);
            }
            k.Disc(trim, 0, 4.2f, -1.74f, 0.5f, 16);
            k.Disc(((Look)"#FFD792").Glow(0.95f), 0, 4.2f, -1.76f, 0.37f, 16);
            k.Box(((Look)(seed == 3 ? "#7A1C34" : "#24406A")), 0, 1.36f, -2.05f, w * 0.72f, 0.26f, 0.6f);
            k.Halo("#FFCF92", 0.26f, 0, 1f, -2.4f, 7f, 3.4f);
        }

        /// <summary>A white hotel whose floors step back like the decks of a liner.</summary>
        static void HarbourHotel(Kit k)
        {
            Look white = ShipWhite.Shade(0.8f, 1f), rooms = ((Look)"#DCD0DE").With(Pat.Bands, 0.62f, 0.78f, 0.72f);
            for (int i = 0; i < 7; i++)
            {
                float half = 5f - i * 0.42f, x = i * 0.42f - 0.6f, y = 1.3f + i * 0.96f;
                var plan = Kit.RoundRect(half * 2, 4f, 1.6f, 3);
                using (k.At(x, 0, 0))
                {
                    k.Body(rooms, plan, y, y + 0.78f, 0.95f, 0.95f, true);
                    k.Body(white, plan, y + 0.78f, y + 0.96f, 1, 1, true);
                }
            }
            k.Box(((Look)"#E6DAE2").With(Pat.Arches, 1.05f, 1.3f, 0.98f), -0.6f, 0, 0, 10.4f, 1.3f, 4.2f);
            k.Box(Champagne, 1.9f, 8.08f, -1.2f, 4.4f, 0.07f, 0.05f);
            k.Cyl(white, 3f, 8f, 0, 0.09f, 2.6f, 5, 0.03f);
            k.Halo("#FFDDB0", 0.22f, 0, 3.4f, -2.6f, 16f, 10f);
        }

        /// <summary>Ship-to-shore crane, its boom raised for the night.</summary>
        static void GantryCrane(Kit k, float seed)
        {
            Look red = ((Look)"#A83A50").To("#D05A6A").Gloss(0.3f), white = ShipWhite.Shade(0.85f, 1f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Bar(red, new Vector3(s * 1.7f, 0, 0), new Vector3(s * 1.35f, 8f, 0), 0.34f);
                k.Bar(red, new Vector3(s * 1.35f, 8f, 0), new Vector3(0.6f, 11.6f, 0), 0.24f);
                k.Bar(red, new Vector3(s * 1.6f, 2.6f, 0), new Vector3(-s * 1.4f, 7.6f, 0), 0.14f);
            }
            k.Box(red, 0, 2.4f, 0, 3.6f, 0.3f, 0.5f);
            k.Bar(white, new Vector3(3.6f, 8f, -0.2f), new Vector3(-1.6f, 8f, -0.2f), 0.42f, 0.5f);
            Vector3 hinge = new Vector3(-1.6f, 8.05f, -0.2f), tip = new Vector3(-6.4f, 12f, -0.2f);
            k.Bar(white, hinge, tip, 0.36f, 0.5f);
            k.Bar(red, new Vector3(0.6f, 11.6f, -0.2f), Vector3.Lerp(hinge, tip, 0.86f), 0.08f);
            k.Bar(red, new Vector3(0.6f, 11.6f, -0.2f), Vector3.Lerp(hinge, tip, 0.45f), 0.08f);
            k.Bar(red, new Vector3(0.6f, 11.6f, -0.2f), new Vector3(3.5f, 8.3f, -0.2f), 0.08f);
            k.Box(white, 2.2f, 7f, -0.2f, 1.2f, 0.9f, 0.9f);
            for (int i = 0; i <= 6; i++) { var q = Vector3.Lerp(hinge, tip, i / 6f); k.Bulb(Champagne, q.x, q.y - 0.32f, -0.5f, 0.09f); }
            k.Ball(((Look)"#FF6A78").Glow(), tip.x, tip.y + 0.3f, tip.z, 0.15f, 0, 0, 7, 5);
            k.Ball(((Look)"#FF6A78").Glow(), 0.6f, 11.9f, 0, 0.15f, 0, 0, 7, 5);
        }

        /// <summary>A palm: slender ringed trunk, arching fronds, a little lamp at its foot.</summary>
        static void Palm(Kit k, System.Random r, float x, float y, float z, float s, Look? leaves = null, Look? bark = null)
        {
            using (k.At(x, y, z, 0, s))
            {
                float lean = Rf(r, -0.3f, 0.3f);
                Vector3 top = new Vector3(lean, 3f, 0);
                Look trunk = bark ?? ((Look)"#6A5468").To("#8E7480"), leaf = leaves ?? ((Look)"#2E5A68").To("#6FA08C");
                k.Tube(trunk, 0.14f, 0.085f, 7, Vector3.zero, new Vector3(lean * 0.25f, 1.1f, 0), new Vector3(lean * 0.6f, 2.1f, 0), top);
                k.Ball(trunk.Shade(0.8f, 0.9f), top.x, top.y - 0.03f, 0, 0.15f, 0.2f, 0.15f, 7, 5);
                for (int i = 0; i < 15; i++)
                {
                    // feathered fronds in two crowns: the upper ones stand, the lower ones hang
                    bool high = i % 2 == 0;
                    float a = i * 2.4f + lean * 3, cs = Mathf.Cos(a), sn = Mathf.Sin(a) * 0.6f, len = (high ? 1.5f : 1.4f) * Rf(r, 0.9f, 1.1f), rise = high ? 0.95f : 0.42f, drop = high ? 1.15f : 1.3f;
                    Vector3 P(float t) => top + new Vector3(cs * len * t, len * (rise * t - drop * t * t) + 0.08f, sn * len * t);
                    Look l = leaf.Shade(high ? 1 : 0.8f, high ? 1.05f : 0.9f);
                    foreach (int side in new[] { -1, 1 })
                    {
                        Vector3 off = new Vector3(-sn * 0.5f, 0, cs * 0.5f) * side + new Vector3(cs * 0.35f, -0.72f, sn * 0.35f);
                        for (int j = 0; j < 7; j++)
                        {
                            float t0 = 0.06f + j * 0.134f, t1 = t0 + 0.134f, w = 0.4f * Mathf.Pow(Mathf.Sin(Mathf.Clamp01(t1 * 0.86f + 0.12f) * Mathf.PI), 0.7f);
                            Vector3 p0 = P(t0), p1 = P(t1), q1 = P(Mathf.Min(1.04f, t1 + 0.05f)) + off * w, q0 = P(t0 + 0.05f) + off * w * 0.72f;
                            Look half = side < 0 ? l : l.Shade(0.82f, 0.86f);
                            if (Vector3.Cross(p0 - q0, q1 - q0).z < 0) k.Quad(half, q0, p0, p1, q1); else k.Quad(half, q1, p1, p0, q0);
                        }
                    }
                }
            }
        }

        /// <summary>The Antarctic icebreaker Fuji, moored for good as a museum: orange hull, white decks, dressed overall with lights.</summary>
        static void Fuji(Kit k)
        {
            var b = k.Moving("Fuji", 0, 0, 0);
            b.all = false;
            Look orange = ((Look)"#B8401F").To("#EE7A3C").Gloss(0.3f), white = ShipWhite.Shade(0.86f, 1f), cream = ((Look)"#EFE2DC").With(Pat.Bands, 0.56f, 0.9f, 0.92f);
            Hull(b, orange, 17f, 2.1f, 3.4f, 0.7f, 1.3f, white);
            b.Box(((Look)"#2A2440"), 0, 0, -0.1f, 15.2f, 0.2f, 3.1f);
            b.Box(cream, 1.6f, 2.1f, 0, 7.6f, 0.9f, 2.5f);
            b.Box(white, 1.6f, 3f, 0, 8f, 0.14f, 2.8f);
            b.Box(cream, 2.1f, 3.14f, 0, 5.6f, 0.86f, 2.2f);
            b.Box(white, 2.1f, 4f, 0, 6f, 0.14f, 2.5f);
            b.Box(cream, 2.9f, 4.14f, 0, 3.4f, 0.86f, 1.9f);
            b.Box(white, 2.9f, 5f, 0, 3.8f, 0.16f, 2.2f);
            // funnel, masts and derricks
            b.Body(orange, Kit.RoundRect(1.5f, 1.2f, 0.5f, 3), 4.14f, 6f, 1, 0.9f, true);
            b.Body(white, Kit.RoundRect(1.5f, 1.2f, 0.5f, 3), 5.1f, 5.4f, 0.97f, 0.96f, true);
            foreach (var (x, y, h) in new[] { (3.4f, 5.1f, 4.2f), (-4.4f, 2.2f, 4.6f), (6.2f, 2.5f, 3.6f) })
            {
                b.Cyl(Gold.Plain(), x, y, 0, 0.12f, h, 6, 0.06f);
                b.Bar(white, new Vector3(x - 0.6f, y + h * 0.7f, 0), new Vector3(x + 0.6f, y + h * 0.7f, 0), 0.07f);
            }
            b.Bar(Gold.Plain(), new Vector3(-4.4f, 3f, 0), new Vector3(-2.6f, 5.2f, 0), 0.1f);
            b.Bar(Gold.Plain(), new Vector3(6.2f, 3.1f, 0), new Vector3(7.8f, 4.9f, 0), 0.1f);
            // helicopter deck at the stern, boats at the davits
            b.Box(white, -6.6f, 2.7f, 0, 3.4f, 0.14f, 3f);
            foreach (float x in new[] { -5.2f, -7.9f }) b.Box(white, x, 2.2f, -1.2f, 0.1f, 0.5f, 0.1f);
            foreach (float x in new[] { -0.4f, 1.6f }) b.Ball(orange, x, 3.42f, -1.32f, 0.66f, 0.24f, 0.2f, 10, 5);
            for (float x = -6.4f; x <= 6.4f; x += 1.6f) b.Disc(((Look)"#FFE3AE").Glow(0.9f), x, 1.3f, -1.72f, 0.13f, 8);
            // dressed overall
            Vector3 bow = new Vector3(8.9f, 2.9f, 0), mast = new Vector3(3.4f, 9.2f, 0), aft = new Vector3(-4.4f, 6.7f, 0), stern = new Vector3(-8.2f, 2.8f, 0);
            foreach (var (from, to, n) in new[] { (bow, mast, 16), (mast, aft, 16), (aft, stern, 11) })
            {
                var line = Kit.Hang(from, to, 0.35f, n);
                for (int i = 0; i <= n; i++) b.Bulb(((Look)(i % 3 == 0 ? "#FFC4D8" : "#FFE6B4")).Glow(), line[i].x, line[i].y, -0.1f, 0.095f);
            }
            for (float x = -7.4f; x <= 7.6f; x += 0.75f) b.Bulb(Champagne, x, 2.32f + 0.55f * x * x / 72f, -1.55f, 0.06f);
            b.Halo("#FFCB9A", 0.34f, 0.6f, 3f, -2f, 24f, 9f);
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = Vector3.zero; d.bob = 0.035f;
        }

        /// <summary>A sailing boat out on the water, its sails lit by a lamp on deck.</summary>
        static void SailBoat(Kit k, float length, float mast, float phase)
        {
            var b = k.Moving("SailBoat", 0, 0, 0);
            b.all = false;
            Hull(b, ShipWhite.Shade(0.66f, 0.95f), length, 0.62f, 1.4f, 0.22f, 0.7f, Walnut);
            Look sail = ((Look)"#FFEFD6").To("#D9CFEA").Glow(0.42f);
            float e = length * 0.5f;
            b.Cyl(ShipWhite, 0.2f, 0.6f, 0, 0.055f, mast, 5, 0.035f);
            b.Grid(sail.With(Pat.Slabs, 1, 1, 0.55f), 6, 8, (u, v) => new Vector3(Mathf.Lerp(0.14f - (e - 0.2f) * Mathf.Pow(1 - v, 0.8f), 0.14f, u), 1.1f + (mast - 0.9f) * v, -0.32f * Mathf.Sin(u * Mathf.PI) * (1 - v)), 1, 6);
            b.Grid(sail.With(Pat.Slabs, 1, 1, 0.55f), 6, 8, (u, v) => new Vector3(Mathf.Lerp(0.3f, 0.3f + (e - 0.1f) * (1 - v), u), 0.95f + (mast - 1.6f) * v - 0.2f * u * (1 - v), -0.3f * Mathf.Sin(u * Mathf.PI) * (1 - v)), 1, 5);
            b.Bulb(Champagne, 0.2f, 0.7f + mast, 0, 0.09f);
            b.Bulb(Champagne, -0.6f, 1f, -0.5f, 0.09f);
            b.Halo("#FFE3BC", 0.24f, 0, mast * 0.4f, -0.8f, length * 1.6f, mast * 1.2f);
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(6f, 0, 0); d.period = 120f + phase * 4; d.bob = 0.05f; d.phase = phase * 7;
        }

        // ------------------------------------------------------------------ the promenade by the marina

        public static IEnumerator MidPort(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            Look stone = ((Look)"#D8CEDC").Gloss(0.25f), teak = ((Look)"#6A4640").To("#8E6354").Gloss(0.3f), navy = ((Look)"#232B50").Gloss(0.5f);
            Paving(k, w, "#8C82A8", "#544C74", "#D8B874", Pat.Inlay, 1.5f, -6f, 3f);
            // the basin and its pontoon
            Water(k, "#1D3378", w, 3f, 9f, 0.4f, 0.011f, 5);
            k.Box(stone.Shade(0.6f, 0.8f), 0, 0, 2.9f, w, 0.06f, 0.4f);
            k.Box(teak.Shade(0.7f, 0.9f).With(Pat.Planks, 1f, 0.3f), 0, 0, 8.7f, w, 0.34f, 1.1f);
            for (float x = -w / 2 + 1; x < w / 2; x += 2f) k.Bulb(Champagne, x, 0.5f, 8.2f, 0.07f);
            MarinaYacht(k, -29f, 6f, 1f, "#22305E", 2f);
            MarinaYacht(k, -14f, 6.4f, 0.92f, "#F6F0F0", 5f);
            yield return null;
            MarinaYacht(k, 21.5f, 6.2f, 1f, "#7A1C34", 9f);
            MarinaYacht(k, 32f, 6.5f, 0.9f, "#F6F0F0", 13f);
            yield return null;

            // ship's railing: white posts, steel ropes, a teak handrail with brass fittings
            for (float x = -w / 2; x < w / 2; x += 1.8f)
            {
                k.Cyl(ShipWhite, x, 0, 2.5f, 0.05f, 0.98f, 7);
                k.Cyl(Gold, x, 0, 2.5f, 0.1f, 0.05f, 8);
                k.Ball(Gold, x, 1.02f, 2.5f, 0.075f, 0, 0, 7, 5);
            }
            for (int i = 0; i < 3; i++) k.Box(ShipWhite, 0, 0.24f + i * 0.24f, 2.5f, w, 0.025f, 0.025f);
            k.Box(teak, 0, 0.94f, 2.5f, w, 0.08f, 0.14f);
            yield return null;

            // the lamps stand beside the heart, never in front of it
            foreach (float x in new[] { -36f, -27f, -17.4f, -9.4f, -1f, 5f, 15f, 23.4f, 29.6f }) { StreetLamp(k, x, 0.2f, 4.9f, 2, navy, "#FFE4B4"); yield return null; }
            foreach (float x in new[] { -31.5f, -22.8f, -12.6f, -3f, 2f, 18.4f, 33f }) Bench(k, x, 1.2f, teak);
            yield return null;
            int n = 0;
            foreach (float x in new[] { -33.7f, -15.2f, 0.6f, 19.9f }) Flag(k, x, 2.1f, 6f, n++ % 2 == 0 ? "#2C4A8E" : "#8E1C34");
            for (float x = -w / 2 + 3f; x < w / 2; x += 4.5f) if (x < 5f || x > 15f) Bollard(k, x, -1.9f, 1f);
            yield return null;
            using (k.At(10f, 0, 1f)) PierHeart(k, stone);
            yield return null;
            using (k.At(-6f, 0, 1f)) Anchor(k, r, stone);
            yield return null;
            Look leaf = ((Look)"#24504E").To("#649A7E");
            Tree(k, r, -20f, 1.1f, 1.02f, Bark, leaf, leaf.Shade(1.2f, 1.3f), 9, 1.1f, "#FFE6B4");
            yield return null;
            Tree(k, r, 26.4f, 1.1f, 1.05f, Bark, leaf, leaf.Shade(1.2f, 1.3f), 9, 1.1f, "#FFE6B4");
            yield return null;
            foreach (float x in new[] { -34.6f, -29.6f, -24.8f, -14f, -1.9f, 3.6f, 16.6f, 21.6f, 31.2f }) { Urn(k, r, x, 0, 1.3f, 0.86f, stone, Leaf, "#F4EAF6", "#C9B4F0", "#F4B8D2"); yield return null; }
            yield return k.Baking(true, 0.22f);
        }

        /// <summary>A yacht at its berth: slim hull, lit cabin, furled sail and strings of lights up to the mast.</summary>
        static void MarinaYacht(Kit k, float x, float z, float s, string paint, float phase)
        {
            Kit b;
            using (k.At(x, 0, z, 0, s)) b = k.Moving("Yacht", 0, 0, 0);
            b.all = false;
            Look white = ShipWhite.Shade(0.84f, 1f), glass = ((Look)"#FFD79A").To("#FFEFCB").Glow(0.75f), wood = ((Look)"#7E5444").Gloss(0.4f);
            Hull(b, ((Look)paint).Shade(0.7f, 1f).Gloss(0.6f), 9f, 1.05f, 2.4f, 0.34f, 1.1f, white);
            b.Grid(Gold, 16, 1, (u, v) => { float t = 2 * u - 1, f = Mathf.Sqrt(Mathf.Clamp01(1 - Mathf.Pow(Mathf.Abs(t), 3.2f))); return new Vector3(t * 4.5f + (t > 0 ? 0.92f * t * t : -0.32f * t * t), 0.8f + 0.29f * t * t + v * 0.05f, -1.2f * f * 0.955f - 0.02f); });
            b.Plate(white, -0.2f, 1.1f, 0, 1.5f, -2.8f, 0, -2.5f, 0.5f, 1.6f, 0.5f, 2.6f, 0);
            b.Plate(glass, -0.4f, 1.2f, -0.03f, 1.5f, -2.1f, 0.02f, -1.95f, 0.26f, 1.2f, 0.26f, 1.75f, 0.02f);
            b.Box(wood, -3.1f, 1.12f, -0.2f, 1.3f, 0.22f, 1.2f);
            const float m = 0.7f, top = 9.6f;
            b.Cyl(white, m, 1.2f, 0, 0.075f, top - 1.2f, 7, 0.045f);
            b.Bar(white, new Vector3(m - 0.8f, 5.9f, 0), new Vector3(m + 0.8f, 5.9f, 0), 0.05f);
            b.Tube(white, 0.05f, 5, new Vector3(m, 2.2f, 0), new Vector3(-3.6f, 2.3f, 0));
            b.Tube(((Look)"#EFE6DA"), 0.17f, 0.1f, 8, new Vector3(m - 0.1f, 2.42f, 0), new Vector3(-1.4f, 2.46f, 0), new Vector3(-3.4f, 2.46f, 0));
            for (int i = 0; i < 5; i++) b.Arc(((Look)paint), m - 0.7f - i * 0.7f, 2.44f, 0, 0.1f, 0.19f, 0.09f, 0, 360, 8);
            Vector3 mast = new Vector3(m, top, 0), bow = new Vector3(5.3f, 1.5f, 0), stern = new Vector3(-4.5f, 1.5f, 0);
            foreach (var (end, n) in new[] { (bow, 13), (stern, 14) })
            {
                b.Bar(white, mast, end, 0.02f);
                for (int i = 0; i <= n; i++) { var q = Vector3.Lerp(mast, end, i / (float)n); b.Bulb(Champagne, q.x, q.y, -0.06f, 0.055f); }
            }
            foreach (float side in new[] { -0.8f, 0.8f }) { b.Bar(white, new Vector3(m, top - 0.4f, 0), new Vector3(m + side, 5.9f, 0), 0.02f); b.Bar(white, new Vector3(m + side, 5.9f, 0), new Vector3(m + side * 1.1f, 1.2f, -0.8f), 0.02f); }
            b.Halo("#FFDDA8", 0.34f, -0.4f, 1.5f, -1.4f, 9f, 3.2f);
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = Vector3.zero; d.bob = 0.045f; d.phase = phase;
        }

        /// <summary>A flag of heavy silk with a gilded border, moving in the breeze of the harbour.</summary>
        static void Flag(Kit k, float x, float z, float h, string silk)
        {
            k.Lathe(ShipWhite, x, 0, z, 8, true, 0.16f, 0, 0.14f, 0.1f, 0.06f, 0.16f, 0.055f, 1f, 0.04f, h);
            k.Lathe(Gold, x, h, z, 8, true, 0.03f, 0, 0.09f, 0.07f, 0.09f, 0.13f, 0f, 0.24f);
            Vector3 F(float u, float v) => new Vector3(x + 0.05f + u * 1.5f, h - 1.12f + v * 0.96f - 0.16f * u + 0.05f * Mathf.Sin(u * 6f), z - 0.02f + 0.16f * u * Mathf.Sin(u * 7f + x));
            Look l = ((Look)silk).Shade(0.86f, 1.1f).Gloss(0.25f);
            k.Grid(l, 9, 3, F);
            foreach (var (a, b) in new[] { (0f, 0.09f), (0.91f, 1f) }) k.Grid(PaleGold.Plain(), 9, 1, (u, v) => F(u, Mathf.Lerp(a, b, v)) + Vector3.back * 0.012f);
            k.Grid(PaleGold.Plain(), 1, 3, (u, v) => F(Mathf.Lerp(0.95f, 1f, u), v) + Vector3.back * 0.012f);
        }

        /// <summary>Mooring bollard of black iron with a cap of brass.</summary>
        static void Bollard(Kit k, float x, float z, float s)
        {
            using (k.At(x, 0, z, 0, s))
            {
                k.Lathe(((Look)"#262338").Gloss(0.6f), 0, 0, 0, 12, true, 0.3f, 0, 0.29f, 0.08f, 0.17f, 0.15f, 0.15f, 0.44f, 0.26f, 0.53f, 0.27f, 0.6f);
                k.Lathe(Gold, 0, 0.6f, 0, 12, true, 0.275f, 0, 0.27f, 0.04f, 0.16f, 0.12f, 0f, 0.15f);
            }
        }

        /// <summary>
        /// Where he asked her: the pink heart that has stood on this pier from the beginning. A solid heart on a thin post, set in a block of stone.
        /// </summary>
        static void PierHeart(Kit k, Look stone)
        {
            Look pink = ((Look)"#FA6A8F").Gloss(0.5f).Glow(0.25f);
            k.Box(stone.Shade(0.86f), 0, 0, 0, 2.4f, 0.3f, 1.2f);
            k.Cyl(pink.Shade(0.8f, 0.8f), 0, 0.3f, 0, 0.08f, 0.95f, 10);
            SolidHeart(k, pink, 0, 2.45f, 0, 1.506f, 0.576f, 0.05f);
        }

        /// <summary>A ship's anchor as a monument, among flowers.</summary>
        static void Anchor(Kit k, System.Random r, Look stone)
        {
            Look iron = ((Look)"#2C2A44").To("#4A4668").Gloss(0.7f);
            k.Box(stone.Shade(0.8f), 0, 0, 0, 2f, 0.26f, 1.3f);
            k.Box(stone, 0, 0.26f, 0, 1.5f, 0.44f, 0.9f);
            k.Box(Gold, 0, 0.42f, -0.46f, 0.9f, 0.16f, 0.02f);
            using (k.At(new Vector3(0, 0.7f, 0), new Vector3(0, 0, -9)))
            {
                k.Cyl(iron, 0, 0.1f, 0, 0.1f, 2.3f, 8, 0.075f);
                var arms = new Vector3[13];
                for (int i = 0; i <= 12; i++) { float a = Mathf.Lerp(200, 340, i / 12f) * Mathf.Deg2Rad; arms[i] = new Vector3(Mathf.Cos(a) * 0.95f, 1.05f + Mathf.Sin(a) * 0.95f, 0); }
                k.Tube(iron, 0.1f, 7, arms);
                foreach (int s in new[] { -1, 1 })
                {
                    Vector3 e = arms[s < 0 ? 0 : 12];
                    k.Plate(iron, e.x, e.y, 0, 0.14f, 0, 0.34f, s * 0.24f, -0.12f, 0, -0.04f, -s * 0.2f, -0.06f);
                    k.Ball(Gold, s * 0.62f, 2.05f, 0, 0.09f, 0, 0, 7, 5);
                }
                k.Tube(iron, 0.06f, 7, new Vector3(-0.6f, 2.05f, 0), new Vector3(0.6f, 2.05f, 0));
                k.Arc(Gold, 0, 2.62f, 0, 0.15f, 0.24f, 0.09f, 0, 360, 16);
            }
            foreach (int s in new[] { -1, 1 }) Blossoms(k, r, new Vector3(s * 1.05f, 0.34f, -0.35f), new Vector3(0.42f, 0.26f, 0.3f), 11, 0.1f, Leaf, "#F4EAF6", "#C9B4F0", "#F4B8D2");
            k.Pool("#FFE0B8", 0.3f, 0, -1.2f, 5f, 3f);
        }

        public static IEnumerator FrontPort(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            // a deck of teak along the water, stone on the far side of the road
            k.Ground(((Look)"#8C6A66").Gloss(0.3f).With(Pat.Planks, 1f, 0.36f), -w / 2, w / 2, Nearest, 0.1f, 0.055f);
            k.Ground(((Look)"#D8B874").Metal(0.5f), -w / 2, w / 2, 0.1f, 0.17f, 0.057f);
            k.Ground(((Look)"#5E5478").Gloss(0.3f).With(Pat.Slabs, 1.5f, 0.75f, 0.5f), -w / 2, w / 2, 0.17f, 0.88f, 0.056f);
            k.Ground(((Look)"#8C82A8").Gloss(0.2f).With(Pat.Slabs, 1.5f, 1.1f, 0.6f), -w / 2, w / 2, 7.1f, 9.3f, 0.124f);
            Look post = ((Look)"#4A322E").To("#6E4C42").Gloss(0.4f);
            for (float x = -w / 2; x < w / 2; x += 3f)
            {
                k.Lathe(post, x, 0.05f, 0.42f, 10, true, 0.13f, 0, 0.12f, 0.1f, 0.095f, 0.16f, 0.09f, 0.7f);
                k.Lathe(Gold, x, 0.74f, 0.42f, 10, true, 0.1f, 0, 0.125f, 0.03f, 0.115f, 0.09f, 0.05f, 0.15f, 0f, 0.17f);
                k.Cyl(Gold, x, 0.56f, 0.42f, 0.105f, 0.06f, 10);
                k.Tube(BrassRope, 0.034f, 6, Kit.Hang(new Vector3(x, 0.59f, 0.42f), new Vector3(x + 3f, 0.59f, 0.42f), 0.2f, 12));
                yield return null;
            }
            for (float x = -w / 2 + 5; x < w / 2; x += 16f)
                using (k.At(x, 0.05f, -0.75f))
                {
                    k.Lathe(((Look)"#2C3458").Gloss(0.6f), 0, 0, 0, 14, true, 0.3f, 0, 0.34f, 0.2f, 0.42f, 0.42f);
                    k.Lathe(Gold, 0, 0.4f, 0, 14, false, 0.44f, 0, 0.44f, 0.06f);
                    Blossoms(k, r, new Vector3(0, 0.6f, 0), new Vector3(0.52f, 0.3f, 0.44f), 17, 0.115f, Leaf, "#F6A9BE", "#FFF1EE", "#C9B4F0");
                }
            yield return k.Baking(true, 0.15f, 0.4f);
        }
    }
}
