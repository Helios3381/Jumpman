using UnityEngine;
using Rig = WeddingRun.ModelFactory.Rig;
using Outfit = WeddingRun.ModelFactory.Outfit;

namespace WeddingRun
{
    /// <summary>
    /// The groom and the bride, three outfits each: everyday clothes, wedding attire, engagement (文定).
    /// The figures themselves are in Resources/Figures; here they get their joints and what she carries.
    /// </summary>
    public static class Couple
    {
        /// <summary>How far they turn their heads towards the camera while they look ahead.</summary>
        public const float Glance = 19f;

        static readonly string[] His = { "him", "groom", "fiance" }, Hers = { "her", "bride", "fiancee" }, Held = { "cup", "bouquet", "fan" };

        public static Rig Groom(Transform parent, Outfit o) => Rigged(parent, "Groom_" + o, His[(int)o], false);

        public static Rig Bride(Transform parent, Outfit o)
        {
            var r = Rigged(parent, "Bride_" + o, Hers[(int)o], true);
            // bubble tea, wedding bouquet or a silk fan with 囍: in the hand towards the camera
            r.bouquet = ModelFactory.Node(r.elbowL, "Held", new Vector3(0.018f, -0.198f, 0.004f));
            Figure.Make(r.bouquet, Held[(int)o]).transform.localScale = Vector3.one * (o == Outfit.Casual ? 1.45f : 1.22f);
            r.tilt = o == Outfit.Casual ? 0 : o == Outfit.Wedding ? -24 : 8;
            r.give = o == Outfit.Casual ? 0.42f : 0.95f;
            r.gown = o != Outfit.Casual;
            return r;
        }

        static Rig Rigged(Transform parent, string name, string model, bool bride)
        {
            var r = new Rig { isBride = bride, root = ModelFactory.Node(parent, name, Vector3.zero) };
            var f = r.figure = Figure.Make(r.root, model, "Facing");
            r.body = f[Limb.Body]; r.hip = f[Limb.Hip]; r.torso = f[Limb.Torso];
            r.legL = f[Limb.LegL]; r.legR = f[Limb.LegR]; r.kneeL = f[Limb.KneeL]; r.kneeR = f[Limb.KneeR];
            r.sideL = f[Limb.SideL]; r.sideR = f[Limb.SideR]; r.armL = f[Limb.ArmL]; r.armR = f[Limb.ArmR]; r.elbowL = f[Limb.ElbowL]; r.elbowR = f[Limb.ElbowR];
            r.head = f[Limb.Head]; r.look = f[Limb.Look]; r.tail = f[Limb.Tail];
            r.skirt = f[Limb.Skirt]; r.skirtF = f[Limb.SkirtF]; r.skirtB = f[Limb.SkirtB];
            f.transform.localRotation = Quaternion.Euler(0, 28, 0);
            r.look.localRotation = Quaternion.Euler(0, Glance, 0);
            return r;
        }
    }
}
