using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

namespace WeddingRun.EditorTools
{
    /// <summary>
    /// Builds small *static* TextMeshPro font assets that contain only the characters the game actually uses
    /// (every string / char literal in Assets/Wedding/Scripts + ASCII). The dynamic CJK fonts drag the whole
    /// .TTC files (≈20 MB) into the WebGL download; these subsets are ≈1 MB and need no font file at runtime.
    /// They are regenerated automatically whenever the set of characters in the scripts changes.
    /// </summary>
    public static class FontSubsetter
    {
        const string ScriptDir = "Assets/Wedding/Scripts";
        const string OutDir = "Assets/Fonts/Subset";
        const string BoldPath = OutDir + "/MSJHBD Subset SDF.asset";
        const string JapanesePath = OutDir + "/BIZ-UDMINCHOM Subset SDF.asset";
        const string CharsetPath = OutDir + "/charset.txt";
        const string BoldSource = "Assets/Fonts/MSJHBD.TTC";
        const string JapaneseSource = "Assets/Fonts/BIZ-UDMINCHOM.TTC";

        // Same proportions as the original dynamic assets (90 pt / padding 9), a bit smaller so it all fits one atlas.
        const int PointSize = 64, Padding = 6;

        // Heavy serif of the UI (titles, buttons, names, numbers): the same face in two sizes.
        const string SerifSource = "Assets/Fonts/LoveRunSerif-Black.ttf";
        const string SerifPath = OutDir + "/LoveRunSerif Subset SDF.asset";
        const string DisplayPath = OutDir + "/LoveRunSerif Display SDF.asset";
        static readonly string[] SerifScripts = { "GameUI.cs", "WeddingData.cs", "WeddingGame.cs", "Loc.cs" };
        const int SerifSize = 48, SerifPadding = 6, DisplaySize = 144, DisplayPadding = 14;   // sizes weighed against the download (guests are on mobile data)
        const string DisplayChars = " LOVERUNG!0123456789,.-+×";                            // title, scores, countdown; anything else comes from the text font
        const string Extra = "…·、。，！？：；（）「」『』—～×→↑↓←★♥♡©・ー　";

        /// <summary>Returns (main font, Japanese fallback or null), regenerating them if needed.</summary>
        public static (TMP_FontAsset bold, TMP_FontAsset japanese) Ensure()
        {
            string chars = CollectCharacters();
            var bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldPath);
            var jp = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(JapanesePath);
            bool upToDate = bold != null && File.Exists(CharsetPath) && File.ReadAllText(CharsetPath, Encoding.UTF8) == chars;
            if (upToDate) return (bold, jp);
            return Generate(chars);
        }

        [MenuItem("Tools/Wedding Run/Rebuild Font Subsets")]
        public static void RebuildMenu()
        {
            var (bold, _) = Generate(CollectCharacters());
            AssetDatabase.DeleteAsset(SerifPath);
            AssetDatabase.DeleteAsset(DisplayPath);
            EnsureSerif(bold);
        }

        /// <summary>
        /// The serif with every character of the UI texts, and the same face with large capitals and digits (LOVE RUN, scores).
        /// Regenerated when a UI text needs a character that is not in there yet.
        /// </summary>
        public static (TMP_FontAsset text, TMP_FontAsset display) EnsureSerif(TMP_FontAsset fallback)
        {
            var source = AssetDatabase.LoadAssetAtPath<Font>(SerifSource);
            string chars = CollectCharacters(SerifScripts);
            var text = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SerifPath);
            if (text == null || !text.HasCharacters(chars))
            {
                text = Make(source, SerifPath, chars, 2048, 1024, out string missing, SerifSize, SerifPadding);
                if (!string.IsNullOrEmpty(missing)) Debug.LogWarning("[FontSubset] not in the serif, shown in the main font: " + missing);
                CentreLine(text);
                text.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };
                Debug.Log($"[FontSubset] {chars.Length} characters → {SerifPath} ({text.atlasTextures.Length} atlas)");
            }
            var display = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DisplayPath);
            if (display == null)
            {
                display = Make(source, DisplayPath, DisplayChars, 1024, 1024, out _, DisplaySize, DisplayPadding);
                CentreLine(display);
                EvenDigits(display);
                display.fallbackFontAssetTable = new List<TMP_FontAsset> { text };
                Debug.Log($"[FontSubset] {DisplayChars.Length} large characters → {DisplayPath} ({display.atlasTextures.Length} atlas)");
            }
            EditorUtility.SetDirty(text);
            EditorUtility.SetDirty(display);
            AssetDatabase.SaveAssets();
            return (text, display);
        }

        /// <summary>The font's line box leaves more room above the characters than below: even it out, so that text sits in the middle of a button.</summary>
        static void CentreLine(TMP_FontAsset fa)
        {
            var info = fa.faceInfo;
            info.ascentLine = 2 * 0.38f * info.pointSize - info.descentLine;   // 0.38 em = middle of a CJK character
            fa.faceInfo = info;
        }

        /// <summary>Every digit as wide as a zero (the font's 1 is narrower), so that a running score does not wobble.</summary>
        static void EvenDigits(TMP_FontAsset fa)
        {
            float width = fa.characterLookupTable['0'].glyph.metrics.horizontalAdvance;
            for (char c = '1'; c <= '9'; c++)
            {
                var g = fa.characterLookupTable[c].glyph;
                var m = g.metrics;
                g.metrics = new GlyphMetrics(m.width, m.height, m.horizontalBearingX + (width - m.horizontalAdvance) / 2, m.horizontalBearingY, width);
            }
        }

        static string CollectCharacters(params string[] scripts)
        {
            var set = new SortedSet<char>();
            for (char c = (char)32; c < 127; c++) set.Add(c);
            foreach (char c in Extra) set.Add(c);
            var literal = new Regex(@"""(?:[^""\\\n]|\\.)*""|'(?:[^'\\\n]|\\.)'");
            foreach (var file in Directory.GetFiles(ScriptDir, "*.cs", SearchOption.AllDirectories).Where(f => scripts.Length == 0 || scripts.Contains(Path.GetFileName(f))))
                foreach (Match m in literal.Matches(File.ReadAllText(file, Encoding.UTF8)))
                    foreach (char c in m.Value)
                        if (c > 126 && !char.IsSurrogate(c) && !char.IsControl(c)) set.Add(c);
            return new string(set.ToArray());
        }

        static (TMP_FontAsset, TMP_FontAsset) Generate(string chars)
        {
            if (!AssetDatabase.IsValidFolder(OutDir)) AssetDatabase.CreateFolder("Assets/Fonts", "Subset");

            var bold = Make(AssetDatabase.LoadAssetAtPath<Font>(BoldSource), BoldPath, chars, 2048, 2048, out string missing);
            TMP_FontAsset jp = null;
            AssetDatabase.DeleteAsset(JapanesePath);
            if (!string.IsNullOrEmpty(missing))
            {
                // characters the Chinese font lacks (Japanese-only kanji forms …) come from the Japanese font
                int size = missing.Length <= 30 ? 512 : 1024;
                jp = Make(AssetDatabase.LoadAssetAtPath<Font>(JapaneseSource), JapanesePath, missing, size, size, out string stillMissing);
                if (!string.IsNullOrEmpty(stillMissing)) Debug.LogWarning("[FontSubset] no glyph in either font: " + stillMissing);
                bold.fallbackFontAssetTable = new List<TMP_FontAsset> { jp };
                EditorUtility.SetDirty(bold);
            }

            File.WriteAllText(CharsetPath, chars, Encoding.UTF8);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(CharsetPath);
            Debug.Log($"[FontSubset] {chars.Length} characters → {BoldPath} ({bold.atlasTextures.Length} atlas)" +
                      (jp != null ? $" + {missing.Length} from {JapanesePath}" : ""));
            return (bold, jp);
        }

        static TMP_FontAsset Make(Font source, string path, string chars, int w, int h, out string missing, int pointSize = PointSize, int padding = Padding)
        {
            AssetDatabase.DeleteAsset(path);
            var fa = TMP_FontAsset.CreateFontAsset(source, pointSize, padding, GlyphRenderMode.SDFAA, w, h, AtlasPopulationMode.Dynamic, true);
            fa.name = Path.GetFileNameWithoutExtension(path);
            fa.TryAddCharacters(chars, out missing);

            AssetDatabase.CreateAsset(fa, path);
            for (int i = 0; i < fa.atlasTextures.Length; i++)
            {
                var tex = fa.atlasTextures[i];
                tex.name = fa.name + " Atlas" + (i > 0 ? " " + i : "");
                AssetDatabase.AddObjectToAsset(tex, fa);
            }
            var mat = fa.material;
            mat.name = fa.name + " Material";
            var sdf = Shader.Find("TextMeshPro/Distance Field");   // same shader as the original font assets
            if (sdf != null) mat.shader = sdf;
            AssetDatabase.AddObjectToAsset(mat, fa);

            // Static: glyphs are baked, and the source .TTC reference is dropped so it is not shipped in builds.
            fa.atlasPopulationMode = AtlasPopulationMode.Static;
            EditorUtility.SetDirty(fa);
            return fa;
        }
    }
}
