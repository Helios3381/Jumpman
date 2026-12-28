using System;
using System.Collections.Generic;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// The groom (player) and — from Taipei on — the bride, who follows exactly in his footsteps.
    /// Custom arcade physics: variable jump height (hold), double jump, slide, fast-fall,
    /// coyote time and input buffering.
    /// </summary>
    public class CoupleRunner : MonoBehaviour
    {
        // ---- tuning ----
        public const float Gravity = 44f;
        public const float JumpVelocity = 13.2f;             // a tap: 2.0 m, held: 2.8 m, twice: 5.0 m
        public const float DoubleJumpVelocity = 11.4f;
        public const float HoldGravityScale = 0.6f;   // lighter gravity while the button is held on the way up
        public const float MaxHoldTime = 0.22f;
        public const float FallMultiplier = 1.3f;     // snappier fall
        public const float FastFallVelocity = -26f;   // slide pressed in the air
        public const float CoyoteTime = 0.09f;
        public const float JumpBuffer = 0.14f;
        public const float SlideMin = 0.45f, SlideMax = 1.1f;

        public const float GroomX = -5f;
        public const float BrideGap = 1.2f;
        public const float BrideZ = 0.8f;
        public const float HalfWidth = 0.32f;
        public const float Height = 1.7f;
        public const float SlideHeight = 0.8f;

        /// <summary>Dead = bumped into something: the groom sits down dizzy, the bride comes over (no "death").</summary>
        /// <summary>Celebrate = wedding finale: they stop, hug and kiss.</summary>
        public enum State { Idle, Run, Dead, Celebrate, Propose, Engage }
        public State state = State.Idle;

        public float Y { get; private set; }
        public float VY { get; private set; }
        public bool Grounded { get; private set; } = true;
        public bool Sliding { get; private set; }
        public bool HasShield { get; private set; }
        public bool BrideVisible { get; private set; } = true;

        public event Action Jumped, DoubleJumped, Landed, SlideStarted, Kissed, ProposalAccepted, TeaServed;

        float proposeTimer;
        bool accepted;
        Transform ringBox, ringGem, ringShine;
        Transform[] ringGlints;

        /// <summary>Proposal at the Port of Nagoya: he kneels with a ring, she says yes, they hug.</summary>
        public void BeginPropose()
        {
            state = State.Propose;
            proposeTimer = 0; accepted = false;
            Sliding = false; slideQueued = false; buffer = 0;
            Y = 0; VY = 0; Grounded = true;
        }

        float engageTimer;
        bool served;
        Transform teaTray, teaCupOnTray, teaCup;

        /// <summary>文定: she serves him sweet tea with both hands, he bows and drinks, everyone cheers.</summary>
        public void BeginEngage()
        {
            state = State.Engage;
            engageTimer = 0; served = false;
            Sliding = false; slideQueued = false; buffer = 0;
            Y = 0; VY = 0; Grounded = true;
        }

        public void EndEngage()
        {
            state = State.Run;
            teaTray.gameObject.SetActive(false);
            teaCup.gameObject.SetActive(false);
        }

        public void EndPropose()
        {
            state = State.Run;
            ringBox.gameObject.SetActive(false);
            loveHeart.gameObject.SetActive(false);
        }

        float celebrateTimer, sinceJump = 9f, brideZ = BrideZ;
        bool kissed;

        /// <summary>Wedding finale: the bride walks up, they face each other, hug and kiss.</summary>
        public void BeginCelebrate()
        {
            state = State.Celebrate;
            celebrateTimer = 0; kissed = false;
            Sliding = false; slideQueued = false; buffer = 0;
            Y = 0; VY = 0; Grounded = true;
        }

        public void EndCelebrate()
        {
            state = State.Run;
            loveHeart.gameObject.SetActive(false);
            kissHeart.gameObject.SetActive(false);
        }

        ModelFactory.Rig groom, bride;
        ModelFactory.Rig[] groomRigs, brideRigs;   // indexed by ModelFactory.Outfit: casual, wedding attire, engagement
        Transform groomHolder, brideHolder;
        public bool Formal { get; private set; }
        public ModelFactory.Outfit CurrentOutfit { get; private set; }

        /// <summary>Casual clothes for the journey; wedding attire from the wedding venue on.</summary>
        public void SetFormal(bool formal, bool animate) => SetOutfit(formal ? ModelFactory.Outfit.Wedding : ModelFactory.Outfit.Casual, animate);

        public void SetOutfit(ModelFactory.Outfit outfit, bool animate)
        {
            CurrentOutfit = outfit;
            Formal = outfit == ModelFactory.Outfit.Wedding;
            int i = (int)outfit;
            for (int k = 0; k < groomRigs.Length; k++)
            {
                groomRigs[k].root.gameObject.SetActive(k == i);
                brideRigs[k].root.gameObject.SetActive(k == i);
            }
            groom = groomRigs[i];
            bride = brideRigs[i];
            if (animate) changeSpin = 1f;
        }

        float changeSpin;
        Transform shieldFx, groundRing, dizzy, loveHeart, kissHeart;
        readonly Transform[] orbiters = new Transform[3];
        float shieldAppear;
        int airJumps = 1;
        float coyote, buffer, holdTime, phase, flipTimer, deadTimer, landSquash, brideLandSquash, slideTimer, brideScale = 1;
        bool holdAllowed, slideQueued;
        float travelled;   // used for the bride's trail
        readonly List<Vector3> trail = new List<Vector3>(); // (distance, y, sliding)
        float brideY, brideYPrev, brideX = GroomX - BrideGap;
        bool brideSliding;

        public void Build()
        {
            groomHolder = ModelFactory.Node(transform, "GroomHolder", Vector3.zero);
            brideHolder = ModelFactory.Node(transform, "BrideHolder", Vector3.zero);
            groomRigs = new[] { Couple.Groom(groomHolder, ModelFactory.Outfit.Casual), Couple.Groom(groomHolder, ModelFactory.Outfit.Wedding), Couple.Groom(groomHolder, ModelFactory.Outfit.Engagement) };
            brideRigs = new[] { Couple.Bride(brideHolder, ModelFactory.Outfit.Casual), Couple.Bride(brideHolder, ModelFactory.Outfit.Wedding), Couple.Bride(brideHolder, ModelFactory.Outfit.Engagement) };
            SetFormal(false, false);
            groomHolder.localPosition = new Vector3(GroomX, 0, 0);
            brideHolder.localPosition = new Vector3(GroomX - BrideGap, 0, BrideZ);

            // Shield active: three little golden shields orbit him + a soft golden ring under his feet
            shieldFx = ModelFactory.Node(groomHolder, "ShieldFx", Vector3.zero);
            groundRing = ModelFactory.Node(shieldFx, "Ring", new Vector3(0, 0.04f, 0), new Vector3(90, 0, 0));
            ModelFactory.Part(groundRing, MeshKit.Torus(0.72f, 0.035f, 40, 5), new Color(1f, 0.86f, 0.42f), Vector3.zero, Vector3.one, default, true);
            ModelFactory.Part(groundRing, MeshKit.Torus(0.6f, 0.012f, 40, 4), new Color(1f, 0.95f, 0.75f), Vector3.zero, Vector3.one, default, true);
            for (int i = 0; i < orbiters.Length; i++)
            {
                var o = ModelFactory.Node(shieldFx, "Orbiter" + i, Vector3.zero);
                Figure.Prop(o, "charm");
                orbiters[i] = o;
            }
            shieldFx.gameObject.SetActive(false);

            // little spinning stars above the head after a bump
            dizzy = ModelFactory.Node(groomHolder, "Dizzy", new Vector3(0, 1.75f, 0));
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 2 / 5;
                Figure.Prop(dizzy, "star", new Vector3(Mathf.Cos(a) * 0.45f, 0, Mathf.Sin(a) * 0.45f));
            }
            dizzy.gameObject.SetActive(false);

            ringBox = ModelFactory.Node(groomHolder, "RingBox", Vector3.zero);
            Figure.Prop(ringBox, "ringbox");
            // a big diamond that catches the light: bright facets and twinkling star glints
            ringGem = ModelFactory.Node(ringBox, "Diamond", new Vector3(0, 0.35f, 0));
            Figure.Prop(ringGem, "gem", default, new Color(0.98f, 1.5f, 1.72f));
            // light around the stone and a flash on it, so that it sparkles in the dark harbour as well
            SoftLight.Halo(ringBox, new Color(0.80f, 0.93f, 1f, 0.42f), new Vector3(0, 0.36f, 0.16f), 0.80f, 0.80f);
            ringShine = ModelFactory.Node(ringBox, "Shine", new Vector3(-0.055f, 0.405f, -0.15f));
            SoftLight.Halo(ringShine, new Color(1f, 1f, 1f, 0.7f), Vector3.zero, 0.10f, 0.10f);
            SoftLight.Twinkle(ringShine, Color.white, new Vector3(0, 0, -0.01f), 0.24f, 0.022f);
            Vector3[] glintAt = { new Vector3(-0.19f, 0.52f, -0.1f), new Vector3(0.17f, 0.47f, -0.1f), new Vector3(0.03f, 0.62f, -0.1f), new Vector3(-0.13f, 0.27f, -0.1f), new Vector3(0.2f, 0.3f, -0.1f), new Vector3(-0.24f, 0.4f, -0.1f) };
            ringGlints = new Transform[glintAt.Length];
            for (int i = 0; i < glintAt.Length; i++)
            {
                var g = ModelFactory.Node(ringBox, "Glint", glintAt[i]);
                SoftLight.Halo(g, new Color(1f, 0.93f, 0.72f, 0.5f), Vector3.zero, 0.17f, 0.17f);
                SoftLight.Twinkle(g, new Color(1f, 0.95f, 0.72f), new Vector3(0, 0, -0.005f), 0.13f, 0.055f, 45);
                SoftLight.Twinkle(g, Color.white, new Vector3(0, 0, -0.01f), 0.26f, 0.048f);
                ringGlints[i] = g;
            }
            ringBox.gameObject.SetActive(false);
            // 文定: her red tea tray with two cups, and the cup he drinks from
            teaTray = ModelFactory.Node(brideHolder, "TeaTray", Vector3.zero);
            Figure.Prop(teaTray, "teatray");
            teaCupOnTray = ModelFactory.Node(teaTray, "Cup", new Vector3(0.07f, 0.015f, -0.05f));
            Figure.Prop(teaCupOnTray, "teacup");
            Figure.Prop(ModelFactory.Node(teaTray, "Cup2", new Vector3(-0.08f, 0.015f, 0.04f)), "teacup");
            teaTray.gameObject.SetActive(false);
            teaCup = ModelFactory.Node(transform, "TeaCup", Vector3.zero);
            teaCup.localScale = Vector3.one * 1.3f;
            Figure.Prop(teaCup, "teacup");
            teaCup.gameObject.SetActive(false);
            // the hearts above them shine, by night as well
            Color shine = new Color(1.15f, 1.3f, 1.25f);
            kissHeart = ModelFactory.Node(transform, "KissHeart", Vector3.zero);
            Figure.Prop(kissHeart, "heart", default, shine).localScale = Vector3.one * 0.87f;
            kissHeart.gameObject.SetActive(false);
            loveHeart = ModelFactory.Node(transform, "LoveHeart", Vector3.zero);
            Figure.Prop(loveHeart, "heart", default, shine).localScale = Vector3.one * 0.87f;
            loveHeart.gameObject.SetActive(false);
            kissHeart.gameObject.SetActive(false);
        }

        public void ResetRunner(bool brideVisible)
        {
            Y = 0; VY = 0; Grounded = true; airJumps = 1; coyote = 0; buffer = 0; holdTime = 0;
            flipTimer = 0; deadTimer = 0; travelled = 0; trail.Clear(); brideY = 0;
            celebrateTimer = 0; sinceJump = 9f; brideZ = BrideZ; kissed = false;
            proposeTimer = 0; accepted = false;
            engageTimer = 0; served = false;
            if (ringBox) ringBox.gameObject.SetActive(false);
            if (teaTray) teaTray.gameObject.SetActive(false);
            if (teaCup) teaCup.gameObject.SetActive(false);
            foreach (var rr in groomRigs) rr.body.parent.localRotation = Quaternion.Euler(0, 28, 0);
            foreach (var rr in brideRigs) rr.body.parent.localRotation = Quaternion.Euler(0, 28, 0);
            Sliding = false; slideQueued = false; brideSliding = false;
            SetShield(false);
            SetBrideVisible(brideVisible, false);
            state = State.Idle;
            SetFormal(false, false);
            changeSpin = 0;
            groomHolder.localRotation = Quaternion.identity;
            brideHolder.localRotation = Quaternion.identity;
            var allRigs = new List<ModelFactory.Rig>(groomRigs);
            allRigs.AddRange(brideRigs);
            foreach (var r in allRigs)
            {
                r.body.localPosition = Vector3.zero;
                r.body.localRotation = Quaternion.identity;
                r.body.localScale = Vector3.one;
                if (r.head) r.head.localRotation = Quaternion.identity;
            }
            dizzy.gameObject.SetActive(false);
            loveHeart.gameObject.SetActive(false);
            brideX = GroomX - BrideGap;
            groomHolder.localPosition = new Vector3(GroomX, 0, 0);
            brideHolder.localPosition = new Vector3(brideX, 0, BrideZ);
        }

        /// <summary>In Hong Kong he runs alone; she joins in Taipei (where they met).</summary>
        public void SetBrideVisible(bool on, bool animate)
        {
            BrideVisible = on;
            brideHolder.gameObject.SetActive(on);
            brideScale = on && animate ? 0.01f : 1f;
            brideHolder.localScale = Vector3.one * brideScale;
        }

        public Vector3 BridePosition => brideHolder.position;

        public void SetShield(bool on)
        {
            HasShield = on;
            if (shieldFx) shieldFx.gameObject.SetActive(on);
            shieldAppear = 0;
        }

        public void Die()
        {
            state = State.Dead;
            deadTimer = 0;
            Sliding = false;
        }

        public Rect Hitbox => new Rect(GroomX - HalfWidth, Y + 0.05f, HalfWidth * 2, Sliding ? SlideHeight : Height);

        /// <summary>Called by the game every frame.</summary>
        public void Tick(float dt, float speed, bool jumpPressed, bool jumpHeld, bool slidePressed, bool slideHeld)
        {
            if (state == State.Run)
            {
                if (jumpPressed) buffer = JumpBuffer; else buffer -= dt;
                sinceJump += dt;
                coyote = Grounded ? CoyoteTime : coyote - dt;
                if (!jumpHeld) holdAllowed = false;

                // ---- slide / fast fall
                if (slidePressed)
                {
                    if (Grounded && !Sliding) StartSlide();
                    else if (!Grounded)
                    {
                        // a down-swipe right after a tap turns the little hop into a slide almost instantly
                        VY = Mathf.Min(VY, sinceJump < 0.25f ? -45f : FastFallVelocity);
                        holdAllowed = false; slideQueued = true;
                    }
                }
                if (Sliding)
                {
                    slideTimer += dt;
                    if ((!slideHeld && slideTimer >= SlideMin) || slideTimer >= SlideMax) Sliding = false;
                }

                // ---- jump (also cancels a slide)
                if (buffer > 0)
                {
                    if (Grounded || coyote > 0)
                    {
                        Sliding = false; slideQueued = false;
                        VY = JumpVelocity; Grounded = false; coyote = 0; buffer = 0; holdTime = 0; holdAllowed = true;
                        sinceJump = 0;
                        Jumped?.Invoke();
                    }
                    else if (airJumps > 0)
                    {
                        slideQueued = false;
                        VY = DoubleJumpVelocity; airJumps--; buffer = 0; holdTime = 0; holdAllowed = true; flipTimer = 0.4f;
                        DoubleJumped?.Invoke();
                    }
                }

                if (!Grounded)
                {
                    float g = Gravity;
                    if (VY > 0 && holdAllowed && holdTime < MaxHoldTime) { g *= HoldGravityScale; holdTime += dt; }
                    else if (VY < 0) g *= FallMultiplier;
                    VY -= g * dt;
                    Y += VY * dt;
                    if (Y <= 0)
                    {
                        Y = 0; VY = 0; Grounded = true; airJumps = 1; landSquash = 1;
                        Landed?.Invoke();
                        if (slideQueued || slideHeld) StartSlide();
                        slideQueued = false;
                    }
                }
                travelled += speed * dt;
            }
            else if (state == State.Idle)
            {
                travelled += speed * dt;
            }
            else if (state == State.Celebrate)
            {
                celebrateTimer += dt;
                if (!kissed && celebrateTimer > 1.5f) { kissed = true; Kissed?.Invoke(); }
            }
            else if (state == State.Propose)
            {
                proposeTimer += dt;
                if (!accepted && proposeTimer > 2.3f) { accepted = true; ProposalAccepted?.Invoke(); }
            }
            else if (state == State.Engage)
            {
                engageTimer += dt;
                if (!served && engageTimer > 2.2f) { served = true; TeaServed?.Invoke(); }
            }

            // Bride replays the groom's height (and slide) at the point where she now stands.
            trail.Add(new Vector3(travelled, Y, Sliding ? 1 : 0));
            float target = travelled - BrideGap;
            while (trail.Count > 2 && trail[1].x <= target) trail.RemoveAt(0);
            brideYPrev = brideY;
            if (state != State.Dead && state != State.Celebrate && state != State.Propose && state != State.Engage && trail.Count >= 2 && trail[0].x <= target)
            {
                var a = trail[0]; var b = trail[1];
                float t = Mathf.Approximately(b.x, a.x) ? 1 : Mathf.Clamp01((target - a.x) / (b.x - a.x));
                brideY = Mathf.Lerp(a.y, b.y, t);
                brideSliding = (t < 0.5f ? a.z : b.z) > 0.5f;
            }
            else
            {
                brideY = Mathf.MoveTowards(brideY, 0, dt * 10);
                brideSliding = false;
            }
            if (brideYPrev > 0.01f && brideY <= 0.01f) brideLandSquash = 1;

            if (state == State.Dead) deadTimer += dt;
            phase += dt * Mathf.Max(speed, 4f) * 1.15f;
            Animate(groom, Y, Grounded, Sliding, dt, 0f);
            if (BrideVisible) Animate(bride, brideY, brideY <= 0.01f, brideSliding, dt, 0.6f);

            groomHolder.localPosition = new Vector3(GroomX, Y, 0);
            // after a bump she walks up next to him; at the wedding finale she walks right up to him
            bool together = state == State.Celebrate || state == State.Propose || state == State.Engage;
            float bx = state == State.Dead ? GroomX - 1.82f
                     : state == State.Celebrate ? GroomX - 0.82f
                     : state == State.Engage ? GroomX - 1.55f
                     : state == State.Propose ? (proposeTimer > 2.9f ? GroomX - 0.84f : GroomX - 1.12f)
                     : GroomX - BrideGap;
            brideX = Mathf.MoveTowards(brideX, bx, dt * (together ? 1.6f : 2.5f));
            brideZ = Mathf.MoveTowards(brideZ, together ? -0.22f : BrideZ, dt * 1.5f);
            float tiptoe = state == State.Celebrate && celebrateTimer > 1.3f ? Mathf.Min(0.07f, (celebrateTimer - 1.3f) * 0.3f) : 0f;
            if (state == State.Propose && proposeTimer > 2.2f && proposeTimer < 2.9f)
                tiptoe = Mathf.Abs(Mathf.Sin((proposeTimer - 2.2f) * 13f)) * 0.22f;        // she hops: "yes!"
            if (state == State.Propose)
            {
                // ring box held out towards her while he kneels
                bool showRing = proposeTimer > 0.8f && proposeTimer < 3.0f;
                if (ringBox.gameObject.activeSelf != showRing) ringBox.gameObject.SetActive(showRing);
                float pop = Mathf.Clamp01((proposeTimer - 0.8f) * 4f);
                ringBox.localPosition = groomHolder.InverseTransformPoint((Palm(groom.elbowL) + Palm(groom.elbowR)) / 2) + new Vector3(-0.21f, 0.155f, 0);
                ringBox.localRotation = Quaternion.Euler(0, -20, 0);
                ringBox.localScale = Vector3.one * UIKit.EaseOutBack(pop) * 1.7f;     // large, so that the ring can be read from far away
                if (showRing)
                {
                    float tw = Time.time;
                    ringGem.localRotation = Quaternion.Euler(0, tw * 70f, 0);
                    ringShine.localScale = Vector3.one * (0.75f + 0.35f * Mathf.Sin(tw * 5.2f));
                    ringShine.localRotation = Quaternion.Euler(0, 0, 12f * Mathf.Sin(tw * 1.7f));
                    for (int i = 0; i < ringGlints.Length; i++)
                    {
                        float k = Mathf.Max(0f, Mathf.Sin(tw * 6.5f + i * 1.9f));
                        ringGlints[i].localScale = Vector3.one * k * k * 1.3f;
                        ringGlints[i].localRotation = Quaternion.Euler(0, 0, tw * 80f + i * 25f);
                    }
                }
            }
            if (teaTray)
            {
                // the tray in both her hands, held out to him; he takes one cup and drinks
                bool offering = state == State.Engage && engageTimer > 0.5f && engageTimer < 2.6f;
                if (teaTray.gameObject.activeSelf != offering) teaTray.gameObject.SetActive(offering);
                if (offering)
                {
                    teaTray.localPosition = brideHolder.InverseTransformPoint((Palm(bride.elbowL) + Palm(bride.elbowR)) / 2) + new Vector3(0.12f, 0.055f, 0);
                    teaTray.localScale = Vector3.one * UIKit.EaseOutBack(Mathf.Clamp01((engageTimer - 0.5f) * 4f)) * 1.3f;
                }
                bool drinking = state == State.Engage && engageTimer > 1.5f && engageTimer < 2.6f;
                teaCupOnTray.gameObject.SetActive(!drinking);
                if (teaCup.gameObject.activeSelf != drinking) teaCup.gameObject.SetActive(drinking);
                if (drinking) teaCup.position = groom.elbowR.TransformPoint(new Vector3(0.045f, -0.20f, -0.02f));
            }
            brideHolder.localPosition = new Vector3(brideX, brideY + tiptoe, brideZ);
            // the groom turns around to face her
            // (fully side-on during the kiss so both faces read clearly from the camera)
            bool facingEachOther = (state == State.Celebrate && celebrateTimer > 0.15f) || (state == State.Propose && proposeTimer > 0.15f)
                                   || (state == State.Engage && engageTimer > 0.15f);
            var facing = groom.body.parent;
            facing.localRotation = Quaternion.Slerp(facing.localRotation, Quaternion.Euler(0, facingEachOther ? 163f : 28f, 0), dt * 6f);
            var bFacing = bride.body.parent;
            bool brideTurned = facingEachOther && ((state == State.Celebrate && celebrateTimer > 0.9f) || (state == State.Propose && proposeTimer > 0.6f)
                                                   || (state == State.Engage && engageTimer > 0.5f));
            bFacing.localRotation = Quaternion.Slerp(bFacing.localRotation, Quaternion.Euler(0, brideTurned ? -14f : 28f, 0), dt * 6f);
            if (brideScale < 1)
            {
                brideScale = Mathf.Min(1, brideScale + dt * 3f);
                brideHolder.localScale = Vector3.one * UIKit.EaseOutBack(brideScale);
            }

            bool showShield = HasShield && state != State.Propose && state != State.Celebrate && state != State.Engage;
            if (shieldFx && shieldFx.gameObject.activeSelf != showShield)
            {
                shieldFx.gameObject.SetActive(showShield);
                if (showShield) shieldAppear = 0;
            }
            if (shieldFx && showShield)
            {
                shieldAppear = Mathf.Min(1, shieldAppear + dt * 3f);
                float grow = UIKit.EaseOutBack(shieldAppear);
                float baseY = Sliding ? 0.45f : 1.0f;
                for (int i = 0; i < orbiters.Length; i++)
                {
                    float a = Time.time * 2.4f + i * Mathf.PI * 2f / orbiters.Length;
                    var o = orbiters[i];
                    o.localPosition = new Vector3(Mathf.Cos(a) * 0.95f * grow, baseY + Mathf.Sin(Time.time * 3f + i * 2f) * 0.1f, Mathf.Sin(a) * 0.55f * grow);
                    // always face the camera (undo the holder's facing) and wobble a little
                    o.rotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 4f + i) * 12f);
                    o.localScale = Vector3.one * grow;
                }
                float pulse = 1f + Mathf.Sin(Time.time * 5f) * 0.06f;
                groundRing.localScale = new Vector3(pulse, pulse, 1f) * grow;
                groundRing.localPosition = new Vector3(0, 0.04f - Y, 0);   // stays on the road while jumping
            }

            if (changeSpin > 0)
            {
                changeSpin = Mathf.Max(0, changeSpin - dt * 1.6f);
                float k = 1 - changeSpin;
                var q = Quaternion.Euler(0, 720f * UIKit.EaseOutCubic(k), 0);
                groomHolder.localRotation = q;
                brideHolder.localRotation = q;
            }

            UpdateBumpEffects(dt);
            if (state == State.Celebrate && celebrateTimer > 1.5f)
            {
                // a big heart rises above the kiss
                if (!loveHeart.gameObject.activeSelf) loveHeart.gameObject.SetActive(true);
                float k = Mathf.Clamp01((celebrateTimer - 1.5f) / 1.2f);
                loveHeart.localPosition = new Vector3(GroomX - 0.4f, 2.3f + UIKit.EaseOutCubic(k) * 0.9f, -0.2f);
                loveHeart.localScale = Vector3.one * (0.3f + UIKit.EaseOutBack(k) * 0.7f + Mathf.Sin(celebrateTimer * 6f) * 0.04f);
                loveHeart.localRotation = Quaternion.identity;
            }
            if (state == State.Propose && proposeTimer > 2.3f)
            {
                if (!loveHeart.gameObject.activeSelf) loveHeart.gameObject.SetActive(true);
                float k = Mathf.Clamp01((proposeTimer - 2.3f) / 1.0f);
                loveHeart.localPosition = new Vector3(GroomX - 0.5f, 2.2f + UIKit.EaseOutCubic(k) * 1.0f, -0.2f);
                loveHeart.localScale = Vector3.one * (0.3f + UIKit.EaseOutBack(k) * 0.7f + Mathf.Sin(proposeTimer * 6f) * 0.04f);
                loveHeart.localRotation = Quaternion.identity;
            }
            // a little heart right at the kiss
            bool kissing = state == State.Celebrate && celebrateTimer > 1.4f;
            if (kissHeart.gameObject.activeSelf != kissing) kissHeart.gameObject.SetActive(kissing);
            if (kissing)
            {
                kissHeart.localPosition = new Vector3(GroomX - 0.42f, 2.12f + Mathf.Sin(celebrateTimer * 3f) * 0.03f, -0.45f);
                kissHeart.localScale = Vector3.one * (0.22f + Mathf.Abs(Mathf.Sin(celebrateTimer * 5f)) * 0.06f) * Mathf.Clamp01((celebrateTimer - 1.4f) * 4f);
            }
        }

        public void DebugSlide() { if (Grounded) { StartSlide(); slideTimer = -0.6f; } }

        void StartSlide()
        {
            Sliding = true;
            slideTimer = 0;
            SlideStarted?.Invoke();
        }

        void UpdateBumpEffects(float dt)
        {
            bool bumped = state == State.Dead;
            if (dizzy.gameObject.activeSelf != bumped) dizzy.gameObject.SetActive(bumped);
            if (bumped)
            {
                dizzy.localPosition = new Vector3(-0.46f, 1.56f, 0);
                dizzy.Rotate(0, dt * 240f, 0, Space.Self);
                // a small heart floats up between them once she reaches him
                if (BrideVisible && deadTimer > 0.6f)
                {
                    if (!loveHeart.gameObject.activeSelf) loveHeart.gameObject.SetActive(true);
                    float k = Mathf.Repeat(deadTimer - 0.6f, 1.8f) / 1.8f;
                    loveHeart.localPosition = new Vector3(GroomX - 0.45f, 1.7f + k * 1.2f, -0.2f);
                    loveHeart.localScale = Vector3.one * (0.45f + Mathf.Sin(k * Mathf.PI) * 0.25f);
                }
            }
        }

        /// <summary>How the joints are bent, in degrees: knees backwards, elbows forwards, arms inwards.</summary>
        struct Joints
        {
            public float kneeL, kneeR, elbowL, elbowR;
            public float wrap;          // forearms turned inwards (hug)
            public float openL, openR;  // arms further away from the body
            public float glance;        // head turned towards the camera
            public float twist;         // shoulders against the hips
            public float blow;          // hair and veil lifted by the wind
            public bool shut, joy, wide;     // eyes shut, laughing, surprised
        }

        /// <summary>The middle of a hand.</summary>
        static Vector3 Palm(Transform elbow) => elbow.TransformPoint(new Vector3(0, -0.207f, 0));

        static Quaternion ArmPose(bool left, float forwards, float inwards = 0) => Quaternion.Euler(0, left ? -inwards : inwards, forwards);

        /// <summary>Poses one of the two. Only their looks: where they are and what they touch is decided in Tick.</summary>
        void Animate(ModelFactory.Rig r, float y, bool grounded, bool sliding, float dt, float phaseOffset)
        {
            float p = phase - phaseOffset;
            float s = Mathf.Sin(p), c = Mathf.Cos(p);
            float bob = 0, lean = 0;
            var j = new Joints { glance = Couple.Glance };

            void Arms(float l, float ri, float rate, float inL = 0, float inR = 0)
            {
                r.armL.localRotation = Quaternion.Slerp(r.armL.localRotation, ArmPose(true, l, inL), dt * rate);
                r.armR.localRotation = Quaternion.Slerp(r.armR.localRotation, ArmPose(false, ri, inR), dt * rate);
            }
            // a few steps on the spot where they meet
            void Walk(float w)
            {
                r.legL.localRotation = Quaternion.Euler(0, 0, w * 25f);
                r.legR.localRotation = Quaternion.Euler(0, 0, -w * 25f);
                float cw = Mathf.Cos(Time.time * 9f);
                j.kneeL = 6 + 38 * Mathf.Max(0, cw); j.kneeR = 6 + 38 * Mathf.Max(0, -cw);
            }
            void Stand()
            {
                r.legL.localRotation = Quaternion.Slerp(r.legL.localRotation, Quaternion.identity, dt * 8);
                r.legR.localRotation = Quaternion.Slerp(r.legR.localRotation, Quaternion.identity, dt * 8);
            }

            if (state == State.Dead)
            {
                float k = Mathf.Clamp01(deadTimer / 0.35f);
                float e = 1 - (1 - k) * (1 - k);
                if (!r.isBride)
                {
                    // plop down on the ground, a little dazed
                    float hop = Mathf.Sin(Mathf.Clamp01(deadTimer / 0.3f) * Mathf.PI) * 0.35f;
                    r.body.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(0, 24f, e));
                    r.body.localPosition = new Vector3(-0.1f * e, Mathf.Lerp(0, -0.36f, e) + hop, 0);
                    r.legL.localRotation = Quaternion.Euler(0, 0, 66 * e);
                    r.legR.localRotation = Quaternion.Euler(0, 0, 57 * e);
                    r.armL.localRotation = ArmPose(true, -52 * e, -10 * e);
                    r.armR.localRotation = ArmPose(false, -52 * e, -10 * e);
                    r.head.localRotation = Quaternion.Euler(Mathf.Sin(deadTimer * 5f) * 8f * e, 0, -8f * e);
                    j.kneeL = 26 * e; j.kneeR = 12 * e; j.elbowL = j.elbowR = 5; j.shut = e > 0.4f;
                }
                else
                {
                    // she bends towards him and offers her hand
                    r.body.localRotation = Quaternion.Slerp(r.body.localRotation, Quaternion.Euler(0, 0, -12f), dt * 6);
                    r.body.localPosition = Vector3.zero;
                    Arms(10, 72, 6);
                    j.elbowL = 66; j.elbowR = 12; j.glance = 8;
                    r.legL.localRotation = Quaternion.identity;
                    r.legR.localRotation = Quaternion.identity;
                    r.head.localRotation = Quaternion.Slerp(r.head.localRotation, Quaternion.Euler(0, 0, -10), dt * 6);
                    if (r.skirt) r.skirt.localRotation = Quaternion.identity;
                }
                r.body.localScale = Vector3.one;
                Bend(r, j, dt, y, 14);
                return;
            }

            if (state == State.Propose)
            {
                float t = proposeTimer;
                bool hugging = t > 2.9f;
                if (!r.isBride)
                {
                    // kneel on one knee, hold the ring box out; stand up for the hug
                    float kneel = Mathf.Clamp01((t - 0.5f) / 0.5f) * (1f - Mathf.Clamp01((t - 2.9f) / 0.4f));
                    float e = kneel * kneel * (3 - 2 * kneel);
                    // far leg: thigh forward, shin straight down, foot flat on the ground
                    // near leg: knee on the ground, shin back along the road, toes tucked
                    r.body.localPosition = Vector3.Lerp(r.body.localPosition, new Vector3(hugging ? -0.08f : 0, -0.205f * e, 0), dt * 12);
                    r.body.localRotation = Quaternion.Slerp(r.body.localRotation, Quaternion.Euler(0, 0, hugging ? -5f : 0f), dt * 8);
                    r.legL.localRotation = Quaternion.Euler(0, 0, 75f * e);
                    r.kneeL.localRotation = Quaternion.Euler(0, 0, -75f * e);
                    r.legR.localRotation = Quaternion.Euler(0, 0, -5f * e);
                    r.kneeR.localRotation = Quaternion.Euler(0, 0, -103f * e);
                    j.kneeL = 75 * e; j.kneeR = 103 * e;
                    // both hands hold the box
                    if (hugging) { Arms(58, 54, 10); j.elbowL = j.elbowR = 20; j.wrap = 38; j.openL = j.openR = 10; }
                    else { Arms(76 * e, 76 * e, 10, 14 * e, 14 * e); j.elbowL = j.elbowR = 4 + 4 * e; }
                    j.glance = hugging ? 6 : -14; j.joy = hugging && t > 3.1f;
                    r.head.localRotation = Quaternion.Slerp(r.head.localRotation, Quaternion.Euler(0, 0, hugging ? -4f : 8f * e), dt * 8);
                }
                else
                {
                    bool walking = t < 0.6f;
                    float w = Mathf.Sin(Time.time * 9f);
                    if (walking) Walk(w); else Stand();
                    // surprised: a hand to her mouth → nods "yes" → hug
                    bool surprised = t > 0.8f && t < 2.2f, yes = t >= 2.2f && !hugging;
                    if (hugging) { Arms(104, 100, 10); j.elbowL = j.elbowR = 8; j.wrap = 26; j.openL = j.openR = 4; }
                    else if (surprised) { Arms(20, 82, 10, 6, 27); j.elbowL = 84; j.elbowR = 88; }
                    else if (yes) { Arms(34, 40, 10, 12, 22); j.elbowL = 84; j.elbowR = 98; }
                    else { Arms(14, 10, 10); j.elbowL = 76; j.elbowR = 14; }
                    r.body.localRotation = Quaternion.Slerp(r.body.localRotation, Quaternion.Euler(0, 0, surprised ? 7f : hugging ? -5f : 0f), dt * 8);
                    r.body.localPosition = Vector3.Lerp(r.body.localPosition, new Vector3(hugging ? -0.08f : 0, 0, 0), dt * 8);
                    float nod = yes ? Mathf.Sin((t - 2.2f) * 18f) * 12f : 0f;
                    r.head.localRotation = Quaternion.Euler(0, 0, nod + (hugging ? 3f : 0f));
                    if (r.skirt) r.skirt.localRotation = Quaternion.Euler(0, 0, walking ? w * 4f : 0f);
                    j.glance = hugging ? 22 : 26; j.wide = surprised; j.joy = yes || (hugging && t > 3.2f);
                }
                r.body.localScale = Vector3.one;
                Bend(r, j, dt, y, 12);
                return;
            }

            if (state == State.Engage)
            {
                float t = engageTimer;
                bool served = t > 2.2f, drinking = t > 1.5f && t < 2.6f;
                if (!r.isBride)
                {
                    // he bows to her, then drinks the tea; afterwards he cheers
                    float bow = t > 0.7f && t < 1.45f ? Mathf.Sin((t - 0.7f) / 0.75f * Mathf.PI) : 0f;
                    float cheer = served && !drinking ? Mathf.Sin(Time.time * 8f) * 15f : 0f;
                    Stand();
                    r.body.localRotation = Quaternion.Slerp(r.body.localRotation, Quaternion.Euler(0, 0, -12f * bow), dt * 10);
                    r.body.localPosition = Vector3.Lerp(r.body.localPosition, Vector3.zero, dt * 8);
                    if (drinking) { Arms(52, 80, 10, 24, 26); j.elbowL = 86; j.elbowR = 74; }
                    else if (served) { Arms(70f + cheer, 70f - cheer, 10); j.elbowL = j.elbowR = 60; j.openL = j.openR = 12; }
                    else { Arms(6 + 20 * bow, 6 + 20 * bow, 10, 14 * bow, 14 * bow); j.elbowL = j.elbowR = 12 + 46 * bow; }
                    r.head.localRotation = Quaternion.Slerp(r.head.localRotation, Quaternion.Euler(0, 0, drinking ? 14f : 0f), dt * 8);
                    j.glance = served && !drinking ? -26 : -14; j.shut = bow > 0.5f || drinking; j.joy = served && !drinking;
                }
                else
                {
                    bool walking = t < 0.6f;
                    float w = Mathf.Sin(Time.time * 9f);
                    if (walking) Walk(w); else Stand();
                    // both hands hold the tray out to him; once he has drunk she claps
                    bool offering = t > 0.5f && t < 2.6f;
                    float clap = served && !offering ? Mathf.Sin(Time.time * 14f) * 9f : 0f;
                    if (offering) { Arms(66, 66, 10, -3, -3); j.elbowL = j.elbowR = 18; }
                    else if (served) { Arms(56, 56, 10, 27 + clap, 27 + clap); j.elbowL = j.elbowR = 64; }
                    else { Arms(20, 20, 10); j.elbowL = 70; j.elbowR = 20; }
                    r.body.localRotation = Quaternion.Slerp(r.body.localRotation, Quaternion.Euler(0, 0, offering && t > 0.8f && t < 1.4f ? -10f : 0f), dt * 8);
                    r.body.localPosition = Vector3.Lerp(r.body.localPosition, Vector3.zero, dt * 8);
                    float nod = served && t < 2.9f ? Mathf.Sin((t - 2.2f) * 18f) * 10f : 0f;
                    r.head.localRotation = Quaternion.Euler(0, 0, nod);
                    if (r.skirt) r.skirt.localRotation = Quaternion.Euler(0, 0, walking ? w * 4f : 0f);
                    j.glance = 26; j.joy = served && !offering;
                }
                r.body.localScale = Vector3.one;
                Bend(r, j, dt, y, 12);
                return;
            }

            if (state == State.Celebrate)
            {
                float t = celebrateTimer;
                bool walking = r.isBride && t < 1.1f;
                float hug = Mathf.Clamp01((t - 0.9f) / 0.4f);
                float kiss = Mathf.Clamp01((t - 1.3f) / 0.3f);
                if (walking) Walk(Mathf.Sin(Time.time * 9f));
                else
                {
                    r.legL.localRotation = Quaternion.Slerp(r.legL.localRotation, Quaternion.identity, dt * 8);
                    r.legR.localRotation = Quaternion.Slerp(r.legR.localRotation, Quaternion.Euler(0, 0, r.isBride ? -18f * kiss : 0), dt * 8);
                    if (r.isBride) j.kneeR = 44 * kiss;
                }
                // arms wrap around each other, bodies lean in, heads tilt for the kiss
                Arms(Mathf.Lerp(r.isBride ? 16f : 4f, r.isBride ? 104f : 58f, hug), Mathf.Lerp(4f, r.isBride ? 100f : 54f, hug), 10);
                j.elbowL = Mathf.Lerp(r.isBride ? 72 : 12, r.isBride ? 8 : 20, hug); j.elbowR = Mathf.Lerp(12, r.isBride ? 8 : 20, hug); j.wrap = (r.isBride ? 26 : 38) * hug;
                j.openL = j.openR = (r.isBride ? 4 : 10) * hug;
                r.body.localRotation = Quaternion.Slerp(r.body.localRotation, Quaternion.Euler(0, 0, -5f * hug), dt * 8);
                r.body.localPosition = Vector3.Lerp(r.body.localPosition, new Vector3(-0.10f * hug + 0.02f * kiss, 0, 0), dt * 8);
                r.body.localScale = Vector3.one;
                r.head.localRotation = Quaternion.Slerp(r.head.localRotation, Quaternion.Euler(0, 0, (r.isBride ? 5f : -3f) * kiss), dt * 8);
                if (r.skirt) r.skirt.localRotation = Quaternion.Euler(0, 0, walking ? Mathf.Sin(Time.time * 9f) * 4f : 0f);
                j.glance = (r.isBride ? 24 : -12) * (1 - hug); j.shut = kiss > 0.4f;
                Bend(r, j, dt, y, 12);
                return;
            }

            if (sliding && grounded && state != State.Idle)
            {
                // baseball-style slide: lean back, legs forward
                // body leans back 70°, legs stretch forward along the ground (kept above the road so they stay visible)
                float lean2 = r.isBride ? 52f : 70f;
                r.legL.localRotation = Quaternion.Slerp(r.legL.localRotation, Quaternion.Euler(0, 0, 90f - lean2 + 12f), dt * 25);
                r.legR.localRotation = Quaternion.Slerp(r.legR.localRotation, Quaternion.Euler(0, 0, 76f - lean2 + 4f), dt * 25);
                j.kneeL = 34; j.kneeR = 6;
                if (r.isBride) { Arms(30, -72, 16); j.elbowL = 72; j.elbowR = 12; }
                else { Arms(-50, -72, 16, -8, 4); j.elbowL = 14; j.elbowR = 26; }
                var target = Quaternion.Euler(0, 0, lean2);
                r.body.localRotation = Quaternion.Slerp(r.body.localRotation, target, dt * 25);
                r.body.localPosition = new Vector3(r.isBride ? 0.35f : 0.45f, r.isBride ? 0.02f : 0.04f, 0);
                r.body.localScale = Vector3.one;
                r.head.localRotation = Quaternion.Slerp(r.head.localRotation, Quaternion.Euler(0, 0, -20), dt * 16);
                if (r.skirt) r.skirt.localRotation = Quaternion.Euler(0, 0, -6);
                j.blow = 26;
                Bend(r, j, dt, y, 22);
                return;
            }

            if (state == State.Idle)
            {
                bob = Mathf.Sin(Time.time * 2.2f + phaseOffset) * 0.025f;
                r.legL.localRotation = Quaternion.identity;
                r.legR.localRotation = Quaternion.identity;
                float sway = Mathf.Sin(Time.time * 2.2f) * 4;
                if (r.isBride) { Arms(14 + sway * 0.4f, 8, 16); j.elbowL = 76; j.elbowR = 14; }
                else { Arms(-6 + sway, 108, 16); j.elbowL = 14; j.elbowR = 48 + Mathf.Sin(Time.time * 7f) * 24f; j.openR = 30; }    // groom waves
                j.blow = 2;
            }
            else if (grounded)
            {
                // the leg that swings forwards bends its knee, the arms swing against the legs
                float legSwing = s * (r.gown ? 23f : 42f), armSwing = -s * 38f;
                bob = Mathf.Abs(c) * 0.08f;
                lean = -7f;
                r.legL.localRotation = Quaternion.Euler(0, 0, legSwing);
                r.legR.localRotation = Quaternion.Euler(0, 0, -legSwing);
                j.kneeL = 9 + 74 * Mathf.Max(0, c); j.kneeR = 9 + 74 * Mathf.Max(0, -c);
                if (r.isBride) { Arms(15 + s * 6, -armSwing * 0.86f, 16); j.elbowL = 74; j.elbowR = 66 + 12 * s; }
                else { Arms(armSwing, -armSwing, 16); j.elbowL = 74 - 14 * s; j.elbowR = 74 + 14 * s; }
                j.twist = -s * 9; j.blow = 9 + 4 * Mathf.Sin(2 * p);
            }
            else
            {
                r.legL.localRotation = Quaternion.Slerp(r.legL.localRotation, Quaternion.Euler(0, 0, r.gown ? 24 : 48), dt * 18);
                r.legR.localRotation = Quaternion.Slerp(r.legR.localRotation, Quaternion.Euler(0, 0, r.gown ? -14 : -20), dt * 18);
                // one arm up in the air, on the far side, so that both faces stay free
                if (r.isBride) { Arms(38, 138, 16); j.elbowL = 66; j.elbowR = 12; j.openR = -48; } else { Arms(-46, 130, 16); j.elbowL = 32; j.elbowR = 12; j.openL = 10; j.openR = -48; }
                j.kneeL = 62; j.kneeR = 46; j.blow = 8;
                lean = -4f;
            }

            // double-jump flip (groom only) + land squash
            float flip = 0;
            if (!r.isBride && flipTimer > 0)
            {
                flipTimer -= dt;
                flip = -360f * (1 - Mathf.Clamp01(flipTimer / 0.4f));
            }
            ref float squash = ref r.isBride ? ref brideLandSquash : ref landSquash;
            squash = Mathf.MoveTowards(squash, 0, dt * 6f);
            float sq = Mathf.Sin(squash * Mathf.PI) * 0.18f;
            r.body.localScale = new Vector3(1 + sq * 0.6f, 1 - sq, 1 + sq * 0.6f);
            if (Mathf.Abs(flip) > 0.01f)
            {
                // rotate around the body centre rather than the feet
                Vector3 pivot = new Vector3(0, 0.9f, 0);
                var q = Quaternion.Euler(0, 0, flip + lean);
                r.body.localRotation = q;
                r.body.localPosition = pivot - q * pivot + new Vector3(0, bob, 0);
            }
            else
            {
                r.body.localRotation = Quaternion.Slerp(r.body.localRotation, Quaternion.Euler(0, 0, lean), dt * 20);
                r.body.localPosition = Vector3.Lerp(r.body.localPosition, new Vector3(0, bob, 0), dt * 20);
            }
            r.head.localRotation = Quaternion.Slerp(r.head.localRotation, Quaternion.Euler(0, 0, -lean * 0.5f), dt * 16);
            if (r.skirt) r.skirt.localRotation = Quaternion.Euler(0, 0, grounded ? s * 4f : 8f);
            Bend(r, j, dt, y, state == State.Run && grounded ? 26 : 16);
        }

        /// <summary>Knees, elbows, the look on their faces, and everything that follows a movement: hair, veil, skirt, what she holds.</summary>
        void Bend(ModelFactory.Rig r, in Joints j, float dt, float y, float rate)
        {
            void To(Transform t, Quaternion q) => t.localRotation = Quaternion.Slerp(t.localRotation, q, dt * rate);
            // under a long gown the shins stay where the cloth is
            float most = r.gown ? 30 : 180;
            To(r.kneeL, Quaternion.Euler(0, 0, -Mathf.Min(most, j.kneeL))); To(r.kneeR, Quaternion.Euler(0, 0, -Mathf.Min(most, j.kneeR)));
            To(r.sideL, Quaternion.Euler(10 + j.openL, 0, 0)); To(r.sideR, Quaternion.Euler(-10 - j.openR, 0, 0));
            To(r.elbowL, Quaternion.Euler(-j.wrap, 0, j.elbowL)); To(r.elbowR, Quaternion.Euler(j.wrap, 0, j.elbowR));
            To(r.torso, Quaternion.Euler(0, j.twist, 0));
            r.look.localRotation = Quaternion.Slerp(r.look.localRotation, Quaternion.Euler(0, j.glance - j.twist * 0.7f, 0), dt * 7f);

            // the look on the face, and a blink every few seconds
            float beat = Mathf.Repeat(Time.time + (r.isBride ? 1.7f : 0f), 3.7f);
            r.figure.mood = j.joy ? 2 : j.shut || beat < 0.11f ? 1 : j.wide ? 3 : 0;

            // hair and veil stream behind her and fly up when she comes down
            float fall = dt > 1e-5f ? Mathf.Clamp((r.lastY - y) / dt * 2.4f, -7f, 40f) : 0f;
            r.lastY = y;
            r.sway = Mathf.Lerp(r.sway, j.blow + fall, Mathf.Min(1, dt * 9f));
            if (r.tail) r.tail.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 2.3f) * 2.5f, -r.sway * 1.2f - Mathf.Sin(Time.time * 5.1f) * 2f);

            // the skirt gives way to the legs
            if (r.skirtF)
            {
                float a = Mathf.DeltaAngle(0, r.legL.localEulerAngles.z), b = Mathf.DeltaAngle(0, r.legR.localEulerAngles.z), own = Mathf.DeltaAngle(0, r.skirt.localEulerAngles.z);
                r.skirtF.localRotation = Quaternion.Euler(0, 0, Mathf.Max(0, Mathf.Max(a, b) * r.give - Mathf.Max(0, own)));
                r.skirtB.localRotation = Quaternion.Euler(0, 0, Mathf.Min(0, Mathf.Min(a, b) * r.give - Mathf.Min(0, own)));
            }
            // tea, flowers and fan stay upright in her hand; the fan is put away while she serves the tea
            if (r.bouquet)
            {
                r.bouquet.rotation = r.torso.rotation * Quaternion.Euler(0, 0, r.tilt);
                r.bouquet.localScale = Vector3.one * (state == State.Engage ? 1 - Mathf.Clamp01((engageTimer - 0.35f) * 8f) + Mathf.Clamp01((engageTimer - 2.7f) * 6f) : 1);
            }
        }
    }
}
