using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static WeddingRun.UIKit;

namespace WeddingRun
{
    /// <summary>
    /// "Helios Studios" logo intro shown once per launch, between loading and the title screen.
    /// The emblem is the official site's logo: a polished gold sun (sixteen tapered rays, long and short in turn) on a
    /// lacquered navy tile with a gloss, a lit gold edge and a band of light that crosses it.
    /// Everything (background, logo, light sweeps) is drawn in code so the WebGL download gains no image or video.
    /// Tap, click or any key skips it.
    /// Its sound (SfxBank.Logo) is timed to this timeline and fades out with the picture when skipped.
    /// </summary>
    public class IntroSplash : MonoBehaviour, IPointerDownHandler
    {
        const string Wordmark = "HELIOS";
        const string Subtitle = "STUDIOS";
        const int SortingOrder = 100;       // above GameUI (10)

        // timeline in seconds
        const float EmblemIn = 0.15f, EmblemDur = 0.75f;
        const float WordIn = 0.45f, WordDur = 0.7f;
        const float SubIn = 0.8f, SubDur = 0.5f;
        const float SweepIn = 1.05f, SweepDur = 0.75f;
        const float FadeOutAt = 2.2f, FadeOutDur = 0.5f, SkipFadeDur = 0.3f;
        // The first frames after the WebGL loader finishes can take seconds; clamping keeps them from skipping the animation.
        // Kept loose so ordinary slow frames (a phone just turned sideways) still follow real time and stay in step with the sound.
        const float MaxStep = 0.1f;
        // On the web, sound is allowed only once the guest taps start on the page. If that comes after the timeline has begun,
        // the sound is left out rather than starting out of step with the picture.
        const float LateSoundLimit = 0.1f;
        const float SoundVolume = 0.9f;

        // Studio night colours, as behind the logo on the official site
        static readonly Color BgCenter = Stages.C("#1A2236");
        static readonly Color BgEdge = Stages.C("#0A0E18");
        static readonly Color GlowGold = Stages.C("#E2B35E");
        static readonly Color SweepColor = Stages.C("#FFF6E0");

        // Logo colours, from the site's favicon.svg
        static readonly Color TileTop = Stages.C("#222C47");
        static readonly Color TileBottom = Stages.C("#0A0E18");
        static readonly Color HaloGold = Stages.C("#F0CD7A");
        static readonly Color EdgeGold = Stages.C("#F6DC95");
        static readonly (float t, Color c)[] GoldStops =
        {
            (0f, Stages.C("#FFF6D5")), (0.22f, Stages.C("#F0CD7A")), (0.48f, Stages.C("#A8732A")),
            (0.68f, Stages.C("#F6DC95")), (0.84f, Stages.C("#D9A84F")), (1f, Stages.C("#9C6A24")),
        };
        const int LogoTex = 256;
        const float TileSize = 240f;

        CanvasGroup group;
        RectTransform emblem, rays, core, tileSweep, logo;
        Image glow;
        TextMeshProUGUI word, sub;
        Image line;
        Action done, gone;
        AudioClip sound;
        Func<bool> canSound, canRun;
        bool held;
        AudioSource voice;
        float time;
        bool skipped, finished;

        /// <summary>
        /// Builds the intro on its own overlay canvas; <paramref name="onFinished"/> runs when it starts fading out,
        /// <paramref name="onGone"/> once it has faded out completely (its sound has ended too).
        /// <paramref name="sound"/> plays with the timeline when <paramref name="canSound"/> allows it (sound effects on, web audio unlocked).
        /// While <paramref name="canRun"/> is false (the web page has not shown the game yet, or the phone is upright) the intro waits, sound paused.
        /// </summary>
        public static IntroSplash Play(Action onFinished, Action onGone = null, AudioClip sound = null, Func<bool> canSound = null, Func<bool> canRun = null)
        {
            var intro = new GameObject("IntroSplash", typeof(RectTransform)).AddComponent<IntroSplash>();
            intro.done = onFinished;
            intro.gone = onGone;
            intro.sound = sound;
            intro.canSound = canSound;
            intro.canRun = canRun;
            intro.Build();
            return intro;
        }

        void Build()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            scaler.matchWidthOrHeight = aspect >= 1.5f ? 1f : (aspect >= 1f ? 0.6f : 0f);
            gameObject.AddComponent<GraphicRaycaster>();
            var root = (RectTransform)transform;
            group = gameObject.AddComponent<CanvasGroup>();

            // Full-screen warm vignette; it also takes the skip tap so it never reaches the title buttons underneath.
            var bg = Stretch(root, "Bg");
            Img(bg, Sprite.Create(Vignette(64), new Rect(0, 0, 64, 64), Vector2.one * 0.5f), Color.white).raycastTarget = true;

            logo = Rect(root, "Logo", new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(1200, 600));

            var g = Rect(logo, "Glow", new Vector2(0.5f, 0.5f), new Vector2(0, 150), new Vector2(560, 560));
            glow = Img(g, Sprite.Create(Glow(64), new Rect(0, 0, 64, 64), Vector2.one * 0.5f), new Color(GlowGold.r, GlowGold.g, GlowGold.b, 0));
            glow.raycastTarget = false;

            emblem = Rect(logo, "Emblem", new Vector2(0.5f, 0.5f), new Vector2(0, 150), new Vector2(TileSize, TileSize));
            // The tile masks everything on it, so the light band stays inside the rounded square.
            var tile = Stretch(emblem, "Tile");
            Img(tile, LogoSprite(TileBase), Color.white).raycastTarget = false;
            tile.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            rays = Stretch(tile, "Rays");
            Img(rays, LogoSprite(SunRays), Color.white).raycastTarget = false;
            core = Stretch(tile, "Disc");
            Img(core, LogoSprite(SunDisc), Color.white).raycastTarget = false;
            Img(Stretch(tile, "Gloss"), LogoSprite(TileGloss), Color.white).raycastTarget = false;
            var band = Rect(tile, "SweepBand", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            band.localRotation = Quaternion.Euler(0, 0, -25f);
            tileSweep = Rect(band, "Sweep", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(70, 420));
            Img(tileSweep, Sprite.Create(SweepBand(32, 8), new Rect(0, 0, 32, 8), Vector2.one * 0.5f), Color.white).raycastTarget = false;

            word = Label(logo, Wordmark, 150, Palette.Cream, new Vector2(0.5f, 0.5f), new Vector2(0, -50), new Vector2(1200, 180));
            word.enableWordWrapping = false; word.enableAutoSizing = false;
            word.characterSpacing = 18;

            var l = Rect(logo, "Line", new Vector2(0.5f, 0.5f), new Vector2(0, -148), new Vector2(520, 3));
            line = Img(l, White, Palette.Gold);
            line.raycastTarget = false;

            sub = Label(logo, Subtitle, 46, Palette.Gold, new Vector2(0.5f, 0.5f), new Vector2(0, -200), new Vector2(1200, 70), TextAlignmentOptions.Center, false);
            sub.enableWordWrapping = false; sub.enableAutoSizing = false;
            sub.characterSpacing = 60;

            var c = Label(root, GameUI.Copyright, 22, new Color(1, 1, 1, 0.45f), new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(1000, 30), TextAlignmentOptions.Center, false);
            c.enableWordWrapping = false;

            Apply(0);
        }

        public void OnPointerDown(PointerEventData e) => Skip();

        void Skip()
        {
            if (skipped || time >= FadeOutAt) return;
            skipped = true;
            Finish();
        }

        void Finish()
        {
            if (finished) return;
            finished = true;
            // Let clicks through right away so the title screen is usable while the intro fades.
            group.blocksRaycasts = false;
            done?.Invoke();
        }

        void Update()
        {
            // The scene's scripts already run while Unity's own splash is drawn on top, so hold the timeline until it is gone.
            if (!UnityEngine.Rendering.SplashScreen.isFinished) return;
            if (canRun != null && !canRun())
            {
                if (voice != null && voice.isPlaying) { voice.Pause(); held = true; }
                return;
            }
            if (held) { held = false; voice.UnPause(); }
            if (Input.anyKeyDown && !Input.GetMouseButtonDown(0)) Skip();   // mouse/touch go through OnPointerDown
            StartSound();
            time += Mathf.Min(Time.unscaledDeltaTime, MaxStep);

            if (skipped)
            {
                group.alpha = Mathf.MoveTowards(group.alpha, 0, Mathf.Min(Time.unscaledDeltaTime, MaxStep) / SkipFadeDur);
                if (voice != null) voice.volume = SoundVolume * group.alpha;
                if (group.alpha <= 0) Destroy(gameObject);
                return;
            }

            Apply(time);
            if (time >= FadeOutAt) Finish();
            if (time >= FadeOutAt + FadeOutDur) Destroy(gameObject);
        }

        void OnDestroy() => gone?.Invoke();

        void StartSound()
        {
            if (voice != null || sound == null || skipped || time > LateSoundLimit) return;
            if (canSound != null && !canSound()) return;
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.clip = sound;
            voice.volume = SoundVolume;
            voice.Play();
        }

        static float Phase(float t, float start, float dur) => Mathf.Clamp01((t - start) / dur);

        void Apply(float t)
        {
            float e = Phase(t, EmblemIn, EmblemDur);
            emblem.localScale = Vector3.one * Mathf.LerpUnclamped(0.55f, 1f, EaseOutBack(e));
            SetAlpha(emblem, EaseOutCubic(Mathf.Clamp01(e * 2f)));
            // The disc grows, then the rays turn into place; a band of light crosses the tile with the text sweep.
            core.localScale = Vector3.one * Mathf.Max(0f, EaseOutBack(Phase(t, EmblemIn + 0.05f, 0.6f)));
            float r = EaseOutCubic(Phase(t, EmblemIn + 0.15f, 0.9f));
            rays.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(40f, 0f, r));
            rays.localScale = Vector3.one * Mathf.Lerp(0.55f, 1f, r);
            tileSweep.anchoredPosition = new Vector2(Mathf.Lerp(-260f, 260f, Mathf.SmoothStep(0, 1, Phase(t, SweepIn - 0.1f, SweepDur))), 0);
            glow.color = new Color(GlowGold.r, GlowGold.g, GlowGold.b, 0.32f * EaseOutCubic(e) + 0.05f * Mathf.Sin(t * 3f) * e);

            float w = Phase(t, WordIn, WordDur);
            word.alpha = EaseOutCubic(w);
            word.characterSpacing = Mathf.Lerp(48f, 18f, EaseOutCubic(w));
            word.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.06f, 1f, EaseOutCubic(w));

            float s = Phase(t, SubIn, SubDur);
            sub.alpha = EaseOutCubic(s);
            line.rectTransform.localScale = new Vector3(EaseOutCubic(s), 1, 1);
            line.color = new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.8f * s);

            Sweep(word, Phase(t, SweepIn, SweepDur), 1f);
            Sweep(sub, Phase(t, SweepIn + 0.12f, SweepDur), 0.7f);

            float o = Phase(t, FadeOutAt, FadeOutDur);
            group.alpha = 1 - EaseOutCubic(o);
            logo.localScale = Vector3.one * (1 + 0.04f * o);
        }

        static void SetAlpha(RectTransform rt, float a)
        {
            foreach (var img in rt.GetComponentsInChildren<Image>())
            {
                var c = img.color; c.a = a; img.color = c;
            }
        }

        /// <summary>
        /// Light sweep: brightens the glyph vertices near a band that travels left to right.
        /// Done on the text mesh colours so the light stays inside the letters without a mask or extra texture.
        /// </summary>
        static void Sweep(TextMeshProUGUI text, float k, float strength)
        {
            text.ForceMeshUpdate();
            var info = text.textInfo;
            if (info.characterCount == 0) return;
            var bounds = text.textBounds;
            const float band = 0.18f;   // half-width of the band, as a share of the text width
            float centre = Mathf.Lerp(-band * 2f, 1f + band * 2f, k);
            bool active = k > 0 && k < 1;
            Color32 baseCol = text.color;
            byte a = (byte)Mathf.RoundToInt(text.alpha * 255);
            for (int m = 0; m < info.meshInfo.Length; m++)
            {
                var cols = info.meshInfo[m].colors32;
                var verts = info.meshInfo[m].vertices;
                if (cols == null || verts == null) continue;
                for (int v = 0; v < info.meshInfo[m].vertexCount; v++)
                {
                    // slanted band: higher vertices count as further right
                    float x = Mathf.InverseLerp(bounds.min.x, bounds.max.x, verts[v].x + (verts[v].y - bounds.center.y) * 0.35f);
                    float lit = active ? Mathf.Clamp01(1 - Mathf.Abs(x - centre) / band) * strength : 0;
                    var c = Color32.Lerp(baseCol, SweepColor, lit);
                    c.a = a;
                    cols[v] = c;
                }
            }
            text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }

        // ------------------------------------------------------------------ generated textures

        /// <summary>Soft round light (white, alpha falls off to the edge); tinted by the Image colour.</summary>
        static Texture2D Glow(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size - 0.5f, dy = (y + 0.5f) / size - 0.5f;
                    float k = Mathf.Clamp01(1 - Mathf.Sqrt(dx * dx + dy * dy) * 2f);
                    px[y * size + x] = new Color(1, 1, 1, k * k);
                }
            tex.SetPixels(px); tex.Apply();
            return tex;
        }

        static Texture2D Vignette(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size - 0.5f, dy = ((y + 0.5f) / size - 0.55f) * 1.15f;
                    float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / 0.72f);
                    px[y * size + x] = Color.Lerp(BgCenter, BgEdge, d * d);
                }
            tex.SetPixels(px); tex.Apply();
            return tex;
        }

        // --- Logo layers, drawn in the site's 64-unit grid (y down, as in favicon.svg) ---

        static Sprite LogoSprite(Func<Vector2, float, Color> shade)
        {
            var tex = new Texture2D(LogoTex, LogoTex, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[LogoTex * LogoTex];
            float pixel = 64f / LogoTex;
            for (int y = 0; y < LogoTex; y++)
                for (int x = 0; x < LogoTex; x++)
                    px[y * LogoTex + x] = shade(new Vector2((x + 0.5f) * pixel, 64f - (y + 0.5f) * pixel), pixel);
            tex.SetPixels(px); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, LogoTex, LogoTex), Vector2.one * 0.5f);
        }

        static float Cover(float distance, float pixel) => Mathf.Clamp01(0.5f - distance / pixel);

        /// <summary>Signed distance to the rounded tile (64 square, corner radius 15).</summary>
        static float TileDistance(Vector2 g)
        {
            var q = new Vector2(Mathf.Abs(g.x - 32f), Mathf.Abs(g.y - 32f)) - new Vector2(17f, 17f);
            return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - 15f;
        }

        /// <summary>The navy tile with a soft gold halo behind the sun.</summary>
        static Color TileBase(Vector2 g, float pixel)
        {
            var c = Color.Lerp(TileTop, TileBottom, g.y / 64f);
            c = Color.Lerp(c, HaloGold, 0.28f * Mathf.Clamp01(1f - Vector2.Distance(g, new Vector2(32f, 32f)) / 28f));
            c.a = Cover(TileDistance(g), pixel);
            return c;
        }

        /// <summary>Gloss over the top of the tile and the gold edge line, bright at the top and bottom.</summary>
        static Color TileGloss(Vector2 g, float pixel)
        {
            float u = (g.x - 32f) / 32f;
            // Half the site's strength: the project renders in linear colour, where white overlays read brighter.
            float gloss = g.y < 25f + 5f * (1f - u * u) ? 0.1f * Mathf.Clamp01(1f - g.y / 30f) : 0f;
            float v = g.y / 64f;
            float edgeAlpha = v < 0.5f ? Mathf.Lerp(0.95f, 0.3f, v * 2f) : Mathf.Lerp(0.3f, 0.65f, v * 2f - 1f);
            var edgeColor = v < 0.5f ? Color.Lerp(EdgeGold, GlowGold, v * 2f) : Color.Lerp(GlowGold, EdgeGold, v * 2f - 1f);
            float d = TileDistance(g);
            float edge = edgeAlpha * 0.85f * Cover(Mathf.Abs(d + 0.4f) - 0.4f, pixel);
            // Edge over gloss, both straight alpha
            float a = edge + gloss * (1f - edge);
            if (a <= 0f) return Color.clear;
            var c = (edgeColor * edge + Color.white * gloss * (1f - edge)) / a;
            c.a = a * Cover(d, pixel);
            return c;
        }

        /// <summary>Sixteen tapered rays, long and short in turn, in polished gold.</summary>
        static Color SunRays(Vector2 g, float pixel)
        {
            float best = float.MaxValue;
            var centre = new Vector2(32f, 32f);
            for (int i = 0; i < 16; i++)
            {
                float ang = i * Mathf.PI / 8f - Mathf.PI / 2f;
                float tip = i % 2 == 0 ? 25f : 20f, half = i % 2 == 0 ? 1.9f : 1.4f;
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var side = new Vector2(-dir.y, dir.x) * half;
                var b = centre + dir * 13.5f;
                best = Mathf.Min(best, Triangle(g, b + side, centre + dir * tip, b - side));
            }
            var c = GoldAt(((g.x - 7f) + (g.y - 7f)) / 100f);
            c.a = Cover(best, pixel);
            return c;
        }

        /// <summary>The gold disc with a white highlight on its upper left.</summary>
        static Color SunDisc(Vector2 g, float pixel)
        {
            var c = GoldAt(((g.x - 22.5f) + (g.y - 22.5f)) / 38f);
            float r = Vector2.Distance(g, new Vector2(22.5f + 19f * 0.36f, 22.5f + 19f * 0.3f)) / (19f * 0.7f);
            float spec = r < 0.35f ? Mathf.Lerp(0.9f, 0.22f, r / 0.35f) : Mathf.Lerp(0.22f, 0f, Mathf.Clamp01((r - 0.35f) / 0.65f));
            c = Color.Lerp(c, Color.white, spec);
            c.a = Cover(Vector2.Distance(g, new Vector2(32f, 32f)) - 9.5f, pixel);
            return c;
        }

        static Color GoldAt(float t)
        {
            t = Mathf.Clamp01(t);
            for (int i = 1; i < GoldStops.Length; i++)
                if (t <= GoldStops[i].t)
                    return Color.Lerp(GoldStops[i - 1].c, GoldStops[i].c, Mathf.InverseLerp(GoldStops[i - 1].t, GoldStops[i].t, t));
            return GoldStops[GoldStops.Length - 1].c;
        }

        /// <summary>Signed distance to a triangle (negative inside).</summary>
        static float Triangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            Vector2 e0 = b - a, e1 = c - b, e2 = a - c, v0 = p - a, v1 = p - b, v2 = p - c;
            Vector2 pq0 = v0 - e0 * Mathf.Clamp01(Vector2.Dot(v0, e0) / Vector2.Dot(e0, e0));
            Vector2 pq1 = v1 - e1 * Mathf.Clamp01(Vector2.Dot(v1, e1) / Vector2.Dot(e1, e1));
            Vector2 pq2 = v2 - e2 * Mathf.Clamp01(Vector2.Dot(v2, e2) / Vector2.Dot(e2, e2));
            float s = Mathf.Sign(e0.x * e2.y - e0.y * e2.x);
            float dx = Mathf.Min(Mathf.Min(Vector2.Dot(pq0, pq0), Vector2.Dot(pq1, pq1)), Vector2.Dot(pq2, pq2));
            float dy = Mathf.Min(Mathf.Min(s * (v0.x * e0.y - v0.y * e0.x), s * (v1.x * e1.y - v1.y * e1.x)), s * (v2.x * e2.y - v2.y * e2.x));
            return -Mathf.Sqrt(dx) * Mathf.Sign(dy);
        }

        /// <summary>A vertical band of white light, transparent at both sides and brightest in the middle.</summary>
        static Texture2D SweepBand(int width, int height)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    px[y * width + x] = new Color(1, 1, 1, 0.3f * (1f - Mathf.Abs((x + 0.5f) / width * 2f - 1f)));
            tex.SetPixels(px); tex.Apply();
            return tex;
        }
    }
}
