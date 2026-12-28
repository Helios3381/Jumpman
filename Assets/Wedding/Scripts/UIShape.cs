using UnityEngine;
using UnityEngine.UI;

namespace WeddingRun
{
    /// <summary>
    /// Rounded rectangle, capsule or circle (no radius set = as round as possible) drawn by the "WeddingRun/UI Shape" shader:
    /// flat or gradient fill, gold foil, border, blur for shadows. The setters chain: <c>shape.Gradient(a, b).Border(2, gold)</c>.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class UIShape : MaskableGraphic
    {
        enum FillMode { Vertical, Horizontal, Foil, Disc }
        enum DetailMode { None, Highlight, Hairline }

        FillMode fill;
        DetailMode detail;
        bool glint;
        float radius = -1, border, blur, grow, detailOffset, detailAlpha;
        Color from = Color.white, to = Color.white, edge = Color.clear;

        public override Material defaultMaterial => UITheme.ShapeMaterial != null ? UITheme.ShapeMaterial : base.defaultMaterial;

        UIShape Dirty() { SetVerticesDirty(); return this; }

        public UIShape Paint(Color c) { fill = FillMode.Vertical; from = to = c; return Dirty(); }
        public UIShape Gradient(Color top, Color bottom) { fill = FillMode.Vertical; from = top; to = bottom; return Dirty(); }
        public UIShape GradientX(Color left, Color right) { fill = FillMode.Horizontal; from = left; to = right; return Dirty(); }
        /// <summary>Gold foil; with <paramref name="shine"/> a glint runs across it every few seconds.</summary>
        public UIShape Foil(bool shine = false) { fill = FillMode.Foil; from = to = Color.white; glint = shine; return Dirty(); }
        /// <summary>Lacquer disc lit from the upper left.</summary>
        public UIShape Disc(Color light, Color dark) { fill = FillMode.Disc; from = light; to = dark; return Dirty(); }
        public UIShape Corner(float r) { radius = r; return Dirty(); }
        /// <summary>Line of this width along the inside of the edge.</summary>
        public UIShape Border(float width, Color c) { border = width; edge = c; return Dirty(); }
        /// <summary>Soft edge: a shadow or a glow.</summary>
        public UIShape Blur(float r) { blur = r; return Dirty(); }
        /// <summary>Bigger than its RectTransform by this much on every side.</summary>
        public UIShape Grow(float r) { grow = r; return Dirty(); }
        /// <summary>Thin light line along the upper edge.</summary>
        public UIShape Highlight(float thickness, float alpha) { detail = DetailMode.Highlight; detailOffset = thickness; detailAlpha = alpha; return Dirty(); }
        /// <summary>Second, finer frame in the border colour, this far inside the edge.</summary>
        public UIShape Hairline(float inset, float alpha) { detail = DetailMode.Hairline; detailOffset = inset; detailAlpha = alpha; return Dirty(); }
        /// <summary>Takes touches (off by default).</summary>
        public UIShape Solid() { raycastTarget = true; return this; }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            Vector2 half = r.size * 0.5f + new Vector2(grow, grow), c = r.center;
            if (half.x <= 0 || half.y <= 0) return;
            float round = Mathf.Min(half.x, half.y);
            var form = new Vector4(radius < 0 ? round : Mathf.Min(radius + grow, round), border, blur, (int)fill + 4 * (int)detail + (glint ? 16 : 0));
            var fills = new Vector4(Pack(from), from.a, Pack(to), to.a);
            var edges = new Vector4(Pack(edge), edge.a, detailOffset, detailAlpha);
            Vector2 reach = half + Vector2.one * (blur + 2f);   // room for the soft edge and the anti-aliasing
            for (int i = 0; i < 4; i++)
            {
                var p = new Vector2(i == 0 || i == 1 ? -reach.x : reach.x, i == 0 || i == 3 ? -reach.y : reach.y);
                vh.AddVert(c + p, color, new Vector4(p.x, p.y, half.x, half.y), form, fills, edges, Vector3.back, new Vector4(1, 0, 0, -1));
            }
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
        }

        static float Pack(Color color)
        {
            Color32 c = color;
            return c.r * 65536f + c.g * 256f + c.b;
        }
    }

    /// <summary>Colour fade over a whole area (screen scrims, the stage banner): a few vertex-coloured strips, cheap at full-screen size.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class UIGradient : MaskableGraphic
    {
        bool vertical;
        (float at, Color color)[] stops = new (float, Color)[0];

        /// <summary>Stops run from 0 to 1: left to right, or top to bottom when <paramref name="topDown"/>.</summary>
        public UIGradient Set(bool topDown, params (float at, Color color)[] list)
        {
            vertical = topDown; stops = list;
            SetVerticesDirty();
            return this;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            for (int i = 0; i < stops.Length; i++)
            {
                Color c = stops[i].color * color;
                float x = Mathf.Lerp(r.xMin, r.xMax, stops[i].at), y = Mathf.Lerp(r.yMax, r.yMin, stops[i].at);
                vh.AddVert(vertical ? new Vector3(r.xMin, y) : new Vector3(x, r.yMin), c, Vector4.zero);
                vh.AddVert(vertical ? new Vector3(r.xMax, y) : new Vector3(x, r.yMax), c, Vector4.zero);
                if (i == 0) continue;
                int k = i * 2;
                vh.AddTriangle(k - 2, k - 1, k + 1);
                vh.AddTriangle(k + 1, k, k - 2);
            }
        }
    }
}
