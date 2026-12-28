using System.Collections;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Hong Kong at dusk, seen from the Tsim Sha Tsui promenade: the towers of Wan Chai and Central across Victoria Harbour with the
    /// Peak behind them; along the promenade the Clock Tower, heritage shophouses, a tram and a taxi.
    /// </summary>
    public static partial class Scenery
    {
        static readonly Look[] hkGlass = { ((Look)"#2B3B74").To("#232F62"), ((Look)"#40366F").To("#312A62"), ((Look)"#254A70").To("#1D3A62"), ((Look)"#5C3F66").To("#46325E") };
        static readonly Look[] hkStone = { "#9182AE", "#B29FBC", "#75679C", "#C4AEBE", "#8A7894" };
        static readonly string[] hkLight = { "#FFE0A6", "#FFE0A6", "#FFD0C8", "#D9C6FF" };

        public static IEnumerator FarHongKong(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            // ---- the Peak: two wooded ridges with the lights of the mid-levels
            k.haze = 0.34f;
            Ridge(k, ((Look)"#5A4F92").To("#4A4488"), w, 30f, 9.5f, 16.5f, 1.1f, 2);
            k.haze = 0.2f;
            Ridge(k, ((Look)"#544A86").To("#3D3A74"), w, 22f, 5.5f, 12f, 3.6f, 3);
            for (int i = 0; i < 90; i++) k.Bulb(Champagne, Rf(r, -w / 2, w / 2), Rf(r, 2.5f, 7.5f), 21f, Rf(r, 0.05f, 0.1f));
            PeakTower(k, 55f, 12.4f, 25f);
            yield return null;

            // ---- three rows of towers, each further back in the haze
            float Sky(float x) => 11.5f + 3.4f * Mathf.Sin(x * 0.0698f + 1f) + 1.8f * Mathf.Sin(x * 0.2443f);
            k.haze = 0.46f;
            yield return Row(k, r, -w / 2, w / 2 - 2, 15f, x => Sky(x) * 1.2f, hkGlass, hkStone, hkLight, 0.3f, 0.3f);
            k.haze = 0.26f;
            yield return Row(k, r, -w / 2, w / 2 - 2, 8f, x => Sky(x + 9f), hkGlass, hkStone, hkLight, 0.36f, 0.7f, new[] { -30f, -24f, 1.5f, 6.5f, 11f, 17f, 26f, 32f });
            k.haze = 0.06f;
            yield return Row(k, r, -w / 2, w / 2 - 2, 0f, x => Sky(x + 30f) * 0.66f, hkGlass, hkStone, hkLight, 0.42f, 1.6f, new[] { -44f, -24.5f, -18.6f, -13.4f, 1.2f, 18.8f, 25.4f, 32.8f, 36.5f, 43.5f });

            // ---- landmarks
            using (k.At(-27f, 0, -3f)) CentralPlaza(k);
            using (k.At(-16f, 0, -2f)) Hopewell(k);
            yield return null;
            using (k.At(4f, 0, -3f)) TheCenter(k);
            using (k.At(9.2f, 0, -4f)) HsbcBuilding(k);
            yield return null;
            using (k.At(14.6f, 0, -3f)) BankOfChina(k);
            using (k.At(29f, 0, -3f)) Ifc(k);
            yield return null;
            using (k.At(40f, 0, -2f)) ShunTak(k);
            using (k.At(-36.5f, 0, -12f)) ConventionCentre(k);
            yield return null;
            FerrisWheel(k, 21.2f, 0.7f, -11f, 3.7f, 28, 14, "#E9E4F2", new[] { "#FFF3DC", "#FFE0A6", "#FFC9D6" }, ((Look)"#DDE6FA").Glow(0.55f), "#FFE3C0");
            using (k.At(27.6f, 0.7f, -10f)) CentralPier(k);
            using (k.At(35.4f, 0.7f, -10f)) CentralPier(k);
            yield return null;

            // ---- the waterfront: quay wall, trees and a string of lamps
            Look quay = ((Look)"#8E82A6").Shade(0.6f, 1f);
            k.Box(quay.With(Pat.Bricks, 1.2f, 0.35f, 0.5f), 0, 0, -12.6f, w, 0.7f, 3f);
            for (float x = -w / 2 + 0.6f; x < w / 2; x += 1.5f)
            {
                k.Bulb(Champagne, x, 1.15f, -13.8f, 0.09f);
                if (r.NextDouble() < 0.42) k.Blob(((Look)"#2F4660").To("#6B86A0").With(Pat.Leaves, 0.42f, 0.36f, 0.6f), new Vector3(x + 0.7f, 1.45f, -12.4f), new Vector3(0.95f, 0.8f, 0.6f), 2, 0.17f, x, new Vector3(x + 0.7f, 1f, -12f));
                yield return null;
            }

            // ---- the harbour
            k.haze = 0;
            Water(k, "#26376F", w, -52f, -13.9f, 0.95f);
            using (k.At(-25f, 0, -27f)) StarFerry(k);
            yield return null;
            using (k.At(-4f, 0, -34f)) Junk(k);
            using (k.At(38f, 0, -31f)) Yacht(k);
            yield return k.Baking(false);
            SymphonyOfLights(p);
        }

        /// <summary>Glow of the show: searchlights from the waterfront and thin lasers from the top of IFC, slowly sweeping.</summary>
        static void SymphonyOfLights(Transform p)
        {
            var show = ModelFactory.Node(p, "SymphonyOfLights", Vector3.zero);
            show.gameObject.AddComponent<NoMerge>();
            float[] xs = { -37f, -20f, -7f, 9.5f, 24f, 36f };
            for (int i = 0; i < xs.Length; i++)
                for (int j = 0; j < 2; j++)
                {
                    var pivot = ModelFactory.Node(show, "Searchlight", new Vector3(xs[i], 0.8f, 18f), new Vector3(0, 0, j == 0 ? 15 : -15));
                    var sw = pivot.gameObject.AddComponent<Sweeper>();
                    sw.amplitude = 20f; sw.speed = 0.34f + i * 0.07f + j * 0.13f; sw.phase = i * 1.3f + j * 2f;
                    SoftLight.Beam(pivot, i % 2 == 0 ? new Color(1f, 0.93f, 0.82f, 0.32f) : new Color(0.86f, 0.8f, 1f, 0.32f), 3.4f, 34f);
                }
            Color[] laser = { new Color(1f, 0.9f, 0.68f, 0.5f), new Color(0.84f, 0.78f, 1f, 0.45f) };
            for (int i = 0; i < 2; i++)
            {
                var pivot = ModelFactory.Node(show, "Laser", new Vector3(29f, 26.6f, -4f), new Vector3(0, 0, 104 + i * 18));
                var sw = pivot.gameObject.AddComponent<Sweeper>();
                sw.amplitude = 30f; sw.speed = 0.5f + i * 0.2f; sw.phase = i * 1.7f;
                SoftLight.Beam(pivot, laser[i], 0.5f, 46f);
            }
        }

        static void PeakTower(Kit k, float x, float y, float z)
        {
            using (k.At(x, y, z))
            {
                Look white = ((Look)"#C9C2DC").Shade(0.75f, 1.1f);
                foreach (int s in new[] { -1, 1 }) k.Bar(white, new Vector3(s * 1.1f, -1.5f, 0), new Vector3(s * 0.8f, 2.2f, 0), 0.5f);
                k.Box(((Look)"#6A74A8").With(Pat.Bands, 0.5f, 0.7f, 0.95f), 0, 0, 0, 2.6f, 2f, 1.6f);
                k.Grid(white, 14, 3, (u, v) => { float a = Mathf.PI * (1 + u); float rr = Mathf.Lerp(1.7f, 3.4f, v); return new Vector3(Mathf.Cos(a) * rr, 2f + v * v * 1.3f, Mathf.Sin(a) * rr * 0.5f); });
                for (int i = 0; i <= 12; i++) { float a = Mathf.PI * (1 + i / 12f); k.Bulb(Champagne, Mathf.Cos(a) * 3.4f, 3.42f, Mathf.Sin(a) * 1.7f - 0.05f, 0.13f); }
                k.Halo("#FFE0A6", 0.4f, 0, 2.6f, -2f, 10f, 5f);
            }
        }

        /// <summary>Triangular tower with cut corners in gold and silver glass, a golden pyramid and the mast of the light clock.</summary>
        static void CentralPlaza(Kit k)
        {
            var plan = new[] { new Vector2(-2.5f, -1.5f), new Vector2(2.5f, -1.5f), new Vector2(2.95f, -0.75f), new Vector2(0.5f, 2.6f), new Vector2(-0.5f, 2.6f), new Vector2(-2.95f, -0.75f) };
            k.Box(((Look)"#C6AE9A").With(Pat.Arches, 0.9f, 1.5f, 0.98f), 0, 0, 0, 7f, 1.7f, 4.2f);
            k.Body(((Look)"#A98B76").To("#C7A57E").Gloss(0.3f).With(Pat.Piers, 0.62f, 0.7f, 0.5f), plan, 1.7f, 19.6f);
            foreach (float y in new[] { 6.4f, 11f, 15.6f }) k.Body(((Look)"#F0D29A").Glow(0.6f), plan, y, y + 0.12f, 1.015f, 1.015f);
            k.Body(((Look)"#EBCB86").Metal(0.6f), plan, 19.6f, 20f, 1.05f, 1.05f);
            k.Body(((Look)"#D9B26A").Glow(0.45f).With(Pat.Piers, 0.6f, 0.6f, 0.95f), plan, 20f, 21f, 0.86f, 0.8f);
            k.Body(((Look)"#E8BE6E").To("#FFE9B8").Glow(0.62f), plan, 21f, 24.2f, 0.8f, 0.07f);
            string[] clock = { "#FFB3C6", "#FFD9A0", "#CDB8FF", "#FFF1D6" };
            for (int i = 0; i < 4; i++) k.Body(((Look)clock[i]).Glow(), Kit.Ngon(6, 0.34f - i * 0.05f), 24.3f + i * 0.62f, 24.75f + i * 0.62f);
            k.Cyl(PaleGold, 0, 24f, 0, 0.09f, 4.6f, 5, 0.02f);
            k.Halo("#FFD68E", 0.42f, 0, 22.4f, -3f, 11f, 9f);
        }

        /// <summary>The round tower with its revolving restaurant.</summary>
        static void Hopewell(Kit k)
        {
            k.Box(((Look)"#B4A4BC").With(Pat.Bands, 0.7f, 0.7f, 0.9f), 0, 0, 0, 5f, 1.6f, 3.6f);
            k.Lathe(((Look)"#C2B4C8").To("#D8CAD6").With(Pat.Windows, 0.5f, 0.72f, 0.45f), 0, 1.6f, 0, 20, false, 1.95f, 0, 1.95f, 13.6f);
            k.Lathe(((Look)"#E6DAE2").Shade(0.8f, 1.1f), 0, 15.2f, 0, 20, false, 1.95f, 0, 2.35f, 0.4f, 2.35f, 0.6f);
            k.Lathe(((Look)"#FFE0A6").Glow(), 0, 15.8f, 0, 20, false, 2.22f, 0, 2.22f, 0.55f);
            k.Lathe(((Look)"#E6DAE2").Shade(0.9f, 1.1f), 0, 16.35f, 0, 20, false, 2.4f, 0, 2.4f, 0.22f, 1.5f, 0.6f, 1.4f, 1.1f, 0.2f, 1.4f);
            k.Halo("#FFE0A6", 0.4f, 0, 16f, -2.6f, 8.5f, 4f);
        }

        /// <summary>Slim star-shaped tower whose bands of light change softly from rose to violet.</summary>
        static void TheCenter(Kit k)
        {
            var plan = Kit.RoundRect(3.7f, 3.7f, 0.95f, 1);
            k.Box(((Look)"#A99AC0").With(Pat.Bands, 0.7f, 0.7f, 0.9f), 0, 0, 0, 5f, 1.5f, 4.4f);
            k.Body(((Look)"#2E3264").To("#262A5C").With(Pat.Glass, 0.46f, 0.6f, 0.2f), plan, 1.5f, 20f);
            for (int i = 0; i < 20; i++)
            {
                float t = i / 19f, y = 2.2f + i * 0.9f;
                k.Body(((Look)Color.Lerp(Color.Lerp(Hex("#FFE0A6"), Hex("#FF9FBE"), Mathf.Clamp01(t * 2)), Hex("#B79CFF"), Mathf.Clamp01(t * 2 - 1))).Glow(0.92f), plan, y, y + 0.15f, 1.015f, 1.015f);
            }
            float[] s = { 0.86f, 0.62f, 0.36f };
            for (int i = 0; i < 3; i++)
            {
                k.Body(((Look)"#4A4A86").With(Pat.Glass, 0.46f, 0.5f, 0.6f), plan, 20f + i * 0.9f, 20.9f + i * 0.9f, s[i], s[i]);
                k.Body(((Look)"#CDB8FF").Glow(), plan, 20.86f + i * 0.9f, 20.98f + i * 0.9f, s[i] * 1.04f, s[i] * 1.04f);
            }
            k.Cyl(PaleGold, 0, 22.6f, 0, 0.09f, 4f, 5, 0.02f);
            k.Halo("#C9A8FF", 0.3f, 0, 18f, -2.6f, 9f, 13f);
        }

        /// <summary>The bank hung from its own trusses.</summary>
        static void HsbcBuilding(Kit k)
        {
            Look steel = ((Look)"#C4C0D6").Gloss(0.4f);
            k.Box(((Look)"#6F7AA6").To("#5C6798").With(Pat.Glass, 0.44f, 0.55f, 0.72f), 0, 0.9f, 0, 4.4f, 8.6f, 3f);
            k.Box(((Look)"#6F7AA6").With(Pat.Glass, 0.44f, 0.55f, 0.72f), 0.5f, 9.5f, 0.3f, 2.4f, 1.8f, 2.4f);
            foreach (float x in new[] { -2.3f, -0.75f, 0.75f, 2.3f }) k.Box(steel, x, 0, -1.65f, 0.26f, 10.2f, 0.26f);
            foreach (float y in new[] { 2.6f, 5f, 7.4f, 9.4f })
            {
                k.Box(steel, 0, y, -1.65f, 4.8f, 0.16f, 0.2f);
                foreach (int s in new[] { -1, 1 })
                {
                    k.Bar(steel, new Vector3(s * 0.75f, y + 0.08f, -1.7f), new Vector3(s * 1.52f, y - 0.8f, -1.7f), 0.13f);
                    k.Bar(steel, new Vector3(s * 2.3f, y + 0.08f, -1.7f), new Vector3(s * 1.52f, y - 0.8f, -1.7f), 0.13f);
                }
            }
            k.Box(Champagne, 0, 0.9f, -1.6f, 4.3f, 0.12f, 0.1f);
            k.Cyl(steel, -1.4f, 10f, 0, 0.12f, 2f, 5, 0.03f);
        }

        /// <summary>Four triangular shafts of glass that end one after the other, their edges and braces drawn in light.</summary>
        static void BankOfChina(Kit k)
        {
            using (k.At(0, 0, 0, 24f))
            {
                const float s = 2.35f, module = 5.1f;
                var c = new[] { new Vector3(-s, 0, -s), new Vector3(s, 0, -s), new Vector3(s, 0, s), new Vector3(-s, 0, s) };
                float[] top = { module, module * 3, module * 4, module * 2 };          // front, right, back, left
                Look glass = ((Look)"#5C78B4").To("#4A62A6").With(Pat.Glass, 0.5f, 0.56f, 0.3f), roof = ((Look)"#7F97CC").To("#A9BCE4").Gloss(0.6f), line = ((Look)"#F4F0FF").Glow(0.92f);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 a = c[i], b = c[(i + 1) % 4], up = Vector3.up * top[i], peak = Vector3.up * (top[i] + 2.5f);
                    k.Quad(glass, a, a + up, b + up, b);
                    k.Quad(glass.Shade(0.9f, 0.9f), b, b + up, peak, Vector3.zero);     // inner walls, seen above the lower shafts
                    k.Quad(glass.Shade(0.9f, 0.9f), Vector3.zero, peak, a + up, a);
                    k.Quad(roof, a + up, peak, peak, b + up);
                    const float t = 0.09f;
                    Vector3 off = (a + b).normalized * 0.04f;
                    k.Bar(line, a + off, a + up + off, t); k.Bar(line, b + off, b + up + off, t);
                    k.Bar(line, a + up + off, b + up + off, t);
                    k.Bar(line, a + up + off, peak + off, t); k.Bar(line, b + up + off, peak + off, t);
                    for (int q = 0; q < Mathf.RoundToInt(top[i] / module); q++)
                    {
                        Vector3 lo = Vector3.up * module * q, hi = Vector3.up * module * (q + 1);
                        k.Bar(line, a + lo + off, b + hi + off, t); k.Bar(line, b + lo + off, a + hi + off, t);
                        k.Bar(line, a + lo + off, b + lo + off, t);
                    }
                }
                foreach (float x in new[] { -0.35f, 0.5f }) k.Cyl(((Look)"#F4F0FF").Glow(0.7f), x, 22.4f, 0.6f, 0.07f, 4.4f, 4, 0.02f);
            }
            k.Box(((Look)"#A99AC0").With(Pat.Arches, 0.9f, 1.4f, 0.9f), 0, 0, -0.4f, 6.6f, 1.4f, 6f);
        }

        /// <summary>IFC: a tapering tower of silver fins with an open crown of claws.</summary>
        static void Ifc(Kit k)
        {
            var plan = Kit.RoundRect(5.3f, 5.3f, 0.55f, 1);
            float[] y = { 1.8f, 10f, 15.4f, 19.2f, 22f, 23.8f }, s = { 1f, 0.955f, 0.89f, 0.81f, 0.72f };
            k.Box(((Look)"#B9ABC6").With(Pat.Bands, 0.8f, 0.6f, 0.95f), 0, 0, -0.4f, 8.6f, 1.8f, 6.4f);
            for (int i = 0; i < 5; i++)
            {
                k.Body(((Look)Kit.Mix("#7C8DC0", "#93A2D2", i / 4f)).To(Kit.Mix("#8597CA", "#A9B4E0", i / 4f)).Gloss(0.4f).With(Pat.Piers, 0.42f, 0.62f, 0.42f), plan, y[i], y[i + 1], s[i], s[i] - 0.012f);
                k.Body(((Look)"#FFE9C4").Glow(0.85f), plan, y[i + 1] - 0.09f, y[i + 1] + 0.03f, s[i] * 1.012f, s[i] * 1.012f);
            }
            k.Body(((Look)"#FFE0A6").Glow(), plan, 23.8f, 24.6f, 0.56f, 0.5f);
            foreach (int side in new[] { -1, 1 })
                for (int i = 0; i < 6; i++)
                {
                    float t = (i - 2.5f) * 0.62f;
                    Look claw = ((Look)"#E4DFF4").Gloss(0.5f);
                    k.Bar(claw, new Vector3(t, 23.6f, side * 1.9f), new Vector3(t * 0.94f, 25.2f, side * 1.8f), 0.16f, 0.3f);
                    k.Bar(claw, new Vector3(t * 0.94f, 25.1f, side * 1.8f), new Vector3(t * 0.78f, 26.2f, side * 1.35f), 0.13f, 0.24f);
                    k.Bar(claw, new Vector3(side * 1.9f, 23.6f, t), new Vector3(side * 1.8f, 25.2f, t * 0.94f), 0.3f, 0.16f);
                    k.Bar(claw, new Vector3(side * 1.8f, 25.1f, t * 0.94f), new Vector3(side * 1.35f, 26.2f, t * 0.78f), 0.24f, 0.13f);
                }
            k.Halo("#FFE6BC", 0.42f, 0, 24.8f, -3f, 10f, 7f);
            using (k.At(6f, 0, 1.6f))      // One IFC beside it
            {
                k.Body(((Look)"#6E7FB4").To("#8C9BCE").Gloss(0.4f).With(Pat.Piers, 0.42f, 0.62f, 0.5f), Kit.RoundRect(3.6f, 3.4f, 0.4f, 1), 0, 10.6f);
                k.Body(((Look)"#FFE9C4").Glow(0.85f), Kit.RoundRect(3.6f, 3.4f, 0.4f, 1), 10.6f, 10.75f, 1.01f, 1.01f);
                k.Body(((Look)"#8C9BCE").With(Pat.Piers, 0.42f, 0.62f, 0.8f), Kit.RoundRect(3.6f, 3.4f, 0.4f, 1), 10.75f, 12f, 0.84f, 0.8f);
            }
        }

        /// <summary>The twin towers of the Macau ferry terminal, framed in red.</summary>
        static void ShunTak(Kit k)
        {
            Look red = ((Look)"#A83A56").Gloss(0.3f);
            k.Box(((Look)"#A08FB4").With(Pat.Bands, 0.8f, 0.6f, 0.9f), 0, 0, 0, 8.2f, 2f, 4f);
            foreach (int s in new[] { -1, 1 })
                using (k.At(s * 2.1f, 0, 0))
                {
                    k.Box(((Look)"#3A3F74").With(Pat.Glass, 0.46f, 0.6f, 0.5f), 0, 2f, 0, 3f, 9.6f, 3f);
                    foreach (float x in new[] { -1.5f, 1.5f }) k.Box(red, x, 2f, -1.55f, 0.22f, 9.8f, 0.2f);
                    foreach (float y in new[] { 2f, 6.6f, 11.4f }) k.Box(red, 0, y, -1.55f, 3.2f, 0.3f, 0.2f);
                    k.Box(((Look)"#FFC7B8").Glow(0.8f), 0, 11.75f, -1.5f, 2.9f, 0.08f, 0.1f);
                }
        }

        /// <summary>The Convention Centre: shells like the wings of a seabird above a hall of glass, right on the water.</summary>
        static void ConventionCentre(Kit k)
        {
            k.Box(((Look)"#8E82A6").Shade(0.6f), 0, 0, -0.8f, 15f, 0.8f, 5.6f);
            k.Body(((Look)"#8F86B8").With(Pat.Piers, 0.42f, 1.1f, 0.98f), Kit.RoundRect(12.6f, 5f, 1.8f, 4), 0.8f, 3f, 1, 1, true);
            k.Body(((Look)"#A79CC4").With(Pat.Piers, 0.42f, 0.9f, 0.98f), Kit.RoundRect(7.4f, 4f, 1.6f, 4), 3f, 4.2f, 1, 1, true);
            Look shell = ((Look)"#CFC6E2").To("#F2EAF4").Gloss(0.55f);
            void Wing(float cx, float cy, float half, float rise, float zf, float zb, float curl)
            {
                Vector3 F(float u, float v)
                {
                    float t = 2 * u - 1, e = 1 - Mathf.Abs(t);
                    return new Vector3(cx + t * half, cy + rise * Mathf.Sqrt(Mathf.Clamp01(1 - t * t * 0.94f)) * (0.55f + 0.45f * Mathf.Sin(v * Mathf.PI * 0.75f)) - 0.4f + curl * t * t * (1 - v), Mathf.Lerp(zf - 1.1f * e, zb, v));
                }
                k.Grid(shell, 18, 5, F);
                k.Grid(((Look)"#FFDDA4").Glow(0.75f), 18, 1, (u, v) => F(u, 0) + Vector3.down * (0.13f * (1 - v)));
            }
            Wing(-5f, 2.7f, 4.4f, 1.5f, -3.4f, 1.6f, 0.5f);
            Wing(5f, 2.7f, 4.4f, 1.5f, -3.4f, 1.6f, 0.5f);
            Wing(0, 3.5f, 5f, 2.1f, -3.9f, 2f, 0.35f);
            k.Halo("#FFD9A0", 0.5f, 0, 2.2f, -4.4f, 17f, 5f);
            k.Bar(((Look)"#F1EBE2").Glow(0.4f), new Vector3(6.8f, 0.8f, -2.6f), new Vector3(6.8f, 3.4f, -2.6f), 0.08f);
        }

        /// <summary>A Star Ferry pier in the old style: white arcades, a green roof and a little clock tower.</summary>
        static void CentralPier(Kit k)
        {
            Look white = ((Look)"#EFE6EC").Shade(0.78f, 1f), green = ((Look)"#3E7A72").Shade(0.8f, 1.1f);
            k.Box(white.With(Pat.Arches, 0.62f, 1.1f, 0.98f), 0, 0, 0, 5.4f, 1.15f, 2.4f);
            k.Box(white, 0, 1.15f, 0, 5.7f, 0.12f, 2.7f);
            k.Box(white.With(Pat.Arches, 0.62f, 0.9f, 0.95f), 0, 1.27f, 0.1f, 5f, 0.95f, 2.1f);
            k.Gable(green, white, 0, 2.22f, 0.1f, 5.1f, 2.4f, 0.8f, 0.16f);
            k.Box(white, 0, 2.2f, -0.6f, 1.1f, 1.9f, 1.1f);
            k.Disc(((Look)"#FFF6E2").Glow(), 0, 3.5f, -1.17f, 0.34f, 12);
            k.Box(white.Shade(1.1f, 1.1f), 0, 4.1f, -0.6f, 1.3f, 0.12f, 1.3f);
            k.Lathe(green, 0, 4.22f, -0.6f, 8, true, 0.5f, 0, 0.46f, 0.3f, 0.2f, 0.62f, 0.05f, 0.8f, 0.03f, 1.3f);
        }

        // ------------------------------------------------------------------ boats

        /// <summary>A hull seen from the side: bow to the right. sheer = how far bow and stern rise.</summary>
        static void Hull(Kit k, Look l, float length, float height, float beam, float sheer, float rake, Look trim)
        {
            Vector3 F(float u, float v)
            {
                float t = 2 * u - 1, full = Mathf.Sqrt(Mathf.Clamp01(1 - Mathf.Pow(Mathf.Abs(t), 3.2f)));
                return new Vector3(t * length / 2 + (t > 0 ? rake * v * t * t : -rake * 0.35f * v * t * t), v * (height + sheer * t * t), -beam / 2 * full * (0.62f + 0.38f * v));
            }
            k.Grid(l, 16, 3, F);
            k.Grid(trim, 16, 1, (u, v) => F(u, 1) + new Vector3(0, 0.02f + 0.08f * v, -0.03f));
            k.Grid(trim.Shade(0.8f, 0.8f), 16, 1, (u, v) => { var q = F(u, 1); q.z *= 1 - 2 * v; return q; }, 1, 1, true);   // deck
        }

        static void StarFerry(Kit k)
        {
            var b = k.Moving("StarFerry", 0, 0, 0);
            Look green = ((Look)"#2F6E58").Shade(0.7f, 1.05f), white = ((Look)"#F6EEEA").Shade(0.85f, 1f);
            Hull(b, green, 9.4f, 0.95f, 2.4f, 0.28f, 0.4f, white);
            b.Box(white.With(Pat.Bands, 0.5f, 0.85f, 0.98f), 0, 0.95f, 0, 8f, 0.85f, 1.9f);
            b.Box(green, 0, 1.8f, 0, 8.5f, 0.14f, 2.2f);
            b.Box(white.With(Pat.Bands, 0.5f, 0.8f, 0.98f), 0, 1.94f, 0, 6.8f, 0.8f, 1.7f);
            b.Box(green, 0, 2.74f, 0, 7.5f, 0.13f, 2f);
            foreach (int s in new[] { -1, 1 }) b.Body(white.With(Pat.Bands, 0.4f, 0.6f, 0.9f), Kit.RoundRect(1.1f, 1.2f, 0.4f, 3), 2.87f, 3.45f, 1, 1, true);
            b.Lathe(white, 0, 2.87f, 0, 10, false, 0.36f, 0, 0.34f, 0.9f); b.Lathe("#2B2836", 0, 3.77f, 0, 10, false, 0.35f, 0, 0.35f, 0.24f);
            for (float x = -4f; x <= 4f; x += 0.8f) b.Bulb(Champagne, x, 1.76f, -1.16f, 0.06f);
            b.Halo("#FFD9A0", 0.35f, 0, 1.6f, -1.6f, 13f, 4.4f);
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(7f, 0, 0); d.period = 90f; d.bob = 0.04f;
        }

        static void Junk(Kit k)
        {
            var b = k.Moving("Junk", 0, 0, 0);
            Look wood = ((Look)"#4A2E26").To("#7A4A34").With(Pat.Planks, 1f, 0.2f), sail = ((Look)"#8E1F33").To("#C8384A");
            Hull(b, wood, 7.4f, 0.85f, 1.9f, 0.75f, 0.7f, ((Look)"#C99A5A").Gloss(0.3f));
            b.Box(((Look)"#6A3E2E").With(Pat.Lattice, 0.34f, 0.5f, 0.9f), -1.9f, 1f, 0, 1.9f, 0.8f, 1.2f);
            b.Gable("#8A4A36", "#6A3E2E", -1.9f, 1.8f, 0, 2f, 1.4f, 0.3f, 0.12f);
            float[] mx = { -1.7f, 0.5f, 2.5f }, mh = { 4f, 5.6f, 3.6f };
            for (int i = 0; i < 3; i++)
            {
                b.Cyl("#5A3A2A", mx[i], 0.9f, 0.05f, 0.06f, mh[i] + 0.7f, 5);
                float h = mh[i], sw = h * 0.42f;
                Vector3 S(float u, float v) => new Vector3(mx[i] - 0.25f + u * sw * (0.72f + 0.5f * Mathf.Sin((v * 0.7f + 0.15f) * Mathf.PI)), 1.5f + v * h + u * u * h * 0.12f * (v - 0.3f), -0.1f - 0.28f * Mathf.Sin(u * Mathf.PI));
                b.Grid(sail, 5, 8, S);
                for (int j = 0; j <= 6; j++) { float v = j / 6f; b.Tube("#E0A860", 0.03f, 3, S(0, v) + Vector3.back * 0.03f, S(0.5f, v) + Vector3.back * 0.03f, S(1, v) + Vector3.back * 0.03f); }
            }
            foreach (float x in new[] { -3f, -1f, 1.4f, 3.4f }) { b.Ball(((Look)"#FF6A4A").Glow(), x, 1.62f, -0.7f, 0.12f, 0.15f, 0.12f, 6, 4); }
            b.Halo("#FFB27A", 0.35f, 0.4f, 1.8f, -1.2f, 10f, 4f);
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(-5f, 0, 0); d.period = 110f; d.bob = 0.07f; d.phase = 4f;
        }

        static void Yacht(Kit k)
        {
            var b = k.Moving("Yacht", 0, 0, 0);
            Look white = ((Look)"#F4EEF4").Gloss(0.5f), glass = ((Look)"#2A2F58").Gloss(0.9f);
            Hull(b, white.Shade(0.72f, 1f), 9f, 0.9f, 1.9f, 0.3f, 1.1f, PaleGold);
            b.Plate(glass, 0.2f, 1f, 0, 1.4f, -3.4f, 0, -3f, 0.62f, 1.9f, 0.62f, 3f, 0);
            b.Plate(white, 0, 1.6f, 0, 1.6f, -3.6f, 0, -3.5f, 0.14f, 1.8f, 0.14f, 2.3f, 0);
            b.Plate(glass, -0.4f, 1.74f, 0, 1.2f, -2.2f, 0, -1.9f, 0.5f, 0.9f, 0.5f, 1.7f, 0);
            b.Plate(white, -0.5f, 2.24f, 0, 1.4f, -2.4f, 0, -2.3f, 0.12f, 0.9f, 0.12f, 1.3f, 0);
            b.Bar(white, new Vector3(-0.8f, 2.3f, 0), new Vector3(-1.2f, 3.2f, 0), 0.1f);
            for (float x = -3.4f; x <= 2.6f; x += 0.5f) b.Bulb(Champagne, x, 1.02f, -0.98f, 0.05f);
            b.Halo("#FFE6C0", 0.34f, -0.4f, 1.4f, -1.2f, 11f, 3.6f);
            b.Bake(false);
            var d = b.root.gameObject.AddComponent<Drifter>(); d.path = new Vector3(4f, 0, 0); d.period = 130f; d.bob = 0.03f; d.phase = 20f;
        }

        // ------------------------------------------------------------------ the promenade

        public static IEnumerator MidHongKong(Transform p, System.Random r, float w)
        {
            // three heritage shophouses (茶餐廳 and 金鋪 side by side, a 餅家 further along); the rest is the open promenade, so the skyline stays in view
            var k = new Kit(p);
            Look stone = ((Look)"#E2D6D6").Gloss(0.2f);
            Paving(k, w, "#8E8098", "#5E4C66", "#D8B874");
            yield return HongKongShop(k, r, -31f, 0);
            yield return HongKongShop(k, r, -24.5f, 1);
            yield return HongKongShop(k, r, 28f, 2);
            NeonSign(k, -21.9f, 6.6f, -1.2f, "酒家", "#FF7FB0");
            PawnSign(k, 24.4f, 5.6f, -1.6f);
            yield return null;
            using (k.At(-3f, 0, 1.2f)) ClockTower(k);
            yield return null;
            yield return Balustrade(k, -19.5f, -5.1f, 2.7f, stone);
            yield return Balustrade(k, -0.9f, 24f, 2.7f, stone, 0.95f, 3.1f);
            foreach (float x in new[] { -18f, -9f, 3.5f, 11f, 18f, 23f, 34f }) { StreetLamp(k, x, 0, 5f, 2, Iron, "#FFE2AC"); yield return null; }
            for (float x = -16f; x < 24f; x += 4.5f) if (x < -6f || x > 0f) Bench(k, x, 1.6f, Walnut);
            yield return null;
            Look orchid = ((Look)"#D65C9E").To("#FFB3DC"), leaf = ((Look)"#2A5148").To("#6E9E76");
            Tree(k, r, -13.6f, 1.5f, 1f, Bark, leaf, orchid);
            yield return null;
            Tree(k, r, 15.2f, 1.5f, 1.05f, Bark, leaf, orchid);
            yield return null;
            Tree(k, r, 36f, 1.2f, 1.1f, Bark, leaf, orchid);
            yield return null;
            foreach (float x in new[] { -5.1f, -0.9f, 24f, -19.5f }) Urn(k, r, x, 1.05f, 2.68f, 0.7f, stone, Leaf, "#E8589A", "#FFB7D8", "#FFE9F2");
            yield return null;
            using (k.At(8f, 0, -2.7f)) Tram(k);
            yield return null;
            using (k.At(-27f, 0, -2.6f)) Taxi(k);
            yield return k.Baking(true, 0.22f);
        }

        /// <summary>Two storeys: an open shop with its goods in warm light, and French windows behind an iron balcony. 0 茶餐廳, 1 金鋪, 2 餅家.</summary>
        static IEnumerator HongKongShop(Kit k, System.Random r, float x, int kind)
        {
            const float w = 6f, zf = -1.35f;
            Look wall = kind == 0 ? ((Look)"#8FB3A0").To("#A9C7B2") : kind == 1 ? ((Look)"#B98A8E").To("#D3A9A6") : ((Look)"#DCC096").To("#EBD6B0");
            Look wood = (kind == 0 ? ((Look)"#1F5A46").To("#2E7459") : kind == 1 ? ((Look)"#6E1024").To("#8E1C34") : ((Look)"#7A4A30").To("#99633F")).Gloss(0.45f);
            Look cloth = kind == 0 ? "#2F7A5C" : kind == 1 ? "#8E1830" : "#C8485A";
            Look stone = ((Look)"#EADFD6").Gloss(0.15f);
            using (k.At(x, 0, 0.6f))
            {
                // ---- the room behind the open front
                k.Box(((Look)"#8C7468").With(Pat.Slabs, 0.5f, 0.5f, 0.6f), 0, 0, -0.5f, w - 0.3f, 0.12f, 1.78f);
                k.Panel(((Look)(kind == 1 ? "#B4202E" : "#F0B870")).To(kind == 1 ? "#E2604A" : "#FFE2AE").Glow(0.8f), 0, 0.12f, 0.34f, w - 0.5f, 3f);
                k.Box(wood.Shade(0.8f), 0, 0.12f, 0.3f, w - 0.5f, 0.8f, 0.08f);
                k.Box(Gold, 0, 0.92f, 0.28f, w - 0.5f, 0.05f, 0.08f);
                k.Box(wall, 0, 0, 1.1f, w - 0.02f, 3.5f, 1.4f);
                foreach (int s in new[] { -1, 1 })
                {
                    k.Box(wood, s * (w / 2 - 0.24f), 0, -0.45f, 0.48f, 3.4f, 1.78f);
                    k.Box(stone.Shade(0.85f), s * (w / 2 - 0.24f), 0, -0.47f, 0.58f, 0.4f, 1.86f);
                    k.Box(Gold, s * (w / 2 - 0.24f), 2.5f, -0.47f, 0.56f, 0.1f, 1.84f);
                    k.Box(wood.Shade(1.25f, 1.25f), s * (w / 2 - 0.24f), 0.6f, zf - 0.01f, 0.26f, 1.7f, 0.06f);
                }
                k.Box(wood, 0, 2.72f, -0.45f, w + 0.02f, 0.78f, 1.8f);
                for (int i = -1; i <= 1; i++) Pendant(k, i * 1.65f, 2.42f, -0.62f, 0.4f, 1.15f, kind == 1 ? Gold : ((Look)"#F2E6D0").Gloss(0.4f));
                switch (kind)
                {
                    case 0: ChaChaanTeng(k, wood); break;
                    case 1: GoldShop(k, wood); break;
                    default: Bakery(k, wood); break;
                }
                yield return null;
                // ---- sign and awning
                Sign(k, kind == 0 ? "茶餐廳" : kind == 1 ? "金鋪" : "餅家", 0, 3.12f, zf - 0.1f, w - 0.9f, 0.62f, kind == 2 ? ((Look)"#F7EAD2").Glow(0.5f) : wood.Shade(0.75f, 0.9f), kind == 2 ? "#7A1C2E" : "#FFD98A", 4.8f, Gold);
                k.Halo("#FFD08A", 0.24f, 0, 3.1f, zf - 0.4f, 7f, 2.4f);
                Awning(k, cloth, kind != 1, 0, 2.74f, zf - 0.1f, w - 0.3f, 0.36f, 0.86f, 12);
                yield return null;
                // ---- upper floor
                k.Box(stone, 0, 3.5f, -0.35f, w + 0.16f, 0.14f, 2.1f);
                GrandFloor(k, r, w, 3.64f, zf + 0.12f, 1.9f, 3, wall, stone, true, kind == 1 ? 1 : 2, 0.75f);
                for (int i = -1; i <= 1; i++) if (i != 0 || kind == 2) Blossoms(k, r, new Vector3(i * 1.95f, 3.86f, zf - 0.62f), new Vector3(0.6f, 0.2f, 0.18f), 9, 0.09f, Leaf, kind == 1 ? "#F2C04E" : "#E8589A", "#FFE3EC");
                k.Halo("#FFC98A", 0.26f, 0, 1.4f, zf - 0.3f, 8f, 4f);
                k.Pool("#FFD29A", 0.5f, 0, -2.6f, 8.4f, 4.6f);
            }
        }

        static void ChaChaanTeng(Kit k, Look wood)
        {
            Look leather = ((Look)"#8E2434").Gloss(0.5f);
            for (int i = 0; i < 3; i++)
                using (k.At(-1.72f + i * 1.72f, 0.12f, -0.5f))
                {
                    foreach (int s in new[] { -1, 1 })
                    {
                        k.Box(wood, s * 0.66f, 0, 0, 0.12f, 1.05f, 0.9f);
                        k.Box(leather, s * 0.55f, 0.34f, 0, 0.12f, 0.62f, 0.84f);
                        k.Box(leather, s * 0.44f, 0.28f, 0, 0.3f, 0.14f, 0.84f);
                    }
                    k.Cyl(Gold, 0, 0, 0, 0.05f, 0.62f, 6);
                    k.Box(Marble, 0, 0.62f, 0, 0.5f, 0.07f, 0.8f);
                    k.Lathe("#FFF8EC", -0.1f, 0.69f, -0.24f, 8, true, 0.05f, 0, 0.08f, 0.12f);
                    k.Lathe("#C98A5A", -0.1f, 0.79f, -0.24f, 8, false, 0.07f, 0, 0.0f, 0.005f);
                    k.Ball(((Look)"#D98A3E").To("#F5C766"), 0.12f, 0.73f, -0.2f, 0.1f, 0.07f, 0.1f, 7, 4);
                }
            Sign(k, "奶茶", -1.35f, 1.5f, 0.24f, 1.5f, 0.56f, ((Look)"#8E1C2E").Glow(0.45f), "#FFF1D6", 3f, Gold);
            Sign(k, "菠蘿油", 1.35f, 1.5f, 0.24f, 1.5f, 0.56f, ((Look)"#F7E3B4").Glow(0.6f), "#7A1C2E", 3f, Gold);
        }

        static void GoldShop(Kit k, Look wood)
        {
            for (int i = 0; i < 3; i++)
                using (k.At(-1.66f + i * 1.66f, 0.12f, -0.62f))
                {
                    k.Box(wood.Shade(0.8f), 0, 0, 0, 1.44f, 0.7f, 0.7f);
                    k.Box(Gold, 0, 0.66f, 0, 1.5f, 0.06f, 0.76f);
                    k.Box(((Look)"#FFF1CE").Glow(0.95f), 0, 0.72f, 0.06f, 1.38f, 0.34f, 0.5f);
                    for (int j = 0; j < 3; j++)
                    {
                        float jx = -0.44f + j * 0.44f;      // necklaces on velvet busts
                        k.Lathe(((Look)"#4A0E1C").Gloss(0.2f), jx, 0.73f, -0.24f, 8, true, 0.11f, 0, 0.12f, 0.1f, 0.05f, 0.2f, 0.05f, 0.27f);
                        k.Arc(Gold.Glow(0.35f), jx, 0.9f, -0.37f, 0.06f, 0.095f, 0.02f, 180, 360, 8);
                        k.Bulb(((Look)"#FFE9A8").Glow(), jx, 0.79f, -0.39f, 0.035f);
                    }
                    k.Box(PaleGold, 0, 1.06f, 0.06f, 1.44f, 0.05f, 0.56f);
                }
            foreach (int s in new[] { -1, 1 }) k.Panel(((Look)"#FFE2A0").With(Pat.Lattice, 0.24f, 0.24f, 0.7f), s * 1.75f, 1.35f, 0.32f, 1.3f, 1.1f);
            k.Disc(Gold.Glow(0.35f), 0, 1.6f, 0.26f, 0.5f, 24);
            k.Disc(((Look)"#A3182C").Glow(0.3f), 0, 1.6f, 0.24f, 0.42f, 24);
            k.Text("金", Hex("#FFE7A0"), 0, 1.6f, 0.2f, 4.8f);
        }

        static void Bakery(Kit k, Look wood)
        {
            using (k.At(0, 0.12f, -0.9f))
            {
                k.Box(wood, 0, 0, 0, 4.7f, 0.6f, 0.6f);
                for (int i = 0; i < 6; i++) k.Box(wood.Shade(1.25f, 1.25f), -1.95f + i * 0.78f, 0.1f, -0.31f, 0.6f, 0.4f, 0.03f);
                k.Box(Gold, 0, 0.6f, 0, 4.78f, 0.05f, 0.66f);
                k.Box(((Look)"#FFE9C4").Glow(0.9f), 0, 0.65f, 0.12f, 4.6f, 0.36f, 0.34f);
                k.Box(Marble, 0, 1.01f, 0, 4.78f, 0.05f, 0.62f);
                for (int i = 0; i < 9; i++)
                {
                    float tx = -2f + i * 0.5f;                                                     // egg tarts behind the glass
                    k.Lathe("#C98644", tx, 0.67f, -0.17f, 8, false, 0.11f, 0, 0.16f, 0.08f);
                    k.Lathe(((Look)"#FFD25A").Glow(0.5f), tx, 0.75f, -0.17f, 8, false, 0.14f, 0, 0f, 0.01f);
                }
                foreach (float cx in new[] { -1.7f, 1.7f })
                {
                    Look cream = ((Look)"#FFF3E6").Shade(0.9f), rose = "#F08AA6";                     // tiered cakes on stands
                    k.Lathe(PaleGold, cx, 1.06f, 0, 10, true, 0.16f, 0, 0.04f, 0.04f, 0.04f, 0.14f, 0.32f, 0.18f);
                    k.Cyl(cream, cx, 1.24f, 0, 0.28f, 0.17f, 14); k.Cyl(rose, cx, 1.24f, 0, 0.29f, 0.04f, 14);
                    k.Cyl(cream, cx, 1.41f, 0, 0.2f, 0.15f, 14); k.Cyl(rose, cx, 1.41f, 0, 0.21f, 0.035f, 14);
                    k.Cyl(cream, cx, 1.56f, 0, 0.12f, 0.13f, 12);
                    k.Ball(((Look)"#D9365E").With(Pat.Rose, 1, 1, 0.5f, 3), cx, 1.72f, -0.02f, 0.08f, 0, 0, 7, 4);
                }
                for (int i = 0; i < 5; i++) k.Ball(((Look)"#C97E34").To("#F6CB6A"), -0.88f + i * 0.44f, 1.12f, -0.05f, 0.19f, 0.12f, 0.17f, 8, 5);
            }
            k.Box(wood, 0, 1.62f, 0.2f, 4.9f, 0.06f, 0.34f);
            for (int i = 0; i < 7; i++) k.Ball(((Look)"#B96E30").To("#F0BE62"), -1.95f + i * 0.65f, 1.78f, 0.14f, 0.24f, 0.12f, 0.12f, 8, 5);
        }

        /// <summary>A tall shop sign over the street: lacquer in a gilded frame, letters and border of neon.</summary>
        static void NeonSign(Kit k, float x, float y, float z, string text, string neon)
        {
            float h = text.Length * 1.05f + 0.6f;
            k.Box(Iron, x, y + h / 2 + 0.16f, z + 0.8f, 0.09f, 0.09f, 1.9f);
            k.Box(Gold, x, y - h / 2 - 0.08f, z, 1.44f, h + 0.16f, 0.26f);
            k.Box(((Look)"#3A1020").Gloss(0.5f), x, y - h / 2, z - 0.04f, 1.28f, h, 0.24f);
            Look tube = ((Look)neon).Glow(1.1f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Box(tube, x + s * 0.55f, y - h / 2 + 0.1f, z - 0.18f, 0.045f, h - 0.2f, 0.03f);
                k.Box(tube, x, y + s * (h / 2 - 0.1f) - 0.02f, z - 0.18f, 1.1f, 0.045f, 0.03f);
                k.Lathe(PaleGold, x + s * 0.5f, y + h / 2 + 0.08f, z, 8, true, 0.1f, 0, 0.05f, 0.08f, 0.09f, 0.18f, 0, 0.32f);
            }
            var t = k.Text(string.Join("\n", text.ToCharArray()), Hex(neon), x, y, z - 0.2f, 6.4f);
            t.lineSpacing = -22;
            k.Halo(neon, 0.4f, x, y, z + 0.2f, 4.8f, h + 3f);
        }

        /// <summary>Pawnshop sign (蝠鼠吊金錢): a bat, for luck, holding a gourd-shaped board with 押; lacquer, gold and a line of neon.</summary>
        static void PawnSign(Kit k, float x, float y, float z)
        {
            using (k.At(x, y, z))
            {
                Look red = ((Look)"#7A1428").Gloss(0.6f), neon = ((Look)"#FF7A8E").Glow(1.05f);
                k.Box(Iron, 0, 0.98f, 1f, 0.08f, 0.08f, 2f);
                foreach (int s in new[] { -1, 1 })
                {
                    var wing = new float[] { 0, 0.5f, 0, 0.82f, 0.34f, 1.02f, 0.8f, 1.12f, 1.24f, 1.36f, 1.18f, 1.02f, 1.0f, 0.82f, 0.82f, 0.88f, 0.64f, 0.7f, 0.46f, 0.76f, 0.26f, 0.56f };
                    if (s < 0)
                    {
                        // mirrored, and in reverse so the outline stays clockwise
                        var q = new float[wing.Length]; int n = wing.Length / 2;
                        for (int i = 0; i < n; i++) { int j = i == 0 ? 0 : n - i; q[2 * i] = -wing[2 * j]; q[2 * i + 1] = wing[2 * j + 1]; }
                        wing = q;
                    }
                    k.Plate(Gold, 0, 0, 0.03f, 0.1f, wing);
                    using (k.At(new Vector3(0, 0.06f, 0), Vector3.zero, new Vector3(0.88f, 0.93f, 1))) k.Plate(red, 0, 0, -0.03f, 0.08f, wing);
                }
                k.Ball(red, 0, 0.72f, -0.04f, 0.2f, 0.22f, 0.14f, 10, 6);
                foreach (int s in new[] { -1, 1 }) { k.Cyl(red, s * 0.1f, 0.88f, -0.04f, 0.05f, 0.16f, 5, 0f); k.Bulb(Champagne, s * 0.07f, 0.76f, -0.17f, 0.03f); }
                k.Box(Gold, 0, 0.14f, 0, 0.12f, 0.4f, 0.1f);
                foreach (var (cy, cr) in new[] { (-0.1f, 0.34f), (-0.92f, 0.66f) })
                {
                    k.Arc(Gold, 0, cy, 0, 0.02f, cr, 0.16f, 0, 360, 24);
                    k.Disc(red, 0, cy, -0.1f, cr * 0.9f, 24);
                    k.Disc(neon, 0, cy, -0.12f, cr * 0.84f, 24, cr * 0.84f - 0.05f);
                }
                k.Text("押", Hex("#FFD98A"), 0, -0.93f, -0.16f, 8f);
                k.Halo("#FF8A9A", 0.34f, 0, -0.7f, -0.3f, 3.6f, 3.4f);
            }
        }

        /// <summary>The Clock Tower of Tsim Sha Tsui: brick with granite corners, four clocks, an open belfry and a copper dome.</summary>
        static void ClockTower(Kit k)
        {
            Look brick = ((Look)"#A84C3C").To("#C0624A").With(Pat.Bricks, 0.42f, 0.16f, 0.62f), stone = ((Look)"#EDE3DA").Gloss(0.2f), copper = ((Look)"#3F8578").To("#7FC0AC").Gloss(0.35f);
            k.Box(stone.Shade(0.8f, 0.9f), 0, 0, 0, 3.5f, 0.2f, 3.4f);
            k.Box(stone.Shade(0.9f), 0, 0.2f, 0, 3f, 0.22f, 2.9f);
            k.Box(stone.With(Pat.Bricks, 0.7f, 0.4f, 0.55f), 0, 0.42f, 0, 2.6f, 1.2f, 2.5f);
            k.Box(brick, 0, 1.62f, 0, 2.2f, 6.9f, 2.2f);
            // door, windows and the corners of granite
            k.Panel(WarmRoom, 0, 0.42f, -1.262f, 0.8f, 1.7f);
            k.ArchWall(stone, 0, 0.42f, -1.32f, 1.24f, 2.1f, 0.16f, 0.78f, 1.2f, 8);
            k.Box(Walnut, 0, 0.42f, -1.29f, 0.06f, 1.6f, 0.04f);
            for (int i = 0; i < 13; i++)
                foreach (int s in new[] { -1, 1 }) k.Box(stone, s * (1.1f - (i % 2 == 0 ? 0.17f : 0.12f)), 1.66f + i * 0.52f, 0, i % 2 == 0 ? 0.4f : 0.3f, 0.36f, 2.28f);
            foreach (float y in new[] { 3.5f, 5.2f })
            {
                k.Box(stone, 0, y, 0, 2.4f, 0.16f, 2.4f);
                k.Panel(WarmRoom, 0, y + 0.36f, -1.112f, 0.42f, 1f);
                k.ArchWall(stone, 0, y + 0.3f, -1.15f, 0.72f, 1.2f, 0.1f, 0.4f, 0.75f, 6);
            }
            k.Box(stone, 0, 6.36f, 0, 2.5f, 0.2f, 2.5f);
            // the clock
            k.Box(stone.Shade(0.95f), 0, 6.56f, 0, 2.3f, 1.86f, 2.3f);
            k.Disc(Gold, 0, 7.5f, -1.17f, 0.8f, 28);
            k.Disc(((Look)"#FFF0D2").Glow(1f), 0, 7.5f, -1.19f, 0.69f, 28);
            for (int i = 0; i < 12; i++)
                using (k.At(new Vector3(0, 7.5f, -1.2f), new Vector3(0, 0, i * 30))) k.Box("#4A2A38", 0, 0.5f, 0, i % 3 == 0 ? 0.07f : 0.04f, 0.13f, 0.01f);
            k.Bar("#3A2030", new Vector3(0, 7.5f, -1.22f), new Vector3(0, 7.96f, -1.22f), 0.055f, 0.02f);
            k.Bar("#3A2030", new Vector3(0, 7.5f, -1.22f), new Vector3(0.32f, 7.5f, -1.22f), 0.07f, 0.02f);
            k.Halo("#FFE6B8", 0.4f, 0, 7.5f, -1.5f, 3.4f, 3.4f);
            // cornice, belfry, dome
            k.Box(stone, 0, 8.42f, 0, 2.6f, 0.16f, 2.6f); k.Box(stone.Shade(1.05f, 1.05f), 0, 8.58f, 0, 2.86f, 0.14f, 2.86f);
            foreach (int s in new[] { -1, 1 }) k.Lathe(stone, s * 1.18f, 8.72f, -1.18f, 8, true, 0.17f, 0, 0.07f, 0.1f, 0.16f, 0.28f, 0f, 0.62f);
            k.Panel(WarmRoom, 0, 8.72f, 0.1f, 1.3f, 1.3f);
            for (int i = 0; i < 8; i++) { float a = (i * 45 + 22.5f) * Mathf.Deg2Rad; k.Cyl(stone, Mathf.Cos(a) * 0.82f, 8.72f, Mathf.Sin(a) * 0.82f, 0.1f, 1.2f, 7); }
            k.Lathe(stone, 0, 9.92f, 0, 16, false, 1.02f, 0, 1.02f, 0.14f, 1.12f, 0.2f, 1.12f, 0.28f);
            k.Lathe(copper, 0, 10.2f, 0, 16, true, 0.98f, 0, 0.94f, 0.3f, 0.76f, 0.66f, 0.42f, 0.94f, 0.14f, 1.06f, 0.1f, 1.2f);
            k.Lathe(PaleGold, 0, 11.4f, 0, 8, true, 0.12f, 0, 0.13f, 0.1f, 0.03f, 0.22f, 0.025f, 1.0f, 0f, 1.1f);
            k.Halo("#FFD59A", 0.34f, 0, 9.3f, -1.2f, 3.4f, 2.6f);
        }

        /// <summary>A Ding Ding tram dressed for the wedding: racing green and cream with gilded lines, 囍 between garlands of roses.</summary>
        static void Tram(Kit k)
        {
            Look green = ((Look)"#1C5A44").To("#2C7858").Gloss(0.55f), cream = ((Look)"#F2E7CE").Gloss(0.4f), glass = ((Look)"#4A4260").With(Pat.Glass, 0.84f, 0.7f, 0.98f, 12);
            var plan = Kit.RoundRect(5.7f, 1.7f, 0.42f, 4);
            k.Body(((Look)"#241F2E").Gloss(0.2f), Kit.RoundRect(5.2f, 1.5f, 0.3f, 2), 0.12f, 0.4f);
            foreach (float x in new[] { -1.75f, -0.95f, 0.95f, 1.75f }) Wheel(k, x, 0.26f, -0.7f, 0.26f, 0.2f, "#8A8494");
            void Line(float y, Look l, float h = 0.05f) => k.Body(l, plan, y, y + h, 1.012f, 1.012f, true);
            k.Body(green, plan, 0.36f, 1.08f, 1, 1, true);
            Line(0.44f, Gold); Line(1.02f, Gold);
            k.Body(glass, plan, 1.08f, 1.78f, 0.995f, 0.995f, true);
            k.Body(cream, plan, 1.78f, 1.94f, 1.01f, 1.01f, true);
            k.Body(green, plan, 1.94f, 2.52f, 1, 1, true);
            Line(1.94f, Gold); Line(2.47f, Gold);
            k.Body(glass, plan, 2.52f, 3.2f, 0.995f, 0.995f, true);
            k.Body(cream, plan, 3.2f, 3.36f, 1.01f, 1.01f, true);
            k.Body(cream.Shade(0.92f), plan, 3.36f, 3.6f, 1.01f, 0.9f, true);
            k.Body(green.Shade(0.8f), plan, 3.6f, 3.68f, 0.9f, 0.84f, true);
            // panel with 囍 and roses
            Sign(k, "囍", 0.4f, 2.23f, -0.9f, 2.6f, 0.54f, ((Look)"#A31C36").Glow(0.3f), "#FFE3A0", 3.9f, Gold);
            var rnd = new System.Random(8);
            foreach (int s in new[] { -1, 1 })
                for (int i = 0; i < 4; i++)
                    k.Ball(((Look)(i % 2 == 0 ? "#F7A8BE" : "#FFF0EC")).With(Pat.Rose, 1, 1, 0.5f, i + 1), 0.4f + s * (0.46f + i * 0.22f), 2.22f + (i % 2) * 0.06f, -1.0f, 0.13f, 0.13f, 0.08f, 8, 5);
            for (int i = 0; i < 5; i++) Garland(k, rnd, new Vector3(-2.35f + i * 0.94f, 0.98f, -0.93f), new Vector3(-1.41f + i * 0.94f, 0.98f, -0.93f), 0.2f, 6, 0.075f, Leaf, "#F7A8BE", "#FFF3EE");
            k.Tube(Iron, 0.03f, 4, new Vector3(1.4f, 3.7f, 0), new Vector3(0.2f, 5.3f, 0));
            k.Box(Iron, 1.3f, 3.62f, 0, 0.7f, 0.14f, 0.5f);
            foreach (int s in new[] { -1, 1 }) k.Ball(Champagne, s * 2.8f, 0.72f, -0.4f, 0.1f, 0, 0, 7, 5);
            k.Halo("#FFD79A", 0.1f, 0, 2.1f, -1.2f, 8f, 4.6f);
            k.Pool("#FFD79A", 0.42f, 0, -1.2f, 7.4f, 3f);
        }

        /// <summary>The red taxi with its silver roof.</summary>
        static void Taxi(Kit k)
        {
            Look red = ((Look)"#A81828").To("#DB3A3E").Gloss(0.85f), silver = ((Look)"#D8D6DE").Gloss(0.8f), glass = ((Look)"#2A2C48").To("#5E6690").Gloss(1f), chrome = ((Look)"#DAD8E2").Metal(0.8f);
            float Ends(float u, float p) => Mathf.Pow(Mathf.Clamp01(1 - Mathf.Pow(Mathf.Abs(2 * u - 1), p)), 0.4f);
            Loft(k, red, 22, 7, -2.05f, 2.05f, u => 0.34f, u => 0.5f + 0.52f * Ends(u, 12) - 0.05f * Mathf.Abs(2 * u - 1), u => 0.55f + 0.27f * Ends(u, 10), 0.34f);
            Loft(k, glass, 14, 6, -1.35f, 1.0f, u => 0.9f, u => 0.94f + 0.62f * Mathf.Pow(Mathf.Clamp01(1 - Mathf.Pow(Mathf.Abs(2 * u - 1), 5)), 0.62f), u => 0.72f, 0.3f);
            Loft(k, silver, 12, 5, -0.98f, 0.62f, u => 1.5f, u => 1.52f + 0.1f * Ends(u, 5), u => 0.7f, 0.35f);
            foreach (float x in new[] { -0.92f, -0.16f, 0.6f }) k.Bar(silver, new Vector3(x * 1.12f, 0.98f, -0.73f), new Vector3(x, 1.54f, -0.7f), 0.075f, 0.05f);
            k.Box(chrome, 0, 0.62f, -0.83f, 3.6f, 0.035f, 0.03f);
            k.Box(chrome, 0, 0.36f, -0.8f, 2.1f, 0.06f, 0.05f);
            foreach (float x in new[] { -0.52f, 0.3f }) k.Box(chrome, x, 0.78f, -0.84f, 0.2f, 0.03f, 0.03f);
            foreach (float x in new[] { -1.28f, 1.28f }) { k.Arc(((Look)"#1A1620"), x, 0.35f, -0.72f, 0.02f, 0.44f, 0.26f, 0, 180, 12); Wheel(k, x, 0.33f, -0.78f, 0.33f, 0.2f, chrome); }
            k.Ball(((Look)"#FFF3D0").Glow(1.1f), -2f, 0.66f, -0.52f, 0.1f, 0.1f, 0.12f, 8, 5);
            k.Ball(((Look)"#FF4A4A").Glow(0.8f), 2f, 0.68f, -0.52f, 0.07f, 0.09f, 0.12f, 8, 5);
            k.Box(((Look)"#FFE7A8").Glow(1f), -0.18f, 1.62f, 0, 0.62f, 0.2f, 0.26f);
            k.Box(chrome, -0.18f, 1.6f, 0, 0.72f, 0.04f, 0.32f);
            k.Halo("#FFE9B8", 0.5f, -2.1f, 0.66f, -0.8f, 1.6f, 1.2f);
            k.Pool("#FFE9B8", 0.4f, -3.3f, -0.5f, 3.4f, 1.6f);
        }

        // ------------------------------------------------------------------ the near pavement

        public static IEnumerator FrontHongKong(Transform p, System.Random r, float w)
        {
            var k = new Kit(p);
            NearPaving(k, w, "#CDBFC6", "#8C7488", "#D8B874");
            // the green railings of the city, with gilded caps
            Look green = ((Look)"#1E5242").To("#2E7459").Gloss(0.5f);
            for (float x = -w / 2; x < w / 2; x += 2.4f)
            {
                k.Lathe(green, x, 0.05f, 0.4f, 8, true, 0.11f, 0, 0.1f, 0.1f, 0.055f, 0.16f, 0.055f, 0.82f);
                k.Lathe(Gold, x, 0.82f, 0.4f, 8, true, 0.065f, 0, 0.085f, 0.03f, 0.05f, 0.06f, 0.08f, 0.11f, 0.05f, 0.17f, 0f, 0.19f);
                k.Box(Gold, x + 1.2f, 0.8f, 0.4f, 2.3f, 0.055f, 0.07f);
                k.Box(green, x + 1.2f, 0.62f, 0.4f, 2.3f, 0.035f, 0.05f);
                k.Box(green, x + 1.2f, 0.17f, 0.4f, 2.3f, 0.05f, 0.05f);
                for (int i = 1; i < 8; i++) k.Box(green, x + i * 0.3f, 0.2f, 0.4f, 0.032f, 0.6f, 0.032f);
                for (int i = 0; i < 7; i++) k.Arc(Gold, x + 0.45f + i * 0.3f, 0.728f, 0.4f, 0.043f, 0.0725f, 0.03f, 0, 360, 8);
                yield return null;
            }
            for (float x = -w / 2 + 5; x < w / 2; x += 16f) Urn(k, r, x, 0.05f, -0.6f, 0.76f, ((Look)"#E9DED6").Gloss(0.25f), Leaf, "#E8589A", "#FFB7D8", "#FFEAF3");
            yield return k.Baking(true, 0.18f, 0.5f);
        }
    }
}
