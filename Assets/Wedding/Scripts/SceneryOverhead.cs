using System.Collections.Generic;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// What hangs over the lane: the couple slides under it. The gantry stands behind the lane and reaches over it;
    /// whatever hangs from it ends at y = 1.15, never lower.
    /// </summary>
    public static partial class Scenery
    {
        const float BeamHeight = 3.6f, HangsAt = 1.15f;

        public static void Overhead(ModelId id, Transform root)
        {
            var k = new Kit(root) { all = true, shared = true };
            var r = new System.Random((int)id * 17 + 5);
            switch (id)
            {
                case ModelId.OverheadSign: DinerSign(k); break;
                case ModelId.OverheadBanner: WelcomeBanner(k); break;
                case ModelId.OverheadFirecracker: FirecrackerStrings(k); break;
                case ModelId.OverheadNoren: ShopCurtain(k); break;
                case ModelId.OverheadBaxian: BlessingBanner(k); break;
                case ModelId.OverheadGarland: RoseBoard(k, r); break;
            }
            k.Bake(true);
        }

        // ------------------------------------------------------------------ what they have in common

        /// <summary>Two turned posts with arms, and a beam between them; w = how wide the thing is that hangs from it.</summary>
        static void Gantry(Kit k, float w, Look post, Look trim)
        {
            const float h = BeamHeight, back = 1.7f;
            float e = w / 2 + 0.15f;
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * e;
                k.Lathe(post.Shade(0.75f, 0.95f), x, 0, back, 12, true, 0.2f, 0, 0.2f, 0.07f, 0.155f, 0.11f, 0.135f, 0.3f, 0.09f, 0.38f);
                k.Lathe(trim, x, 0.36f, back, 12, true, 0.092f, 0, 0.116f, 0.035f, 0.092f, 0.07f);
                k.Lathe(post, x, 0.42f, back, 12, true, 0.08f, 0, 0.066f, 2.86f);
                k.Lathe(trim, x, 3.24f, back, 12, true, 0.07f, 0, 0.1f, 0.03f, 0.075f, 0.07f, 0.1f, 0.16f, 0.105f, 0.2f);
                k.Lathe(post, x, 3.42f, back, 12, true, 0.1f, 0, 0.095f, 0.2f, 0.05f, 0.27f);
                k.Ball(trim, x, h + 0.16f, back, 0.085f, 0, 0, 12, 7);
                k.Tube(post, 0.052f, 8, new Vector3(x, h, back), new Vector3(x, h, 0));
                // a brace with a scroll
                var q = new Vector3[8];
                for (int i = 0; i < q.Length; i++) { float a = i / 7f * Mathf.PI / 2; q[i] = new Vector3(x, h - 0.72f + 0.67f * Mathf.Sin(a), back - 0.72f * (1 - Mathf.Cos(a))); }
                k.Tube(trim, 0.024f, 6, q);
                k.Ball(trim, s * (e + 0.19f), h, 0, 0.082f, 0, 0, 12, 7);
                k.Lathe(trim, x, h - 0.085f, 0, 10, true, 0.06f, 0, 0.085f, 0.03f, 0.085f, 0.14f, 0.06f, 0.17f);
            }
            k.Tube(post, 0.062f, 10, new Vector3(-e - 0.15f, h, 0), new Vector3(e + 0.15f, h, 0));
        }

        /// <summary>Two rods from the beam down to the top of the board, each with a bead at its ends.</summary>
        static void Hangers(Kit k, float apart, float top, Look trim)
        {
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * apart / 2;
                k.Cyl(trim, x, top, 0, 0.017f, BeamHeight - top, 6);
                k.Ball(trim, x, top + 0.03f, 0, 0.045f, 0, 0, 9, 6);
                k.Ball(trim, x, BeamHeight - 0.1f, 0, 0.045f, 0, 0, 9, 6);
            }
        }

        /// <summary>The outline of a board with round corners, clockwise; x, y = its middle.</summary>
        static float[] Rounded(float w, float h, float r, int n = 5)
        {
            var p = new List<float>();
            for (int c = 0; c < 4; c++)
            {
                float sx = c == 0 || c == 3 ? -1 : 1, sy = c < 2 ? 1 : -1, from = 180 - c * 90;
                for (int i = 0; i <= n; i++)
                {
                    float a = (from - i * 90f / n) * Mathf.Deg2Rad;
                    p.Add(sx * (w / 2 - r) + Mathf.Cos(a) * r); p.Add(sy * (h / 2 - r) + Mathf.Sin(a) * r);
                }
            }
            return p.ToArray();
        }

        /// <summary>A bar that runs round a board: a line of neon, a gilded moulding.</summary>
        static void Border(Kit k, Look l, float x, float y, float z, float w, float h, float r, float thick, int seg = 6)
        {
            var p = Rounded(w, h, r);
            int n = p.Length / 2;
            var path = new Vector3[n + 2];
            for (int i = 0; i < path.Length; i++) path[i] = new Vector3(x + p[2 * (i % n)], y + p[2 * (i % n) + 1], z);
            k.Tube(l, thick, seg, path);
        }

        /// <summary>A silk tassel on a cord; y = where it is tied.</summary>
        static void Tassel(Kit k, float x, float y, float z, float s, Look silk)
        {
            k.Cyl(PaleGold, x, y - 0.12f * s, z, 0.008f * s, 0.12f * s, 5);
            k.Ball(Gold, x, y - 0.14f * s, z, 0.032f * s, 0, 0, 9, 6);
            k.Lathe(silk, x, y - 0.46f * s, z, 9, true, 0.05f * s, 0, 0.044f * s, 0.12f * s, 0.032f * s, 0.24f * s, 0.022f * s, 0.3f * s);
            k.Lathe(PaleGold, x, y - 0.215f * s, z, 9, true, 0.03f * s, 0, 0.036f * s, 0.015f * s, 0.03f * s, 0.03f * s);
        }

        // ------------------------------------------------------------------ Hong Kong

        /// <summary>The sign of a tea restaurant (茶餐廳): dark enamel in a chrome rim, two lines of neon, letters of light and a row of bulbs.</summary>
        static void DinerSign(Kit k)
        {
            const float w = 1.9f, h = 1.1f, y = 1.72f;
            Look chrome = ((Look)"#8F8BAA").To("#E9E5F4").Metal(0.8f);
            Gantry(k, w, ((Look)"#3A3550").To("#4C4668").Gloss(0.5f), chrome);
            Hangers(k, w * 0.76f, y + h / 2, chrome);
            k.Plate(chrome, 0, y, 0, 0.26f, Rounded(w, h, 0.15f));
            k.Plate(((Look)"#1C1630").To("#362C58").Gloss(0.75f), 0, y, -0.012f, 0.26f, Rounded(w - 0.1f, h - 0.1f, 0.11f));
            Look pink = ((Look)"#FF4F9A").Glow(1.35f), blue = ((Look)"#5FE3EC").Glow(1.2f);
            Border(k, pink, 0, y, -0.165f, w - 0.24f, h - 0.24f, 0.09f, 0.019f);
            Border(k, blue, 0, y, -0.16f, w - 0.36f, h - 0.36f, 0.05f, 0.0095f, 5);
            for (int i = 0; i < 11; i++)
            {
                float x = (i - 5) * 0.158f;
                k.Ball(Champagne.Glow(1.3f), x, y + h / 2 + 0.028f, -0.02f, 0.036f, 0, 0, 8, 5);
                k.Cyl(chrome, x, y + h / 2 - 0.01f, -0.02f, 0.026f, 0.022f, 7);
            }
            k.Text("茶餐廳", Hex("#FFD84A"), 0, y, -0.18f, 4.6f);
            k.Halo("#FFB347", 0.42f, 0, y, -0.15f, 2.1f, 1.0f);
            k.Halo("#FF4F9A", 0.38f, 0, y, 0.16f, 3.6f, 2.7f);
        }

        /// <summary>A banner of red silk (歡迎光臨) on a gilded rod, with a fringe and a tassel at each end.</summary>
        static void WelcomeBanner(Kit k)
        {
            const float w = 2.0f, low = HangsAt + 0.1f, top = 2.08f;
            Gantry(k, w, ((Look)"#5A2A24").To("#7A3C30").Gloss(0.5f), Gold);
            Hangers(k, w * 0.8f, top, Gold);
            Look silk = ((Look)"#B0142A").To("#E23142").Gloss(0.45f), gold = ((Look)"#D9A03C").To("#FBE0A0").Metal(0.6f);
            Vector3 F(float u, float v, float lift) => new Vector3((u - 0.5f) * w, Mathf.Lerp(low, top, v) - 0.02f * Mathf.Sin(u * Mathf.PI) * (1 - v), -lift + 0.026f * Mathf.Sin(u * 31f) * (1.05f - v));
            void Cloth(Look l, float v0, float v1, float lift, int nv) => k.Grid(l, 30, nv, (u, v) => F(u, Mathf.Lerp(v0, v1, v), lift));
            Cloth(silk, 0, 1, 0, 5);
            k.Grid(silk.Shade(0.7f, 0.7f), 16, 2, (u, v) => F(1 - u, v, -0.006f));
            foreach (float v in new[] { 0.035f, 0.90f }) { Cloth(gold, v, v + 0.055f, 0.007f, 1); Cloth(gold, v + (v < 0.5f ? 0.075f : -0.032f), v + (v < 0.5f ? 0.087f : -0.02f), 0.007f, 1); }
            for (int i = 0; i < 30; i++) { float u = (i + 0.5f) / 30; var p = F(u, 0, 0); k.Lathe(gold, p.x, HangsAt, p.z, 5, false, 0.026f, 0, 0.019f, p.y - HangsAt + 0.01f); }
            k.Tube(Gold, 0.034f, 10, new Vector3(-w / 2 - 0.08f, top, 0), new Vector3(w / 2 + 0.08f, top, 0));
            foreach (int s in new[] { -1, 1 })
            {
                k.Ball(Gold, s * (w / 2 + 0.1f), top, 0, 0.06f, 0, 0, 10, 6);
                Tassel(k, s * (w / 2 + 0.075f), top - 0.02f, -0.02f, 1.35f, ((Look)"#C21F33").To("#EE4A55"));
            }
            k.Text("歡迎光臨", Hex("#FFE39A"), 0, 1.655f, -0.062f, 4.5f);
        }

        // ------------------------------------------------------------------ Taipei and Kinmen

        /// <summary>Five strings of firecrackers in red paper with gilded rims, each hung from a knot and ending in a tassel.</summary>
        static void FirecrackerStrings(Kit k)
        {
            Gantry(k, 1.8f, ((Look)"#7E1C24").To("#A8323A").Gloss(0.55f), Gold);
            Look red = ((Look)"#B7142A").To("#E8364A").Gloss(0.3f), deep = ((Look)"#93101F").To("#C4233A").Gloss(0.3f), gold = ((Look)"#E3AE45").To("#FFE6A6").Metal(0.65f);
            for (int i = 0; i < 5; i++)
            {
                float x = -0.72f + i * 0.36f;
                k.Cyl("#C8A15A", x, 1.3f, 0, 0.012f, BeamHeight - 1.3f, 5);
                // the knot: a gilded bead between two caps of silk
                k.Lathe(((Look)"#C21F33").To("#EE4A55").Gloss(0.4f), x, 2.80f, 0, 10, true, 0.03f, 0, 0.085f, 0.03f, 0.075f, 0.07f, 0.02f, 0.13f);
                k.Ball(Gold, x, 2.98f, 0, 0.062f, 0, 0, 10, 7);
                k.Lathe(((Look)"#C21F33").To("#EE4A55").Gloss(0.4f), x, 3.03f, 0, 10, true, 0.02f, 0, 0.055f, 0.03f, 0.02f, 0.08f);
                for (int n = 0; n < 8; n++)
                    foreach (int s in new[] { -1, 1 })
                    {
                        float y = 1.36f + n * 0.187f + (s > 0 ? 0.05f : 0);
                        using (k.At(new Vector3(x + s * 0.052f, y, s * 0.022f - (n % 2) * 0.03f), new Vector3(0, 0, s * 33)))
                        {
                            k.Cyl((n + i + (s > 0 ? 1 : 0)) % 2 == 0 ? red : deep, 0, -0.088f, 0, 0.045f, 0.176f, 8);
                            k.Lathe(gold, 0, -0.092f, 0, 8, false, 0.048f, 0, 0.048f, 0.03f);
                            k.Lathe(gold, 0, 0.062f, 0, 8, false, 0.048f, 0, 0.048f, 0.03f);
                        }
                    }
                k.Lathe(((Look)"#D9A03C").To("#C21F33"), x, HangsAt, 0, 8, true, 0.045f, 0, 0.034f, 0.09f, 0.02f, 0.15f);
            }
        }

        /// <summary>八仙彩: the long embroidered banner hung over Minnan doorways for weddings and engagements.</summary>
        static void BlessingBanner(Kit k)
        {
            const float w = 2.0f, low = HangsAt + 0.155f, h = 0.8f;
            Gantry(k, w, ((Look)"#6A2019").To("#8E3326").Gloss(0.5f), Gold);
            Hangers(k, w * 0.8f, low + h, Gold);
            EightImmortals(k, 0, low, 0, w, h);
            foreach (int s in new[] { -1, 1 })
            {
                k.Ball(((Look)"#B9152C").To("#EE4152").Gloss(0.35f).With(Pat.Rose, 1, 1), s * (w / 2), low + h, -0.06f, 0.15f, 0.15f, 0.08f, 14, 7);
                k.Ball(Gold, s * (w / 2), low + h, -0.145f, 0.036f, 0, 0, 9, 6);
                Tassel(k, s * (w / 2 + 0.05f), low + h - 0.1f, -0.05f, 1.5f, ((Look)"#C21F33").To("#EE4A55"));
            }
        }

        // ------------------------------------------------------------------ Nagoya

        /// <summary>A shop curtain (暖簾) of indigo cloth in three panels, each on its own loops, with a white crest.</summary>
        static void ShopCurtain(Kit k)
        {
            const float top = 2.7f;
            Look wood = ((Look)"#5C3B2A").To("#8A5F43").Gloss(0.35f), cloth = ((Look)"#1C2A54").To("#31487F"), white = "#FFFDF8";
            Gantry(k, 2.0f, wood, Bronze);
            Hangers(k, 1.9f, 2.79f, Bronze);
            k.Tube(wood, 0.043f, 10, new Vector3(-1.13f, 2.79f, 0), new Vector3(1.13f, 2.79f, 0));
            foreach (int s in new[] { -1, 1 }) k.Ball(Bronze, s * 1.14f, 2.79f, 0, 0.058f, 0, 0, 10, 6);
            for (int i = 0; i < 3; i++)
            {
                float c = -0.665f + i * 0.665f, w = 0.635f;
                Vector3 F(float u, float v, float lift) => new Vector3(c + (u - 0.5f) * w * (1 - 0.03f * (1 - v)), Mathf.Lerp(HangsAt, top, v) + 0.02f * Mathf.Abs(u - 0.5f) * (1 - v), -lift + (0.05f * Mathf.Sin(u * 10f + i * 1.7f) - 0.03f) * (1 - v));
                k.Grid(cloth, 10, 5, (u, v) => F(u, v, 0));
                k.Grid(cloth.Shade(0.7f, 0.7f), 6, 2, (u, v) => F(1 - u, v, -0.005f));
                foreach (float v in new[] { 0.06f, 0.095f }) k.Grid(white, 10, 1, (u, q) => F(u, v + q * (v < 0.08f ? 0.022f : 0.008f), 0.006f));
                foreach (float u in new[] { 0.12f, 0.5f, 0.88f }) k.Box(cloth.Shade(1.05f, 1.1f), c + (u - 0.5f) * w, top - 0.03f, 0, 0.09f, 0.165f, 0.1f);
                // the crest: flat, just in front of the foremost fold
                float front = 0;
                for (int q = 0; q <= 40; q++) for (int v = 0; v <= 4; v++) front = Mathf.Min(front, F(0.18f + q * 0.016f, 0.5f + v * 0.07f, 0.003f).z);
                void Round(Look l, float x, float y, float r, float inner, float lift, int seg = 24) => k.Disc(l, c + x, 2.15f + y, front - lift, r, seg, inner);
                Round(white, 0, 0, 0.19f, 0, 0, 28);
                Round(cloth.Shade(1.05f, 1f), 0, 0, 0.174f, 0.166f, 0.002f, 28);
                if (i == 1) k.Text("名", Hex("#24345E"), c, 2.15f, front - 0.012f, 2.5f);
                else
                    // a cherry blossom
                    for (int p = 0; p < 5; p++)
                    {
                        float a = (90 + p * 72) * Mathf.Deg2Rad, x = Mathf.Cos(a), y = Mathf.Sin(a);
                        Round(((Look)"#EE8FAE").To("#F8B9CC"), x * 0.072f, y * 0.072f, 0.056f, 0, 0.004f + p * 0.0005f, 12);
                        Round(white, x * 0.028f, y * 0.028f, 0.012f, 0, 0.009f, 7);
                    }
            }
        }

        // ------------------------------------------------------------------ the wedding

        /// <summary>A board with 囍 in a frame of pink satin, wound round with roses.</summary>
        static void RoseBoard(Kit k, System.Random r)
        {
            const float w = 2.1f, h = 0.8f, y = HangsAt + h / 2;
            Look white = ((Look)"#EFE3E4").To("#FFFFFF").Gloss(0.45f), pink = ((Look)"#F27FA2").To("#FFB3C9").Gloss(0.4f);
            Gantry(k, w, white, Gold);
            Hangers(k, w * 0.8f, y + h / 2, Gold);
            k.Plate(pink, 0, y, 0, 0.08f, Rounded(w, h, 0.12f));
            k.Plate(((Look)"#FFF4F2").To("#FFFFFF"), 0, y, -0.008f, 0.08f, Rounded(w - 0.17f, h - 0.17f, 0.07f));
            Border(k, Gold, 0, y, -0.05f, w - 0.17f, h - 0.17f, 0.07f, 0.012f);
            Border(k, ((Look)"#FFC2D2").Gloss(0.4f), 0, y, -0.048f, w - 0.27f, h - 0.27f, 0.045f, 0.006f, 5);
            k.Text("囍", Hex("#D7263D"), 0, y - 0.02f, -0.066f, 5f);
            Look heart = ((Look)"#E8436C").To("#FF86A4").Gloss(0.7f);
            foreach (int s in new[] { -1, 1 }) SolidHeart(k, heart, s * 0.47f, y - 0.02f, -0.05f, 0.085f, 0.05f, 0.015f, 24);
            string[] rose = { "#FF6F91", "#FFE3EC", "#FF9DB6", "#FFF6F0", "#F7577F" };
            Garland(k, r, new Vector3(-1.06f, y + h / 2 - 0.06f, -0.07f), new Vector3(1.06f, y + h / 2 - 0.06f, -0.07f), -0.17f, 15, 0.098f, Leaf, rose);
            foreach (int s in new[] { -1, 1 }) Blossoms(k, r, new Vector3(s * 0.97f, HangsAt + 0.17f, -0.04f), new Vector3(0.17f, 0.12f, 0.1f), 6, 0.072f, Leaf, rose);
        }
    }
}
