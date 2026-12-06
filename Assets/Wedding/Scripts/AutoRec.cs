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

            // Game time advances exactly one frame per rendered frame, however long the capture takes
            Time.captureDeltaTime = 1f / Fps;
            yield return new WaitForSeconds(1.5f);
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

            // the proposal at the Port of Nagoya (first lap only)
            game.DebugJumpTo(WeddingGame.ProposeAt - 47f);
            yield return new WaitForSeconds(0.5f);
            yield return Rec("04_proposal", 8.5f);

            game.DebugJumpTo(Stages.List[4].startDistance + 2);
            yield return Rec("05_kinmen", 6f);

            // the engagement (文定): she serves him sweet tea; recorded before the finale so it plays in story order
            game.DebugJumpTo(WeddingGame.EngageAt - 47f);
            yield return Rec("06_engagement", 8f);

            // wedding finale: slow-down, hug, kiss and the guests
            game.DebugJumpTo(Stages.FirstLapLength - 45);
            yield return Rec("07_finale", 9f);

            Time.captureDeltaTime = 0;
            Application.Quit();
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
