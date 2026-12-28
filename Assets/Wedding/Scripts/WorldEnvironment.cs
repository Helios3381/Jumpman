using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static WeddingRun.ModelFactory;

namespace WeddingRun
{
    /// <summary>
    /// Sky, road, parallax city skylines and particles. Each stage of the journey has its own skyline
    /// (香港 → 台北 → 名古屋 → 名古屋港 → 金門 → 文定 → 婚禮) that rises up while the previous one sinks away.
    /// It is put together beforehand, a little per frame and out of sight, so the run never stutters when the stage changes.
    /// </summary>
    public class WorldEnvironment : MonoBehaviour
    {
        class Strip
        {
            public Transform root;
            public float factor, width, baseY, y, targetY;
            public bool dying;
            public float Depth => factor < 0.3f ? 45f : 14f;     // how far it sinks to be out of sight
        }

        Camera cam;
        Light sun;
        Mesh skyMesh;
        Transform skyQuad, stars, farHaze, moonPath;
        Material coronaMat, haloMat, hazeMat, moonPathMat;
        Material roadMat, curbMat, farGroundMat, midGroundMat, lineMat, cloudMat, sunMat, starMat;

        /// <summary>A flat picture facing the camera.</summary>
        static Transform SkyPicture(Transform parent, Vector3 pos, float size, Material mat)
        {
            var t = Part(parent, MeshKit.WithVertexColors(MeshKit.QuadMesh), Color.white, pos, new Vector3(size, size, 1), default, true);
            t.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return t;
        }
        readonly List<Strip> strips = new List<Strip>();
        Strip roadLines, clouds;
        ParticleSystem petals, sparkle, fireworks;
        Texture2D petalTex, dotTex;

        int stage = -1;
        StageDef from, to;
        float blend = 1;
        float fireworkTimer;

        public void Build(Camera camera, Light light)
        {
            cam = camera; sun = light; FaceOn.Eye = camera.transform;
            petalTex = MakeBlobTexture(32, 0.55f);
            dotTex = MakeBlobTexture(32, 1f);

            // ---- sky gradient (child of camera so it always fills the view)
            skyMesh = new Mesh { name = "Sky" };
            SetSky(Color.blue, Color.white, Color.white);
            skyQuad = new GameObject("Sky").transform;
            skyQuad.SetParent(cam.transform, false);
            skyQuad.localPosition = new Vector3(0, 0, cam.farClipPlane * 0.9f);
            skyQuad.gameObject.AddComponent<MeshFilter>().sharedMesh = skyMesh;
            var sr = skyQuad.gameObject.AddComponent<MeshRenderer>();
            sr.sharedMaterial = new Material(VertexMaterial) { renderQueue = 1000 };
            sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            sr.receiveShadows = false;

            stars = new GameObject("Stars").transform;
            stars.SetParent(cam.transform, false);
            stars.localPosition = new Vector3(0, 0, cam.farClipPlane * 0.85f);
            var rnd = new System.Random(7);
            starMat = new Material(VertexMaterial) { mainTexture = SoftLight.GlowTexture, renderQueue = 1001 };
            for (int i = 0; i < 220; i++)
            {
                float x = (float)(rnd.NextDouble() - 0.5) * cam.farClipPlane * 2.6f;
                float y = (float)(rnd.NextDouble() * 0.5 + 0.05) * cam.farClipPlane * 0.8f;
                float k = (float)rnd.NextDouble();
                SkyPicture(stars, new Vector3(x, y, 0), Mathf.Lerp(3.2f, 8.5f, k * k * k), starMat);
            }
            MeshKit.Merge(stars, false);

            // sun by day, moon by night: a disc in a glow that melts into the sky (between the journey bar and the pause button)
            Vector3 sunAt = new Vector3(SunX, 0.183f, 0.8f) * cam.farClipPlane;
            haloMat = new Material(VertexMaterial) { mainTexture = SoftLight.GlowTexture, renderQueue = 1002 };
            coronaMat = new Material(haloMat) { renderQueue = 1003 };
            sunMat = new Material(haloMat) { mainTexture = SoftLight.SunTexture, renderQueue = 1004 };
            SkyPicture(cam.transform, sunAt + new Vector3(0, 0, 2), 440f, haloMat);
            SkyPicture(cam.transform, sunAt + new Vector3(0, 0, 1), 135f, coronaMat);
            SkyPicture(cam.transform, sunAt, 54f, sunMat);

            // ---- ground
            var groundRoot = new GameObject("Ground").transform;
            groundRoot.SetParent(transform, false);
            roadMat = new Material(Mat(Color.gray));
            curbMat = new Material(Mat(Color.white));
            farGroundMat = new Material(Mat(Color.green));
            midGroundMat = new Material(Mat(Color.gray));
            lineMat = new Material(Mat(Color.white, true));
            Box(groundRoot, Color.gray, new Vector3(0, -0.5f, -0.4f), new Vector3(400, 1, 6)).GetComponent<MeshRenderer>().sharedMaterial = roadMat;
            Box(groundRoot, Color.white, new Vector3(0, -0.38f, 3.8f), new Vector3(400, 1, 2.4f)).GetComponent<MeshRenderer>().sharedMaterial = curbMat;
            Box(groundRoot, Color.white, new Vector3(0, -0.45f, -23.4f), new Vector3(400, 1, 40f)).GetComponent<MeshRenderer>().sharedMaterial = curbMat;
            Box(groundRoot, Color.gray, new Vector3(0, -0.5f, 12.5f), new Vector3(600, 1, 15f)).GetComponent<MeshRenderer>().sharedMaterial = midGroundMat;
            Box(groundRoot, Color.green, new Vector3(0, -0.53f, 402.5f), new Vector3(2400, 1, 795)).GetComponent<MeshRenderer>().sharedMaterial = farGroundMat;

            // soft shading where the road meets the kerbs
            var shade = new Material(VertexMaterial) { color = new Color(0.05f, 0.02f, 0.1f) };
            SoftLight.Ribbon(groundRoot, "KerbShade", shade, 200f, (new Vector3(0, 0.022f, 2.6f), 0.34f), (new Vector3(0, 0.022f, 2.25f), 0.17f), (new Vector3(0, 0.022f, 1.5f), 0f));
            SoftLight.Ribbon(groundRoot, "KerbShade", shade, 200f, (new Vector3(0, 0.022f, 5.9f), 0f), (new Vector3(0, 0.022f, 5.3f), 0.13f), (new Vector3(0, 0.022f, 5f), 0.26f));
            SoftLight.Ribbon(groundRoot, "KerbShade", shade, 200f, (new Vector3(0, 0.022f, -2.5f), 0f), (new Vector3(0, 0.022f, -3.1f), 0.12f), (new Vector3(0, 0.022f, -3.4f), 0.24f));

            // haze: hides the line where the ground meets the sky, and lies thinly at the foot of the skyline
            hazeMat = new Material(VertexMaterial);
            farHaze = SoftLight.Ribbon(transform, "FarHaze", hazeMat, 420f,
                (new Vector3(0, -6.4f, 0), 0f), (new Vector3(0, -4f, 0), 0.4f), (new Vector3(0, -1.1f, 0), 0.95f), (new Vector3(0, 0.6f, 0), 0.97f), (new Vector3(0, 2.6f, 0), 0.8f),
                (new Vector3(0, 5.5f, 0), 0.45f), (new Vector3(0, 9f, 0), 0.17f), (new Vector3(0, 13.5f, 0), 0f));
            SoftLight.Ribbon(transform, "NearHaze", hazeMat, 300f,
                (new Vector3(0, -0.02f, 55.6f), 0f), (new Vector3(0, 1.1f, 55.6f), 0.1f), (new Vector3(0, 2.8f, 55.6f), 0.14f), (new Vector3(0, 5.5f, 55.6f), 0.1f), (new Vector3(0, 9f, 55.6f), 0.04f), (new Vector3(0, 13f, 55.6f), 0f));

            // the moon mirrored in the harbour (Hong Kong and the Port of Nagoya)
            moonPathMat = new Material(haloMat) { renderQueue = 2990 };
            moonPath = Node(transform, "MoonPath", Vector3.zero);
            for (int i = 0; i < 16; i++)
            {
                float k = i / 15f, z = Mathf.Lerp(22.5f, 56.3f, k);
                var glint = SkyPicture(moonPath, new Vector3(z * SunX / 0.8f + Mathf.Sin(i * 2.4f) * 0.45f, 0.012f, z), 1f, moonPathMat);
                glint.localRotation = Quaternion.Euler(90, 0, 0);
                glint.localScale = new Vector3(Mathf.Lerp(2.6f, 6f, k) * (0.75f + 0.25f * Mathf.Cos(i * 1.7f)), 1.2f, 1);
            }
            MeshKit.Merge(moonPath, false);

            // road dashes (scroll at full speed)
            roadLines = NewStrip("RoadLines", 0f, 1f, 48f);
            Finish(Fill(roadLines, RoadDashes, false));
            strips.Add(roadLines);
            foreach (var mr in roadLines.root.GetComponentsInChildren<MeshRenderer>()) mr.sharedMaterial = lineMat;

            // clouds (very slow, shared by all stages): painted billows, bright on top, shaded underneath
            cloudMat = new Material(VertexMaterial) { color = Color.white, mainTexture = SoftLight.CloudTexture, renderQueue = 1005 };
            clouds = NewStrip("Clouds", 160f, 0.04f, 360f);
            Finish(Fill(clouds, Clouds, true));
            strips.Add(clouds);

            BuildParticles();
        }

        IEnumerator RoadDashes(Transform p, System.Random r, float w)
        {
            for (float x = -w / 2; x < w / 2; x += 4f)
                Box(p, Color.white, new Vector3(x + 1, 0.005f, -2.2f), new Vector3(2f, 0.02f, 0.18f), default, true);
            for (float x = -w / 2; x < w / 2; x += 3f)
                Box(p, Color.white, new Vector3(x + 1, 0.11f, 2.655f), new Vector3(2.9f, 0.04f, 0.12f), default, true);   // just in front of the kerb, or the two flicker
            yield break;
        }

        IEnumerator Clouds(Transform p, System.Random r, float w)
        {
            for (int i = 0; i < 11; i++)
            {
                float x = -w / 2 + (i + (float)r.NextDouble() * 0.7f) * w / 11, y = 20 + (float)r.NextDouble() * 24, s = 22 + (float)r.NextDouble() * 20;
                SoftLight.Cloud(p, cloudMat, new Vector3(x, y, 0), s, s * 0.42f, i % 4);
            }
            yield break;
        }

        // ------------------------------------------------------------------ stage switching

        /// <summary>Switch to a visual theme (0 HK, 1 Kinmen, 2 Taipei, 3 Nagoya, 4 Wedding, 5 Port of Nagoya, 6 Engagement in Kinmen).</summary>
        public void SetStage(int index, bool instant)
        {
            if (index == stage) return;
            var def = Stages.ByTheme(index);
            from = stage >= 0 && !instant ? CurrentBlend() : def;
            to = def;
            blend = instant ? 1 : 0;
            int previous = stage;
            stage = index;

            foreach (var s in strips)
                if (s != roadLines && s != clouds && !s.dying)
                {
                    s.dying = true;
                    s.targetY = s.baseY - s.Depth;
                    if (instant) s.y = s.targetY;
                }

            // normally the scenery has been waiting for this moment (see Prepare); if not, it comes up as soon as it is finished
            if (coming == null || coming.theme != index) Begin(index);
            entering = true;
            if (Work(coming.work, instant ? float.PositiveInfinity : 0)) Enter(instant);

            // nobody at the night-time port, and only Kinmen has elderly villagers: clear whoever is still off-screen ahead
            if (index == 5 || InKinmen(index) != InKinmen(previous))
                for (int i = walkers.Count - 1; i >= 0; i--)
                    if (walkers[i].x > 12f || instant) { Destroy(walkers[i].p.root.gameObject); walkers.RemoveAt(i); }

            var pm = petals.main;
            pm.startColor = new ParticleSystem.MinMaxGradient(def.petalA, def.petalB);
            if (instant) ApplyColors(def);
        }

        // ------------------------------------------------------------------ building the next stage behind the scenes

        /// <summary>The far, middle and near scenery of one stage while it is being built or waits to be shown.</summary>
        class Backstage
        {
            public int theme;
            public readonly List<Strip> strips = new List<Strip>();
            public readonly Stack<IEnumerator> work = new Stack<IEnumerator>();
        }
        Backstage coming;
        bool entering;                      // the stage has begun, its scenery comes up as soon as it is finished
        const float OutOfSight = -400f;     // where it is built
        const float SliceAhead = 0.003f, SliceLate = 0.008f;     // seconds of building per frame: beforehand, and once the stage has begun

        /// <summary>Starts to build the scenery of the stage that lies ahead (call it well before the couple gets there).</summary>
        public void Prepare(int theme)
        {
            if (entering || theme == stage || (coming != null && coming.theme == theme)) return;
            Begin(theme);
        }

        void Begin(int theme)
        {
            if (coming != null) foreach (var s in coming.strips) Destroy(s.root.gameObject);
            string name = Stages.ByTheme(theme).nameEn;
            coming = new Backstage { theme = theme };
            Strip far = NewStrip("Far_" + name, 70f, 0.12f, 180f), mid = NewStrip("Mid_" + name, 11f, 0.55f, 72f), front = NewStrip("Front_" + name, -4.3f, 1f, 48f);
            coming.strips.AddRange(new[] { far, mid, front });
            foreach (var s in coming.strips) { s.y = OutOfSight; Place(s); }
            // the last one pushed is the first one built
            coming.work.Push(Fill(front, FrontBuilder(theme), true));
            coming.work.Push(Fill(mid, MidBuilder(theme), true));
            coming.work.Push(Fill(far, FarBuilder(theme), true));
        }

        /// <summary>The finished scenery takes its place under the horizon (or on it) and joins the moving strips.</summary>
        void Enter(bool instant)
        {
            foreach (var s in coming.strips)
            {
                s.targetY = s.baseY;
                s.y = instant ? s.baseY : s.baseY - s.Depth;
                Place(s);
                strips.Add(s);
            }
            coming = null;
            entering = false;
        }

        /// <summary>Goes on with the work for about this many seconds; true = all done. A builder may wait for another one: "yield return Other()".</summary>
        static bool Work(Stack<IEnumerator> work, float seconds)
        {
            double end = Time.realtimeSinceStartupAsDouble + seconds;
            while (work.Count > 0)
            {
                var step = work.Peek();
                if (!step.MoveNext()) work.Pop();
                else if (step.Current is IEnumerator inner) { work.Push(inner); continue; }
                if (work.Count > 0 && Time.realtimeSinceStartupAsDouble >= end) return false;
            }
            return true;
        }

        static void Finish(IEnumerator job)
        {
            var work = new Stack<IEnumerator>();
            work.Push(job);
            Work(work, float.PositiveInfinity);
        }

        // ------------------------------------------------------------------ colours of the stages

        StageDef current; // blended snapshot used when a transition is interrupted

        StageDef CurrentBlend() => current ?? to;

        void ApplyColors(StageDef d)
        {
            current = d;
            SetSky(d.skyTop, d.skyBottom, d.horizon);
            hazeMat.color = d.horizon;
            cam.backgroundColor = d.skyBottom;
            RenderSettings.fogColor = d.fog;
            // light from the sky above, the horizon around and the ground below, so shapes stay readable in the shade
            RenderSettings.ambientSkyColor = d.ambient;
            RenderSettings.ambientEquatorColor = Color.Lerp(d.ambient, d.horizon, 0.18f) * 0.94f;
            RenderSettings.ambientGroundColor = Color.Lerp(d.ambient, d.midGround, 0.35f) * 0.8f;
            roadMat.color = d.road;
            curbMat.color = d.curb;
            farGroundMat.color = d.farGround;
            midGroundMat.color = d.midGround;
            lineMat.color = d.roadLine;
            sun.color = d.light;
            sun.intensity = d.lightIntensity;
            sunMat.color = Color.Lerp(new Color(1f, 0.98f, 0.88f), new Color(1f, 0.97f, 0.88f), d.night);
            sunMat.mainTexture = d.night > 0.5f ? SoftLight.MoonTexture : SoftLight.SunTexture;
            coronaMat.color = Color.Lerp(new Color(1f, 0.98f, 0.86f, 0.9f), new Color(1f, 0.93f, 0.84f, 0.42f), d.night);
            haloMat.color = Color.Lerp(new Color(1f, 0.99f, 0.95f, 0.5f), new Color(0.86f, 0.8f, 1f, 0.2f), d.night);
            moonPathMat.color = new Color(1f, 0.95f, 0.86f, 0.8f * d.moonlitWater);
            moonPath.gameObject.SetActive(d.moonlitWater > 0.01f);
            cloudMat.color = Color.Lerp(Color.white, d.skyBottom, Mathf.Lerp(0.2f, 0.55f, d.night));
            starMat.color = new Color(1, 0.96f, 0.85f, d.night);
            // glass and water mirror the sky of the stage; windows light up at night
            Shader.SetGlobalVector("_WrSkyTop", d.skyTop.linear);
            Shader.SetGlobalVector("_WrSkyLow", d.skyBottom.linear);
            Shader.SetGlobalVector("_WrHorizon", d.horizon.linear);
            Shader.SetGlobalFloat("_WrNight", d.night);
            stars.gameObject.SetActive(d.night > 0.01f);
        }

        const float SunX = 0.34f;   // how far right of the middle the sun and the moon stand (× far clip plane)

        /// <summary>Sky gradient in camera space: light of the horizon → lower sky → upper sky (the view ends at 20°).</summary>
        void SetSky(Color top, Color bottom, Color horizon)
        {
            float D = cam.farClipPlane * 0.9f, W = D * 3f;
            const int steps = 14;
            var v = new List<Vector3>();
            var c = new List<Color>();
            var t = new List<int>();
            for (int i = 0; i < steps; i++)
            {
                float k = (i - 1) / (steps - 2f);   // the first row only covers what lies below the horizon
                float y = i == 0 ? -D : D * Mathf.Tan(Mathf.Lerp(5f, 24f, k) * Mathf.Deg2Rad);
                Color sky = k < 0.42f ? Color.Lerp(horizon, bottom, Mathf.SmoothStep(0, 1, k / 0.42f)) : Color.Lerp(bottom, top, Mathf.SmoothStep(0, 1, (k - 0.42f) / 0.58f));
                sky = sky.linear;                   // vertex colours skip the gamma→linear conversion
                v.Add(new Vector3(-W, y)); v.Add(new Vector3(W, y)); c.Add(sky); c.Add(sky);
                if (i > 0) { int a = i * 2 - 2; t.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }); }
            }
            skyMesh.Clear();
            skyMesh.SetVertices(v); skyMesh.SetColors(c); skyMesh.SetTriangles(t, 0);
            skyMesh.bounds = new Bounds(Vector3.zero, new Vector3(W * 2, D * 2, 10));
        }

        static StageDef Lerp(StageDef a, StageDef b, float t)
        {
            return new StageDef
            {
                theme = t < 0.5f ? a.theme : b.theme,
                skyTop = Color.Lerp(a.skyTop, b.skyTop, t),
                skyBottom = Color.Lerp(a.skyBottom, b.skyBottom, t),
                fog = Color.Lerp(a.fog, b.fog, t),
                ambient = Color.Lerp(a.ambient, b.ambient, t),
                road = Color.Lerp(a.road, b.road, t),
                curb = Color.Lerp(a.curb, b.curb, t),
                farGround = Color.Lerp(a.farGround, b.farGround, t),
                midGround = Color.Lerp(a.midGround, b.midGround, t),
                roadLine = Color.Lerp(a.roadLine, b.roadLine, t),
                light = Color.Lerp(a.light, b.light, t),
                lightIntensity = Mathf.Lerp(a.lightIntensity, b.lightIntensity, t),
                horizon = Color.Lerp(a.horizon, b.horizon, t),
                night = Mathf.Lerp(a.night, b.night, t),
                moonlitWater = Mathf.Lerp(a.moonlitWater, b.moonlitWater, t),
            };
        }

        // ------------------------------------------------------------------ per-frame

        // ------------------------------------------------------------------ passers-by

        const int KinmenTheme = 1, EngagementTheme = 6;
        static bool InKinmen(int theme) => theme == KinmenTheme || theme == EngagementTheme;
        class Walker { public ModelFactory.Person p; public float x, y, z, dir, pace, phase; public bool watcher; }
        readonly List<Walker> walkers = new List<Walker>();
        /// <summary>While true (the proposal), passers-by stop and watch the couple.</summary>
        public bool Spectate;
        float walkerTimer = 0.5f;
        int walkerSeed;

        /// <summary>A few townspeople strolling along the pavements (behind the road, sometimes in front).</summary>
        void UpdateWalkers(float dt, float speed)
        {
            walkerTimer -= dt;
            bool wedding = stage == 4 || Spectate;
            if (walkerTimer <= 0)
            {
                // the night-time port is just the two of them
                if (stage != 5 && walkers.Count < (wedding ? 8 : 5)) SpawnWalker(speed);
                walkerTimer = wedding ? Random.Range(0.8f, 1.8f) : Random.Range(1.4f, 3.4f);
            }
            for (int i = walkers.Count - 1; i >= 0; i--)
            {
                var w = walkers[i];
                if (wedding && !w.watcher && w.z > 0) w.watcher = true;   // people on the far pavement stop to watch the couple
                if (w.watcher)
                {
                    // stand still, turn towards the bride & groom, clap — and wave and hop as they pass
                    w.x -= speed * dt;
                    float dx = CoupleRunner.GroomX - 0.5f - w.x, dz = -w.z;
                    var look = Quaternion.Euler(0, Mathf.Atan2(-dz, dx) * Mathf.Rad2Deg, 0);
                    w.p.root.localRotation = Quaternion.Slerp(w.p.root.localRotation, look, dt * 6f);
                    w.phase += dt;
                    bool near = Mathf.Abs(dx) < 5f;
                    float clap = Mathf.Sin(w.phase * 14f) * 14f;
                    w.p.legL.localRotation = Quaternion.identity;
                    w.p.legR.localRotation = Quaternion.identity;
                    w.p.armL.localRotation = Quaternion.Slerp(w.p.armL.localRotation, Quaternion.Euler(0, 0, near ? 150f + clap : 75f + clap), dt * 10f);
                    w.p.armR.localRotation = Quaternion.Slerp(w.p.armR.localRotation, Quaternion.Euler(0, 0, near ? 150f - clap : 75f - clap), dt * 10f);
                    w.p.body.localPosition = new Vector3(0, near ? Mathf.Abs(Mathf.Sin(w.phase * 7f)) * 0.2f : 0f, 0);
                    w.p.root.localPosition = new Vector3(w.x, w.y, w.z);
                    if (w.x < -26f) { Destroy(w.p.root.gameObject); walkers.RemoveAt(i); }
                    continue;
                }
                if (w.dir > 0 && speed > w.pace)
                    w.dir = -1f;   // the run started again: turn round instead of drifting backwards
                w.p.root.localRotation = Quaternion.Slerp(w.p.root.localRotation, Quaternion.Euler(0, w.dir > 0 ? 20f : 160f, 0), dt * 8f);
                w.x += (w.dir * w.pace - speed) * dt;
                w.phase += dt * w.pace * 5.5f;
                float sw = Mathf.Sin(w.phase);
                float stride = w.p.elder ? 18f : 28f, armSwing = w.p.elder ? 10f : 22f;
                w.p.legL.localRotation = Quaternion.Euler(0, 0, sw * stride);
                w.p.legR.localRotation = Quaternion.Euler(0, 0, -sw * stride);
                w.p.armL.localRotation = Quaternion.Euler(0, 0, w.p.elder ? ModelFactory.CaneArmAngle - sw * 3f : -sw * armSwing);
                w.p.armR.localRotation = Quaternion.Euler(0, 0, w.p.bag ? sw * 8f : sw * armSwing);
                w.p.body.localPosition = new Vector3(0, Mathf.Abs(Mathf.Cos(w.phase)) * (w.p.elder ? 0.015f : 0.04f), 0);
                w.p.root.localPosition = new Vector3(w.x, w.y, w.z);
                if (w.x < -26f || w.x > 32f)
                {
                    Destroy(w.p.root.gameObject);
                    walkers.RemoveAt(i);
                }
            }
        }

        void SpawnWalker(float speed)
        {
            bool elder = InKinmen(stage);
            // While the world scrolls, someone walking the same way as the couple drifts backwards on screen and looks
            // like they are moonwalking, so everyone comes towards the couple unless the world has stopped.
            var w = new Walker { dir = speed > 0.5f || Random.value < 0.5f ? -1f : 1f, pace = elder ? Random.Range(0.8f, 1.1f) : Random.Range(1.1f, 1.7f), phase = Random.value * 6f };
            bool front = stage != 4 && !Spectate && Random.value < 0.25f;   // wedding watchers line the far pavement only
            w.z = front ? Random.Range(-6.2f, -5.4f) : Random.Range(3.3f, 4.5f);
            w.y = front ? 0.05f : 0.12f;
            w.x = speed > 2f ? 27f : (w.dir > 0 ? -24f : 27f);
            if (stage == 4 || Spectate) { w.watcher = true; w.x = speed > 2f ? 27f : Random.Range(-14f, 14f); }
            w.p = ModelFactory.BuildPerson(transform, 7000 + walkerSeed++ * 13, true, elder);
            if (elder && front) w.p.body.localScale *= 0.82f;   // the near pavement is closer to the camera
            w.p.root.localRotation = Quaternion.Euler(0, w.dir > 0 ? 20f : 160f, 0);
            w.p.root.localPosition = new Vector3(w.x, w.y, w.z);
            walkers.Add(w);
        }

        public void Tick(float dt, float speed)
        {
            if (coming != null && Work(coming.work, entering ? SliceLate : SliceAhead) && entering) Enter(false);
            UpdateWalkers(dt, speed);
            if (blend < 1)
            {
                blend = Mathf.Min(1, blend + dt / 2.2f);
                ApplyColors(Lerp(from, to, Mathf.SmoothStep(0, 1, blend)));
            }

            for (int i = strips.Count - 1; i >= 0; i--)
            {
                var s = strips[i];
                s.root.localPosition += Vector3.left * speed * s.factor * dt;
                if (s.root.localPosition.x <= -s.width) s.root.localPosition += Vector3.right * s.width;
                s.y = Mathf.MoveTowards(s.y, s.targetY, dt * (s.factor < 0.3f ? 30f : 10f));
                Place(s);
                if (s.dying && Mathf.Approximately(s.y, s.targetY))
                {
                    Destroy(s.root.gameObject);
                    strips.RemoveAt(i);
                }
            }

            // the haze stays on the horizon and the moon's reflection under the moon, wherever the camera stands
            Vector3 eye = cam.transform.position;
            farHaze.localPosition = new Vector3(eye.x, eye.y, 98f);
            farHaze.localScale = new Vector3(1, eye.y / 5.9f, 1);   // on an upright phone the camera stands higher and further away
            moonPath.localPosition = new Vector3(eye.x - eye.z * SunX / 0.8f, 0, 0);

            // keep particle emitter in view
            var shape = petals.shape;
            shape.position = cam.transform.position + new Vector3(10, 9, 14);

            if (stage == 4)
            {
                fireworkTimer -= dt;
                if (fireworkTimer <= 0)
                {
                    fireworkTimer = Random.Range(0.6f, 1.6f);
                    Firework(cam.transform.position + new Vector3(Random.Range(-30f, 40f), Random.Range(14f, 26f), 70f));
                }
            }
        }

        static void Place(Strip s)
        {
            var p = s.root.localPosition;
            s.root.localPosition = new Vector3(p.x, s.y, p.z);
        }

        /// <summary>A belt of scenery: it moves to the left at <paramref name="factor"/> times the speed of the road and starts again after its width.</summary>
        Strip NewStrip(string name, float z, float factor, float width)
        {
            return new Strip { factor = factor, width = width, root = Node(transform, name, new Vector3(0, 0, z)) };
        }

        /// <summary>Builds the first half of the belt ("A") and copies it ("B").</summary>
        static IEnumerator Fill(Strip s, System.Func<Transform, System.Random, float, IEnumerator> build, bool merge)
        {
            var a = Node(s.root, "A", Vector3.zero);
            yield return build(a, new System.Random(s.root.name.GetHashCode()), s.width);
            if (merge)
            {
                foreach (var made in MeshKit.Merge(a, s.factor > 0.3f)) made.gameObject.AddComponent<OwnMesh>().mesh = made.sharedMesh;
                yield return null;
            }
            var b = Node(s.root, "B", new Vector3(s.width, 0, 0));
            for (int i = 0; i < a.childCount; i++)
            {
                var part = a.GetChild(i);
                Instantiate(part.gameObject, b).name = part.name;
                yield return null;
            }
        }

        // ------------------------------------------------------------------ particles

        static Texture2D MakeBlobTexture(int size, float aspect)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2 - 1, dy = ((y + 0.5f) / size * 2 - 1) / aspect;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((1 - d) * 4)));
                }
            tex.Apply();
            return tex;
        }

        ParticleSystem MakePS(string name, Texture2D tex)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = new Material(VertexMaterial) { mainTexture = tex };
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;
            return ps;
        }

        void BuildParticles()
        {
            petals = MakePS("Petals", petalTex);
            var m = petals.main;
            m.loop = true; m.startLifetime = 7f; m.startSpeed = 0f; m.maxParticles = 300;
            m.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.34f);
            m.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            var em = petals.emission; em.rateOverTime = 14;
            var sh = petals.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(44, 1, 18);
            var vel = petals.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-5f, -2.5f); vel.y = new ParticleSystem.MinMaxCurve(-1.6f, -0.8f); vel.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
            var rot = petals.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-2f, 2f);
            var noise = petals.noise; noise.enabled = true; noise.strength = 0.6f; noise.frequency = 0.4f;
            petals.Play();

            sparkle = MakePS("Sparkle", dotTex);
            m = sparkle.main;
            m.loop = false; m.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f); m.startSpeed = new ParticleSystem.MinMaxCurve(3f, 7f);
            m.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.3f); m.maxParticles = 600; m.gravityModifier = 0.6f;
            em = sparkle.emission; em.rateOverTime = 0;
            sh = sparkle.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.3f;
            var sz = sparkle.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0));
            sparkle.Play();

            fireworks = MakePS("Fireworks", dotTex);
            m = fireworks.main;
            m.loop = false; m.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.5f); m.startSpeed = new ParticleSystem.MinMaxCurve(8f, 12f);
            m.startSize = new ParticleSystem.MinMaxCurve(0.6f, 1.0f); m.maxParticles = 1500; m.gravityModifier = 0.35f;
            em = fireworks.emission; em.rateOverTime = 0;
            sh = fireworks.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.5f;
            sz = fireworks.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0));
            var drag = fireworks.limitVelocityOverLifetime; drag.enabled = true; drag.drag = 1.5f;
            fireworks.Play();
        }

        public void Burst(Vector3 pos, Color c, int count, float speedScale = 1f)
        {
            var ep = new ParticleSystem.EmitParams { applyShapeToPosition = true };
            for (int i = 0; i < count; i++)
            {
                ep.position = pos;
                ep.velocity = Random.onUnitSphere * Random.Range(3f, 7f) * speedScale + Vector3.up * 2f;
                ep.startColor = Color.Lerp(c, Color.white, Random.Range(0f, 0.5f));
                sparkle.Emit(ep, 1);
            }
        }

        public void Firework(Vector3 pos)
        {
            Color[] cols = { Palette.Gold, Palette.Rose, new Color(1f, 0.6f, 0.75f), new Color(0.7f, 0.85f, 1f), Color.white };
            Color c = cols[Random.Range(0, cols.Length)];
            var ep = new ParticleSystem.EmitParams { applyShapeToPosition = true };
            for (int i = 0; i < 70; i++)
            {
                ep.position = pos;
                ep.velocity = Random.onUnitSphere * Random.Range(9f, 12f);
                ep.startColor = Color.Lerp(c, Color.white, Random.Range(0f, 0.3f));
                fireworks.Emit(ep, 1);
            }
        }

        public void Confetti(Vector3 pos)
        {
            Color[] cols = { Palette.Gold, Palette.Rose, new Color(0.6f, 0.85f, 1f), new Color(0.65f, 0.9f, 0.7f), Color.white };
            var ep = new ParticleSystem.EmitParams { applyShapeToPosition = true };
            for (int i = 0; i < 90; i++)
            {
                ep.position = pos;
                ep.velocity = new Vector3(Random.Range(-6f, 6f), Random.Range(6f, 13f), Random.Range(-2f, 2f));
                ep.startColor = cols[Random.Range(0, cols.Length)];
                ep.startSize = Random.Range(0.2f, 0.35f);
                ep.startLifetime = Random.Range(1.2f, 2f);
                sparkle.Emit(ep, 1);
            }
        }

        // ------------------------------------------------------------------ what each stage is built from (Scenery*.cs)

        /// <summary>Skylines, z ≈ 70.</summary>
        static System.Func<Transform, System.Random, float, IEnumerator> FarBuilder(int i)
        {
            switch (i)
            {
                case 0: return Scenery.FarHongKong;
                case 1: return Scenery.FarKinmen;
                case 2: return Scenery.FarTaipei;
                case 3: return Scenery.FarNagoya;
                case 5: return Scenery.FarPort;
                case 6: return Scenery.FarKinmen;  // the engagement is at her family home in Kinmen
                default: return Scenery.FarWedding;
            }
        }

        /// <summary>Houses, trees and shops beyond the road, z ≈ 11.</summary>
        static System.Func<Transform, System.Random, float, IEnumerator> MidBuilder(int i)
        {
            switch (i)
            {
                case 0: return Scenery.MidHongKong;
                case 1: return Scenery.MidKinmen;
                case 2: return Scenery.MidTaipei;
                case 3: return Scenery.MidNagoya;
                case 5: return Scenery.MidPort;
                case 6: return Scenery.MidEngagement;
                default: return Scenery.MidWedding;
            }
        }

        /// <summary>The near pavement, z ≈ −4.3. Kept under about 1 m so that it never hides the lane the couple runs on.</summary>
        static System.Func<Transform, System.Random, float, IEnumerator> FrontBuilder(int i)
        {
            switch (i)
            {
                case 0: return Scenery.FrontHongKong;
                case 1: return Scenery.FrontKinmen;
                case 2: return Scenery.FrontTaipei;
                case 3: return Scenery.FrontNagoya;
                case 5: return Scenery.FrontPort;
                case 6: return Scenery.FrontEngagement;
                default: return Scenery.FrontWedding;
            }
        }
    }
}
