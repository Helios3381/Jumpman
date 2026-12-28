using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Lets the people around the couple move like bodies. Whoever steers them only swings arms and legs; knees, elbows, hands,
    /// skirt, the look on the face and whatever hangs from a hand follow from that. Looks only: nothing here touches the game.
    /// </summary>
    [DefaultExecutionOrder(-20)]
    public sealed class Folk : MonoBehaviour
    {
        public enum Role { Person, Elder, Rider, Pig }

        public Figure figure;
        public Role role;
        /// <summary>How far a skirt follows the legs; 0 = trousers.</summary>
        public float give;
        /// <summary>Hang from the right hand / stands under the left hand.</summary>
        public Transform bag, cane;
        /// <summary>Everybody blinks and steps at another moment.</summary>
        public float own;
        [HideInInspector] public bool settled;

        const float CaneLength = 0.66f;
        float lastL, lastR, bendL, bendR;

        static float Z(Transform t) => Mathf.DeltaAngle(0, t.localEulerAngles.z);
        static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

        void LateUpdate()
        {
            if (role == Role.Pig) { Charge(Time.time * 13f + own); return; }
            if (!settled) Follow(Time.deltaTime);
            else if (role != Role.Elder) figure.mood = Blinks ? 1 : 0;
        }

        bool Blinks => Mathf.Repeat(Time.time + own, 3.3f + own * 0.15f) < 0.11f;

        /// <summary>For those who only stand there: takes the pose once and keeps it.</summary>
        public void Settle()
        {
            lastL = Z(figure[Limb.LegL]); lastR = Z(figure[Limb.LegR]);
            Follow(1);
            settled = figure.still = true;
        }

        void Follow(float dt)
        {
            Transform armL = figure[Limb.ArmL], armR = figure[Limb.ArmR];
            float a = Z(armL), b = Z(armR), l = Z(figure[Limb.LegL]), r = Z(figure[Limb.LegR]);
            bool elder = role == Role.Elder;

            // the leg that swings forwards bends its knee
            float k = Mathf.Min(1, dt * 16f), pace = 1f / (Mathf.Max(dt, 1e-4f) * 170f), soft = elder ? 7 : 3, most = elder ? 18 : give > 0.6f ? 20 : 42;
            bendL = Mathf.Lerp(bendL, Mathf.Clamp01((l - lastL) * pace), k); bendR = Mathf.Lerp(bendR, Mathf.Clamp01((r - lastR) * pace), k);
            lastL = l; lastR = r;
            figure[Limb.KneeL].localRotation = Quaternion.Euler(0, 0, -soft - most * bendL);
            figure[Limb.KneeR].localRotation = Quaternion.Euler(0, 0, -soft - most * bendR);
            if (give > 0)
            {
                figure[Limb.SkirtF].localRotation = Quaternion.Euler(0, 0, Mathf.Max(0, Mathf.Max(l, r)) * give);
                figure[Limb.SkirtB].localRotation = Quaternion.Euler(0, 0, Mathf.Min(0, Mathf.Min(l, r)) * give);
            }

            // hands: folded in front of the body, clapping, or up in the air
            float low = Mathf.Min(a, b), high = Mathf.Max(a, b), apart = (a - b) / 2;
            float fold = Step(28, 36, low) * (1 - Step(48, 58, high)), clap = Step(50, 62, low) * (1 - Step(96, 112, high));
            Arm(Limb.SideL, Limb.ElbowL, 1, a, fold, clap, apart, false);
            Arm(Limb.SideR, Limb.ElbowR, -1, b, fold, clap, -apart, bag);

            // a glance towards us, a nod while clapping
            var c = Quaternion.Inverse(figure.transform.rotation) * Vector3.back;
            float yaw = Mathf.Atan2(-c.z, c.x) * Mathf.Rad2Deg;
            yaw = Mathf.Abs(yaw) > 120 ? 0 : Mathf.Clamp(yaw * 0.6f, -20, 20);
            figure[Limb.Look].localRotation = Quaternion.Euler(0, yaw + 5 * Mathf.Sin(Time.time * 0.8f + own * 2), clap * 3 * Mathf.Sin(Time.time * 6 + own));
            if (elder)
            {
                figure[Limb.Torso].localRotation = Quaternion.Euler(0, 0, -8);
                figure[Limb.Head].localRotation = Quaternion.Euler(0, 0, 5);
            }
            else figure.mood = clap > 0.5f || high > 118 ? 2 : Blinks ? 1 : 0;       // the old people smile anyway

            if (bag) bag.rotation = figure.transform.rotation * Quaternion.Euler(0, 0, -b * 0.6f);
            if (cane)
            {
                // upright, with its tip on the ground
                cane.rotation = figure.transform.rotation;
                cane.localScale = new Vector3(1, figure.transform.InverseTransformPoint(cane.position).y / CaneLength, 1);
            }
        }

        void Arm(Limb side, Limb elbow, int way, float angle, float fold, float clap, float ahead, bool carries)
        {
            float up = Step(92, 126, angle), bend = carries ? 5 : cane && way > 0 ? 20 : 12 + Mathf.Max(0, angle) * 0.7f, inwards = 0, open = 10;
            bend = Mathf.Lerp(bend, 50, fold); inwards = Mathf.Lerp(inwards, 40, fold); open = Mathf.Lerp(open, 7, fold);
            bend = Mathf.Lerp(bend, 17 - ahead * 0.9f, clap); inwards = Mathf.Lerp(inwards, 36 + ahead * way * 0.8f, clap); open = Mathf.Lerp(open, 3, clap);
            // above the shoulders the arm leans outwards the other way round, so that the hand stays beside the head
            bend = Mathf.Lerp(bend, 14 + (angle - 150) * 0.5f, up); inwards = Mathf.Lerp(inwards, 0, up); open = Mathf.Lerp(open, -40, up);
            figure[side].localRotation = Quaternion.Euler(way * open, 0, 0);
            figure[elbow].localRotation = Quaternion.Euler(-way * inwards, 0, bend);
        }

        /// <summary>The miso pig runs with short quick steps and pushes with its arms.</summary>
        public void Charge(float t)
        {
            float s = Mathf.Sin(t), c = Mathf.Cos(t);
            void Turn(Limb limb, float x, float z) => figure[limb].localRotation = Quaternion.Euler(x, 0, z);
            Turn(Limb.LegL, 0, 36 * s); Turn(Limb.LegR, 0, -36 * s);
            Turn(Limb.KneeL, 0, -8 - 46 * Mathf.Max(0, c)); Turn(Limb.KneeR, 0, -8 - 46 * Mathf.Max(0, -c));
            Turn(Limb.SideL, 14, 0); Turn(Limb.SideR, -14, 0);
            Turn(Limb.ArmL, 0, 78 - 17 * s); Turn(Limb.ArmR, 0, 78 + 17 * s);
            Turn(Limb.ElbowL, -8, 14 + 10 * s); Turn(Limb.ElbowR, 8, 14 - 10 * s);
            Turn(Limb.Torso, 0, -9); Turn(Limb.Head, 3 * s, 5);
            figure[Limb.Look].localRotation = Quaternion.Euler(0, -14, 0);
            figure[Limb.Body].localPosition = new Vector3(0, 0.045f * Mathf.Abs(c), 0);
        }
    }
}
