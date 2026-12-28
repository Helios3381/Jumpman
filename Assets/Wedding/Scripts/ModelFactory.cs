using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace WeddingRun
{
    /// <summary>Builds every character / item / obstacle model out of simple low-poly parts.</summary>
    public static class ModelFactory
    {
        static Material litTemplate, unlitTemplate, vertexTemplate, fadeTemplate;
        public static TMP_FontAsset Font;
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static Transform prototypeRoot;
        static readonly Dictionary<ModelId, GameObject> prototypes = new Dictionary<ModelId, GameObject>();

        public static void Init(Material lit, Material unlit, Material vertex, Material fade, TMP_FontAsset font)
        {
            litTemplate = lit; unlitTemplate = unlit; vertexTemplate = vertex; fadeTemplate = fade; Font = font;
        }

        public static Material VertexMaterial => vertexTemplate;

        public static Material Mat(Color c, bool unlit = false, float smooth = 0.25f)
        {
            string key = (unlit ? "u" : "l") + ColorUtility.ToHtmlStringRGBA(c) + smooth;
            if (mats.TryGetValue(key, out var m) && m != null) return m;
            if (c.a < 0.999f)
            {
                m = new Material(fadeTemplate) { color = c };
            }
            else
            {
                m = new Material(unlit ? unlitTemplate : litTemplate) { color = c };
                if (!unlit && m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            }
            m.name = key;
            mats[key] = m;
            return m;
        }

        public static Color H(string hex) => Stages.C(hex);

        // ------------------------------------------------------------------ parts

        public static Transform Node(Transform parent, string name, Vector3 pos, Vector3 euler = default)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localEulerAngles = euler;
            return t;
        }

        public static Transform Part(Transform parent, Mesh mesh, Color c, Vector3 pos, Vector3 scale, Vector3 euler = default, bool unlit = false, float smooth = 0.25f)
        {
            var go = new GameObject(mesh.name);
            var t = go.transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localEulerAngles = euler;
            t.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = Mat(c, unlit, smooth);
            if (unlit) { r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; }
            return t;
        }

        public static Transform Box(Transform p, Color c, Vector3 pos, Vector3 size, Vector3 euler = default, bool unlit = false)
            => Part(p, MeshKit.Cube, c, pos, size, euler, unlit);

        public static TextMeshPro Text3D(Transform parent, string text, Color c, Vector3 pos, float size, Vector3 euler = default)
        {
            var go = new GameObject("Text_" + text);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            var t = go.AddComponent<TextMeshPro>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = c.linear;   // vertex colours are not converted: without this every sign comes out washed out
            t.alignment = TextAlignmentOptions.Center;
            t.enableWordWrapping = false;
            t.rectTransform.sizeDelta = new Vector2(4, 2);
            t.fontStyle = FontStyles.Bold;
            return t;
        }

        public static void SetLayer(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform c in go.transform) SetLayer(c.gameObject, layer);
        }

        // ------------------------------------------------------------------ items

        /// <summary>Builds everything that can appear, so that nothing has to be built while running.</summary>
        public static void Prepare() { foreach (ModelId id in System.Enum.GetValues(typeof(ModelId))) Prototype(id); }

        static GameObject Prototype(ModelId id)
        {
            if (prototypeRoot == null)
            {
                // Root stays active (TextMeshPro needs Awake to run while building); each prototype is disabled after.
                prototypeRoot = new GameObject("[Prototypes]").transform;
                prototypeRoot.position = new Vector3(0, -5000, 0);
                Object.DontDestroyOnLoad(prototypeRoot.gameObject);
            }
            if (prototypes.TryGetValue(id, out var proto) && proto != null) return proto;
            proto = new GameObject(id.ToString());
            proto.transform.SetParent(prototypeRoot, false);
            BuildModel(id, proto.transform);
            proto.SetActive(false);
            return prototypes[id] = proto;
        }

        /// <summary>Returns a fresh instance of the model (prototypes are built once and cloned).</summary>
        public static GameObject Spawn(ModelId id, Transform parent)
        {
            var go = Object.Instantiate(Prototype(id), parent);
            go.name = id.ToString();
            go.transform.localPosition = Vector3.zero;
            go.SetActive(true);
            foreach (var figure in go.GetComponentsInChildren<Figure>()) figure.Refresh();       // pictures are taken at once
            return go;
        }

        static void BuildModel(ModelId id, Transform r)
        {
            // Sculpted beforehand (Resources/Figures); what is written on them is real text. The middle of an item is the origin.
            Color white = Color.white, gold = Palette.Gold, red = H("#C8172F");
            switch (id)
            {
                case ModelId.Heart: Figure.Prop(r, "heart"); break;
                case ModelId.Ring: Figure.Prop(r, "ring"); break;
                case ModelId.RedPacket:
                    Figure.Prop(r, "packet");
                    Text3D(r, "囍", red, new Vector3(0, 0.105f, -0.086f), 2.3f);
                    Text3D(r, "福", H("#F6D27E"), new Vector3(0, -0.19f, -0.064f), 2.4f);
                    break;
                case ModelId.PineappleBun:
                    // Hong Kong pineapple bun, tilted towards the camera so the famous crust is what you see
                    Figure.Prop(Node(r, "Bun", new Vector3(0, -0.01f, 0), new Vector3(-32, 0, 0)), "bun");
                    break;
                case ModelId.GongCandy:
                    Figure.Prop(r, "candy");
                    Text3D(r, "貢", red, new Vector3(0, 0, -0.232f), 1.7f);
                    break;
                case ModelId.BubbleTea:
                    Figure.Prop(r, "bubble");
                    Text3D(r, "珍奶", H("#8A4B2F"), new Vector3(0, -0.045f, -0.296f), 1.25f, new Vector3(-6, 0, 0));
                    break;
                case ModelId.EbiFry: Figure.Prop(r, "shrimp"); break;
                case ModelId.MisoKatsu:
                    // Nagoya miso katsu: sliced cutlet with dark miso sauce, sesame and cabbage
                    Figure.Prop(Node(r, "Katsu", Vector3.zero, new Vector3(-25, 0, 0)), "katsu");
                    break;
                case ModelId.WeddingCookie:
                    Figure.Prop(r, "cookie");
                    Text3D(r, "囍", H("#FFE3A0"), new Vector3(0, 0.01f, -0.134f), 3.4f);
                    break;
                case ModelId.Rose: Figure.Prop(r, "rose"); break;
                case ModelId.SweetTea:
                    // sweet tea (甜茶) served at the engagement: two little cups on a red lacquer tray with red dates
                    Figure.Prop(Node(r, "Tray", new Vector3(0, -0.12f, 0), new Vector3(-30, 0, 0)), "sweet");
                    break;
                case ModelId.Shield:
                    {
                        SoftLight.Halo(r, new Color(1f, 0.86f, 0.5f, 0.5f), new Vector3(0, -0.02f, 0.1f), 1.9f, 2.1f);
                        Figure.Prop(r, "shield");
                        Text3D(r, "囍", white, new Vector3(0, -0.03f, -0.142f), 3.6f);
                        for (int i = 0; i < 4; i++)
                        {
                            float a = (45 + i * 90) * Mathf.Deg2Rad;
                            Figure.Prop(r, "spark", new Vector3(Mathf.Cos(a) * 0.64f, Mathf.Sin(a) * 0.62f, -0.12f));
                        }
                    }
                    break;
                case ModelId.AlarmClock: Figure.Prop(r, "clock"); break;
                case ModelId.Briefcase:
                    Figure.Prop(r, "briefcase");
                    Text3D(r, "加班", H("#FFF1DC"), new Vector3(0, -0.055f, -0.137f), 1.9f);
                    break;
                case ModelId.RainCloud: Figure.Prop(r, "cloud"); break;

                // ------------------------------------------------ obstacles (base on y=0)

                case ModelId.Cone: Figure.Prop(r, "cone"); break;
                case ModelId.Barrier: Figure.Prop(r, "barrier"); break;
                case ModelId.GiftStack1: Figure.Prop(r, "gift1"); break;
                case ModelId.GiftStack2: Figure.Prop(r, "gift2"); break;
                case ModelId.GiftStack3: Figure.Prop(r, "gift3"); break;
                case ModelId.LiquorJar:
                    Figure.Prop(r, "jar");
                    Text3D(r, "酒", H("#FFE3A0"), new Vector3(0, 0.6f, -0.552f), 3.1f);
                    break;
                case ModelId.BrickWall: Figure.Prop(r, "wall"); break;
                case ModelId.Scooter: Figure.Prop(r, "scooter", default, H("#58C4B0")); break;
                case ModelId.Suitcase:
                    Figure.Prop(r, "suitcase");
                    Text3D(r, "NGO", H("#1D8F9C"), new Vector3(-0.125f, 0.45f, -0.243f), 1.15f, new Vector3(0, 0, 8));
                    break;
                case ModelId.ChampagneTower: Figure.Prop(r, "tower"); break;

                // ------------------------------------------------ special obstacles

                case ModelId.SumoPig:
                    {
                        // generic Nagoya "miso pig" in a red apron and headband; sculpted facing +X and turned round: it charges at the player
                        var pg = Node(r, "Pig", Vector3.zero, new Vector3(0, 180, 0));
                        var f = Figure.Make(pg, "pig").Fit(new Bounds(new Vector3(0.08f, 0.98f, 0), new Vector3(1.3f, 1.96f, 1.15f)));
                        Text3D(f[Limb.Torso], "味噌", Color.white, new Vector3(0.533f, 0.27f, 0), 1.9f, new Vector3(0, -90, 0));
                        var folk = f.gameObject.AddComponent<Folk>();
                        folk.figure = f; folk.role = Folk.Role.Pig;
                        folk.Charge(0.9f);
                    }
                    break;

                case ModelId.ScooterRider:
                    {
                        // Taipei rider speeding at the player: a little scooter with a man in a helmet and rolled-up courage.
                        // Sculpted facing +X, then turned around to face -X like the other chargers
                        var ride = Node(r, "Ride", Vector3.zero, new Vector3(0, 180, 0));
                        ride.localScale = Vector3.one * 1.06f;
                        Figure.Prop(ride, "scooter", default, H("#D9343F"));

                        var f = Figure.Make(ride, "rider").Dress(1, H("#3F639C")).Dress(2, H("#5A6478")).Dress(3, H("#2B2427")).Dress(4, H("#F8D0B2"));
                        f.transform.localPosition = new Vector3(-0.24f, 0.115f, 0);                                         // hips on the seat
                        void Bend(Limb limb, float x, float y, float z) => f[limb].localRotation = Quaternion.Euler(x, y, z);
                        Bend(Limb.LegL, 0, 9, 84); Bend(Limb.LegR, 0, -9, 84); Bend(Limb.KneeL, 0, 0, -84); Bend(Limb.KneeR, 0, 0, -84);     // feet on the floor
                        Bend(Limb.Torso, 0, 0, -12); Bend(Limb.Head, 0, 0, 9); Bend(Limb.Look, 0, -16, 0);
                        Bend(Limb.SideL, 14, 0, 0); Bend(Limb.SideR, -14, 0, 0);
                        Bend(Limb.ArmL, 0, 0, 58); Bend(Limb.ArmR, 0, 0, 58); Bend(Limb.ElbowL, 0, 0, 38); Bend(Limb.ElbowR, 0, 0, 38);     // hands on the handlebar
                        f.Fit(new Bounds(new Vector3(0.03f, 1.15f, 0), new Vector3(0.85f, 1.68f, 0.8f)));
                        f.still = true;
                        var folk = f.gameObject.AddComponent<Folk>();
                        folk.figure = f; folk.role = Folk.Role.Rider; folk.settled = true;
                    }
                    break;

                default: Scenery.Overhead(id, r); break;            // slide under (bottom edge at y = 1.15)
            }
        }

        // ------------------------------------------------------------------ characters

        public class Rig
        {
            public Transform root, body, hip, torso, legL, legR, armL, armR, head, skirt, bouquet;
            public Transform kneeL, kneeR, elbowL, elbowR;
            public Transform look;                      // the head turns a little towards the camera
            public Transform sideL, sideR;              // how far the arms stand off from the body
            public Transform tail, skirtF, skirtB;      // ponytail or veil; the front and the back of a skirt give way to the legs
            public Figure figure;                       // what is drawn; also changes the look on the face
            public bool isBride, gown;
            public float give, tilt;        // how much the skirt follows the legs; how she holds what is in her hand
            public float lastY, sway;       // for whatever follows a movement
        }

        public enum Outfit { Casual, Wedding, Engagement }

        /// <summary>Someone in the street, a guest or a relative: whoever steers them swings these arms and legs, <see cref="Folk"/> does the rest.</summary>
        public class Person { public Transform root, body, armL, armR, legL, legR, head; public bool elder, bag; public Folk folk; }

        /// <summary>A wedding guest in fine clothes, or a night-market visitor who only stands there. Returns the arm nodes for waving.</summary>
        public static Transform BuildGuest(Transform parent, int seed, out Transform armL, out Transform armR, bool visitor = false)
        {
            var pr = BuildPerson(parent, seed, false, false, visitor);
            armL = pr.armL; armR = pr.armR;
            if (visitor) pr.folk.Settle();
            return pr.root;
        }

        /// <summary>How far forward an elder holds the arm with the walking stick.</summary>
        public const float CaneArmAngle = 22f;

        /// <param name="withBag">Out for a walk: everyday clothes, often with a shopping bag.</param>
        /// <param name="elder">Kinmen villagers: white hair, a slight stoop, a walking stick, some in straw hats.</param>
        /// <param name="casual">Everyday clothes instead of a suit or an evening dress.</param>
        public static Person BuildPerson(Transform parent, int seed, bool withBag, bool elder = false, bool casual = false)
        {
            var rnd = new System.Random((int)((uint)seed * 2654435761u >> 1));       // neighbouring numbers would give almost the same person
            string Pick(params string[] list) => list[rnd.Next(list.Length)];
            bool woman = rnd.NextDouble() < 0.5;
            float s = (elder ? 1.05f : 0.82f) + (float)rnd.NextDouble() * (elder ? 0.1f : 0.12f);
            string skin = elder ? Pick("#F0C6A2", "#E8BC98", "#EFCBB0") : Pick("#FFDCC2", "#F8D0B2", "#F0BF9C", "#FFE2D0");
            string hair = elder ? Pick("#F4F2EE", "#E8E6E1", "#D6D4D0") : Pick("#2B2427", "#3A2822", "#241F26", "#54382A", "#6B4A36");
            string model, main, second;
            if (elder)
            {
                model = woman ? "grandma" : "grandpa";
                main = woman ? Pick("#8A5F86", "#5F7F92", "#9A5F66", "#6F8262", "#A87A9C") : Pick("#6E7C88", "#84735F", "#56687C", "#8C8A78");
                second = Pick("#4A4650", "#3F4654", "#574A48");
            }
            else if (casual || withBag)
            {
                model = woman ? Pick("miss", "girl") : Pick("mate", "lad");
                main = woman ? Pick("#F7A8C4", "#9ED9C3", "#C3B1E1", "#FFE0A0", "#8FC8F0", "#FFB996") : Pick("#7FA08A", "#D9A94E", "#6484B4", "#C4685E", "#8C7AA8", "#E9E2D4");
                second = Pick("#5C6E92", "#4A5470", "#7C9AC2", "#7A6A58");
            }
            else
            {
                model = woman ? Pick("lady", "madam", "miss") : Pick("gent", "uncle");
                main = !woman ? Pick("#3E4C6E", "#5C5C68", "#74503E", "#345E52", "#6A5C8C")
                    : model == "madam" ? Pick("#2F7F78", "#3E5C9A", "#7A3F78", "#5E7F4A", "#B9688A")
                    : Pick("#F2A6C2", "#96D2BC", "#B9A7E0", "#F6D28E", "#8CC2EA", "#FFB08E");
                second = Pick("#B8455E", "#2E5E6E", "#D9A94E", "#4A3A5E");         // tie or bow tie
            }

            var pr = new Person { elder = elder, root = Node(parent, "Guest", Vector3.zero) };
            pr.body = Node(pr.root, "Body", Vector3.zero);
            pr.body.localScale = Vector3.one * s;
            var f = Figure.Make(pr.body, model).Dress(1, H(main)).Dress(2, H(second)).Dress(3, H(hair)).Dress(4, H(skin));
            pr.armL = f[Limb.ArmL]; pr.armR = f[Limb.ArmR]; pr.legL = f[Limb.LegL]; pr.legR = f[Limb.LegR]; pr.head = f[Limb.Head];
            var folk = pr.folk = f.gameObject.AddComponent<Folk>();
            folk.figure = f;
            folk.role = elder ? Folk.Role.Elder : Folk.Role.Person;
            folk.give = model == "lady" ? 0.95f : model == "madam" ? 0.75f : model == "miss" ? 0.5f : 0;
            folk.own = (float)rnd.NextDouble() * 5;

            Transform Held(string thing, Limb limb, float x, float y, float size = 1)
            {
                var t = Figure.Make(f[limb], thing);
                t.still = true;
                t.transform.localPosition = new Vector3(x, y, 0);
                t.transform.localScale = Vector3.one * size;
                return t.transform;
            }
            if (elder)
            {
                if (rnd.NextDouble() < 0.4) Held("strawhat", Limb.Look, 0, 0, 1.07f);          // Kinmen straw hat
                else if (rnd.NextDouble() < 0.5) Held("glasses", Limb.Look, 0, 0, 1.07f);
                folk.cane = Held("cane", Limb.ElbowL, 0.026f, woman ? -0.202f : -0.221f);
            }
            else if (withBag && rnd.NextDouble() < 0.6)
            {
                pr.bag = true;
                folk.bag = Held("bag", Limb.ElbowR, 0.005f, woman ? -0.211f : -0.236f);
                folk.bag.GetComponent<Figure>().Dress(1, H(Pick("#E86A8C", "#F2C65E", "#8FC8F0", "#FFFFFF", "#9ED9C3", "#C9A27A")));
            }
            return pr;
        }
    }
}
