using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace WeddingRun
{
    /// <summary>The joints of a figure, from the ground up. L is the side towards the camera while running.</summary>
    public enum Limb { Body, Hip, LegL, KneeL, LegR, KneeR, Torso, SideL, ArmL, ElbowL, SideR, ArmR, ElbowR, Head, Look, Tail, Skirt, SkirtF, SkirtB }

    /// <summary>
    /// A person (or something in a hand) that was sculpted beforehand and is stored in Resources/Figures/*.bytes.
    /// Everything solid is one mesh and one draw, whatever is see-through a second one; the joints are ordinary transforms
    /// and are applied to the mesh by the graphics card (Figure.shader).
    /// </summary>
    public sealed class Figure : MonoBehaviour
    {
        const int Limbs = 19;

        // ------------------------------------------------------------------ the files
        sealed class Model
        {
            public Mesh solid, sheer;
            public int face;
            public float rest;
            public readonly int[] parent = new int[Limbs];              // -2 = this figure does not have the joint
            public readonly Vector3[] at = new Vector3[Limbs];
            public readonly Matrix4x4[] bind = new Matrix4x4[Limbs];
        }
        static readonly Dictionary<string, Model> models = new Dictionary<string, Model>();
        static Material solidMaterial, sheerMaterial;
        static readonly int LimbId = Shader.PropertyToID("_Limb"), FaceId = Shader.PropertyToID("_Face"), TintId = Shader.PropertyToID("_Tint");

        [StructLayout(LayoutKind.Sequential)]
        struct Point { public Vector3 at; public uint normal, tangent, color; public ushort u, v; public uint mat, limb; }
        static readonly VertexAttributeDescriptor[] Layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4),
        };

        /// <summary>Reads what the sculpting tool wrote: plain numbers first, then one stream per property, each as differences to the one before.</summary>
        sealed class Reader
        {
            readonly byte[] d; int p;
            public Reader(byte[] data) { d = data; }
            public int U8() => d[p++];
            public int U16() { int v = d[p] | d[p + 1] << 8; p += 2; return v; }
            public float F32() { float v = BitConverter.ToSingle(d, p); p += 4; return v; }
            public Vector3 V3() => new Vector3(F32(), F32(), F32());
            public byte[] Bytes(int n)
            {
                var r = new byte[n]; byte last = 0;
                for (int i = 0; i < n; i++) r[i] = last = (byte)(last + d[p + i]);
                p += n; return r;
            }
            public ushort[] Words(int n)
            {
                var r = new ushort[n]; int last = 0;
                for (int i = 0; i < n; i++) { int z = d[p + i] << 8 | d[p + n + i]; last = (last + ((z >> 1) ^ -(z & 1))) & 0xffff; r[i] = (ushort)last; }
                p += 2 * n; return r;
            }
        }

        static uint Pack(float x, float y, float z) => (uint)(byte)(sbyte)Mathf.RoundToInt(x * 127) | (uint)(byte)(sbyte)Mathf.RoundToInt(y * 127) << 8 | (uint)(byte)(sbyte)Mathf.RoundToInt(z * 127) << 16;
        static uint Pack(int a, int b, int c, int d) => (uint)(a | b << 8 | c << 16 | d << 24);

        static Model Load(string name)
        {
            if (models.TryGetValue(name, out var m) && m.solid) return m;
            var file = Resources.Load<TextAsset>("Figures/" + name);
            if (!file) throw new InvalidOperationException("Figure '" + name + "' is missing");
            var r = new Reader(file.bytes);
            if (r.U8() != 'W' || r.U8() != 'R' || r.U8() != 'F' || r.U8() != '1') throw new InvalidOperationException("Figure '" + name + "' cannot be read");
            m = new Model();
            for (int i = 0; i < Limbs; i++) m.parent[i] = -2;
            for (int n = r.U8(); n > 0; n--) { int id = r.U8(), up = r.U8(); m.parent[id] = up == 255 ? -1 : up; m.at[id] = r.V3(); }
            float spread = r.F32(); m.rest = r.F32(); m.face = r.U8();

            // the joints as they stood when the figure was sculpted: arms a little away from the body
            var world = new Matrix4x4[Limbs];
            for (int i = 0; i < Limbs; i++)
            {
                world[i] = m.bind[i] = Matrix4x4.identity;
                if (m.parent[i] == -2) continue;
                var own = Matrix4x4.TRS(m.at[i], Side(i, spread), Vector3.one);
                world[i] = m.parent[i] < 0 ? own : world[m.parent[i]] * own;
                m.bind[i] = world[i].inverse;
            }

            int[] verts = { r.U16(), r.U16() }, tris = { r.U16(), r.U16() };
            int all = verts[0] + verts[1];
            Vector3 lo = r.V3(), size = r.V3();
            float u0 = r.F32(), v0 = r.F32(), us = r.F32(), vs = r.F32();
            var palette = new int[r.U8() + 1];
            for (int i = 0; i < palette.Length; i++) palette[i] = r.U8() | r.U8() << 8 | r.U8() << 16;
            ushort[] x = r.Words(all), y = r.Words(all), z = r.Words(all), u = r.Words(all), v = r.Words(all);
            byte[] nx = r.Bytes(all), ny = r.Bytes(all), turn = r.Bytes(all), hue = r.Bytes(all), open = r.Bytes(all), mat = r.Bytes(all), amount = r.Bytes(all), alpha = r.Bytes(all),
                   a = r.Bytes(all), b = r.Bytes(all), share = r.Bytes(all), tint = r.Bytes(all);
            for (int part = 0, o = 0; part < 2; o += verts[part], part++)
            {
                if (verts[part] == 0) continue;
                var p = new Point[verts[part]];
                for (int i = 0; i < p.Length; i++)
                {
                    int q = o + i;
                    // direction from the unfolded octahedron
                    float f = nx[q] / 127f - 1, g = ny[q] / 127f - 1, h = 1 - Mathf.Abs(f) - Mathf.Abs(g);
                    if (h < 0) { float t = f; f = (1 - Mathf.Abs(g)) * (t >= 0 ? 1 : -1); g = (1 - Mathf.Abs(t)) * (g >= 0 ? 1 : -1); }
                    float l = 1 / Mathf.Sqrt(f * f + g * g + h * h); f *= l; g *= l; h *= l;
                    // the tangent is an angle round it
                    float s = h >= 0 ? 1 : -1, k = -1 / (s + h), c = f * g * k, w = turn[q] / 255.99f * 2 * Mathf.PI, co = Mathf.Cos(w), si = Mathf.Sin(w);
                    p[i] = new Point
                    {
                        at = new Vector3(lo.x + size.x * x[q] / 65535f, lo.y + size.y * y[q] / 65535f, lo.z + size.z * z[q] / 65535f),
                        normal = Pack(f, g, h),
                        tangent = Pack((1 + s * f * f * k) * co + c * si, s * c * co + (s + g * g * k) * si, -s * f * co - g * si),
                        color = (uint)palette[hue[q]] | (uint)open[q] << 24,
                        u = Mathf.FloatToHalf(u0 + us * u[q] / 65535f), v = Mathf.FloatToHalf(v0 + vs * v[q] / 65535f),
                        mat = Pack(mat[q], amount[q], alpha[q], tint[q]), limb = Pack(a[q], b[q], share[q], 0),
                    };
                }
                var mesh = new Mesh { name = name + (part == 0 ? "" : " (sheer)") };
                mesh.SetVertexBufferParams(p.Length, Layout);
                mesh.SetVertexBufferData(p, 0, 0, p.Length, 0, MeshUpdateFlags.DontRecalculateBounds);
                var index = r.Words(tris[part] * 3);
                mesh.SetIndexBufferParams(index.Length, IndexFormat.UInt16);
                mesh.SetIndexBufferData(index, 0, 0, index.Length, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices);
                mesh.SetSubMesh(0, new SubMeshDescriptor(0, index.Length), MeshUpdateFlags.DontRecalculateBounds);
                var room = lo + size / 2;
                // wherever an arm or a leg may go
                mesh.bounds = m.parent[(int)Limb.Hip] == -2 ? new Bounds(room, size) : new Bounds(new Vector3(0, 0.95f, 0), new Vector3(3.2f, 3.4f, 3.2f));
                mesh.UploadMeshData(true);
                if (part == 0) m.solid = mesh; else m.sheer = mesh;
            }
            models[name] = m;
            return m;
        }

        static Quaternion Side(int limb, float angle) => limb == (int)Limb.SideL ? Quaternion.Euler(angle, 0, 0) : limb == (int)Limb.SideR ? Quaternion.Euler(-angle, 0, 0) : Quaternion.identity;

        static void Materials()
        {
            if (solidMaterial) return;
            solidMaterial = Resources.Load<Material>("Figures/WR_Figure");
            sheerMaterial = new Material(solidMaterial) { name = "WR_Figure (sheer)", renderQueue = (int)RenderQueue.Transparent };
            sheerMaterial.SetFloat("_Src", (float)BlendMode.SrcAlpha); sheerMaterial.SetFloat("_Dst", (float)BlendMode.OneMinusSrcAlpha);
            sheerMaterial.SetFloat("_ZWrite", 0); sheerMaterial.SetFloat("_Cull", (float)CullMode.Off);
        }

        // ------------------------------------------------------------------ things without joints
        static readonly Dictionary<Color, Material> solids = new Dictionary<Color, Material>(), sheers = new Dictionary<Color, Material>();

        /// <summary>
        /// Something that was sculpted in one piece (what is collected, what stands in the way, what the couple holds): nothing but what is
        /// drawn, so it can be copied and moved about like any other object. <paramref name="paint"/> colours the parts meant for it.
        /// </summary>
        public static Transform Prop(Transform parent, string model, Vector3 at = default, Color? paint = null)
        {
            var m = Load(model);
            var go = new GameObject(model);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            go.AddComponent<NoMerge>();
            Show(go, m.solid, Rigid(solids, paint ?? Color.white), true);
            if (m.sheer)
            {
                var over = new GameObject("Sheer");
                over.transform.SetParent(go.transform, false);
                Show(over, m.sheer, Rigid(sheers, paint ?? Color.white), false);
            }
            return go.transform;
        }

        /// <summary>One material for all things of a colour: the joints are where they were, and stay there.</summary>
        static Material Rigid(Dictionary<Color, Material> made, Color paint)
        {
            if (made.TryGetValue(paint, out var mat) && mat) return mat;
            Materials();
            mat = new Material(made == sheers ? sheerMaterial : solidMaterial) { name = made == sheers ? "WR_Prop (sheer)" : "WR_Prop" };
            var rows = new Vector4[Limbs * 3];
            for (int i = 0; i < rows.Length; i++) rows[i][i % 3] = 1;
            mat.SetVectorArray(LimbId, rows);
            mat.SetVectorArray(TintId, new[] { Vector4.one, (Vector4)paint.linear, Vector4.one, Vector4.one, Vector4.one });
            mat.SetFloat(FaceId, 0);
            return made[paint] = mat;
        }

        // ------------------------------------------------------------------ one person
        // what a clone has to know
        [SerializeField, HideInInspector] string file;
        [SerializeField, HideInInspector] Transform[] limbs;
        [SerializeField, HideInInspector] Vector4[] tints;
        [SerializeField, HideInInspector] MeshRenderer solid, sheer;
        [SerializeField, HideInInspector] int first;
        [SerializeField, HideInInspector] Bounds room;

        Matrix4x4[] now;
        Vector4[] rows;
        Model model;
        MaterialPropertyBlock block;
        int shown = -1;
        bool painted, posed;

        /// <summary>0 calm, 1 eyes shut, 2 laughing, 3 surprised.</summary>
        [HideInInspector] public int mood;
        /// <summary>Nobody moves the joints any more (people who only stand there).</summary>
        [HideInInspector] public bool still;

        public Transform this[Limb limb] => limbs[(int)limb];

        /// <summary>Places a figure under a node; its own transform is where it stands and which way it looks.</summary>
        public static Figure Make(Transform parent, string model, string name = null)
        {
            var go = new GameObject(name ?? model);
            go.transform.SetParent(parent, false);
            var f = go.AddComponent<Figure>();
            go.AddComponent<NoMerge>();           // people in the scenery stay people
            f.file = model;
            f.Build(Load(model));
            return f;
        }

        void Build(Model m)
        {
            first = m.face;
            limbs = new Transform[Limbs];
            tints = new[] { Vector4.one, Vector4.one, Vector4.one, Vector4.one, Vector4.one };
            Materials();
            solid = Show(gameObject, m.solid, solidMaterial, true);
            if (m.sheer)
            {
                var go = new GameObject("Sheer");
                go.transform.SetParent(transform, false);
                sheer = Show(go, m.sheer, sheerMaterial, false);
            }
            for (int i = 0; i < Limbs; i++)
            {
                if (m.parent[i] == -2) continue;
                var t = new GameObject(((Limb)i).ToString()).transform;
                t.SetParent(m.parent[i] < 0 ? transform : limbs[m.parent[i]], false);
                t.localPosition = m.at[i];
                t.localRotation = Side(i, m.rest);
                limbs[i] = t;
            }
            Ready();
        }

        void Ready()
        {
            model = Load(file);
            now = new Matrix4x4[Limbs]; rows = new Vector4[Limbs * 3];
            block = new MaterialPropertyBlock();
            if (room.size.x > 0) Fit(room);
        }

        /// <summary>The space it takes up in its pose, where that matters (pictures of the obstacles are framed by it).</summary>
        public Figure Fit(Bounds space)
        {
            room = space;
            solid.localBounds = space;
            if (sheer) sheer.localBounds = space;
            return this;
        }

        static MeshRenderer Show(GameObject go, Mesh mesh, Material material, bool shadow)
        {
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return r;
        }

        /// <summary>Colours of what differs from person to person (1 … 4, as set in the sculpting tool).</summary>
        public Figure Dress(int slot, Color c) { tints[slot] = c.linear; painted = false; return this; }
        /// <summary>Another painted face than the one it was made with.</summary>
        public Figure Face(int row) { first = row; shown = -1; return this; }

        void LateUpdate()
        {
            if (posed && still && shown == first + mood) return;
            if (posed && !solid.isVisible && !(sheer && sheer.isVisible)) return;
            Refresh();
        }

        /// <summary>Hands the pose of the joints to the graphics card.</summary>
        public void Refresh()
        {
            if (model == null) Ready();
            for (int i = 0; i < Limbs; i++)
            {
                var t = limbs[i];
                Matrix4x4 m;
                if (!t) m = Matrix4x4.identity;
                else
                {
                    var own = Matrix4x4.TRS(t.localPosition, t.localRotation, t.localScale);
                    now[i] = model.parent[i] < 0 ? own : now[model.parent[i]] * own;
                    m = now[i] * model.bind[i];
                }
                rows[i * 3] = m.GetRow(0); rows[i * 3 + 1] = m.GetRow(1); rows[i * 3 + 2] = m.GetRow(2);
            }
            block.SetVectorArray(LimbId, rows);
            if (!painted) { block.SetVectorArray(TintId, tints); painted = true; }
            if (shown != first + mood) { shown = first + mood; block.SetFloat(FaceId, shown); }
            solid.SetPropertyBlock(block);
            if (sheer) sheer.SetPropertyBlock(block);
            posed = true;
        }
    }
}
