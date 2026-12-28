using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace WeddingRun
{
    /// <summary>Patterns drawn by the scenery shader. The numbers have to match Scenery.shader.</summary>
    public enum Pat
    {
        None = 0,
        Glass = 1, Windows = 2, Bands = 3, Arches = 4, Piers = 5,   // walls with windows: amount = share of lit ones at night
        Bricks = 6, Slabs = 7,                                      // amount = brightness of the joints
        Tiles = 8, Leaves = 9, Water = 10, Rose = 11, Lattice = 12, Planks = 13, Stripes = 14,
        Inlay = 15,                                                 // polished floor: slabs with small dark insets
    }

    /// <summary>How a surface looks. A colour or a "#hex" string is a plain matt surface; the methods return refined copies.</summary>
    public struct Look
    {
        public Color low, high;                     // colour at the foot and at the top of the part
        public float gloss, glow, metal, haze, amount;
        public Pat pat;
        public float cw, ch;                        // width and height of one window, brick, tile …
        public int seed;

        public static implicit operator Look(Color c) => new Look { low = c, high = c, cw = 1, ch = 1, amount = 0.5f };
        public static implicit operator Look(string hex) => Kit.Hex(hex);

        public Look To(Color top) { var l = this; l.high = top; return l; }
        public Look To(string top) => To(Kit.Hex(top));
        public Look Shade(float foot, float top = 1f) { var l = this; l.low = Kit.Dim(low, foot); l.high = Kit.Dim(high, top); return l; }
        public Look Gloss(float g) { var l = this; l.gloss = g; return l; }
        public Look Glow(float g = 1f) { var l = this; l.glow = g; return l; }
        public Look Metal(float g = 0.7f) { var l = this; l.metal = 1; l.gloss = g; return l; }
        public Look Haze(float h) { var l = this; l.haze = h; return l; }
        public Look With(Pat p, float cellWidth, float cellHeight, float amount = 0.5f, int seed = 0)
        {
            var l = this; l.pat = p; l.cw = cellWidth; l.ch = cellHeight; l.amount = amount; l.seed = seed; return l;
        }
        public Look Plain() { var l = this; l.pat = Pat.None; return l; }
    }

    /// <summary>
    /// Builds scenery straight into one mesh: every part is added to the same lists, faces that can never be seen from the
    /// road are left out, and the whole street is drawn in one call with the scenery material.
    /// Lengths are metres; y is the underside of a part, x and z its middle. Unity's camera looks along +z.
    /// </summary>
    public sealed partial class Kit
    {
        /// <summary>The scenery material (assigned at start-up).</summary>
        public static Material Material;
        /// <summary>The same for what neither casts nor receives shadows: left out of the passes that prepare them.</summary>
        static Material Distant
        {
            get
            {
                if (distant == null) { distant = new Material(Material) { name = "WR_SceneryDistant" }; distant.SetShaderPassEnabled("ShadowCaster", false); }
                return distant;
            }
        }
        static Material distant;

        public readonly Transform root;
        /// <summary>Haze added to everything built from now on (0 … 1): pushes a row of buildings into the distance.</summary>
        public float haze;
        /// <summary>Keep the faces that look away from the road (for parts that turn).</summary>
        public bool all;
        /// <summary>The mesh is for something that will be copied: it stays when one of the copies goes.</summary>
        public bool shared;

        /// <summary>Working lists. A finished kit hands them on to the next one, so that building a stage leaves hardly anything for the garbage collector.</summary>
        sealed class Lists
        {
            public readonly List<Vector3> pos = new List<Vector3>(), nor = new List<Vector3>();
            public readonly List<Paint> paint = new List<Paint>();
            public readonly List<int> tri = new List<int>(), map = new List<int>(), sorted = new List<int>();
            public readonly List<Corner> corner = new List<Corner>();
        }
        static readonly Stack<Lists> spare = new Stack<Lists>();

        // A vertex takes 36 bytes in two streams. The first one is all that shadows and depth need to read.
        struct Corner { public Vector3 pos; public uint normal; }
        struct Paint
        {
            public Color32 color; public Vector2 uv;
            public Color32 what;        // pattern, its seed, its amount
            public uint surface;        // gloss, own light, haze, metal
        }
        static readonly VertexAttributeDescriptor[] layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4, 0),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4, 1), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2, 1),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4, 1), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.SNorm8, 4, 1),
        };

        /// <summary>Four signed bytes; <paramref name="one"/> is the byte that stands for 1.</summary>
        static uint Pack(float x, float y, float z, float w, float one)
        {
            uint Byte(float f) => (byte)(sbyte)Mathf.Clamp((int)(f * one + (f < 0 ? -0.5f : 0.5f)), -127, 127);
            return Byte(x) | Byte(y) << 8 | Byte(z) << 16 | Byte(w) << 24;
        }

        Lists lists;
        List<Vector3> pos, nor;
        List<Paint> paint;
        List<int> tri;
        Matrix4x4 m = Matrix4x4.identity, nm = Matrix4x4.identity;
        bool flip;
        Color32 cWhat; uint cSurface;
        int serial;

        public Kit(Transform root)
        {
            this.root = root;
            lists = spare.Count > 0 ? spare.Pop() : new Lists();
            pos = lists.pos; nor = lists.nor; paint = lists.paint; tri = lists.tri;
        }

        // ------------------------------------------------------------------ colours

        static readonly Dictionary<string, Color> hexes = new Dictionary<string, Color>();
        public static Color Hex(string hex)
        {
            if (!hexes.TryGetValue(hex, out var c)) { ColorUtility.TryParseHtmlString(hex, out c); hexes[hex] = c; }
            return c;
        }
        public static Color Dim(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a);
        public static Color Mix(string a, string b, float t) => Color.Lerp(Hex(a), Hex(b), t);

        // ------------------------------------------------------------------ placing

        public readonly struct Frame : IDisposable
        {
            readonly Kit k; readonly Matrix4x4 old;
            internal Frame(Kit k, Matrix4x4 old) { this.k = k; this.old = old; }
            public void Dispose() => k.Set(old);
        }

        /// <summary>Everything inside the using-block is built relative to this place.</summary>
        public Frame At(float x, float y, float z, float yaw = 0, float scale = 1) => At(new Vector3(x, y, z), new Vector3(0, yaw, 0), Vector3.one * scale);
        public Frame At(Vector3 p, Vector3 euler, Vector3 scale)
        {
            var old = m;
            Set(m * Matrix4x4.TRS(p, Quaternion.Euler(euler), scale));
            return new Frame(this, old);
        }
        public Frame At(Vector3 p, Vector3 euler) => At(p, euler, Vector3.one);

        void Set(Matrix4x4 x) { m = x; nm = x.inverse.transpose; flip = x.determinant < 0; }

        public Vector3 World(Vector3 p) => m.MultiplyPoint3x4(p);
        float Size => m.GetColumn(0).magnitude;

        // ------------------------------------------------------------------ vertices

        static bool IsWall(Pat p) => p >= Pat.Glass && p <= Pat.Piers;

        void Use(in Look l)
        {
            int s = l.seed != 0 ? l.seed : IsWall(l.pat) || l.pat == Pat.Leaves ? ++serial % 211 + 1 : 0;
            cWhat = new Color32((byte)l.pat, (byte)s, (byte)(Mathf.Clamp(l.amount, 0.01f, 0.98f) * 255 + 0.5f), 0);
            cSurface = Pack(l.gloss, l.glow, 1 - (1 - l.haze) * (1 - haze), l.metal, 64);
        }

        int Add(Vector3 p, Vector3 n, Color c, float u, float v)
        {
            pos.Add(m.MultiplyPoint3x4(p));
            nor.Add(nm.MultiplyVector(n).normalized);
            paint.Add(new Paint { color = c, uv = new Vector2(u, v), what = cWhat, surface = cSurface });
            return pos.Count - 1;
        }

        /// <summary>Turned away from the road, or an underside below eye level.</summary>
        bool Hidden(Vector3 n, Vector3 p) => !all && (n.z > 0.6f || (n.y < -0.8f && p.y < 5f));

        void Tri(int a, int b, int c)
        {
            Vector3 n = nor[a] + nor[b] + nor[c];
            if (Hidden(n.normalized, pos[a])) return;
            tri.Add(a);
            if (flip) { tri.Add(c); tri.Add(b); } else { tri.Add(b); tri.Add(c); }
        }

        void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color low, Color high, float u0, float u1, float v0, float v1)
        {
            Vector3 n = Vector3.Cross(b - a, d - a);
            if (n.sqrMagnitude < 1e-12f) n = Vector3.Cross(c - b, d - b);
            n.Normalize();
            if (Hidden(nm.MultiplyVector(n).normalized, m.MultiplyPoint3x4(a))) return;
            int i = Add(a, n, low, u0, v0);
            Add(b, n, high, u0, v1); Add(c, n, high, u1, v1); Add(d, n, low, u1, v0);
            Tri(i, i + 1, i + 2); Tri(i, i + 2, i + 3);
        }

        /// <summary>A smooth curve through all points, t = 0 … 1.</summary>
        public static Vector3 Curve(Vector3[] p, float t)
        {
            int n = p.Length - 1;
            float x = Mathf.Clamp01(t) * n;
            int i = Mathf.Min(n - 1, (int)x);
            Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(n, i + 2)];
            x -= i;
            return b + 0.5f * x * (c - a + x * (2 * a - 5 * b + 4 * c - d + x * (3 * (b - c) + d - a)));
        }

        static int Cells(float length, float cell) => Mathf.Max(1, Mathf.RoundToInt(length / Mathf.Max(0.01f, cell)));

        // ------------------------------------------------------------------ flat parts

        /// <summary>Four corners, clockwise as seen from outside: bottom left, top left, top right, bottom right.</summary>
        public void Quad(in Look l, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float nu = 0, float nv = 0)
        {
            Use(l);
            if (nu <= 0) nu = l.pat == Pat.None ? 1 : Cells((d - a).magnitude, l.cw);
            if (nv <= 0) nv = l.pat == Pat.None ? 1 : Cells((b - a).magnitude, l.ch);
            Face(a, b, c, d, l.low, l.high, 0, nu, 0, nv);
        }

        /// <summary>A flat rectangle facing the road.</summary>
        public void Panel(in Look l, float x, float y, float z, float w, float h)
            => Quad(l, new Vector3(x - w / 2, y, z), new Vector3(x - w / 2, y + h, z), new Vector3(x + w / 2, y + h, z), new Vector3(x + w / 2, y, z));

        /// <summary>Ground from x0 to x1 and z0 to z1. The pattern runs in metres from the origin, so it joins at the ends of a strip.</summary>
        public void Ground(in Look l, float x0, float x1, float z0, float z1, float y)
        {
            Use(l);
            Vector3 a = new Vector3(x0, y, z0), b = new Vector3(x0, y, z1), c = new Vector3(x1, y, z1), d = new Vector3(x1, y, z0);
            Face(a, b, c, d, l.low, l.high, x0 / l.cw, x1 / l.cw, z0 / l.ch, z1 / l.ch);
        }

        public void Box(in Look l, float x, float y, float z, float w, float h, float d)
        {
            Use(l);
            float x0 = x - w / 2, x1 = x + w / 2, y1 = y + h, z0 = z - d / 2, z1 = z + d / 2;
            bool p = l.pat != Pat.None;
            int nx = p ? Cells(w, l.cw) : 1, ny = p ? Cells(h, l.ch) : 1, nz = p ? Cells(d, l.cw) : 1;
            Face(new Vector3(x0, y, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y, z0), l.low, l.high, 0, nx, 0, ny);
            Face(new Vector3(x1, y, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y, z1), l.low, l.high, nx, nx + nz, 0, ny);
            Face(new Vector3(x0, y, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y, z0), l.low, l.high, -nz, 0, 0, ny);
            if (all) Face(new Vector3(x1, y, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y, z1), l.low, l.high, 0, nx, 0, ny);
            if (IsWall(l.pat)) cWhat.r = 0;
            Color top = IsWall(l.pat) ? Dim(l.high, 0.8f) : l.high;
            Face(new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), top, top, 0, nx, 0, nz);
            Color under = Dim(l.low, 0.75f);
            Face(new Vector3(x0, y, z1), new Vector3(x0, y, z0), new Vector3(x1, y, z0), new Vector3(x1, y, z1), under, under, 0, nx, 0, nz);
        }

        /// <summary>A box turned by <paramref name="euler"/> around its middle.</summary>
        public void Slab(in Look l, Vector3 centre, Vector3 size, Vector3 euler)
        {
            using (At(centre, euler)) Box(l, 0, -size.y / 2, 0, size.x, size.y, size.z);
        }

        /// <summary>A square bar from a to b.</summary>
        public void Bar(in Look l, Vector3 a, Vector3 b, float thick, float deep = 0)
        {
            Vector3 d = b - a; float len = d.magnitude;
            if (len < 1e-4f) return;
            Vector3 f = Vector3.ProjectOnPlane(Vector3.forward, d);
            var q = Quaternion.LookRotation(f.sqrMagnitude < 1e-6f * len * len ? Vector3.up : f, d);
            var old = m;
            Set(m * Matrix4x4.TRS((a + b) / 2, q, Vector3.one));
            Box(l, 0, -len / 2, 0, thick, len, deep > 0 ? deep : thick);
            Set(old);
        }

        // ------------------------------------------------------------------ bodies over a plan

        /// <summary>
        /// Upright walls over a plan: points in x and z, anticlockwise as seen from above (front edge from left to right).
        /// The plan is scaled by s0 at the foot and by s1 at the top.
        /// </summary>
        public void Body(in Look l, Vector2[] plan, float y0, float y1, float s0 = 1, float s1 = 1, bool round = false, bool cap = true)
        {
            Use(l);
            int n = plan.Length;
            bool p = l.pat != Pat.None;
            float around = 0;
            for (int i = 0; i < n; i++) around += (plan[(i + 1) % n] - plan[i]).magnitude;
            float s = Mathf.Max(s0, s1), k = p ? Cells(around * s, l.cw) / around : 1 / around, nv = p ? Cells(y1 - y0, l.ch) : 1, u = 0;
            for (int i = 0; i < n; i++)
            {
                Vector2 a = plan[i], b = plan[(i + 1) % n], e = b - a;
                float w = round || !p ? e.magnitude * k : Cells(e.magnitude * s, l.cw);
                Vector3 A = new Vector3(a.x * s0, y0, a.y * s0), B = new Vector3(a.x * s1, y1, a.y * s1), C = new Vector3(b.x * s1, y1, b.y * s1), D = new Vector3(b.x * s0, y0, b.y * s0);
                if (!round) Face(A, B, C, D, l.low, l.high, u, u + w, 0, nv);
                else
                {
                    Vector2 before = a - plan[(i + n - 1) % n], after = plan[(i + 2) % n] - b;
                    float slope = (s0 - s1) * a.magnitude / Mathf.Max(0.01f, y1 - y0);
                    Vector3 na = Side(before.normalized + e.normalized, slope), nb = Side(e.normalized + after.normalized, slope);
                    int q = Add(A, na, l.low, u, 0); Add(B, na, l.high, u, nv); Add(C, nb, l.high, u + w, nv); Add(D, nb, l.low, u + w, 0);
                    Tri(q, q + 1, q + 2); Tri(q, q + 2, q + 3);
                }
                u += w;
            }
            if (cap && World(new Vector3(0, y1, 0)).y < 7f) Cap(l, plan, y1, s1);
        }

        static Vector3 Side(Vector2 along, float slope) => new Vector3(along.y, slope * along.magnitude, -along.x).normalized;

        void Cap(in Look l, Vector2[] plan, float y, float s)
        {
            if (IsWall(l.pat)) cWhat.r = 0;
            Color c = IsWall(l.pat) ? Dim(l.high, 0.8f) : l.high;
            Vector2 mid = Vector2.zero;
            foreach (var q in plan) mid += q / plan.Length;
            int o = Add(new Vector3(mid.x * s, y, mid.y * s), Vector3.up, c, 0, 0), first = pos.Count;
            foreach (var q in plan) Add(new Vector3(q.x * s, y, q.y * s), Vector3.up, c, q.x, q.y);
            for (int i = 0; i < plan.Length; i++) Tri(o, first + (i + 1) % plan.Length, first + i);
        }

        public static Vector2[] Rect(float w, float d) => new[] { new Vector2(-w / 2, -d / 2), new Vector2(w / 2, -d / 2), new Vector2(w / 2, d / 2), new Vector2(-w / 2, d / 2) };

        /// <summary>Regular polygon; <paramref name="turn"/> in degrees, 0 = a corner towards the road.</summary>
        public static Vector2[] Ngon(int n, float r, float turn = 0)
        {
            var p = new Vector2[n];
            for (int i = 0; i < n; i++) { float a = (turn - 90 + i * 360f / n) * Mathf.Deg2Rad; p[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; }
            return p;
        }

        /// <summary>Rectangle with rounded (n &gt; 1) or cut (n = 1) corners.</summary>
        public static Vector2[] RoundRect(float w, float d, float r, int n = 4)
        {
            var p = new List<Vector2>();
            var c = new[] { new Vector2(w / 2 - r, -d / 2 + r), new Vector2(w / 2 - r, d / 2 - r), new Vector2(-w / 2 + r, d / 2 - r), new Vector2(-w / 2 + r, -d / 2 + r) };
            for (int i = 0; i < 4; i++)
                for (int j = 0; j <= n; j++)
                {
                    float a = (-90 + i * 90 + j * 90f / n) * Mathf.Deg2Rad;
                    p.Add(c[i] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
                }
            return p.ToArray();
        }

        // ------------------------------------------------------------------ round parts

        /// <summary>A turned shape: pairs of (radius, height) from the foot to the top.</summary>
        public void Lathe(in Look l, float x, float y, float z, int seg, bool soft, params float[] ry)
        {
            Use(l);
            int n = ry.Length / 2;
            float yMin = ry[1], yMax = ry[2 * n - 1], rMax = 0;
            for (int i = 0; i < n; i++) rMax = Mathf.Max(rMax, ry[2 * i]);
            bool p = l.pat != Pat.None;
            float nu = p ? Cells(2 * Mathf.PI * rMax, l.cw) : 1, span = Mathf.Max(1e-4f, yMax - yMin);
            for (int i = 0; i + 1 < n; i++)
            {
                float r0 = ry[2 * i], y0 = ry[2 * i + 1], r1 = ry[2 * i + 2], y1 = ry[2 * i + 3];
                Vector2 s = Slope(ry, i), a = soft && i > 0 ? (s + Slope(ry, i - 1)).normalized : s, b = soft && i + 2 < n ? (s + Slope(ry, i + 1)).normalized : s;
                Color ca = Color.Lerp(l.low, l.high, (y0 - yMin) / span), cb = Color.Lerp(l.low, l.high, (y1 - yMin) / span);
                float va = p ? y0 / l.ch : 0, vb = p ? y1 / l.ch : 1;
                int first = pos.Count;
                for (int j = 0; j <= seg; j++)
                {
                    float t = (j * 360f / seg - 90) * Mathf.Deg2Rad, cs = Mathf.Cos(t), sn = Mathf.Sin(t), u = j * nu / seg;
                    Add(new Vector3(x + cs * r0, y + y0, z + sn * r0), new Vector3(cs * a.x, a.y, sn * a.x), ca, u, va);
                    Add(new Vector3(x + cs * r1, y + y1, z + sn * r1), new Vector3(cs * b.x, b.y, sn * b.x), cb, u, vb);
                }
                for (int j = 0; j < seg; j++) { int q = first + j * 2; Tri(q, q + 1, q + 3); Tri(q, q + 3, q + 2); }
            }
            if (ry[2 * n - 2] > 0.005f && World(new Vector3(x, y + yMax, z)).y < 7f)
            {
                var plan = Ngon(seg, ry[2 * n - 2]);
                using (At(x, y, z)) Cap(l, plan, yMax, 1);
            }
        }

        static Vector2 Slope(float[] ry, int i)
        {
            float dr = ry[2 * i + 2] - ry[2 * i], dy = ry[2 * i + 3] - ry[2 * i + 1];
            return new Vector2(dy, -dr).normalized;
        }

        /// <summary>Upright column or cone.</summary>
        public void Cyl(in Look l, float x, float y, float z, float r, float h, int seg = 10, float top = -1)
            => Lathe(l, x, y, z, seg, false, r, 0, top < 0 ? r : top, h);

        /// <summary>A round disc facing the road (clock faces, coins, round windows).</summary>
        public void Disc(in Look l, float x, float y, float z, float r, int seg = 16, float inner = 0)
        {
            Use(l);
            int first = pos.Count;
            for (int j = 0; j <= seg; j++)
            {
                float t = j * 2 * Mathf.PI / seg, cs = Mathf.Cos(t), sn = Mathf.Sin(t);
                Color c = Color.Lerp(l.low, l.high, sn * 0.5f + 0.5f);
                Add(new Vector3(x + cs * inner, y + sn * inner, z), Vector3.back, c, cs * inner / r, sn * inner / r);
                Add(new Vector3(x + cs * r, y + sn * r, z), Vector3.back, c, cs, sn);
            }
            for (int j = 0; j < seg; j++) { int q = first + j * 2; Tri(q, q + 3, q + 1); if (inner > 0) Tri(q, q + 2, q + 3); }
        }

        public void Ball(in Look l, float x, float y, float z, float rx, float ry = 0, float rz = 0, int seg = 10, int rings = 6)
        {
            if (ry <= 0) ry = rx;
            if (rz <= 0) rz = rx;
            Use(l);
            int first = pos.Count;
            for (int i = 0; i <= rings; i++)
            {
                float b = (i / (float)rings - 0.5f) * Mathf.PI, cb = Mathf.Cos(b), sb = Mathf.Sin(b);
                Color c = Color.Lerp(l.low, l.high, sb * 0.5f + 0.5f);
                for (int j = 0; j <= seg; j++)
                {
                    float t = (j * 360f / seg - 90) * Mathf.Deg2Rad, cs = Mathf.Cos(t), sn = Mathf.Sin(t);
                    var p = new Vector3(cs * cb, sb, sn * cb);
                    bool rose = l.pat == Pat.Rose;
                    Add(new Vector3(x + p.x * rx, y + p.y * ry, z + p.z * rz), new Vector3(p.x / rx, p.y / ry, p.z / rz), c, rose ? p.x : j * rx * 6.3f / seg / l.cw, rose ? p.y : i * ry * 3.1f / rings / l.ch);
                }
            }
            for (int i = 0; i < rings; i++)
                for (int j = 0; j < seg; j++)
                {
                    int q = first + i * (seg + 1) + j, up = q + seg + 1;
                    if (i > 0) Tri(q, up, q + 1);
                    if (i < rings - 1) Tri(q + 1, up, up + 1);
                }
        }

        /// <summary>A small blossom: a dome of petals facing the road (much lighter than a ball).</summary>
        public void Bloom(in Look l, float x, float y, float z, float r)
        {
            Use(l);
            int q = pos.Count; const int n = 7;
            Add(new Vector3(x, y, z - r), Vector3.back, l.high, 0, 0);
            for (int ring = 0; ring < 2; ring++)
            {
                float m = ring == 0 ? 0.62f : 1f, d = ring == 0 ? 0.76f : 0.12f;
                for (int j = 0; j < n; j++)
                {
                    float t = (j + ring * 0.5f) * 2 * Mathf.PI / n, cs = Mathf.Cos(t) * m, sn = Mathf.Sin(t) * m;
                    Add(new Vector3(x + cs * r, y + sn * r, z - d * r), new Vector3(cs, sn, -d), Color.Lerp(l.low, l.high, sn * 0.5f + 0.5f), cs, sn);
                }
            }
            for (int j = 0; j < n; j++)
            {
                int a = q + 1 + j, b = q + 1 + (j + 1) % n, c = a + n, e = b + n;
                Tri(q, b, a); Tri(a, b, c); Tri(b, e, c);
            }
        }

        /// <summary>A tiny lamp (a double pyramid).</summary>
        public void Bulb(in Look l, float x, float y, float z, float r)
        {
            Use(l);
            int q = pos.Count;
            Add(new Vector3(x, y - r, z), new Vector3(0, -0.4f, -1), l.low, 0, 0); Add(new Vector3(x - r, y, z), new Vector3(-1, 0, -0.4f), l.low, 0, 0);
            Add(new Vector3(x, y, z - r), Vector3.back, l.high, 0, 0); Add(new Vector3(x + r, y, z), new Vector3(1, 0, -0.4f), l.low, 0, 0);
            Add(new Vector3(x, y + r, z), new Vector3(0, 0.4f, -1), l.high, 0, 0);
            Tri(q, q + 1, q + 2); Tri(q, q + 2, q + 3); Tri(q + 1, q + 4, q + 2); Tri(q + 2, q + 4, q + 3);
        }

        // ------------------------------------------------------------------ curved surfaces

        /// <summary>Surface f(u, v), u to the right and v upwards as seen from outside; the pattern repeats cu × cv times.</summary>
        public void Grid(in Look l, int nu, int nv, Func<float, float, Vector3> f, float cu = 1, float cv = 1, bool soft = true, Func<float, float, Vector2> uv = null)
        {
            Use(l);
            const float e = 0.004f;
            Vector3 Normal(float u, float v)
            {
                var n = Vector3.Cross(f(u, Mathf.Min(1, v + e)) - f(u, Mathf.Max(0, v - e)), f(Mathf.Min(1, u + e), v) - f(Mathf.Max(0, u - e), v));
                float q = n.sqrMagnitude;                       // Vector3.normalized gives up on vectors as short as these
                return q < 1e-16f ? Vector3.zero : n / Mathf.Sqrt(q);
            }
            Vector2 At2(float u, float v) => uv != null ? uv(u, v) : new Vector2(u * cu, v * cv);
            if (soft)
            {
                int first = pos.Count;
                for (int j = 0; j <= nv; j++)
                    for (int i = 0; i <= nu; i++)
                    {
                        float u = i / (float)nu, v = j / (float)nv;
                        var n = Normal(u, v);
                        if (n == Vector3.zero) n = Normal(Mathf.Clamp(u, 0.02f, 0.98f), Mathf.Clamp(v, 0.02f, 0.98f));
                        var t = At2(u, v);
                        Add(f(u, v), n, Color.Lerp(l.low, l.high, v), t.x, t.y);
                    }
                for (int j = 0; j < nv; j++)
                    for (int i = 0; i < nu; i++)
                    {
                        int q = first + j * (nu + 1) + i, up = q + nu + 1;
                        Tri(q, up, up + 1); Tri(q, up + 1, q + 1);
                    }
                return;
            }
            for (int j = 0; j < nv; j++)
                for (int i = 0; i < nu; i++)
                {
                    float u0 = i / (float)nu, u1 = (i + 1f) / nu, v0 = j / (float)nv, v1 = (j + 1f) / nv;
                    Vector2 s = At2(u0, v0), t = At2(u1, v1);
                    Face(f(u0, v0), f(u0, v1), f(u1, v1), f(u1, v0), Color.Lerp(l.low, l.high, v0), Color.Lerp(l.low, l.high, v1), s.x, t.x, s.y, t.y);
                }
        }

        /// <summary>A round bar along a path.</summary>
        public void Tube(in Look l, float r, int seg, params Vector3[] path) => Tube(l, r, r, seg, path);
        public void Tube(in Look l, float r0, float r1, int seg, params Vector3[] path)
        {
            Use(l);
            int n = path.Length, first = pos.Count;
            Vector3 side = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                Vector3 d = (path[Mathf.Min(n - 1, i + 1)] - path[Mathf.Max(0, i - 1)]).normalized;
                if (side == Vector3.zero) side = Vector3.Cross(d, Mathf.Abs(d.z) > 0.9f ? Vector3.up : Vector3.forward).normalized;
                side = (side - d * Vector3.Dot(side, d)).normalized;
                Vector3 other = Vector3.Cross(d, side);
                float k = i / (n - 1f), r = Mathf.Lerp(r0, r1, k);
                Color c = Color.Lerp(l.low, l.high, k);
                for (int j = 0; j <= seg; j++)
                {
                    float a = j * 2 * Mathf.PI / seg;
                    Vector3 o = side * Mathf.Cos(a) + other * Mathf.Sin(a);
                    Add(path[i] + o * r, o, c, j, i);
                }
            }
            for (int i = 0; i + 1 < n; i++)
                for (int j = 0; j < seg; j++)
                {
                    int q = first + i * (seg + 1) + j, up = q + seg + 1;
                    Tri(q, up + 1, up); Tri(q, q + 1, up + 1);
                }
        }

        /// <summary>Points of a rope hanging between a and b.</summary>
        public static Vector3[] Hang(Vector3 a, Vector3 b, float sag, int n)
        {
            var p = new Vector3[n + 1];
            for (int i = 0; i <= n; i++) { float t = i / (float)n; p[i] = Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4 * t * (1 - t)); }
            return p;
        }

        /// <summary>Part of a ring standing upright: radii r0 to r1, from angle a0 to a1 (degrees, 0 = right, 90 = up), d deep.</summary>
        public void Arc(in Look l, float x, float y, float z, float r0, float r1, float d, float a0, float a1, int seg)
        {
            Use(l);
            float zf = z - d / 2, zb = z + d / 2;
            for (int i = 0; i < seg; i++)
            {
                float s = Mathf.Lerp(a1, a0, i / (float)seg) * Mathf.Deg2Rad, t = Mathf.Lerp(a1, a0, (i + 1f) / seg) * Mathf.Deg2Rad;
                Vector3 S = new Vector3(Mathf.Cos(s), Mathf.Sin(s)), T = new Vector3(Mathf.Cos(t), Mathf.Sin(t)), o = new Vector3(x, y, 0);
                Vector3 F = Vector3.forward * zf, B = Vector3.forward * zb;
                float u = i * r1 * Mathf.Abs(a1 - a0) * Mathf.Deg2Rad / seg / l.cw, w = (i + 1) * r1 * Mathf.Abs(a1 - a0) * Mathf.Deg2Rad / seg / l.cw;
                Face(o + S * r0 + F, o + S * r1 + F, o + T * r1 + F, o + T * r0 + F, l.low, l.high, u, w, 0, 1);
                Face(o + S * r1 + F, o + S * r1 + B, o + T * r1 + B, o + T * r1 + F, l.high, l.high, u, w, 0, 1);
                Face(o + S * r0 + B, o + S * r0 + F, o + T * r0 + F, o + T * r0 + B, Dim(l.low, 0.8f), Dim(l.low, 0.8f), u, w, 0, 1);
            }
        }

        /// <summary>A wall with an arched opening: ow wide, its sides oh high, the round part on top of them.</summary>
        public void ArchWall(in Look l, float x, float y, float z, float w, float h, float d, float ow, float oh, int seg = 10, float flat = 1)
        {
            Use(l);
            float zf = z - d / 2, zb = z + d / 2, r = ow / 2, x0 = x - w / 2, x1 = x + w / 2, kx = 1 / l.cw, ky = 1 / l.ch;
            Color low = l.low, high = l.high;
            Color At3(float yy) => Color.Lerp(low, high, (yy - y) / h);
            void Flat(float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
            {
                Vector3 n = Vector3.back;
                int q = Add(new Vector3(ax, ay, zf), n, At3(ay), (ax - x0) * kx, (ay - y) * ky);
                Add(new Vector3(bx, by, zf), n, At3(by), (bx - x0) * kx, (by - y) * ky);
                Add(new Vector3(cx, cy, zf), n, At3(cy), (cx - x0) * kx, (cy - y) * ky);
                Add(new Vector3(dx, dy, zf), n, At3(dy), (dx - x0) * kx, (dy - y) * ky);
                Tri(q, q + 1, q + 2); Tri(q, q + 2, q + 3);
            }
            Flat(x0, y, x0, y + h, x - r, y + h, x - r, y);
            Flat(x + r, y, x + r, y + h, x1, y + h, x1, y);
            Color inner = Dim(At3(y + oh), 0.72f);
            for (int i = 0; i < seg; i++)
            {
                float s = Mathf.PI * (1 - i / (float)seg), t = Mathf.PI * (1 - (i + 1f) / seg);
                float ax = x + Mathf.Cos(s) * r, ay = y + oh + Mathf.Sin(s) * r * flat, bx = x + Mathf.Cos(t) * r, by = y + oh + Mathf.Sin(t) * r * flat;
                Flat(ax, ay, ax, y + h, bx, y + h, bx, by);
                Face(new Vector3(ax, ay, zb), new Vector3(ax, ay, zf), new Vector3(bx, by, zf), new Vector3(bx, by, zb), inner, inner, 0, 1, 0, 1);
            }
            Face(new Vector3(x - r, y, zf), new Vector3(x - r, y + oh, zf), new Vector3(x - r, y + oh, zb), new Vector3(x - r, y, zb), inner, inner, 0, 1, 0, 1);
            Face(new Vector3(x + r, y, zb), new Vector3(x + r, y + oh, zb), new Vector3(x + r, y + oh, zf), new Vector3(x + r, y, zf), inner, inner, 0, 1, 0, 1);
            Face(new Vector3(x1, y, zf), new Vector3(x1, y + h, zf), new Vector3(x1, y + h, zb), new Vector3(x1, y, zb), l.low, l.high, 0, d * kx, 0, h * ky);
            Face(new Vector3(x0, y, zb), new Vector3(x0, y + h, zb), new Vector3(x0, y + h, zf), new Vector3(x0, y, zf), l.low, l.high, 0, d * kx, 0, h * ky);
            cWhat.r = 0;
            Face(new Vector3(x0, y + h, zf), new Vector3(x0, y + h, zb), new Vector3(x1, y + h, zb), new Vector3(x1, y + h, zf), l.high, l.high, 0, 1, 0, 1);
        }

        /// <summary>A flat shape cut out of a plate: outline in x and y, clockwise; must be visible in full from its first point (star-shaped).</summary>
        public void Plate(in Look l, float x, float y, float z, float d, params float[] xy)
        {
            Use(l);
            int n = xy.Length / 2;
            float lo = float.MaxValue, hi = float.MinValue;
            for (int i = 0; i < n; i++) { lo = Mathf.Min(lo, xy[2 * i + 1]); hi = Mathf.Max(hi, xy[2 * i + 1]); }
            Vector3 P(int i, float zz) => new Vector3(x + xy[2 * (i % n)], y + xy[2 * (i % n) + 1], zz);
            Color low = l.low, high = l.high;
            Color C(int i) => Color.Lerp(low, high, (xy[2 * (i % n) + 1] - lo) / Mathf.Max(1e-4f, hi - lo));
            int first = pos.Count;
            for (int i = 0; i < n; i++) { var p = P(i, z - d / 2); Add(p, Vector3.back, C(i), p.x / l.cw, p.y / l.ch); }
            for (int i = 1; i + 1 < n; i++) Tri(first, first + i, first + i + 1);
            if (all)
            {
                first = pos.Count;
                for (int i = 0; i < n; i++) Add(P(i, z + d / 2), Vector3.forward, C(i), 0, 0);
                for (int i = 1; i + 1 < n; i++) Tri(first, first + i + 1, first + i);
            }
            if (d <= 0) return;
            if (IsWall(l.pat)) cWhat.r = 0;
            for (int i = 0; i < n; i++)
            {
                Color c = Dim(C(i), 0.9f);
                Face(P(i, z - d / 2), P(i, z + d / 2), P(i + 1, z + d / 2), P(i + 1, z - d / 2), c, c, 0, 1, 0, 1);
            }
        }

        // ------------------------------------------------------------------ roofs

        /// <summary>Straight roof with the ridge along x; gables at both ends in the colour of <paramref name="gable"/>.</summary>
        public void Gable(in Look l, in Look gable, float x, float y, float z, float w, float d, float h, float over = 0.2f)
        {
            float x0 = x - w / 2, x1 = x + w / 2, k = h / (d / 2), o = over;
            Vector3 fl = new Vector3(x0 - o, y - o * k, z - d / 2 - o), fr = new Vector3(x1 + o, y - o * k, z - d / 2 - o), tl = new Vector3(x0 - o, y + h, z), tr = new Vector3(x1 + o, y + h, z);
            Quad(l, fl, tl, tr, fr);
            Use(gable);
            foreach (int s in new[] { -1, 1 })
            {
                float gx = s < 0 ? x0 : x1; Vector3 n = Vector3.right * s;
                int q = Add(new Vector3(gx, y, z - d / 2), n, gable.low, 0, 0); Add(new Vector3(gx, y + h, z), n, gable.high, 0.5f, 1); Add(new Vector3(gx, y, z + d / 2), n, gable.low, 1, 0);
                if (s > 0) Tri(q, q + 1, q + 2); else Tri(q, q + 2, q + 1);
            }
            Look edge = l.Plain().Shade(0.75f, 0.75f);
            Quad(edge, fl + Vector3.down * 0.09f, fl, fr, fr + Vector3.down * 0.09f);
        }

        /// <summary>
        /// East Asian roof: curved slopes, corners that sweep upwards. y = height of the eaves; w × d at the eaves; ridge = its length
        /// (as long as w makes a gabled roof); lift = how far the corners rise; tile = width of a row of tiles.
        /// </summary>
        public void Roof(in Look tiles, in Look trim, float x, float y, float z, float w, float d, float h, float ridge, float lift, float tile = 0.32f, int rows = 7, int nu = 12, int nv = 5)
        {
            float Y(float t, float v) => y + h * (0.42f * v + 0.58f * v * v) + lift * Mathf.Pow(Mathf.Abs(t), 3.2f) * (1 - v) * (1 - v);
            float HW(float v) => Mathf.Lerp(w, Mathf.Min(w, ridge), v) / 2;
            Vector3 Front(float u, float v) { float t = 2 * u - 1; return new Vector3(x + t * HW(v), Y(t, v), z - d / 2 * (1 - v)); }
            Look l = tiles.With(Pat.Tiles, tile, 1, tiles.amount, tiles.seed);
            Grid(l, nu, nv, Front, 1, 1, true, (u, v) => new Vector2((2 * u - 1) * HW(v) / tile + 100, v * rows));
            bool hipped = ridge < w - 0.01f;
            foreach (int s in new[] { -1, 1 })
            {
                Vector3 Hip(float u, float v) { float t = (2 * u - 1) * s; return new Vector3(x + s * HW(v), Y(1, v), z + t * d / 2 * (1 - v)); }
                if (hipped)
                {
                    Grid(l, 6, nv, Hip, 1, 1, true, (u, v) => new Vector2((2 * u - 1) * d / 2 * (1 - v) / tile + 100, v * rows));
                    // ridge running down to the corner
                    var line = new Vector3[nv + 1];
                    for (int j = 0; j <= nv; j++) line[j] = Front(s < 0 ? 0 : 1, 1 - j / (float)nv) + new Vector3(0, tile * 0.22f, 0);
                    Tube(trim, tile * 0.3f, 5, line);
                }
                else
                {
                    var line = new Vector3[nv + 1];
                    for (int j = 0; j <= nv; j++) line[j] = Front(s < 0 ? 0 : 1, 1 - j / (float)nv) + new Vector3(-s * tile * 0.2f, tile * 0.2f, 0);
                    Tube(trim, tile * 0.34f, 5, line);
                }
            }
            // edge of the eaves and the boards underneath
            float th = Mathf.Max(0.05f, tile * 0.36f), back = Mathf.Min(d * 0.3f, 1.2f);
            Grid(trim.Plain(), nu, 1, (u, v) => Front(u, 0) + Vector3.down * (th * (1 - v)), 1, 1, false);
            Grid(trim.Plain().Shade(0.55f, 0.4f), nu, 1, (u, v) => Front(u, 0) + new Vector3(0, -th, back * (1 - v)), 1, 1, false);
        }

        // ------------------------------------------------------------------ plants

        static readonly Dictionary<int, (Vector3[] v, int[] t)> spheres = new Dictionary<int, (Vector3[], int[])>();

        static (Vector3[] v, int[] t) Sphere(int level)
        {
            if (spheres.TryGetValue(level, out var s)) return s;
            var v = new List<Vector3>(); var t = new List<int>();
            float g = (1 + Mathf.Sqrt(5)) / 2;
            foreach (var p in new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) }) v.Add(p.normalized);
            t.AddRange(new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 });
            for (int i = 0; i < level; i++)
            {
                var mid = new Dictionary<long, int>(); var n = new List<int>();
                int Mid(int a, int b)
                {
                    long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                    if (mid.TryGetValue(key, out int q)) return q;
                    v.Add(((v[a] + v[b]) / 2).normalized);
                    return mid[key] = v.Count - 1;
                }
                for (int j = 0; j < t.Count; j += 3)
                {
                    int a = t[j], b = t[j + 1], c = t[j + 2], ab = Mid(a, b), bc = Mid(b, c), ca = Mid(c, a);
                    n.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
                }
                t = n;
            }
            // make sure every triangle is clockwise as seen from outside
            for (int j = 0; j < t.Count; j += 3)
                if (Vector3.Dot(Vector3.Cross(v[t[j + 1]] - v[t[j]], v[t[j + 2]] - v[t[j]]), v[t[j]]) < 0) (t[j + 1], t[j + 2]) = (t[j + 2], t[j + 1]);
            return spheres[level] = (v.ToArray(), t.ToArray());
        }

        /// <summary>An uneven ball of leaves. <paramref name="heart"/> = middle of the whole crown: the light then wraps around the crown as one.</summary>
        public void Blob(in Look l, Vector3 c, Vector3 r, int level, float rough, float turn, Vector3 heart)
        {
            Use(l);
            var (sv, st) = Sphere(level);
            int first = pos.Count;
            foreach (var p in sv)
            {
                float k = 1 + rough * (Mathf.Sin(p.x * 4.1f + turn) * Mathf.Sin(p.y * 4.7f + turn * 1.7f) + 0.6f * Mathf.Sin(p.z * 6.3f + turn * 2.3f + p.x * 3f));
                Vector3 q = c + Vector3.Scale(p, r) * k;
                Vector3 n = (Vector3.Scale(p, new Vector3(1 / r.x, 1 / r.y, 1 / r.z)).normalized * 0.62f + (q - heart).normalized * 0.38f).normalized;
                Add(q, n, Color.Lerp(l.low, l.high, p.y * 0.5f + 0.5f), (q.x * 0.86f + q.z * 0.5f) / l.cw, (q.y + q.z * 0.4f) / l.ch);
            }
            for (int j = 0; j < st.Length; j += 3) Tri(first + st[j], first + st[j + 1], first + st[j + 2]);
        }

        /// <summary>Single leaves or petals standing out from a ball, so its outline looks alive.</summary>
        public void Tufts(in Look l, Vector3 c, Vector3 r, int n, float size, System.Random rnd)
        {
            Use(l.Plain());
            for (int i = 0; i < n; i++)
            {
                float a = (float)rnd.NextDouble() * 2 * Mathf.PI, y = (float)rnd.NextDouble() * 1.7f - 0.7f, k = Mathf.Sqrt(Mathf.Max(0, 1 - y * y));
                Vector3 p = new Vector3(Mathf.Cos(a) * k, y, -Mathf.Abs(Mathf.Sin(a)) * k * 0.8f), at = c + Vector3.Scale(p, r) * (1.0f + (float)rnd.NextDouble() * 0.1f);
                float t = (float)rnd.NextDouble() * 6.28f, s = size * (0.6f + 0.8f * (float)rnd.NextDouble());
                Vector3 e1 = new Vector3(Mathf.Cos(t), Mathf.Sin(t), 0.35f * (float)rnd.NextDouble()) * s, e2 = new Vector3(-Mathf.Sin(t), Mathf.Cos(t), 0) * s * 0.48f;
                Color q = Color.Lerp(l.low, l.high, Mathf.Clamp01(p.y * 0.45f + 0.35f + 0.5f * (float)rnd.NextDouble()));
                Vector3 nn = (p + Vector3.back * 0.6f).normalized;
                int v = Add(at - e1, nn, q, 0, 0); Add(at + e2, nn, q, 0, 0); Add(at + e1, nn, q, 0, 0); Add(at - e2, nn, q, 0, 0);
                Tri(v, v + 1, v + 2); Tri(v, v + 2, v + 3);
            }
        }

        // ------------------------------------------------------------------ writing and light

        public TMPro.TextMeshPro Text(string text, Color c, float x, float y, float z, float size)
        {
            var t = ModelFactory.Text3D(root, text, c, World(new Vector3(x, y, z)), size * Size);
            t.transform.localRotation = Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1));
            return t;
        }

        /// <summary>A soft glow facing the road; alpha = strength.</summary>
        public void Halo(string hex, float alpha, float x, float y, float z, float w, float h) => SoftLight.Halo(root, Alpha(Hex(hex), alpha), World(new Vector3(x, y, z)), w * Size, h * Size);

        /// <summary>Light falling on the ground.</summary>
        public void Pool(string hex, float alpha, float x, float z, float w, float d) => SoftLight.Pool(root, Alpha(Hex(hex), alpha), World(new Vector3(x, 0.03f, z)), w * Size, d * Size);

        static Color Alpha(Color c, float a) { c.a = a; return c; }

        // ------------------------------------------------------------------ result

        /// <summary>A separate kit for a part that moves; bake it on its own.</summary>
        public Kit Moving(string name, float x, float y, float z)
        {
            var t = new GameObject(name).transform;
            t.SetParent(root, false);
            t.localPosition = World(new Vector3(x, y, z));
            t.localRotation = Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1));
            t.localScale = Vector3.one * Size;
            t.gameObject.AddComponent<NoMerge>();
            return new Kit(t) { haze = haze, all = true };
        }

        /// <summary>Turns everything built into one object and ends the kit. <paramref name="foot"/>: how much darker walls get where they meet the ground.</summary>
        public void Bake(bool shadows, float foot = 0, float footHeight = 1.1f)
        {
            var steps = Baking(shadows, foot, footHeight);
            while (steps.MoveNext()) { }
        }

        /// <summary>The same in small steps, for the big meshes of a stage.</summary>
        public IEnumerator Baking(bool shadows, float foot = 0, float footHeight = 1.1f)
        {
            const int step = 12000;
            if (tri.Count > 0)
            {
                // leave out vertices that only belonged to hidden faces
                var map = lists.map; var corner = lists.corner; var sorted = lists.sorted;
                for (int i = 0; i < pos.Count; i++) map.Add(-1);
                float near = float.MaxValue, far = float.MinValue;
                for (int i = 0; i < tri.Count; i++)
                {
                    int v = tri[i]; float z = pos[v].z;
                    map[v] = 0;
                    if (z < near) near = z; if (z > far) far = z;
                    if (i % (4 * step) == 4 * step - 1) yield return null;
                }
                int n = 0;
                for (int i = 0; i < map.Count; i++)
                {
                    if (i % step == step - 1) yield return null;
                    if (map[i] < 0) continue;
                    map[i] = n;
                    Vector3 p = pos[i], q = nor[i]; Paint look = paint[i];
                    if (foot > 0 && p.y < footHeight && (look.surface & 0xff00) == 0 && q.y < 0.8f)
                    {
                        float k = 1 - foot * (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01(p.y / footHeight)));
                        Color32 c = look.color;
                        look.color = new Color32((byte)(c.r * k), (byte)(c.g * k), (byte)(c.b * k), 255);
                    }
                    corner.Add(new Corner { pos = p, normal = Pack(q.x, q.y, q.z, 0, 127) });
                    paint[n] = look;
                    n++;
                }
                // what stands in front is drawn first, so that nothing is painted that ends up behind it
                const int rows = 256;
                var first = new int[rows + 1]; float scale = (rows - 1) * 0.999f / Mathf.Max(0.01f, far - near);
                int Row(int t) => (int)((Mathf.Min(pos[tri[t]].z, Mathf.Min(pos[tri[t + 1]].z, pos[tri[t + 2]].z)) - near) * scale);
                for (int i = 0; i < tri.Count; i += 3) { first[Row(i) + 1] += 3; sorted.Add(0); sorted.Add(0); sorted.Add(0); if (i % (3 * step) == 3 * (step - 1)) yield return null; }
                for (int i = 1; i <= rows; i++) first[i] += first[i - 1];
                for (int i = 0; i < tri.Count; i += 3)
                {
                    int row = Row(i), to = first[row]; first[row] += 3;
                    sorted[to] = map[tri[i]]; sorted[to + 1] = map[tri[i + 1]]; sorted[to + 2] = map[tri[i + 2]];
                    if (i % (3 * step) == 3 * (step - 1)) yield return null;
                }

                var mesh = new Mesh { name = "Scenery", indexFormat = n > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertexBufferParams(n, layout);
                mesh.SetVertexBufferData(corner, 0, 0, n, 0);
                mesh.SetVertexBufferData(paint, 0, 0, n, 1);
                if (n > step) yield return null;
                mesh.SetTriangles(sorted, 0);
                mesh.RecalculateBounds();
                if (n > step) yield return null;
                mesh.UploadMeshData(true);

                var go = new GameObject("Scenery");
                go.transform.SetParent(root, false);
                go.AddComponent<NoMerge>();
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                if (!shared) go.AddComponent<OwnMesh>().mesh = mesh;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = shadows ? Material : Distant;
                r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
                r.receiveShadows = shadows;
                r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }
            pos.Clear(); nor.Clear(); paint.Clear(); tri.Clear(); lists.map.Clear(); lists.corner.Clear(); lists.sorted.Clear();
            spare.Push(lists);
            lists = null; pos = nor = null; paint = null; tri = null;
        }
    }

    /// <summary>Marks a branch that MeshKit.Merge must leave alone (finished meshes and animated parts).</summary>
    public class NoMerge : MonoBehaviour { }

    /// <summary>Frees a mesh that was made for this object as soon as the object goes.</summary>
    public class OwnMesh : MonoBehaviour
    {
        public Mesh mesh;
        void OnDestroy() { if (mesh != null) Destroy(mesh); }
    }

    /// <summary>
    /// Shows a building straight from the front wherever it stands on the screen: whatever lies behind its façade slides sideways with it
    /// instead of running towards the vanishing point, so the house never looks as if it were seen at an angle.
    /// </summary>
    public class FaceOn : MonoBehaviour
    {
        /// <summary>The camera (set by WorldEnvironment).</summary>
        public static Transform Eye;
        static readonly int Front = Shader.PropertyToID("_WrFront");

        public float plane;                 // z of the façade, seen from this object
        public Renderer[] walls;            // drawn by the scenery shader, which does the shifting
        public Transform[] loose;           // writing and lights: moved from here
        public Vector3[] home;
        MaterialPropertyBlock block;

        public static void Add(Transform house, float plane)
        {
            var f = house.gameObject.AddComponent<FaceOn>();
            f.plane = plane;
            var walls = new List<Renderer>(); var loose = new List<Transform>(); var home = new List<Vector3>();
            foreach (Transform t in house)
            {
                var r = t.GetComponent<Renderer>();
                if (t.GetComponent<OwnMesh>() != null && r != null) walls.Add(r);
                else { loose.Add(t); home.Add(t.localPosition); }
            }
            f.walls = walls.ToArray(); f.loose = loose.ToArray(); f.home = home.ToArray();
        }

        void LateUpdate()
        {
            if (Eye == null) return;
            float z = transform.position.z + plane, s = (transform.position.x - Eye.position.x) / Mathf.Max(1f, z - Eye.position.z);
            if (block == null) block = new MaterialPropertyBlock();
            block.SetVector(Front, new Vector4(s == 0 ? 1e-6f : s, z, 0, 0));
            foreach (var r in walls) r.SetPropertyBlock(block);
            for (int i = 0; i < loose.Length; i++) loose[i].localPosition = home[i] + new Vector3(s * (home[i].z - plane), 0, 0);
        }
    }

    /// <summary>Turns steadily around its own z axis (Ferris wheels).</summary>
    public class Spinner : MonoBehaviour
    {
        public float speed = 4f;
        void Update() { transform.Rotate(0, 0, speed * Time.deltaTime, Space.Self); }
    }

    /// <summary>Glides slowly to and fro and bobs on the water (boats, balloons, gondolas).</summary>
    public class Drifter : MonoBehaviour
    {
        public Vector3 path; public float period = 40f, bob = 0.05f, phase;
        [SerializeField] Vector3 home; [SerializeField] bool placed;        // kept in copies: a stage is copied while its boats are already moving
        void Awake() { if (!placed) { home = transform.localPosition; placed = true; } }
        void Update()
        {
            float t = Time.time + phase;
            transform.localPosition = home + path * Mathf.Sin(t * 2 * Mathf.PI / period) + Vector3.up * (bob * Mathf.Sin(t * 1.3f));
        }
    }

    /// <summary>Moves a row of equal parts along by one gap and starts again, so it seems to run on for ever (cable cars).</summary>
    public class Conveyor : MonoBehaviour
    {
        public Vector3 gap; public float period = 12f;
        [SerializeField] Vector3 home; [SerializeField] bool placed;
        void Awake() { if (!placed) { home = transform.localPosition; placed = true; } }
        void Update() { transform.localPosition = home + gap * Mathf.Repeat(Time.time / period, 1); }
    }

    /// <summary>Sways a transform around its local z axis (searchlights, lasers, lanterns).</summary>
    public class Sweeper : MonoBehaviour
    {
        public float amplitude = 25f, speed = 0.6f, phase;
        [SerializeField] Quaternion home; [SerializeField] bool placed;
        void Awake() { if (!placed) { home = transform.localRotation; placed = true; } }
        void Update() { transform.localRotation = home * Quaternion.Euler(0, 0, Mathf.Sin(Time.time * speed + phase) * amplitude); }
    }
}
