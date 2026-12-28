using System.Collections.Generic;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Everything that glows softly: halos around lamps and lanterns, light falling on the ground, the disc of the sun and
    /// the moon, and ribbons that fade out (horizon haze, shading along the kerb). All of it is plain geometry with the
    /// vertex-colour material, so it adds no real-time light, and MeshKit.Merge joins the glows of a street into one mesh.
    /// </summary>
    public static class SoftLight
    {
        static Texture2D glowTex, sunTex, moonTex;
        static Material glowMat;
        static readonly Dictionary<Color, Mesh> quads = new Dictionary<Color, Mesh>();

        /// <summary>White dot that fades smoothly to nothing at its edge.</summary>
        public static Texture2D GlowTexture => glowTex != null ? glowTex : glowTex = Bake(128, (x, y) =>
        {
            float k = Mathf.Clamp01(1 - (x * x + y * y));
            return new Color(1, 1, 1, k * k);
        });

        public static Texture2D SunTexture => sunTex != null ? sunTex : sunTex = Bake(128, (x, y) => new Color(1, 1, 1, Edge(x, y)));

        /// <summary>Full moon with a few faint seas.</summary>
        public static Texture2D MoonTexture => moonTex != null ? moonTex : moonTex = Bake(128, (x, y) =>
        {
            float sea = 0;
            foreach (var s in moonSeas)
                sea = Mathf.Max(sea, Mathf.SmoothStep(0, 1, (1 - new Vector2(x - s.x, y - s.y).magnitude / s.z) * 1.6f));
            float shade = 1 - 0.085f * sea - 0.05f * (x * x + y * y);
            return new Color(shade, shade, shade * 0.985f, Edge(x, y));
        });

        static readonly Vector3[] moonSeas =   // x, y, radius
        {
            new Vector3(-0.34f, 0.26f, 0.42f), new Vector3(0.1f, 0.42f, 0.27f), new Vector3(-0.16f, -0.16f, 0.36f), new Vector3(0.38f, 0.02f, 0.25f), new Vector3(0.16f, -0.5f, 0.2f),
        };

        static Texture2D cloudTex;

        /// <summary>Four billowing clouds (2 x 2), lit from above: brightness in the colour, softness in the alpha.</summary>
        public static Texture2D CloudTexture
        {
            get
            {
                if (cloudTex != null) return cloudTex;
                const int W = 512, H = 256;
                var px = new Color32[W * H];
                for (int n = 0; n < 4; n++)
                {
                    // billows of different size sitting on a level base; each is lit from above
                    var r = new System.Random(n * 31 + 5);
                    var puffs = new Vector3[11];
                    for (int i = 0; i < puffs.Length; i++)
                    {
                        float t = i / (puffs.Length - 1f) * 2 - 1, size = Mathf.Lerp(0.3f, 0.1f, Mathf.Abs(t + 0.17f * n - 0.25f)) * (0.75f + 0.5f * (float)r.NextDouble());
                        puffs[i] = new Vector3(t * 0.66f, -0.27f + size * 0.72f + (float)r.NextDouble() * 0.08f, size * 1.4f);
                    }
                    for (int j = 0; j < H / 2; j++)
                        for (int i = 0; i < W / 2; i++)
                        {
                            float x = (i + 0.5f) / (W / 2) * 2 - 1, y = ((j + 0.5f) / (H / 2) * 2 - 1) * 0.5f, body = 0, up = 0, sum = 1e-4f;
                            foreach (var q in puffs)
                            {
                                float dx = (x - q.x) / 1.1f, dy = (y - q.y) / (y < q.y ? 0.6f : 1f), d = 1 - Mathf.Sqrt(dx * dx + dy * dy) / q.z;
                                if (d <= 0) continue;
                                body = Mathf.Max(body, d);
                                up += (dy - dx * 0.35f) / q.z * d * d; sum += d * d;
                            }
                            byte a = 0; float s = 1;
                            if (body > 0.001f)
                            {
                                float wisps = Mathf.PerlinNoise(x * 5 + n * 7.7f + 20, y * 6.5f + 20) * 0.5f + Mathf.PerlinNoise(x * 12 + n * 3.1f + 40, y * 15 + 40) * 0.32f + Mathf.PerlinNoise(x * 27 + 60, y * 31 + n + 60) * 0.18f;
                                float edge = Mathf.Clamp01((1 - Mathf.Abs(x)) * 9) * Mathf.Clamp01((0.5f - Mathf.Abs(y)) * 14);
                                a = (byte)(240 * edge * Mathf.SmoothStep(0, 1, (body * 1.7f + (wisps - 0.5f) * 0.8f - 0.1f) / 0.62f));
                                s = Mathf.Lerp(0.8f, 1f, Mathf.SmoothStep(0, 1, 0.56f + up / sum * 0.62f + (wisps - 0.5f) * 0.6f + y * 0.7f));
                            }
                            px[(n / 2 * H / 2 + j) * W + n % 2 * W / 2 + i] = new Color32((byte)(255 * s * 0.99f), (byte)(255 * s * 0.985f), (byte)(255 * Mathf.Min(1, s * 1.05f)), a);
                        }
                }
                cloudTex = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
                cloudTex.SetPixels32(px);
                cloudTex.Apply(true, true);
                return cloudTex;
            }
        }

        public static void Cloud(Transform parent, Material mat, Vector3 pos, float width, float height, int kind)
        {
            float u = kind % 2 * 0.5f + 0.004f, v = kind / 2 * 0.5f + 0.008f;
            var mesh = Build("Cloud",
                new List<Vector3> { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) },
                new List<Color> { Color.white, Color.white, Color.white, Color.white },
                new List<Vector2> { new Vector2(u, v), new Vector2(u + 0.492f, v), new Vector2(u + 0.492f, v + 0.484f), new Vector2(u, v + 0.484f) },
                new List<int> { 0, 2, 1, 0, 3, 2 });
            ModelFactory.Part(parent, mesh, Color.white, pos, new Vector3(width, height, 1), default, true).GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        static float Edge(float x, float y) => Mathf.Clamp01((0.97f - Mathf.Sqrt(x * x + y * y)) * 42f);

        static Texture2D Bake(int size, System.Func<float, float, Color> at)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    px[y * size + x] = at((x + 0.5f) / size * 2 - 1, (y + 0.5f) / size * 2 - 1);
            tex.SetPixels(px);
            tex.Apply(true, true);
            return tex;
        }

        // ------------------------------------------------------------------ glows (the alpha of the colour is the strength)

        /// <summary>A glow facing the camera.</summary>
        public static void Halo(Transform parent, Color c, Vector3 pos, float width, float height)
            => Add(parent, Quad(c), pos, new Vector3(width, height, 1), Vector3.zero);

        /// <summary>Light falling on the ground: <paramref name="width"/> along the street, <paramref name="depth"/> across it.</summary>
        public static void Pool(Transform parent, Color c, Vector3 pos, float width, float depth)
            => Add(parent, Quad(c), pos, new Vector3(width, depth, 1), new Vector3(90, 0, 0));

        /// <summary>A twinkle: four long rays that taper off, bright at any hour. <paramref name="size"/> = from tip to tip, <paramref name="waist"/> = how broad it is where the rays meet.</summary>
        public static void Twinkle(Transform parent, Color c, Vector3 pos, float size, float waist = 0.075f, float turn = 0)
        {
            var v = new List<Vector3> { Vector3.zero }; var uv = new List<Vector2> { Vector2.one * 0.5f }; var tri = new List<int>();
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4, r = i % 2 == 0 ? 0.5f : waist, fade = i % 2 == 0 ? 0.36f : 0.12f;      // the texture is weaker the further from its middle
                v.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r)); uv.Add(new Vector2(0.5f + Mathf.Cos(a) * fade, 0.5f + Mathf.Sin(a) * fade));
                tri.Add(0); tri.Add((i + 1) % 8 + 1); tri.Add(i + 1);
            }
            Color k = Vertex(c, 1); var col = new List<Color>(); foreach (var _ in v) col.Add(k);
            Add(parent, Build("Twinkle", v, col, uv, tri), pos, new Vector3(size, size, 1), new Vector3(0, 0, turn));
        }

        /// <summary>Faint cone of light hanging from <paramref name="pos"/>.</summary>
        public static void Cone(Transform parent, Color c, Vector3 pos, float bottomWidth, float height)
        {
            var v = new List<Vector3>(); var col = new List<Color>(); var uv = new List<Vector2>(); var tri = new List<int>();
            const int nx = 6, ny = 4;
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float u = i * 2f / nx - 1, down = j / (float)ny;
                    v.Add(new Vector3(u * Mathf.Lerp(0.16f, 0.5f, down), -down, 0));
                    col.Add(Vertex(c, (1 - u * u) * (1 - down * down)));
                    uv.Add(Vector2.one * 0.5f);   // the middle of the glow texture: solid white
                    if (i == nx || j == ny) continue;
                    int a = j * (nx + 1) + i, b = a + nx + 1;
                    tri.AddRange(new[] { a, a + 1, b, b, a + 1, b + 1 });
                }
            Add(parent, Build("LightCone", v, col, uv, tri), pos, new Vector3(bottomWidth, height, 1), Vector3.zero);
        }

        /// <summary>A searchlight beam rising from <paramref name="parent"/>: narrow and bright below, wide and gone at the top.</summary>
        public static void Beam(Transform parent, Color c, float topWidth, float height)
        {
            var v = new List<Vector3>(); var col = new List<Color>(); var uv = new List<Vector2>(); var tri = new List<int>();
            const int nx = 4, ny = 5;
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float u = i * 2f / nx - 1, up = j / (float)ny;
                    v.Add(new Vector3(u * Mathf.Lerp(0.05f, 0.5f, up), up, 0));
                    col.Add(Vertex(c, (1 - u * u) * Mathf.Pow(1 - up, 1.3f)));
                    uv.Add(Vector2.one * 0.5f);
                    if (i == nx || j == ny) continue;
                    int a = j * (nx + 1) + i, b = a + nx + 1;
                    tri.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                }
            Add(parent, Build("Beam", v, col, uv, tri), Vector3.zero, new Vector3(topWidth, height, 1), Vector3.zero);
        }

        /// <summary>Only light, nothing solid (left out of the pictures of the things that carry one).</summary>
        public static bool IsGlow(Renderer r) => glowMat != null && r.sharedMaterial == glowMat;

        static void Add(Transform parent, Mesh mesh, Vector3 pos, Vector3 scale, Vector3 euler)
        {
            if (glowMat == null) glowMat = new Material(ModelFactory.VertexMaterial) { name = "Glow", mainTexture = GlowTexture };
            ModelFactory.Part(parent, mesh, Color.white, pos, scale, euler, true).GetComponent<MeshRenderer>().sharedMaterial = glowMat;
        }

        static Mesh Quad(Color c)
        {
            if (quads.TryGetValue(c, out var m) && m != null) return m;
            Color k = Vertex(c, 1);
            return quads[c] = Build("GlowQuad",
                new List<Vector3> { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) },
                new List<Color> { k, k, k, k },
                new List<Vector2> { Vector2.zero, Vector2.right, Vector2.one, Vector2.up },
                new List<int> { 0, 2, 1, 0, 3, 2 });
        }

        /// <summary>Vertex colours are not converted by Unity, so they have to be linear already.</summary>
        static Color Vertex(Color c, float strength) { var l = c.linear; l.a = c.a * strength; return l; }

        // ------------------------------------------------------------------ ribbons

        /// <summary>A long white band across the view that fades between <paramref name="rows"/>: (position, opacity).</summary>
        public static Transform Ribbon(Transform parent, string name, Material mat, float halfWidth, params (Vector3 at, float alpha)[] rows)
        {
            var v = new List<Vector3>(); var col = new List<Color>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int i = 0; i < rows.Length; i++)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    v.Add(rows[i].at + Vector3.right * side * halfWidth);
                    col.Add(new Color(1, 1, 1, rows[i].alpha));
                    uv.Add(Vector2.one * 0.5f);
                }
                if (i > 0) { int a = i * 2 - 2; tri.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }); }
            }
            var t = ModelFactory.Part(parent, Build(name, v, col, uv, tri), Color.white, Vector3.zero, Vector3.one, default, true);
            t.name = name;
            t.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return t;
        }

        static Mesh Build(string name, List<Vector3> v, List<Color> col, List<Vector2> uv, List<int> tri)
        {
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetColors(col); m.SetUVs(0, uv); m.SetTriangles(tri, 0);
            m.RecalculateBounds();
            return m;
        }
    }
}
