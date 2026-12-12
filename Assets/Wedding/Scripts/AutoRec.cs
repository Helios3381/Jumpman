using System.Collections;
using System.IO;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>
    /// Promo recording: launch the player with "-autorec &lt;folder&gt;" (plus optional "-lang en|ja|zh" and
    /// "-couple Groom|Bride") and it plays a scripted run on autopilot, saving every frame as a JPEG at a fixed
    /// 30 fps of game time, one sub-folder per clip, then quits. Does nothing in normal runs.
    /// </summary>
    public class AutoRec : MonoBehaviour
    {
        const int Fps = 30;
        string dir;

        IEnumerator Start()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-autorec");
            dir = i >= 0 && i + 1 < args.Length ? args[i + 1] : Application.persistentDataPath;
            Directory.CreateDirectory(dir);
            var game = GetComponent<WeddingGame>();
            WeddingGame.HasReachedWedding = false;
            int li = System.Array.IndexOf(args, "-lang");
            if (li >= 0 && li + 1 < args.Length)
            {
                var target = args[li + 1] == "en" ? Lang.En : args[li + 1] == "ja" ? Lang.Ja : Lang.Zh;
                yield return null;
                while (Loc.Current != target) game.ChangeLanguage();
            }

            // Unity's own splash is drawn over the first seconds of the player: start once it is gone
            while (!UnityEngine.Rendering.SplashScreen.isFinished) yield return null;

            // Game time advances exactly one frame per rendered frame, however long the capture takes
            Time.captureDeltaTime = 1f / Fps;
            // The studio logo intro opens the video, as it opens the game (its sound is added when the clips are joined)
            IntroSplash.Play(null);
            SaveWav(SfxBank.Logo, Path.Combine(dir, "logo.wav"));
            yield return Rec("00_logo", 2.7f);
            yield return new WaitForSeconds(0.3f);
            yield return Rec("01_title", 2.5f);

            game.autoPilot = true;
            game.debugInvincible = true;
            game.StartRun();
            while (!game.IsPlaying) yield return null;
            yield return new WaitForSeconds(1.0f);
            game.DebugGiveShield();
            yield return Rec("02_hongkong", 6f);

            game.DebugJumpTo(Stages.List[1].startDistance + 2);
            yield return Rec("03_taipei", 6f);

            game.DebugJumpTo(Stages.List[2].startDistance + 2);
            yield return Rec("04_nagoya", 6f);

            // the proposal at the Port of Nagoya (first lap only)
            game.DebugJumpTo(WeddingGame.ProposeAt - 47f);
            yield return new WaitForSeconds(0.5f);
            yield return Rec("05_proposal", 8.5f);

            game.DebugJumpTo(Stages.List[4].startDistance + 2);
            yield return Rec("06_kinmen", 6f);

            // the engagement (文定): she serves him sweet tea; recorded before the finale so it plays in story order
            game.DebugJumpTo(WeddingGame.EngageAt - 47f);
            yield return Rec("07_engagement", 8f);

            // wedding finale: slow-down, hug, kiss and the guests
            game.DebugJumpTo(Stages.FirstLapLength - 45);
            yield return Rec("08_finale", 9f);

            Time.captureDeltaTime = 0;
            Application.Quit();
        }

        /// <summary>Writes a clip as 16-bit PCM WAV so the logo sound can be laid under the video.</summary>
        static void SaveWav(AudioClip clip, string path)
        {
            var data = new float[clip.samples * clip.channels];
            clip.GetData(data, 0);
            using var w = new BinaryWriter(File.Create(path));
            int bytes = data.Length * 2;
            w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes);
            w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16);
            w.Write((short)1); w.Write((short)clip.channels); w.Write(clip.frequency);
            w.Write(clip.frequency * clip.channels * 2); w.Write((short)(clip.channels * 2)); w.Write((short)16);
            w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(bytes);
            foreach (var v in data) w.Write((short)(Mathf.Clamp(v, -1f, 1f) * short.MaxValue));
        }

        IEnumerator Rec(string clip, float seconds)
        {
            string sub = Path.Combine(dir, clip);
            Directory.CreateDirectory(sub);
            int n = Mathf.RoundToInt(seconds * Fps);
            for (int f = 0; f < n; f++)
            {
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(sub, $"{f:D4}.jpg"), tex.EncodeToJPG(92));
                Destroy(tex);
            }
            Debug.Log($"[AutoRec] {sub} ({n} frames)");
        }
    }
}
