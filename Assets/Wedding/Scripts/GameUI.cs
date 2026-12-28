using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static WeddingRun.UIKit;
using static WeddingRun.UITheme;

namespace WeddingRun
{
    /// <summary>
    /// Every screen of the game, built in code (title, HUD, pause, game over, ranking, how-to).
    /// Sizes are canvas units: 1080 high on a landscape screen. The look comes from <see cref="UITheme"/>.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        /// <summary>Copyright line shown on the title screen and the logo intro (year fixed to the release year).</summary>
        public const string Copyright = "© 2026 Helios Studios All rights reserved.";

        public class RunResult
        {
            public int score, distance, plus, minus, maxCombo, stage, lap;
            public string hitBy;
            public bool newRecord;
        }

        static readonly Vector2 Mid = new Vector2(0.5f, 0.5f), Top = new Vector2(0.5f, 1), Bottom = new Vector2(0.5f, 0),
            TopLeft = new Vector2(0, 1), TopRight = new Vector2(1, 1), LeftMid = new Vector2(0, 0.5f), RightMid = new Vector2(1, 0.5f);

        WeddingGame game;
        CanvasScaler scaler;
        RectTransform root, title, hud, pause, gameOver, ranking, howTo, popupLayer;
        Image flash;
        Vector2 laidOut;            // canvas size the screens are arranged for

        // title
        RectTransform titleTop, bestChip, titleStart, titleHow, titleBack;
        TextMeshProUGUI titleHint;
        RectTransform portraitHint;
        string hintText;
        GoldLettering titleText, countdown;

        // HUD
        RectTransform scoreCard, comboPill, shieldPill, journey, track, progressFill, progressMarker, lapPill, warnIcon;
        TextMeshProUGUI scoreText, distanceText, comboText, lapText;
        readonly List<UIShape> progressNodes = new List<UIShape>();
        readonly List<TextMeshProUGUI> nodeLabels = new List<TextMeshProUGUI>();
        int lastScoreShown = -1, nodesLit = -1;
        (int score, float distance, float t, int stage, int lap) shown;   // what the HUD says, for when it is built or arranged anew during a pause

        // stage banner and toast
        RectTransform banner, bannerText, toast;
        RectTransform[] bannerLines;
        TextMeshProUGUI bannerStage, bannerTitle, bannerSub, toastText;

        // language and sound switches (title and pause)
        readonly List<(RectTransform row, float gap, float align, RectTransform[] chips)> chipRows = new List<(RectTransform, float, float, RectTransform[])>();

        // cards
        RectTransform pauseCard, goCard, howCard, howGood, howBad;
        UIGradient goDim, goDimUpright;
        TextMeshProUGUI howTitle, howIntro, howFoot;
        TextMeshProUGUI goScore, goReason, goStage;
        readonly TextMeshProUGUI[] goStats = new TextMeshProUGUI[4];
        RectTransform goRecord, goSubmitRow;
        TMP_InputField nameInput;
        Button submitBtn;

        // ranking
        readonly List<TextMeshProUGUI[]> rankRows = new List<TextMeshProUGUI[]>();
        TextMeshProUGUI rankStatus;

        public bool AnyModalOpen => (pause && pause.gameObject.activeSelf) || ranking.gameObject.activeSelf || howTo.gameObject.activeSelf;

        public void Build(WeddingGame g)
        {
            game = g;
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            BuildCanvas();
        }

        /// <summary>Rebuild every screen in the current language, keeping what was visible.</summary>
        public void Rebuild()
        {
            bool titleOn = title.gameObject.activeSelf, hudOn = hud.gameObject.activeSelf, pauseOn = pause.gameObject.activeSelf;
            DropTweens();
            Destroy(root.gameObject);
            progressNodes.Clear(); nodeLabels.Clear(); rankRows.Clear(); chipRows.Clear(); popupPool.Clear(); popups.Clear();
            lastScoreShown = nodesLit = -1;
            BuildCanvas();
            title.gameObject.SetActive(titleOn);
            hud.gameObject.SetActive(hudOn);
            pause.gameObject.SetActive(pauseOn);
            SetScore(shown.score, shown.distance);
        }

        static string T(string zh, string en, string ja) => Loc.T(zh, en, ja);

        void BuildCanvas()
        {
            var cgo = new GameObject("UI", typeof(RectTransform));
            cgo.transform.SetParent(transform, false);
            var canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3;
            scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cgo.AddComponent<GraphicRaycaster>();
            root = (RectTransform)cgo.transform;

            popupLayer = Stretch(root, "Popups");
            BuildBanner();   // under the HUD: the score and the pause button stay readable on the band
            BuildHUD();
            BuildTitle();
            BuildPause();
            BuildGameOver();
            BuildRanking();
            BuildHowTo();

            flash = Img(Stretch(root, "Flash"), White, new Color(1, 1, 1, 0));
            flash.raycastTarget = false;
            countdown = new GoldLettering(root, "", 330, Mid, new Vector2(0, 40), new Vector2(1200, 480));

            foreach (var screen in new[] { hud, pause, gameOver, ranking, howTo }) screen.gameObject.SetActive(false);
            RefreshSoundButtons();
            laidOut = Vector2.zero;
            Layout(FitScreen());
        }

        void Update()
        {
            Layout(FitScreen());
            UpdatePopups(Time.unscaledDeltaTime);
            // the shield tag takes the place of the combo tag when there is no combo
            float slot = comboPill.gameObject.activeSelf ? tagsTop - 69 : tagsTop;
            shieldPill.anchoredPosition = new Vector2(shieldPill.anchoredPosition.x, Mathf.Lerp(shieldPill.anchoredPosition.y, slot, 1 - Mathf.Exp(-14f * Time.unscaledDeltaTime)));
        }

        // ------------------------------------------------------------------ fitting the screen

        /// <summary>Landscape: fit the height. Upright screens: fit a narrower width, so the text stays readable. Returns the canvas size.</summary>
        Vector2 FitScreen()
        {
            float w = Mathf.Max(1, Screen.width), h = Mathf.Max(1, Screen.height), aspect = w / h;
            var reference = new Vector2(aspect < 1f ? 1200 : 1920, 1080);
            float match = aspect >= 1.5f ? 1f : aspect >= 1f ? 0.6f : 0f;
            scaler.referenceResolution = reference;
            scaler.matchWidthOrHeight = match;
            float scale = Mathf.Pow(2, Mathf.Lerp(Mathf.Log(w / reference.x, 2), Mathf.Log(h / reference.y, 2), match));
            return new Vector2(w / scale, h / scale);
        }

        void Layout(Vector2 size)
        {
            if ((size - laidOut).sqrMagnitude < 0.01f) return;
            laidOut = size;
            float w = size.x;
            bool upright = size.y > size.x;

            // title: on upright screens the buttons stack and the hint wraps
            titleTop.anchoredPosition = new Vector2(0, upright ? -170 : 0);
            titleHint.text = upright ? hintText.Replace("　·　", "\n").Replace("  ·  ", "\n") : hintText;   // jump and slide on a line each
            titleHint.rectTransform.sizeDelta = new Vector2(w - 80, upright ? 130 : 50);
            titleHint.rectTransform.anchoredPosition = new Vector2(0, upright ? 116 : 52);
            portraitHint.gameObject.SetActive(upright);
            RectTransform left = titleHow, right = titleBack;
            if (upright)
            {
                titleStart.anchoredPosition = new Vector2(0, 410);
                if (right) Row(39, 0.5f, left, right); else Row(0, 0.5f, left);
                foreach (var b in new[] { left, right }) if (b) b.anchoredPosition = new Vector2(b.anchoredPosition.x, 262);
            }
            else
            {
                if (right) Row(39, 0.5f, left, titleStart, right); else Row(39, 0.5f, left, titleStart);
                foreach (var b in new[] { left, titleStart, right }) if (b) b.anchoredPosition = new Vector2(b.anchoredPosition.x, 153);
            }

            // HUD: the journey sits between the score and the pause button, or in a row of its own
            float journeyY = upright ? -246 : -82.5f, below = journeyY - 55.5f;
            float barWidth = upright ? w - 72 : Mathf.Min(930, w - 2 * (36 + 321 + 20));
            journey.anchoredPosition = new Vector2(0, journeyY);
            journey.sizeDelta = new Vector2(barWidth, 111);
            trackWidth = barWidth - 178;
            track.sizeDelta = new Vector2(trackWidth, 7.5f);
            nodesKey = -2;   // spread the stops again
            lapPill.anchoredPosition = new Vector2(0, below - 37.5f);
            tagsTop = upright ? below - 54 : -202.5f;
            comboPill.anchoredPosition = new Vector2(comboPill.anchoredPosition.x, tagsTop);
            warnIcon.anchoredPosition = new Vector2(-88.5f, upright ? below - 84 : -228);

            banner.anchoredPosition = new Vector2(0, upright ? -620 : -357);
            foreach (var t in new[] { bannerStage, bannerTitle, bannerSub }) t.rectTransform.sizeDelta = new Vector2(w - 100, t.rectTransform.sizeDelta.y);

            // cards: the result leaves the couple visible on its left; whatever is too wide shrinks to fit
            goDim.gameObject.SetActive(!upright);
            goDimUpright.gameObject.SetActive(upright);
            goCard.anchoredPosition = new Vector2(upright ? 0 : Mathf.Clamp(w / 2 - 555 - 60, 0, 345), 0);
            pauseCard.anchoredPosition = new Vector2(0, upright ? 0 : 321 - pauseCard.sizeDelta.y / 2);
            LayoutHowTo(size, upright);
            SetProgress(shown.t, shown.stage, shown.lap);
        }

        /// <summary>Card that must stay inside the canvas.</summary>
        static void Contain(RectTransform card, Vector2 canvas)
            => card.localScale = Vector3.one * Mathf.Min(1, (canvas.x - 48) / card.sizeDelta.x, (canvas.y - 48) / card.sizeDelta.y);

        // ------------------------------------------------------------------ title

        void BuildTitle()
        {
            title = Stretch(root, "Title");
            Scrim(title, "Scrim", true, C("#3A0B22"), (0, 0.4f), (0.42f, 0.14f), (0.58f, 0), (0.72f, 0), (1, 0.72f));

            titleTop = Rect(title, "Top", Top, Vector2.zero, Vector2.zero);

            // 囍 seal
            var seal = Rect(titleTop, "Seal", Mid, new Vector2(0, -132), new Vector2(162, 162));
            Fill(seal, "Shadow", 12).Blur(27).Paint(Dark(Night, 0.6f));
            Fill(seal, "Foil").Foil(true);
            Shape(seal, "Disc", Mid, Vector2.zero, new Vector2(147, 147)).Disc(C("#CF3355"), C("#8A1535")).Border(3, GoldPale);
            SerifLabel(seal, "囍", 90, C("#F6E2A4"), Mid, Vector2.zero, new Vector2(140, 140));
            UIKit.Run(Sway(seal));

            titleText = new GoldLettering(titleTop, "LOVE RUN", 186, Mid, new Vector2(4.6f, -326.7f), new Vector2(1400, 280));

            // names | date
            var names = Rect(titleTop, "Names", Mid, new Vector2(0, -478.5f), new Vector2(600, 87));
            Fill(names, "Bg").Paint(Dark(Deep, 0.77f)).Border(2.25f, new Color(Gold.r, Gold.g, Gold.b, 0.6f));
            var who = SerifLabel(names, $"{game.groomName}  <color=#F3DFA2>&</color>  {game.brideName}", 40.5f, C("#FFF7F0"), LeftMid, Vector2.zero, new Vector2(100, 80));
            var when = SerifLabel(names, game.weddingDate, 34.5f, C("#F8E6B8"), LeftMid, Vector2.zero, new Vector2(100, 80));
            when.characterSpacing = 8;
            float whoW = TextWidth(who), whenW = TextWidth(when);
            who.rectTransform.sizeDelta = new Vector2(whoW + 4, 80); when.rectTransform.sizeDelta = new Vector2(whenW + 4, 80);
            who.rectTransform.anchoredPosition = new Vector2(60 + whoW / 2, 0);
            Shape(names, "Divider", LeftMid, new Vector2(60 + whoW + 25, 0), new Vector2(2.25f, 39)).Corner(0).Paint(Gold);
            when.rectTransform.anchoredPosition = new Vector2(60 + whoW + 50 + whenW / 2, 0);
            names.sizeDelta = new Vector2(60 + whoW + 50 + whenW + 57, 87);

            // best score on the left, language and sound on the right
            var bestRow = Rect(title, "Best", TopLeft, new Vector2(36, -69), Vector2.zero);
            bestChip = Chip(bestRow, Icon.Trophy, "BEST  0", 72, 27, Dark(Deep, 0.77f), null);
            Row(0, 0, bestChip);
            SwitchRow(title, TopRight, new Vector2(-36, -69), 72, 27, 15, 1, Dark(Deep, 0.77f));

            // actions
            titleStart = (RectTransform)MainButton(title, T("開始遊戲  START", "START", "スタート"), Bottom, Vector2.zero, new Vector2(578, 120), 48, game.StartRun).transform;
            var glow = Fill(titleStart, "Glow").Grow(8).Blur(34).Paint(new Color(GoldPale.r, GoldPale.g, GoldPale.b, 0.6f));
            glow.transform.SetAsFirstSibling();
            UIKit.Run(Glow(glow));
            titleHow = (RectTransform)SubButton(title, T("玩法說明", "How to Play", "遊び方"), Bottom, Vector2.zero, new Vector2(270, 87), 31.5f, OpenHowTo).transform;
            titleBack = null;
            if (OnlineRanking.Available)
                titleBack = (RectTransform)SubButton(title, T("排行榜", "Ranking", "ランキング"), Bottom, Vector2.zero, new Vector2(270, 87), 31.5f, OpenRanking).transform;
            else if (Platform.InWebsite)
                titleBack = (RectTransform)SubButton(title, T("返回網頁", "Back to Website", "サイトに戻る"), Bottom, Vector2.zero, new Vector2(270, 87), 31.5f, Platform.ExitToWebsite).transform;

            hintText = T("點擊畫面 / 空白鍵：跳躍（按住更高、空中再點一次＝二段跳）　·　往下滑 / ↓：滑行", "Tap / Space: Jump (hold = higher, tap again in the air = double jump)  ·  Swipe down / ↓: Slide", "タップ / スペース：ジャンプ（長押しで高く・空中でもう一度＝2段ジャンプ）　·　下スワイプ / ↓：スライド");
            titleHint = Label(title, hintText, 27, Cream, Bottom, new Vector2(0, 52), new Vector2(1800, 50));
            var copyright = Label(title, Copyright, 16.5f, Light(Cream, 0.75f), new Vector2(1, 0), new Vector2(-30, 14), new Vector2(700, 24), TextAlignmentOptions.Right);
            copyright.rectTransform.pivot = new Vector2(1, 0.5f);
            copyright.enableWordWrapping = false;
            portraitHint = Rect(title, "Rotate", Bottom, new Vector2(0, 548), new Vector2(600, 72));
            Fill(portraitHint, "Bg").Paint(Dark(Deep, 0.77f)).Border(2.25f, new Color(Gold.r, Gold.g, Gold.b, 0.6f));
            var rotate = Label(portraitHint, T("橫向螢幕遊玩體驗更佳", "Best played in landscape", "スマホを横にして遊んでね"), 34, GoldText, Mid, Vector2.zero, new Vector2(1000, 60));
            portraitHint.sizeDelta = new Vector2(Mathf.Ceil(TextWidth(rotate)) + 84, 72);
        }

        System.Collections.IEnumerator Sway(Transform t)
        {
            while (t)
            {
                if (t.gameObject.activeInHierarchy)
                    t.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.unscaledTime * 1.6f) * 5f);
                yield return null;
            }
        }

        /// <summary>Slow pulse of light around the start button.</summary>
        System.Collections.IEnumerator Glow(UIShape s)
        {
            while (s)
            {
                if (s.gameObject.activeInHierarchy)
                    s.canvasRenderer.SetAlpha(0.45f + 0.4f * Mathf.Sin(Time.unscaledTime * 2.6f));
                yield return null;
            }
        }

        public void SetBest(int best)
        {
            if (!bestChip) return;
            SetChip(bestChip, $"BEST  {best:N0}", true);
            Row(0, 0, bestChip);
        }

        public void ShowTitle()
        {
            Hide(hud, 0.15f);
            Hide(gameOver, 0.15f);
            Hide(pause, 0.15f);
            Show(title);
        }

        public void HideTitle() => Hide(title);

        /// <summary>Language, music and sound switches.</summary>
        void SwitchRow(Transform parent, Vector2 anchor, Vector2 pos, float height, float font, float gap, float align, Color fill)
        {
            var row = Rect(parent, "Switches", anchor, pos, Vector2.zero);
            var chips = new[]
            {
                Chip(row, Icon.Globe, Loc.Label, height, font, fill, game.ChangeLanguage),
                Chip(row, Icon.Note, "", height, font, fill, () => { game.ToggleMusic(); RefreshSoundButtons(); }),
                Chip(row, Icon.Speaker, "", height, font, fill, () => { game.ToggleSfx(); RefreshSoundButtons(); }),
            };
            chipRows.Add((row, gap, align, chips));
        }

        void RefreshSoundButtons()
        {
            string m = T("音樂", "Music", "BGM"), e = T("音效", "Sound", "SE");
            foreach (var r in chipRows)
            {
                SetChip(r.chips[1], m + (game.MusicOn ? " ON" : " OFF"), game.MusicOn);
                SetChip(r.chips[2], e + (game.SfxOn ? " ON" : " OFF"), game.SfxOn);
                Row(r.gap, r.align, r.chips);
            }
        }

        // ------------------------------------------------------------------ HUD

        void BuildHUD()
        {
            hud = Stretch(root, "HUD");

            scoreCard = Rect(hud, "ScoreCard", TopLeft, new Vector2(36, -27), new Vector2(321, 138), new Vector2(0, 1));
            Fill(scoreCard, "Bg").Corner(27).GradientX(Dark(Deep, 0.88f), Dark(Deep, 0.72f)).Border(2.25f, new Color(Gold.r, Gold.g, Gold.b, 0.5f));
            var caption = Label(scoreCard, "SCORE", 24, GoldPale, TopLeft, new Vector2(32 + 90, -33), new Vector2(180, 36), TextAlignmentOptions.Left);
            caption.characterSpacing = 8;
            scoreText = DisplayLabel(scoreCard, "0", 69, C("#FFF7F0"), TopLeft, new Vector2(30, -90.4f), new Vector2(600, 90), TextAlignmentOptions.Left);
            scoreText.rectTransform.pivot = new Vector2(0, 0.5f);
            scoreText.enableAutoSizing = false;
            distanceText = Label(scoreCard, "0 m", 27, C("#FBE9D2"), TopRight, new Vector2(-32 - 80, -34), new Vector2(160, 36), TextAlignmentOptions.Right);

            comboPill = Tag("Combo", 57);
            Fill(comboPill, "Bg").Foil().Solid();
            comboText = SerifLabel(comboPill, "", 27, OnFoil, Mid, Vector2.zero, new Vector2(600, 57));
            comboText.enableAutoSizing = false;
            comboPill.gameObject.SetActive(false);

            shieldPill = Tag("Shield", 57);
            Fill(shieldPill, "Bg").Paint(ScoreRed).Border(2.25f, GoldRim).Solid();
            var shieldText = SerifLabel(shieldPill, T("囍 護盾發動中", "囍 Shield ON", "囍 シールド中"), 27, GoldText, Mid, Vector2.zero, new Vector2(600, 57));
            FitTag(shieldPill, shieldText);
            shieldPill.gameObject.SetActive(false);

            // journey progress 香港 → 台北 → 名古屋 → (名古屋港 once reached) → 金門 → (文定 once reached) → 囍
            journey = Rect(hud, "Journey", Top, new Vector2(0, -82.5f), new Vector2(930, 111));
            Fill(journey, "Bg").Paint(Dark(Deep, 0.77f)).Border(2.25f, new Color(Gold.r, Gold.g, Gold.b, 0.5f)).Solid();
            track = Rect(journey, "Track", Mid, new Vector2(0, 13.8f), new Vector2(trackWidth, 7.5f));
            Fill(track, "Line").Paint(Light(Color.white, 0.22f));
            var fill = Shape(track, "Fill", LeftMid, Vector2.zero, new Vector2(0, 7.5f)).Foil();
            progressFill = fill.rectTransform;
            progressFill.pivot = LeftMid;
            for (int i = 0; i < Stages.List.Length; i++)
            {
                progressNodes.Add(Shape(track, "Node" + i, Mid, Vector2.zero, new Vector2(19.5f, 19.5f)).Grow(3).Border(3, Deep));
                var nl = Label(track, Stages.List[i].ShortName, 25.5f, Cream, Mid, new Vector2(0, -39.8f), new Vector2(180, 40));
                nl.enableWordWrapping = false;   // long names shrink when the bar gets crowded
                nodeLabels.Add(nl);
            }
            nodesKey = -2;
            progressMarker = Rect(track, "Marker", Mid, Vector2.zero, new Vector2(52.5f, 52.5f));
            Fill(progressMarker, "Shadow", 4.5f).Blur(9).Paint(Dark(Color.black, 0.5f));
            Fill(progressMarker, "Disc").Grow(3.75f).Paint(Red).Border(3.75f, GoldPale);
            SerifLabel(progressMarker, "囍", 29, GoldText, Mid, Vector2.zero, new Vector2(52, 52));

            lapPill = Rect(hud, "Lap", Top, new Vector2(0, -175.5f), new Vector2(210, 51));
            Fill(lapPill, "Bg").Foil().Solid();
            lapText = SerifLabel(lapPill, "", 25.5f, OnFoil, Mid, Vector2.zero, new Vector2(190, 50));
            lapPill.gameObject.SetActive(false);

            // control hints: left part of the screen slides, right part jumps
            Hint("HintSlide", 0, T("↓ 往下滑：滑行", "↓ Swipe down: Slide", "↓ 下スワイプ：スライド"));
            Hint("HintJump", 1, T("點擊畫面：跳躍", "Tap: Jump", "タップ：ジャンプ"));

            // "!" warning when something charges in from off-screen. It sits at the top right, under the pause button:
            // the right edge at mid-height is where the thumb taps to jump, so a warning there was hidden by the hand
            warnIcon = Rect(hud, "Warn", TopRight, new Vector2(-88.5f, -228), new Vector2(112, 112));
            Fill(warnIcon, "Glow").Blur(26).Grow(4).Paint(new Color(Bad.r, Bad.g, Bad.b, 0.6f));
            Fill(warnIcon, "Disc").Paint(Bad).Border(4.5f, Cream);
            SerifLabel(warnIcon, "!", 88, Cream, Mid, Vector2.zero, new Vector2(110, 110));
            warnIcon.gameObject.SetActive(false);

            var pb = Rect(hud, "Pause", TopRight, new Vector2(-88.5f, -82.5f), new Vector2(105, 105));
            var face = Fill(pb, "Bg").Paint(Dark(Deep, 0.82f)).Border(3, GoldRim).Solid();
            foreach (float x in new[] { -11.25f, 11.25f }) Shape(pb, "Bar", Mid, new Vector2(x, 0), new Vector2(10.5f, 39)).Corner(4.5f).Paint(Cream);
            AsButton(pb, face, game.Pause);
        }

        RectTransform Tag(string name, float height)
            => Rect(hud, name, TopLeft, new Vector2(36, -202.5f), new Vector2(200, height), LeftMid);

        static void FitTag(RectTransform tag, TextMeshProUGUI text) => tag.sizeDelta = new Vector2(Mathf.Ceil(TextWidth(text)) + 54, tag.sizeDelta.y);

        void Hint(string name, float side, string text)
        {
            var h = Rect(hud, name, new Vector2(side, 0), new Vector2(side > 0 ? -36 : 36, 61.5f), new Vector2(240, 63), new Vector2(side, 0.5f));
            Fill(h, "Bg").Paint(Dark(Deep, 0.74f));
            var t = Label(h, text, 25.5f, Cream, Mid, Vector2.zero, new Vector2(500, 60));
            h.sizeDelta = new Vector2(Mathf.Ceil(TextWidth(t)) + 60, 63);
        }

        public void ShowHUD()
        {
            Show(hud);
            lastScoreShown = -1;
        }

        public void HideHUD() => Hide(hud);

        /// <summary>Blinking "!" at the top right (clear of the thumb) when a charger is coming.</summary>
        public void Warn(Vector3 world)
        {
            if (!warnIcon) return;
            warnIcon.gameObject.SetActive(true);
            var g = Group(warnIcon);
            int id = ++warnId;   // a second charger restarts the blink; the first one's end must not hide it early
            Tween(1.2f, k =>
            {
                if (id != warnId) return;
                g.alpha = Mathf.Repeat(k * 6f, 1f) < 0.65f ? 1f : 0.75f;
                warnIcon.localScale = Vector3.one * (1f + Mathf.Sin(k * Mathf.PI * 6f) * 0.1f);
            }, () => { if (id == warnId) warnIcon.gameObject.SetActive(false); });
        }
        int warnId;

        public void SetScore(int score, float distance)
        {
            shown.score = score; shown.distance = distance;
            if (score != lastScoreShown)
            {
                scoreText.text = score.ToString("N0");
                lastScoreShown = score;
                scoreCard.sizeDelta = new Vector2(Mathf.Max(321, TextWidth(scoreText) + 62), 138);
            }
            distanceText.text = Mathf.FloorToInt(distance) + " m";
        }

        public void PunchScore() => Punch(scoreText.transform, 0.12f);

        public void SetCombo(int combo, float mult)
        {
            bool show = combo >= 2;
            if (show != comboPill.gameObject.activeSelf) comboPill.gameObject.SetActive(show);
            if (show)
            {
                string c = T($"連擊 {combo}", $"Combo {combo}", $"コンボ {combo}");
                comboText.text = mult > 1 ? $"{c}   <size=31.5><color=#A51A38>×{mult:0.#}</color></size>" : c;
                FitTag(comboPill, comboText);
                Punch(comboPill, 0.1f, 0.2f);
            }
        }

        public void SetShield(bool on)
        {
            if (on && !shieldPill.gameObject.activeSelf)
            {
                shieldPill.gameObject.SetActive(true);
                shieldPill.anchoredPosition = new Vector2(36, comboPill.gameObject.activeSelf ? tagsTop - 69 : tagsTop);
                Punch(shieldPill);
            }
            else if (!on) shieldPill.gameObject.SetActive(false);
        }

        public void SetProgress(float t, int stage, int lap)
        {
            shown.t = t; shown.stage = stage; shown.lap = lap;
            bool showLap = lap > 0;
            if (lapPill.gameObject.activeSelf != showLap) lapPill.gameObject.SetActive(showLap);
            if (showLap) lapText.text = T($"第 {lap + 1} 輪", $"LAP {lap + 1}", $"{lap + 1} 周目");
            // later laps skip the wedding venue: the last node means "next lap"
            var last = nodeLabels[nodeLabels.Count - 1];
            string lastText = showLap ? T("再一輪", "Loop", "ループ") : Stages.List[Stages.List.Length - 1].ShortName;
            if (last.text != lastText) last.text = lastText;
            int revealed = 0;
            for (int i = 0; i < progressNodes.Count; i++) if (Stages.HiddenUntilReached(i) && i <= stage) revealed++;
            int key = showLap ? -1 : revealed;
            float k = t < 0.01f || nodesKey == -2 ? 1f : 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime);   // a new run snaps, the port reveal slides
            if (key != nodesKey) { nodesKey = key; LayoutNodes(stage, showLap); }
            shownProgress = Mathf.Lerp(shownProgress, Mathf.Clamp01(t), k);
            for (int i = 0; i < nodeTargets.Length; i++)
            {
                float nx = Mathf.Lerp(progressNodes[i].rectTransform.anchoredPosition.x, nodeTargets[i], k);
                progressNodes[i].rectTransform.anchoredPosition = new Vector2(nx, 0);
                nodeLabels[i].rectTransform.anchoredPosition = new Vector2(nx, -39.8f);
            }
            progressFill.sizeDelta = new Vector2(trackWidth * shownProgress, 7.5f);
            progressMarker.anchoredPosition = new Vector2(trackWidth * (shownProgress - 0.5f), Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 4f);
            int lit = stage + (showLap ? 100 : 0);
            if (lit == nodesLit) return;
            nodesLit = lit;
            for (int i = 0; i < progressNodes.Count; i++)
            {
                progressNodes[i].Paint(i <= stage ? GoldPale : C("#7D4A59"));
                nodeLabels[i].color = i == stage ? GoldText : Light(Cream, 0.85f);
            }
        }

        int nodesKey = -2;            // which stops are on the bar; -2 = place them again
        float[] nodeTargets;
        float shownProgress, trackWidth = 752, tagsTop = -202.5f;

        /// <summary>
        /// First lap: the port and the engagement stay off the bar until the couple gets there. Later laps: the 4 cities,
        /// then "next lap". The visible nodes share the bar evenly; a hidden node waits behind its neighbour.
        /// </summary>
        void LayoutNodes(int stage, bool loop)
        {
            int n = progressNodes.Count;
            var visible = new bool[n];
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                visible[i] = loop ? (Stages.InLoop(i) || i == n - 1) : !(Stages.HiddenUntilReached(i) && i > stage);
                if (visible[i]) count++;
            }
            float spacing = trackWidth / Mathf.Max(1, count - 1);
            if (nodeTargets == null) nodeTargets = new float[n];
            int slot = 0;
            for (int i = 0; i < n; i++)
            {
                progressNodes[i].gameObject.SetActive(visible[i]);
                nodeLabels[i].gameObject.SetActive(visible[i]);
                nodeLabels[i].rectTransform.sizeDelta = new Vector2(LabelRoom(visible, i, spacing - 12), 40);
                nodeTargets[i] = -trackWidth / 2 + (visible[i] ? slot : Mathf.Max(0, slot - 1)) * spacing;
                if (visible[i]) slot++;
            }
        }

        /// <summary>Width a stop's name may take: a long one also uses what its short neighbours leave free, two long ones share.</summary>
        float LabelRoom(bool[] visible, int i, float share)
        {
            float beside = 0;
            foreach (int step in new[] { -1, 1 })
            {
                int j = i + step;
                while (j >= 0 && j < visible.Length && !visible[j]) j += step;
                if (j >= 0 && j < visible.Length) beside = Mathf.Max(beside, TextWidth(nodeLabels[j]));
            }
            return Mathf.Min(190, Mathf.Max(share, 2 * share - beside));
        }

        // ------------------------------------------------------------------ transient feedback

        void BuildBanner()
        {
            banner = Rect(root, "StageBanner", new Vector2(0, 1), new Vector2(0, -357), new Vector2(0, 264));
            banner.anchorMax = TopRight;
            var band = new (float at, Color color)[33];
            for (int i = 0; i < band.Length; i++)
            {
                float x = i / (band.Length - 1f), inward = Mathf.Min(x, 1 - x);
                band[i] = (x, Dark(Color.Lerp(C("#5A1026"), Wine, inward * 2), 0.93f * Mathf.SmoothStep(0, 1, inward / 0.3f)));
            }
            Fade(Stretch(banner, "Band"), false, band);
            bannerLines = new RectTransform[2];
            for (int i = 0; i < 2; i++)
            {
                var line = Rect(banner, "Line", LeftMid, new Vector2(0, i == 0 ? 118.5f : -118.5f), new Vector2(0, 3));
                line.anchorMin = new Vector2(0.12f, 0.5f); line.anchorMax = new Vector2(0.88f, 0.5f);
                Color faded = new Color(GoldPale.r, GoldPale.g, GoldPale.b, 0);
                Fade(line, false, (0, faded), (0.5f, GoldPale), (1, faded));
                bannerLines[i] = line;
            }
            bannerText = Stretch(banner, "Text");
            bannerStage = SerifLabel(bannerText, "", 28.5f, GoldPale, Mid, Vector2.zero, new Vector2(900, 44));
            bannerStage.characterSpacing = 20;
            bannerTitle = SerifLabel(bannerText, "", 87, C("#FFF7F0"), Mid, Vector2.zero, new Vector2(1500, 116));
            bannerSub = SerifLabel(bannerText, "", 30, C("#FBE9D2"), Mid, Vector2.zero, new Vector2(1500, 48));
            bannerSub.characterSpacing = 6;
            banner.gameObject.SetActive(false);

            // toast (new record etc.)
            toast = Rect(root, "Toast", Top, Vector2.zero, new Vector2(600, 90));
            Fill(toast, "Shadow", 9).Blur(20).Paint(Dark(Night, 0.5f));
            Fill(toast, "Bg").Foil(true).Border(2.25f, C("#FBEFC9")).Solid();
            toastText = SerifLabel(toast, "", 42, OnFoil, Mid, Vector2.zero, new Vector2(1000, 80));
            toast.gameObject.SetActive(false);
        }

        public void StageBanner(StageDef s, int lap)
        {
            bannerStage.text = $"STAGE {s.index + 1}";
            bannerTitle.text = Loc.Current == Lang.En ? s.nameEn : s.index == Stages.PortStage ? s.Name : $"{s.Name}  <size=66%><color=#F8E3A8>{s.nameEn}</color></size>";
            bannerSub.text = lap > 0 ? T($"第 {lap + 1} 輪　越跑越快！", $"Lap {lap + 1} — faster and faster!", $"{lap + 1}周目　どんどん速くなる！")
                           : s.index == Stages.EngagementStage ? T("2026.10.11 · 金門", "Oct 11, 2026 · Kinmen", "2026.10.11 · 金門")
                           : s.theme == 4 ? game.weddingDate : "";
            float shift = bannerSub.text.Length > 0 ? 0 : -20;   // two lines instead of three: keep them centred on the band
            bannerStage.rectTransform.anchoredPosition = new Vector2(0, 79 + shift);
            bannerTitle.rectTransform.anchoredPosition = new Vector2(0, 5 + shift);
            bannerSub.rectTransform.anchoredPosition = new Vector2(0, -72);
            banner.gameObject.SetActive(true);
            var g = Group(banner);
            int id = ++bannerId;
            Tween(2.8f, t =>
            {
                if (id != bannerId || !banner) return;
                g.alpha = t < 0.08f ? t / 0.08f : (t > 0.85f ? (1 - t) / 0.15f : 1);
                float open = EaseOutCubic(Mathf.Clamp01(t / 0.2f));
                foreach (var line in bannerLines) line.localScale = new Vector3(open, 1, 1);
                bannerText.anchoredPosition = new Vector2(60 * (1 - open), 0);
            }, () => { if (id == bannerId && banner) banner.gameObject.SetActive(false); });
        }
        int bannerId;

        public void Toast(string text)
        {
            toastText.text = text;
            toast.sizeDelta = new Vector2(Mathf.Max(420, TextWidth(toastText) + 130), 90);
            // under the journey bar, or under the stage banner while that is showing
            toast.anchoredPosition = new Vector2(0, banner.gameObject.activeSelf ? banner.anchoredPosition.y - 200 : lapPill.anchoredPosition.y - 100);
            toast.gameObject.SetActive(true);
            var g = Group(toast);
            Tween(2.2f, t =>
            {
                if (!toast) return;
                g.alpha = t < 0.1f ? t / 0.1f : (t > 0.85f ? (1 - t) / 0.15f : 1);
                toast.localScale = Vector3.one * (t < 0.15f ? Mathf.LerpUnclamped(0.6f, 1, EaseOutBack(t / 0.15f)) : 1);
            }, () => { if (toast) toast.gameObject.SetActive(false); });
        }

        public void Flash(Color c, float alpha = 0.35f, float duration = 0.35f)
        {
            var f = flash;
            Tween(duration, t => { if (f) f.color = new Color(c.r, c.g, c.b, alpha * (1 - t)); });
        }

        // Points and names that float up where something was touched.
        class PopupItem { public TextMeshProUGUI text; public CanvasGroup group; public Vector2 at; public float age, lift, shownLift; }
        readonly List<PopupItem> popups = new List<PopupItem>();
        readonly Queue<PopupItem> popupPool = new Queue<PopupItem>();
        const float PopupLife = 0.9f;

        public void Popup(Vector3 world, string text, Color color, float size = 44)
        {
            var cam = Camera.main;
            if (!cam) return;
            Vector3 sp = cam.WorldToScreenPoint(world);
            if (sp.z < 0) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(popupLayer, sp, null, out var local);
            var p = popupPool.Count > 0 ? popupPool.Dequeue() : CreatePopup();
            p.at = local; p.age = p.lift = p.shownLift = 0;
            // items taken in quick succession: the earlier lines move up, so none is printed over another
            float stack = 0;
            for (int i = popups.Count - 1, n = 1; i >= 0; i--, n++)
            {
                var old = popups[i];
                if (Mathf.Abs(old.at.x - local.x) > 420 || Mathf.Abs(old.at.y - local.y) > 300) continue;
                stack = Mathf.Max(old.lift, stack + size * 1.35f + Mathf.Max(0, local.y - old.at.y));
                old.lift = stack;
                if (n > 4) old.age = Mathf.Max(old.age, PopupLife * 0.7f);
            }
            popups.Add(p);

            int gap = text.IndexOf("  ", System.StringComparison.Ordinal);   // "+30  name": the number leads
            p.text.fontSize = size * (gap > 0 ? 1.2f : 1.05f);
            p.text.text = gap > 0 ? $"{text.Substring(0, gap)} <size=76%>{text.Substring(gap + 2)}</size>" : text;
            StylePopup(p.text, color);
            p.text.gameObject.SetActive(true);
            PlacePopup(p);
        }

        PopupItem CreatePopup()
        {
            var t = SerifLabel(popupLayer, "", 51, Color.white, Mid, Vector2.zero, new Vector2(900, 80));
            t.enableAutoSizing = false;
            return new PopupItem { text = t, group = Group(t.rectTransform) };
        }

        void UpdatePopups(float dt)
        {
            for (int i = popups.Count - 1; i >= 0; i--)
            {
                var p = popups[i];
                p.age += dt;
                p.shownLift = Mathf.Lerp(p.shownLift, p.lift, 1 - Mathf.Exp(-22f * dt));
                if (p.age < PopupLife) { PlacePopup(p); continue; }
                p.text.gameObject.SetActive(false);
                popupPool.Enqueue(p);
                popups.RemoveAt(i);
            }
        }

        static void PlacePopup(PopupItem p)
        {
            float k = p.age / PopupLife;
            var rt = p.text.rectTransform;
            rt.anchoredPosition = p.at + new Vector2(0, 140 * EaseOutCubic(k) + p.shownLift);
            rt.localScale = Vector3.one * (k < 0.2f ? Mathf.LerpUnclamped(0.5f, 1f, EaseOutBack(k / 0.2f)) : 1f);
            p.group.alpha = k > 0.6f ? (1 - k) / 0.4f : 1;
        }

        public System.Collections.IEnumerator Countdown()
        {
            string[] steps = { "3", "2", "1", "GO!" };
            for (int i = 0; i < steps.Length; i++)
            {
                var c = countdown;
                c.Text = steps[i];
                game.PlaySfx(i == 3 ? SfxBank.Go : SfxBank.Beep);
                var g = Group(c.root);
                Tween(0.6f, t =>
                {
                    if (!c.root) return;
                    c.root.localScale = Vector3.one * Mathf.LerpUnclamped(1.6f, 1f, EaseOutBack(Mathf.Clamp01(t * 1.6f)));
                    g.alpha = t > 0.7f ? (1 - t) / 0.3f : 1;
                });
                yield return new WaitForSecondsRealtime(i == 3 ? 0.5f : 0.62f);
            }
            countdown.Text = "";
        }

        // ------------------------------------------------------------------ pause

        void BuildPause()
        {
            pause = Stretch(root, "Pause");
            Img(Stretch(pause, "Dim"), White, Dark(Night, 0.66f));
            bool web = Platform.InWebsite;   // inside the wedding page the way back lives here (the page's own button would cover the score)
            pauseCard = Card(pause, Mid, Vector2.zero, new Vector2(720, web ? 738 : 630));
            SerifLabel(pauseCard, T("暫停中", "Paused", "一時停止"), 57, Wine, Top, new Vector2(0, -82), new Vector2(560, 80));
            var actions = new List<(string text, UnityEngine.Events.UnityAction act)>
            {
                (T("重新開始", "Restart", "やり直す"), game.Restart),
                (T("回主畫面", "Home", "タイトルへ"), game.GoHome),
            };
            if (web) actions.Add((T("返回網頁", "Back to Website", "サイトに戻る"), Platform.ExitToWebsite));
            MainButton(pauseCard, T("繼續遊戲", "Resume", "つづける"), Top, new Vector2(0, -188.4f), new Vector2(480, 96), 34.5f, game.Resume);
            for (int i = 0; i < actions.Count; i++)
                SubButton(pauseCard, actions[i].text, Top, new Vector2(0, -300.9f - i * 108), new Vector2(480, 87), 33, actions[i].act);
            SwitchRow(pauseCard, Bottom, new Vector2(0, 73.5f), 69, 24, 12, 0.5f, Wine);
        }

        public void ShowPause(bool on)
        {
            if (on) Show(pause); else Hide(pause, 0.12f);
        }

        // ------------------------------------------------------------------ game over

        void BuildGameOver()
        {
            gameOver = Stretch(root, "GameOver");
            goDim = Scrim(gameOver, "Dim", false, Night, (0, 0), (0.22f, 0), (0.6f, 0.5f), (1, 0.5f));   // stays clear where the couple sits
            goDimUpright = Scrim(gameOver, "DimUpright", true, Night, (0, 0.5f), (1, 0.5f));
            goDim.raycastTarget = goDimUpright.raycastTarget = true;
            bool submit = OnlineRanking.Available;
            float extra = submit ? 104 : 0;   // room for the name field
            goCard = Card(gameOver, Mid, Vector2.zero, new Vector2(1110, 824 + extra));

            SerifLabel(goCard, T("休息一下～", "Take a break~", "ひと休み～"), 60, Wine, Top, new Vector2(0, -81), new Vector2(980, 84));
            goReason = Label(goCard, "", 27, Muted, Top, new Vector2(0, -139), new Vector2(980, 46));
            var caption = Label(goCard, "SCORE", 24, GoldDeep, Top, new Vector2(0, -201), new Vector2(400, 36));
            caption.characterSpacing = 12;
            goScore = DisplayLabel(goCard, "0", 168, ScoreRed, Top, new Vector2(0, -318), new Vector2(980, 190));

            var record = T("新紀錄 NEW!", "NEW RECORD!", "ハイスコア！");
            goRecord = Rect(goCard, "Record", Top, new Vector2(378, -247), new Vector2(228, 70));
            Fill(goRecord, "Shadow", 5).Blur(12).Paint(Dark(Night, 0.35f));
            Fill(goRecord, "Bg").Foil(true);
            var rt = SerifLabel(goRecord, record, 28.5f, OnFoil, Mid, Vector2.zero, new Vector2(290, 60));
            goRecord.sizeDelta = new Vector2(TextWidth(rt) + 56, 70);
            goRecord.localEulerAngles = new Vector3(0, 0, -7);

            // four figures between two rules
            string[] names = { T("距離", "Distance", "距離"), T("收集加分", "Bonus", "ボーナス"), T("扣分", "Penalty", "マイナス"), T("最高連擊", "Best Combo", "最大コンボ") };
            Color[] tints = { Wine, Good, Bad, Wine };
            foreach (float y in new[] { -426f, -558f }) Shape(goCard, "Rule", Top, new Vector2(0, y), new Vector2(978, 2.25f)).Corner(0).Paint(C("#E6CB8A"));
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 244.5f;
                if (i > 0) Shape(goCard, "Rule", Top, new Vector2(x - 122.25f, -492), new Vector2(2.25f, 130)).Corner(0).Paint(C("#ECD9B4"));
                Label(goCard, names[i], 24, Muted, Top, new Vector2(x, -466), new Vector2(230, 36));
                goStats[i] = SerifLabel(goCard, "0", 40.5f, tints[i], Top, new Vector2(x, -514), new Vector2(230, 60));
            }
            goStage = Label(goCard, "", 27, Ink, Top, new Vector2(0, -599), new Vector2(980, 46));

            goSubmitRow = Rect(goCard, "SubmitRow", Top, new Vector2(0, -599 - extra + 6), new Vector2(980, 84));
            nameInput = InputField(goSubmitRow, new Vector2(-150, 0), new Vector2(560, 80), T("輸入你的名字", "Your name", "名前を入力"));
            submitBtn = SubButton(goSubmitRow, T("上傳成績", "Submit", "スコア送信"), Mid, new Vector2(290, 0), new Vector2(280, 80), 31.5f, OnSubmit);

            // actions
            float ay = -707 - extra;
            var again = (RectTransform)MainButton(goCard, T("再玩一次", "Play Again", "もう一度"), Top, new Vector2(0, ay), new Vector2(375, 108), 40.5f, game.Restart).transform;
            var home = (RectTransform)SubButton(goCard, T("主畫面", "Home", "タイトルへ"), Top, new Vector2(0, ay), new Vector2(228, 90), 33, game.GoHome).transform;
            if (Platform.InWebsite)
                Row(33, 0.5f, again, home, (RectTransform)SubButton(goCard, T("返回網頁", "Back to Website", "サイトに戻る"), Top, new Vector2(0, ay), new Vector2(262, 90), 33, Platform.ExitToWebsite).transform);
            else
                Row(33, 0.5f, again, home);
        }

        TMP_InputField InputField(Transform parent, Vector2 pos, Vector2 size, string placeholder)
        {
            var rt = Rect(parent, "Input", Mid, pos, size);
            var bg = Fill(rt, "Bg").Paint(Color.white).Border(2.25f, Gold).Solid();
            var area = Stretch(rt, "TextArea");
            area.offsetMin = new Vector2(36, 8); area.offsetMax = new Vector2(-36, -8);
            area.gameObject.AddComponent<RectMask2D>();
            var ph = Label(area, placeholder, 34, new Color(Muted.r, Muted.g, Muted.b, 0.6f), TextAlignmentOptions.Left, false);
            var txt = Label(area, "", 34, Ink, TextAlignmentOptions.Left, false);
            txt.enableWordWrapping = false;
            var input = rt.gameObject.AddComponent<TMP_InputField>();
            input.textViewport = area;
            input.textComponent = txt;
            input.placeholder = ph;
            input.fontAsset = Regular;
            input.characterLimit = 16;
            input.targetGraphic = bg;
            input.text = PlayerPrefs.GetString("wr_name", "");
            return input;
        }

        async void OnSubmit()
        {
            submitBtn.interactable = false;
            SetButtonText(submitBtn, T("上傳中…", "Sending…", "送信中…"));
            PlayerPrefs.SetString("wr_name", nameInput.text);
            bool ok = await game.SubmitScore(nameInput.text);
            if (!submitBtn) return;
            SetButtonText(submitBtn, ok ? T("已上傳", "Sent", "送信完了") : T("失敗，重試", "Failed, retry", "失敗・再試行"));
            submitBtn.interactable = !ok;
            if (ok) OpenRanking();
        }

        public void ShowGameOver(RunResult r)
        {
            HideHUD();
            goReason.text = r.hitBy != null ? T($"前面有「{r.hitBy}」，喘口氣再出發吧！", $"Bumped into the {r.hitBy}. Catch your breath and go again!", $"「{r.hitBy}」にぶつかっちゃった。ひと息ついて、また出発！") : "";
            goStats[0].text = r.distance + " m";
            goStats[1].text = "+" + r.plus;
            goStats[2].text = r.minus.ToString();
            goStats[3].text = r.maxCombo.ToString();
            var s = Stages.List[r.stage];
            string lapStr = r.lap > 0 ? T($"第 {r.lap + 1} 輪 · ", $"Lap {r.lap + 1} · ", $"{r.lap + 1}周目 · ") : "";
            goStage.text = T(s.index == Stages.PortStage ? $"到達：{lapStr}{s.Name}" : $"到達：{lapStr}{s.Name} {s.nameEn}", $"Reached: {lapStr}{s.nameEn}", $"到達：{lapStr}{s.Name}");
            if (Platform.IsWebGL) goStage.text += "<space=1.1em><color=#1D7A55>" + T("成績已送出！", "Score sent!", "スコアを送信しました！") + "</color>";
            goRecord.gameObject.SetActive(r.newRecord);
            goSubmitRow.gameObject.SetActive(OnlineRanking.Available);
            submitBtn.interactable = true;
            SetButtonText(submitBtn, T("上傳成績", "Submit", "スコア送信"));
            Show(gameOver);
            // count-up score
            goScore.text = "0";
            Tween(0.9f, t => goScore.text = Mathf.RoundToInt(r.score * EaseOutCubic(t)).ToString("N0"), () => { if (r.newRecord) Punch(goRecord, 0.25f, 0.4f); }, 0.25f);
        }

        public void HideGameOver() => Hide(gameOver, 0.15f);

        // ------------------------------------------------------------------ ranking

        void BuildRanking()
        {
            ranking = Stretch(root, "Ranking");
            Img(Stretch(ranking, "Dim"), White, Dark(Night, 0.66f));
            var card = Card(ranking, Mid, Vector2.zero, new Vector2(900, 850));
            SerifLabel(card, T("排行榜 RANKING", "RANKING", "ランキング"), 57, Wine, Top, new Vector2(0, -84), new Vector2(800, 84));
            for (int i = 0; i < 5; i++)
            {
                float y = -178 - i * 100;
                var rank = Rect(card, "Rank", Top, new Vector2(-336, y), new Vector2(62, 62));
                var disc = Fill(rank, "Bg");
                if (i == 0) disc.Foil(); else disc.Paint(i == 1 ? C("#D5D6DC") : i == 2 ? C("#E0B08C") : C("#F7E6CD"));
                SerifLabel(rank, (i + 1).ToString(), 34, OnFoil, Mid, Vector2.zero, new Vector2(60, 60));
                var n = Label(card, "-", 34, Ink, Top, new Vector2(-60, y), new Vector2(440, 70), TextAlignmentOptions.Left, false);
                var s = SerifLabel(card, "-", 40.5f, ScoreRed, Top, new Vector2(256, y), new Vector2(230, 70), TextAlignmentOptions.Right);
                Shape(card, "Rule", Top, new Vector2(0, y - 50), new Vector2(740, 2.25f)).Corner(0).Paint(C("#ECD9B4"));
                rankRows.Add(new[] { n, s });
            }
            rankStatus = Label(card, "", 27, Muted, Bottom, new Vector2(0, 164), new Vector2(800, 50), TextAlignmentOptions.Center, false);
            MainButton(card, T("返回", "Back", "とじる"), Bottom, new Vector2(0, 88), new Vector2(300, 90), 34.5f, () => Hide(ranking));
        }

        public async void OpenRanking()
        {
            Show(ranking);
            foreach (var r in rankRows) { r[0].text = "-"; r[1].text = "-"; }
            rankStatus.text = T("讀取中…", "Loading…", "よみこみ中…");
            var list = await OnlineRanking.Top(5);
            if (!rankStatus) return;
            if (list == null) { rankStatus.text = T("無法連線到排行榜", "Can't reach the ranking server", "ランキングにつながりません"); return; }
            rankStatus.text = list.Count == 0 ? T("還沒有紀錄，成為第一名吧！", "No scores yet — be the first!", "まだスコアがありません。1位をめざそう！") : "";
            for (int i = 0; i < list.Count && i < 5; i++)
            {
                rankRows[i][0].text = list[i].Key;
                rankRows[i][1].text = ((int)list[i].Value).ToString("N0");
            }
        }

        // ------------------------------------------------------------------ how to play

        void BuildHowTo()
        {
            howTo = Stretch(root, "HowTo");
            Img(Stretch(howTo, "Dim"), White, Dark(Night, 0.66f));
            howCard = Card(howTo, Mid, Vector2.zero, new Vector2(1740, 1002));
            howTitle = SerifLabel(howCard, T("玩法說明", "How to Play", "遊び方"), 57, Wine, Top, new Vector2(0, -70), new Vector2(800, 80));
            howIntro = Label(howCard, T("跳躍：點擊畫面 / 空白鍵 / ↑（按住更高・空中再點一次＝二段跳）　·　滑行：往下滑 / ↓（空中＝急降，第 2 輪起出現要滑行的障礙）\n香港 → 台北 → 名古屋 → 金門 → 婚禮會場，之後四個城市無限循環、越跑越快！", "Jump: tap / Space / ↑ (hold = higher, tap again in the air = double jump)  ·  Slide: swipe down / ↓ (in the air = drop; slide-under obstacles appear from lap 2)\nHong Kong → Taipei → Nagoya → Kinmen → Wedding, then the 4 cities loop forever, faster and faster!", "ジャンプ：タップ / スペース / ↑（長押しで高く・空中でもう一度＝2段ジャンプ）　·　スライド：下スワイプ / ↓（空中＝急降下、スライドが必要な障害物は2周目から）\n香港 → 台北 → 名古屋 → 金門 → 結婚式場、そのあとは4都市を無限ループ、どんどん速くなる！"), 24, Ink,
                Top, new Vector2(0, -149), new Vector2(1640, 84));
            howIntro.lineSpacing = 18;

            ModelId[] good = { ModelId.Heart, ModelId.Ring, ModelId.RedPacket, ModelId.PineappleBun, ModelId.BubbleTea, ModelId.GongCandy, ModelId.EbiFry, ModelId.MisoKatsu, ModelId.Rose, ModelId.WeddingCookie, ModelId.SweetTea, ModelId.Shield };
            ModelId[] bad = { ModelId.AlarmClock, ModelId.Briefcase, ModelId.RainCloud };
            ModelId[] obs = { ModelId.Cone, ModelId.GiftStack2, ModelId.LiquorJar, ModelId.Suitcase, ModelId.ChampagneTower, ModelId.OverheadBanner, ModelId.OverheadFirecracker, ModelId.OverheadBaxian, ModelId.SumoPig, ModelId.ScooterRider };

            howGood = Rect(howCard, "Good", TopLeft, Vector2.zero, new Vector2(699, 593), TopLeft);
            howBad = Rect(howCard, "Bad", TopLeft, Vector2.zero, new Vector2(873, 553), TopLeft);
            Section(howGood, 0, T("加分道具", "Bonus items", "プラスアイテム"), Good, good, 2, 90, 69, 25.5f);
            Section(howBad, 0, T("扣分道具（不會結束）", "Minus items (keep running)", "マイナスアイテム（セーフ）"), Bad, bad, 3, 78, 60, 22.5f);
            Section(howBad, -148.5f, T("障礙物（撞到就 Game Over）", "Obstacles (Game Over)", "障害物（ぶつかるとアウト）"), Wine, obs, 2, 70.5f, 60, 25.5f);

            howFoot = Label(howCard, T("連續收集加分道具可觸發連擊加倍：3連擊 ×1.5、6連擊 ×2、10連擊 ×3　·　囍字護盾可擋下一次障礙物", "Collect bonus items in a row for a combo: 3 = ×1.5, 6 = ×2, 10 = ×3  ·  The 囍 shield blocks one obstacle", "プラスアイテムを連続で取るとコンボ：3連 ×1.5、6連 ×2、10連 ×3　·　「囍」シールドは障害物を1回ガード"), 24, Muted,
                Bottom, new Vector2(0, 157), new Vector2(1640, 50));
            howIntroText = howIntro.text; howFootText = howFoot.text;
            MainButton(howCard, T("知道了！", "Got it!", "OK！"), Bottom, new Vector2(0, 81), new Vector2(360, 84), 34.5f, () => Hide(howTo));
        }

        /// <summary>Underlined heading and a grid of icon, name and what it does.</summary>
        void Section(RectTransform parent, float y, string header, Color color, ModelId[] ids, int columns, float rowH, float icon, float font)
        {
            const float gap = 24;
            float width = parent.sizeDelta.x, cell = (width - gap * (columns - 1)) / columns;
            SerifLabel(parent, header, 28.5f, color, TopLeft, new Vector2(width / 2, y - 16), new Vector2(width, 40), TextAlignmentOptions.Left);
            Shape(parent, "Rule", TopLeft, new Vector2(width / 2, y - 42), new Vector2(width, 3)).Corner(0).Paint(color);
            for (int i = 0; i < ids.Length; i++)
            {
                var def = ItemDef.Get(ids[i]);
                var row = Rect(parent, "Row", TopLeft, new Vector2((i % columns) * (cell + gap), y - 52.5f - (i / columns) * rowH), new Vector2(cell, rowH), TopLeft);
                var raw = Rect(row, "Icon", LeftMid, new Vector2(icon / 2, 0), new Vector2(icon, icon)).gameObject.AddComponent<RawImage>();
                raw.texture = IconStudio.Get(ids[i]);
                raw.raycastTarget = false;
                string pts = def.kind == ItemKind.Shield ? T("擋1次", "Blocks 1", "1回ガード") : def.kind != ItemKind.Obstacle ? (def.points > 0 ? "+" + def.points : def.points.ToString())
                    : def.overhead ? T("要滑行", "Slide", "スライド") : def.charge > 0 ? T("會衝過來", "Charges!", "突進！") : def.tall ? T("要跳高", "Jump high", "高くジャンプ") : "";
                float right = 0;
                if (pts.Length > 0)
                {
                    var p = Label(row, pts, 25.5f, color, RightMid, new Vector2(-85, 0), new Vector2(170, rowH), TextAlignmentOptions.Right);
                    right = Mathf.Min(170, TextWidth(p)) + 10;
                }
                float left = icon + (icon > 65 ? 15 : 10.5f), room = cell - left - right;
                var name = Label(row, def.Name, font, Ink, LeftMid, new Vector2(left + room / 2, 0), new Vector2(room, rowH), TextAlignmentOptions.Left, false);
                float fit = room / TextWidth(name);
                if (fit > 0.88f) name.enableWordWrapping = false;            // nearly fits: a touch smaller beats a second line
                else name.text = def.Name.Replace("（", "\n（");              // otherwise break in front of the remark
            }
        }

        string howIntroText, howFootText;

        /// <summary>The sentences one below the other. One that is a little too wide makes the text smaller; a longer one breaks after the comma nearest its middle.</summary>
        static string Stacked(TextMeshProUGUI label, string text, float width, float size)
        {
            var lines = text.Replace("　·　", "\n").Replace("  ·  ", "\n").Split('\n');
            label.enableAutoSizing = false; label.fontSize = size;
            for (int i = 0; i < lines.Length; i++)
            {
                string s = lines[i];
                if (label.GetPreferredValues(s, 9999, 9999).x * 0.9f < width) continue;
                int at = -1;
                for (int j = 1; j < s.Length - 1; j++)
                    if ("，、,".IndexOf(s[j]) >= 0 && (at < 0 || Mathf.Abs(2 * j - s.Length) < Mathf.Abs(2 * at - s.Length))) at = j;
                if (at > 0) lines[i] = s.Substring(0, at + 1) + "\n" + s.Substring(at + 1).TrimStart();
            }
            label.enableAutoSizing = true;
            return string.Join("\n", lines);
        }

        /// <summary>Two columns; on an upright screen they stand one above the other, and so do the sentences.</summary>
        void LayoutHowTo(Vector2 canvas, bool upright)
        {
            howIntro.enableWordWrapping = howFoot.enableWordWrapping = !upright;
            howIntro.text = upright ? Stacked(howIntro, howIntroText, 1020, 28) : howIntroText;
            howFoot.text = upright ? Stacked(howFoot, howFootText, 1020, 24) : howFootText;
            if (upright)
            {
                float gs = 1020f / 699f, bs = 1020f / 873f;
                howIntro.rectTransform.sizeDelta = new Vector2(1020, 230);
                howIntro.rectTransform.anchoredPosition = new Vector2(0, -240);
                howIntro.fontSizeMax = 28;
                howGood.localScale = Vector3.one * gs; howBad.localScale = Vector3.one * bs;
                howGood.anchoredPosition = new Vector2(50, -390);
                howBad.anchoredPosition = new Vector2(50, -390 - 593 * gs - 30);
                howFoot.rectTransform.sizeDelta = new Vector2(1020, 90);
                howFoot.rectTransform.anchoredPosition = new Vector2(0, 190);
                howCard.sizeDelta = new Vector2(1120, 390 + 593 * gs + 30 + 553 * bs + 260);
            }
            else
            {
                howIntro.rectTransform.sizeDelta = new Vector2(1640, 84);
                howIntro.rectTransform.anchoredPosition = new Vector2(0, -149);
                howIntro.fontSizeMax = 24;
                howGood.localScale = howBad.localScale = Vector3.one;
                howGood.anchoredPosition = new Vector2(60, -205);
                howBad.anchoredPosition = new Vector2(807, -205);
                howFoot.rectTransform.sizeDelta = new Vector2(1640, 50);
                howFoot.rectTransform.anchoredPosition = new Vector2(0, 157);
                howCard.sizeDelta = new Vector2(1740, 1002);
            }
            Contain(howCard, canvas);
        }

        public void OpenHowTo() => Show(howTo);

        public void CloseModals()
        {
            Hide(howTo, 0.1f);
            Hide(ranking, 0.1f);
        }

        static Color C(string hex) => Stages.C(hex);
    }

    /// <summary>Renders each 3D model once into a small transparent texture for the UI legend.</summary>
    public static class IconStudio
    {
        static readonly Dictionary<ModelId, RenderTexture> cache = new Dictionary<ModelId, RenderTexture>();
        static Camera cam;
        const int Layer = 31;

        public static Texture Get(ModelId id)
        {
            if (cache.TryGetValue(id, out var rt) && rt != null) return rt;
            if (cam == null)
            {
                var go = new GameObject("IconCamera");
                Object.DontDestroyOnLoad(go);
                cam = go.AddComponent<Camera>();
                cam.enabled = false;
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0, 0, 0, 0);
                cam.cullingMask = 1 << Layer;
                cam.nearClipPlane = 0.1f; cam.farClipPlane = 50f;
            }
            var holder = new GameObject("IconModel").transform;
            holder.position = new Vector3(0, -1000, 0);
            var model = ModelFactory.Spawn(id, holder);
            model.transform.localRotation = Quaternion.Euler(0, -20, 0);
            ModelFactory.SetLayer(holder.gameObject, Layer);

            var bounds = new Bounds(holder.position, Vector3.zero);
            bool first = true;
            foreach (var r in holder.GetComponentsInChildren<Renderer>())
            {
                if (SoftLight.IsGlow(r)) { r.enabled = false; continue; }
                if (first) { bounds = r.bounds; first = false; } else bounds.Encapsulate(r.bounds);
            }
            cam.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x) * 1.12f + 0.02f;
            cam.transform.position = bounds.center + new Vector3(0, 0, -10);
            cam.transform.rotation = Quaternion.identity;

            rt = new RenderTexture(160, 160, 16, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "Icon_" + id };
            cam.targetTexture = rt;
            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;
            cam.Render();
            RenderSettings.fog = fog;
            cam.targetTexture = null;
            Object.DestroyImmediate(holder.gameObject);
            cache[id] = rt;
            return rt;
        }
    }
}
