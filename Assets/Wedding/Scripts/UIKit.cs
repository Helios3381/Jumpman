using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WeddingRun
{
    /// <summary>Tiny code-only UI kit: builders and unscaled-time tweens. The look itself is in <see cref="UITheme"/>.</summary>
    public static class UIKit
    {
        public static TMP_FontAsset Bold, Regular;
        public static Sprite White;
        public static Action ClickSound, HoverSound;
        static MonoBehaviour runner;

        public static void Init(MonoBehaviour coroutineRunner, TMP_FontAsset bold, TMP_FontAsset regular)
        {
            runner = coroutineRunner; Bold = bold; Regular = regular;
            var tex = new Texture2D(4, 4); var px = new Color[16]; for (int i = 0; i < 16; i++) px[i] = Color.white; tex.SetPixels(px); tex.Apply();
            White = Sprite.Create(tex, new Rect(0, 0, 4, 4), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, new Vector4(1, 1, 1, 1));
        }

        // ------------------------------------------------------------------ builders

        public static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(Transform parent, string name, float inset = 0)
        {
            var rt = Rect(parent, name, Vector2.zero, Vector2.zero, Vector2.zero);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset); rt.offsetMax = new Vector2(-inset, -inset);
            return rt;
        }

        public static Image Img(RectTransform rt, Sprite sprite, Color color, float ppuMultiplier = 1f)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.pixelsPerUnitMultiplier = ppuMultiplier;
            return img;
        }

        public static TextMeshProUGUI Label(Transform parent, string text, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = true)
        {
            var rt = Stretch(parent, "Label");
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = bold ? Bold : Regular;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.enableWordWrapping = true;
            t.enableAutoSizing = true;
            t.fontSizeMax = size;
            t.fontSizeMin = Mathf.Min(size, 16);
            t.overflowMode = TextOverflowModes.Overflow;
            return t;
        }

        public static TextMeshProUGUI Label(Transform parent, string text, float size, Color color, Vector2 anchor, Vector2 pos, Vector2 box, TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = true)
        {
            var rt = Rect(parent, "Label", anchor, pos, box);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = bold ? Bold : Regular;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.enableWordWrapping = true;
            t.enableAutoSizing = true;
            t.fontSizeMax = size;
            t.fontSizeMin = Mathf.Min(size, 16);
            return t;
        }

        public static void SetButtonText(Button b, string text)
        {
            var t = b.GetComponentInChildren<TextMeshProUGUI>();
            if (t) t.text = text;
        }

        public static CanvasGroup Group(RectTransform rt)
        {
            var g = rt.GetComponent<CanvasGroup>();
            return g ? g : rt.gameObject.AddComponent<CanvasGroup>();
        }

        // ------------------------------------------------------------------ tweens (unscaled time)

        public static float EaseOutBack(float t) { const float c1 = 1.70158f, c3 = c1 + 1; return 1 + c3 * Mathf.Pow(t - 1, 3) + c1 * Mathf.Pow(t - 1, 2); }
        public static float EaseOutCubic(float t) => 1 - Mathf.Pow(1 - t, 3);

        public static Coroutine Run(IEnumerator e) => runner.StartCoroutine(e);

        public static Coroutine Tween(float duration, Action<float> step, Action done = null, float delay = 0)
            => runner.StartCoroutine(TweenCo(duration, step, done, delay));

        static int generation;

        /// <summary>Drop every running tween: the screens they animate are about to be destroyed.</summary>
        public static void DropTweens() => generation++;

        static IEnumerator TweenCo(float duration, Action<float> step, Action done, float delay)
        {
            int started = generation;
            if (delay > 0) yield return new WaitForSecondsRealtime(delay);
            float t = 0;
            while (t < duration)
            {
                if (started != generation) yield break;
                step(t / duration);
                yield return null;
                t += Time.unscaledDeltaTime;
            }
            if (started != generation) yield break;
            step(1);
            done?.Invoke();
        }

        /// <summary>Fade a screen in; if it has a "Card", that pops up over the darkened background.</summary>
        public static void Show(RectTransform screen, float delay = 0)
        {
            screen.gameObject.SetActive(true);
            var g = Group(screen);
            g.alpha = 0; g.interactable = true; g.blocksRaycasts = true;
            var card = screen.Find("Card");
            Vector3 full = card ? card.localScale : Vector3.one;   // cards may be scaled down to fit narrow screens
            if (card) card.localScale = full * 0.94f;
            Tween(0.32f, t =>
            {
                g.alpha = EaseOutCubic(t);
                if (card) card.localScale = full * Mathf.LerpUnclamped(0.94f, 1f, EaseOutBack(t));
            }, null, delay);
        }

        public static void Hide(RectTransform screen, float duration = 0.2f)
        {
            if (!screen.gameObject.activeSelf) return;
            var g = Group(screen);
            g.interactable = false; g.blocksRaycasts = false;
            float a0 = g.alpha;
            Tween(duration, t => g.alpha = Mathf.Lerp(a0, 0, t), () => screen.gameObject.SetActive(false));
        }

        public static void Punch(Transform t, float amount = 0.18f, float duration = 0.28f)
        {
            Tween(duration, k => t.localScale = Vector3.one * (1 + Mathf.Sin(k * Mathf.PI) * amount * (1 - k * 0.5f)), () => t.localScale = Vector3.one);
        }
    }

    /// <summary>Feedback for every button: grows a little under the pointer, sinks towards its shadow when pressed.</summary>
    public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public RectTransform face;   // the part that sinks (optional)
        public float travel;
        float target = 1, current = 1, press, down;
        public void OnPointerEnter(PointerEventData e) { target = 1.03f; UIKit.HoverSound?.Invoke(); }
        public void OnPointerExit(PointerEventData e) { target = 1f; press = 0; }
        public void OnPointerDown(PointerEventData e) { target = 0.97f; press = 1; }
        public void OnPointerUp(PointerEventData e) { target = 1.02f; press = 0; }
        void OnDisable() { target = current = 1; press = down = 0; Apply(); }
        void Update()
        {
            float k = 1 - Mathf.Exp(-Time.unscaledDeltaTime * 24f);
            current = Mathf.Lerp(current, target, k);
            down = Mathf.Lerp(down, press, k);
            Apply();
        }
        void Apply()
        {
            transform.localScale = Vector3.one * current;
            if (face) face.anchoredPosition = new Vector2(0, -travel * down);
        }
    }
}
