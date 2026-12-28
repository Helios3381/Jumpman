using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static WeddingRun.UIKit;

namespace WeddingRun
{
    /// <summary>
    /// Look of every screen, after the couple's wedding invitation: wine-red lacquer, gold foil, warm paper and a heavy serif.
    /// Colours, lettering and building blocks (panel, button, chip, card) live here; <see cref="GameUI"/> arranges them.
    /// The colours of the game world (particles, models) stay in <see cref="Palette"/>.
    /// </summary>
    public static class UITheme
    {
        public static readonly Color Wine = C("#7A1630"), Deep = C("#4A0D20"), Night = C("#2A0612");
        public static readonly Color Red = C("#B3203F"), RedLight = C("#C9304F"), RedDark = C("#8F1738"), ScoreRed = C("#A51A38");
        public static readonly Color Gold = C("#D9B86C"), GoldPale = C("#F3DFA2"), GoldText = C("#F8E3A8"), GoldRim = C("#E9CF8E"), GoldDeep = C("#A97F34");
        public static readonly Color Paper = C("#FFF7F0"), Cream = C("#FFF3DA"), Ink = C("#4D2831"), Muted = C("#87636A"), OnFoil = C("#5A1023");
        public static readonly Color Good = C("#1D7A55"), Bad = C("#C22F38");

        /// <summary>Serif for titles, buttons and names; Display is the same face with large glyphs, for LOVE RUN and the scores.</summary>
        public static TMP_FontAsset Serif, Display;
        public static Material ShapeMaterial;
        static Material titleFace, softShadow, popGood, popBad, popGold;
        static Sprite[] icons;

        public static void Init(TMP_FontAsset serif, TMP_FontAsset display, Material shape)
        {
            Serif = serif != null ? serif : Bold;
            Display = display != null ? display : Serif;
            ShapeMaterial = shape;

            titleFace = new Material(Display.material) { name = "Title face" };
            titleFace.SetTexture("_FaceTex", TitleRamp());
            softShadow = new Material(Display.material) { name = "Title shadow" };
            softShadow.SetFloat("_FaceDilate", 0.1f);
            softShadow.SetFloat("_OutlineSoftness", 0.7f);
            popGood = Outlined(Good); popBad = Outlined(Bad); popGold = Outlined(C("#93600F"));
            icons = DrawIcons();
        }

        static Color C(string hex) => Stages.C(hex);

        /// <summary>
        /// The game blends in linear light, where a dark see-through panel hides less of a bright background than the same
        /// alpha does in a design tool. Dark and Light return the colour with the alpha that looks like the designed one.
        /// </summary>
        public static Color Dark(Color c, float alpha) => new Color(c.r, c.g, c.b, 1f - Mathf.Pow(1f - alpha, 1.57f));
        public static Color Light(Color c, float alpha) => new Color(c.r, c.g, c.b, Mathf.Pow(alpha, 1.7f));
        static Color Alpha(Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);

        // ------------------------------------------------------------------ lettering

        public static TextMeshProUGUI SerifLabel(Transform parent, string text, float size, Color color, Vector2 anchor, Vector2 pos, Vector2 box, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var t = Label(parent, text, size, color, anchor, pos, box, align);
            t.font = Serif;
            t.enableWordWrapping = false;
            return t;
        }

        /// <summary>Big numbers and LOVE RUN: every digit is equally wide, so a running score does not wobble.</summary>
        public static TextMeshProUGUI DisplayLabel(Transform parent, string text, float size, Color color, Vector2 anchor, Vector2 pos, Vector2 box, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var t = SerifLabel(parent, text, size, color, anchor, pos, box, align);
            t.font = Display;
            return t;
        }

        /// <summary>White-to-gold lettering on a wine-red edge and a soft shadow (LOVE RUN, countdown).</summary>
        public class GoldLettering
        {
            public readonly RectTransform root;
            readonly TextMeshProUGUI[] layers = new TextMeshProUGUI[3];

            public GoldLettering(Transform parent, string text, float size, Vector2 anchor, Vector2 pos, Vector2 box)
            {
                root = Rect(parent, "GoldLettering", anchor, pos, box);
                var mid = new Vector2(0.5f, 0.5f);
                layers[0] = DisplayLabel(root, text, size, Dark(Night, 0.6f), mid, new Vector2(0, -size * 0.06f), box);
                layers[1] = DisplayLabel(root, text, size, Wine, mid, new Vector2(0, -size * 0.024f), box);
                layers[2] = DisplayLabel(root, text, size, Color.white, mid, Vector2.zero, box);
                layers[0].fontSharedMaterial = softShadow;
                layers[2].fontSharedMaterial = titleFace;
                layers[2].verticalMapping = TextureMappingOptions.Line;
                foreach (var t in layers) { t.characterSpacing = 5; t.enableAutoSizing = false; }
            }

            public string Text { set { foreach (var t in layers) t.text = value; } }
        }

        /// <summary>White number on a coloured edge: green = bonus, red = minus, gold = something special.</summary>
        public static void StylePopup(TextMeshProUGUI t, Color kind) =>
            t.fontSharedMaterial = kind == Palette.Good ? popGood : kind == Palette.Bad ? popBad : popGold;

        static Material Outlined(Color c)
        {
            var m = new Material(Serif.material) { name = "Popup" };
            m.SetColor("_OutlineColor", c.linear);   // an HDR property: takes linear values
            m.SetFloat("_OutlineWidth", 0.36f);
            m.SetFloat("_FaceDilate", 0.36f);        // the edge grows outwards and leaves the strokes as they are
            return m;
        }

        /// <summary>Top to bottom colour of the title letters, laid over the font's line height.</summary>
        static Texture2D TitleRamp()
        {
            const int n = 128;
            var tex = new Texture2D(1, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            Color top = C("#FFFDF6"), mid = C("#F6DFA0"), low = C("#D3A64C");
            for (int i = 0; i < n; i++)
            {
                float v = i / (n - 1f);
                tex.SetPixel(0, i, v > 0.436f ? Color.Lerp(mid, top, (v - 0.436f) / 0.276f) : Color.Lerp(low, mid, (v - 0.263f) / 0.173f));
            }
            tex.Apply();
            return tex;
        }

        // ------------------------------------------------------------------ building blocks

        public static UIShape Shape(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size) => AsShape(Rect(parent, name, anchor, pos, size));

        /// <summary>Shape that follows its parent's size.</summary>
        public static UIShape Fill(Transform parent, string name, float drop = 0)
        {
            var rt = Stretch(parent, name);
            rt.anchoredPosition = new Vector2(0, -drop);
            return AsShape(rt);
        }

        static UIShape AsShape(RectTransform rt)
        {
            var s = rt.gameObject.AddComponent<UIShape>();
            s.raycastTarget = false;
            return s;
        }

        public static UIGradient Fade(RectTransform rt, bool topDown, params (float at, Color color)[] stops)
        {
            var g = rt.gameObject.AddComponent<UIGradient>().Set(topDown, stops);
            g.raycastTarget = false;
            return g;
        }

        /// <summary>Darkening over the whole screen; stops are (position 0..1, designed alpha).</summary>
        public static UIGradient Scrim(Transform parent, string name, bool topDown, Color c, params (float at, float alpha)[] stops)
        {
            const int steps = 4;   // the designed fade is not straight in linear light: follow it in small steps
            var list = new (float, Color)[(stops.Length - 1) * steps + 1];
            for (int i = 0; i < list.Length; i++)
            {
                int k = Mathf.Min(i / steps, stops.Length - 2);
                float t = (i - k * steps) / (float)steps;
                list[i] = (Mathf.Lerp(stops[k].at, stops[k + 1].at, t), Dark(c, Mathf.Lerp(stops[k].alpha, stops[k + 1].alpha, t)));
            }
            return Fade(Stretch(parent, name), topDown, list);
        }

        /// <summary>Sheet of invitation paper: gold edge, fine inner frame, wide soft shadow. It blocks touches to what is behind.</summary>
        public static RectTransform Card(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var card = Rect(parent, "Card", anchor, pos, size);
            Fill(card, "Shadow", 36).Corner(39).Blur(90).Paint(Dark(Night, 0.6f));
            Fill(card, "Paper").Corner(39).Grow(3).Paint(Paper).Border(3, Gold).Hairline(16.5f, 0.53f).Solid();
            return card;
        }

        /// <summary>The main action of a screen: red lacquer in a gold frame.</summary>
        public static Button MainButton(Transform parent, string text, Vector2 anchor, Vector2 pos, Vector2 size, float font, UnityAction onClick)
        {
            var rt = Rect(parent, "Btn_" + text, anchor, pos, size);
            Fill(rt, "Drop", 12).Grow(3).Paint(Dark(Deep, 0.6f));
            var face = Stretch(rt, "Face");
            Fill(face, "Rim").Grow(6.75f).Paint(Wine).Border(3.75f, GoldRim);
            var bg = Fill(face, "Bg").Gradient(RedLight, RedDark).Highlight(3, 0.13f).Solid();
            SerifLabel(face, text, font, C("#FFF6E0"), new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(48, 0));
            return AsButton(rt, bg, onClick, face, 7);
        }

        /// <summary>Every other action: cream paper with a gold line.</summary>
        public static Button SubButton(Transform parent, string text, Vector2 anchor, Vector2 pos, Vector2 size, float font, UnityAction onClick)
        {
            var rt = Rect(parent, "Btn_" + text, anchor, pos, size);
            Fill(rt, "Drop", 7.5f).Grow(1.5f).Paint(Dark(Deep, 0.33f));
            var face = Stretch(rt, "Face");
            var bg = Fill(face, "Bg").Grow(2.25f).Gradient(C("#FFFAF2"), C("#F7E6CD")).Border(2.25f, Gold).Solid();
            SerifLabel(face, text, font, Wine, new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(36, 0));
            return AsButton(rt, bg, onClick, face, 5);
        }

        public static Button AsButton(RectTransform rt, Graphic hit, UnityAction onClick, RectTransform face = null, float travel = 0)
        {
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = hit;
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => ClickSound?.Invoke());
            if (onClick != null) b.onClick.AddListener(onClick);
            var juice = rt.gameObject.AddComponent<ButtonJuice>();
            juice.face = face; juice.travel = travel;
            return b;
        }

        // ------------------------------------------------------------------ chips (best score, language, sound)

        public enum Icon { Trophy, Globe, Note, Speaker }

        /// <summary>Dark capsule with a line icon; without an action it is a plain label. Its width follows the text.</summary>
        public static RectTransform Chip(Transform parent, Icon icon, string text, float height, float font, Color fill, UnityAction onClick)
        {
            var rt = Rect(parent, "Chip" + icon, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, height));
            var bg = Fill(rt, "Bg").Paint(fill).Border(2.25f, Alpha(Gold, 0.6f));
            var ic = Img(Rect(rt, "Icon", new Vector2(0, 0.5f), new Vector2(ChipPad(height) + 15, 0), new Vector2(30, 30)), icons[(int)icon], GoldPale);
            ic.raycastTarget = false;
            var t = Label(rt, text, font, Cream, new Vector2(0, 0.5f), new Vector2(ChipPad(height) + 42, 0), new Vector2(400, height), TextAlignmentOptions.Left);
            t.rectTransform.pivot = new Vector2(0, 0.5f);
            t.enableWordWrapping = false; t.enableAutoSizing = false;
            SetChip(rt, text, true);
            if (onClick != null) AsButton(rt, bg.Solid(), onClick);
            return rt;
        }

        static float ChipPad(float height) => height * 0.36f;

        /// <summary>New text (and width); a switched-off chip is dimmed.</summary>
        public static void SetChip(RectTransform chip, string text, bool on)
        {
            var t = chip.GetComponentInChildren<TextMeshProUGUI>();
            t.text = text;
            t.alpha = on ? 1f : 0.6f;
            chip.Find("Icon").GetComponent<Image>().color = on ? GoldPale : Alpha(GoldPale, 0.5f);
            chip.sizeDelta = new Vector2(Mathf.Ceil(TextWidth(t)) + ChipPad(chip.sizeDelta.y) * 2 + 42, chip.sizeDelta.y);
        }

        public static float TextWidth(TextMeshProUGUI t) => t.GetPreferredValues(t.text, Mathf.Infinity, Mathf.Infinity).x;

        /// <summary>Lines items up from left to right around their parent's centre: align 0 = starts there, 0.5 = centred, 1 = ends there.</summary>
        public static void Row(float gap, float align, params RectTransform[] items)
        {
            float total = -gap;
            foreach (var i in items) total += i.sizeDelta.x + gap;
            float x = -total * align;
            foreach (var i in items)
            {
                i.anchoredPosition = new Vector2(x + i.sizeDelta.x / 2, i.anchoredPosition.y);
                x += i.sizeDelta.x + gap;
            }
        }

        /// <summary>The four line icons (24-unit grid, y down, 1.8 stroke) drawn side by side into one texture.</summary>
        static Sprite[] DrawIcons()
        {
            const int size = 72; const float scale = size / 24f;
            var trophy = new[]
            {
                Join(P(7, 9, 7, 4, 17, 4, 17, 9), Arc(12, 9, 5, 0, 180)), Join(P(7, 6, 4, 6), Curve(4, 6, 4, 9, 5, 10, 7, 10)),
                Join(P(17, 6, 20, 6), Curve(20, 6, 20, 9, 19, 10, 17, 10)), P(12, 14, 12, 18), P(8, 20, 16, 20),
            };
            var globe = new[] { Arc(12, 12, 8.5f, 0, 360), P(3.5f, 12, 20.5f, 12), Curve(12, 3.5f, 17, 8.5f, 17, 15.5f, 12, 20.5f), Curve(12, 3.5f, 7, 8.5f, 7, 15.5f, 12, 20.5f) };
            var note = new[] { P(9, 18, 9, 6, 19, 4, 19, 16), Arc(6.5f, 18, 2.5f, 0, 360), Arc(16.5f, 16, 2.5f, 0, 360) };
            var speaker = new[] { P(4, 10, 4, 14, 8, 14, 13, 18, 13, 6, 8, 10, 4, 10), Arc(13.854f, 12, 4, -48.6f, 48.6f), Arc(13.191f, 12, 8, -43.4f, 43.4f) };
            var all = new[] { trophy, globe, note, speaker };

            var tex = new Texture2D(size * all.Length, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[size * all.Length * size];
            var sprites = new Sprite[all.Length];
            for (int n = 0; n < all.Length; n++)
            {
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        var at = new Vector2((x + 0.5f) / scale, 24 - (y + 0.5f) / scale);
                        float d = 99;
                        foreach (var line in all[n])
                            for (int k = 1; k < line.Length; k++) d = Mathf.Min(d, Distance(at, line[k - 1], line[k]));
                        px[y * size * all.Length + n * size + x] = new Color(1, 1, 1, Mathf.Clamp01(0.5f + (0.9f - d) * scale));
                    }
                sprites[n] = Sprite.Create(tex, new Rect(n * size, 0, size, size), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return sprites;
        }

        static float Distance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            return (p - a - ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f))).magnitude;
        }

        static Vector2[] P(params float[] xy)
        {
            var v = new Vector2[xy.Length / 2];
            for (int i = 0; i < v.Length; i++) v[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
            return v;
        }

        static Vector2[] Arc(float x, float y, float r, float fromDeg, float toDeg)
        {
            var v = new Vector2[17];
            for (int i = 0; i < v.Length; i++)
            {
                float a = Mathf.Lerp(fromDeg, toDeg, i / (v.Length - 1f)) * Mathf.Deg2Rad;
                v[i] = new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r);
            }
            return v;
        }

        static Vector2[] Curve(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3)
        {
            var v = new Vector2[11];
            for (int i = 0; i < v.Length; i++)
            {
                float t = i / (v.Length - 1f), s = 1 - t;
                float a = s * s * s, b = 3 * s * s * t, c = 3 * s * t * t, d = t * t * t;
                v[i] = new Vector2(a * x0 + b * x1 + c * x2 + d * x3, a * y0 + b * y1 + c * y2 + d * y3);
            }
            return v;
        }

        static Vector2[] Join(Vector2[] a, Vector2[] b)
        {
            var v = new Vector2[a.Length + b.Length];
            a.CopyTo(v, 0);
            b.CopyTo(v, a.Length);
            return v;
        }
    }
}
