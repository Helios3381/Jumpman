using UnityEngine;

namespace WeddingRun
{
    /// <summary>Small synthesized sound effects (no extra audio files needed).</summary>
    public static class SfxBank
    {
        const int Rate = 44100;

        public static AudioClip Applause, Bump, Slide, Join, Coin, Chime, Bad, Shield, ShieldBreak, Click, Hover, Beep, Go, Whoosh, Fanfare, Logo;

        public static void Build()
        {
            Coin = Notes("coin", new[] { 1318.5f, 1975.5f }, 0.07f, 0.35f, 0.5f, Wave.Bell);
            Chime = Notes("chime", new[] { 1046.5f, 1318.5f, 1568f, 2093f }, 0.07f, 0.45f, 0.45f, Wave.Bell);
            Bad = Notes("bad", new[] { 392f, 311f, 233f }, 0.09f, 0.2f, 0.35f, Wave.Square);
            Shield = Notes("shield", new[] { 784f, 988f, 1175f, 1568f }, 0.06f, 0.5f, 0.4f, Wave.Bell);
            ShieldBreak = Notes("shieldbreak", new[] { 1568f, 784f, 523f }, 0.05f, 0.3f, 0.4f, Wave.Triangle);
            Click = Notes("click", new[] { 1200f }, 0.0f, 0.06f, 0.3f, Wave.Triangle);
            Hover = Notes("hover", new[] { 1800f }, 0.0f, 0.04f, 0.12f, Wave.Sine);
            Beep = Notes("beep", new[] { 880f }, 0.0f, 0.18f, 0.35f, Wave.Triangle);
            Go = Notes("go", new[] { 1318.5f, 1760f }, 0.06f, 0.35f, 0.4f, Wave.Triangle);
            Whoosh = Noise("whoosh", 0.25f, 0.18f);
            Applause = Claps("applause", 2.6f, 0.5f);
            Bump = Sweep("bump", 520f, 180f, 0.35f, 0.45f);
            Slide = Noise("slide", 0.3f, 0.14f);
            Join = Notes("join", new[] { 784f, 988f, 1175f, 1568f, 1976f }, 0.08f, 0.6f, 0.4f, Wave.Bell);
            Fanfare = Notes("fanfare", new[] { 523.3f, 659.3f, 784f, 1046.5f, 784f, 1046.5f }, 0.11f, 0.6f, 0.4f, Wave.Triangle);
            Logo = LogoSting("logo", 0.8f);
        }

        enum Wave { Sine, Square, Triangle, Bell }

        static float Osc(Wave w, float phase)
        {
            float s = Mathf.Sin(phase);
            switch (w)
            {
                case Wave.Square: return s >= 0 ? 0.5f : -0.5f;
                case Wave.Triangle: return Mathf.Asin(s) * 0.6366f;
                case Wave.Bell: return s * 0.7f + Mathf.Sin(phase * 2.01f) * 0.2f + Mathf.Sin(phase * 3.98f) * 0.1f;
                default: return s;
            }
        }

        /// <summary>Plays notes one after another (step seconds apart), each ringing for decay seconds.</summary>
        static AudioClip Notes(string name, float[] freqs, float step, float decay, float volume, Wave wave)
        {
            float length = step * (freqs.Length - 1) + decay + 0.02f;
            int n = Mathf.CeilToInt(length * Rate);
            var data = new float[n];
            for (int k = 0; k < freqs.Length; k++)
            {
                int start = Mathf.FloorToInt(k * step * Rate);
                int len = Mathf.FloorToInt(decay * Rate);
                for (int i = 0; i < len && start + i < n; i++)
                {
                    float t = i / (float)Rate;
                    float env = Mathf.Min(1, t * 400f) * Mathf.Exp(-t * 5f / decay);
                    data[start + i] += Osc(wave, 2 * Mathf.PI * freqs[k] * t) * env * volume;
                }
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Cartoon "boing": a pitch slide with a wobble.</summary>
        static AudioClip Sweep(string name, float f0, float f1, float length, float volume)
        {
            int n = Mathf.CeilToInt(length * Rate);
            var data = new float[n];
            float ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                float f = Mathf.Lerp(f0, f1, t) * (1 + Mathf.Sin(t * 60f) * 0.06f);
                ph += 2 * Mathf.PI * f / Rate;
                data[i] = Osc(Wave.Triangle, ph) * Mathf.Min(1, t * 60f) * (1 - t) * volume;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Crowd clapping: lots of short noise bursts, fading out.</summary>
        static AudioClip Claps(string name, float length, float volume)
        {
            int n = Mathf.CeilToInt(length * Rate);
            var data = new float[n];
            var rnd = new System.Random(11);
            int claps = (int)(length * 45);
            for (int c = 0; c < claps; c++)
            {
                int start = (int)(rnd.NextDouble() * (n - Rate * 0.05f));
                float fade = 1f - start / (float)n * 0.7f;
                float amp = (0.4f + (float)rnd.NextDouble() * 0.6f) * fade;
                float prev = 0;
                for (int i = 0; i < Rate * 0.03f; i++)
                {
                    float w = (float)rnd.NextDouble() * 2 - 1;
                    float hp = w - prev; prev = w;            // crude high-pass → "clap" texture
                    data[start + i] += hp * amp * Mathf.Exp(-i / (Rate * 0.006f)) * volume * 0.5f;
                }
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip Noise(string name, float length, float volume)
        {
            int n = Mathf.CeilToInt(length * Rate);
            var data = new float[n];
            var rnd = new System.Random(3);
            float lp = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                float env = Mathf.Sin(t * Mathf.PI);
                float cut = Mathf.Lerp(0.05f, 0.35f, t);
                lp += ((float)rnd.NextDouble() * 2 - 1 - lp) * cut;
                data[i] = lp * env * volume;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // ------------------------------------------------------------------ logo sting

        /// <summary>Clip length; matches the IntroSplash timeline (fade-out ends at 2.7 s) so the sound ends with the picture.</summary>
        public const float LogoLength = 2.7f;

        /// <summary>
        /// Sound for the Helios Studios logo intro, timed to IntroSplash (t = 0 is the start of its timeline).
        /// In D major to suit the gold sun: an airy swell while the emblem flies in, a warm bloom as the sun lands,
        /// a rising harp run while the rays turn into place, glints with the light sweep, then a soft pad that fades with the logo.
        /// Kept above 140 Hz so it still sounds full on phone speakers.
        /// </summary>
        static AudioClip LogoSting(string name, float volume)
        {
            const float D4 = 293.66f, Fs4 = 369.99f, A4 = 440f, D5 = 587.33f;
            float[] harp = { D5, 739.99f, 880f, 1174.66f, 1479.98f, 1760f };
            float[] glints = { 2349.32f, 1760f, 2959.96f, 2349.32f };
            float[] pad = { D4, Fs4, A4, D5 };

            int n = Mathf.CeilToInt(LogoLength * Rate);
            var data = new float[n];
            var rnd = new System.Random(5);
            float swellLp = 0, airLp = 0, airPrev = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float v = 0;

                // Swell: noise that opens up and grows until the emblem lands (~0.6 s), then dies away
                float rise = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.02f, 0.6f, t));
                float swellEnv = t < 0.6f ? rise : Mathf.Exp(-(t - 0.6f) / 0.12f);
                float w = (float)rnd.NextDouble() * 2 - 1;
                swellLp += (w - swellLp) * Mathf.Lerp(0.01f, 0.2f, rise);
                v += swellLp * swellEnv * 0.9f;

                // Bloom: the sun lands; a soft bell on D4 over a low D3
                v += Hit(t, 0.58f, 0.7f) * (Osc(Wave.Bell, Tau * D4 * (t - 0.58f)) * 0.32f + Mathf.Sin(Tau * 146.83f * (t - 0.58f)) * 0.22f);

                // Harp run up the D major chord while the rays turn
                for (int k = 0; k < harp.Length; k++)
                {
                    float at = 0.56f + k * 0.07f;
                    float ph = Tau * harp[k] * (t - at);
                    v += Hit(t, at, 0.4f) * (Mathf.Sin(ph) + Mathf.Sin(ph * 2f) * 0.25f) * (0.12f + k * 0.012f);
                }

                // Glints with the light sweep across the wordmark
                for (int k = 0; k < glints.Length; k++)
                {
                    float at = 1.02f + k * 0.13f;
                    v += Hit(t, at, 0.3f) * Osc(Wave.Bell, Tau * glints[k] * (t - at)) * (0.09f - k * 0.012f);
                }
                // and a breath of high air under them
                float air = Mathf.Sin(Mathf.PI * Mathf.Clamp01((t - 0.95f) / 0.8f));
                airLp += (w - airLp) * 0.5f;
                v += (airLp - airPrev) * air * 0.05f;
                airPrev = airLp;

                // Pad: two slightly detuned voices per note for warmth, in after the bloom and out with the logo fade (2.2-2.7 s)
                float padEnv = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.55f, 1.2f, t)) * Mathf.SmoothStep(1, 0, Mathf.InverseLerp(2.05f, LogoLength, t));
                if (padEnv > 0)
                {
                    float vib = 1f + Mathf.Sin(Tau * 5f * t) * 0.002f;
                    float sum = 0;
                    foreach (float f in pad)
                        sum += Mathf.Sin(Tau * f * 0.9975f * vib * t) + Mathf.Sin(Tau * f * 1.0025f * t);
                    v += sum * padEnv * 0.045f;
                }

                data[i] = v;
            }

            // Even level whatever the mix above adds up to, and no click at the very end
            float peak = 0;
            foreach (float x in data) peak = Mathf.Max(peak, Mathf.Abs(x));
            float gain = peak > 0 ? volume / peak : 0;
            int tail = Rate / 100;
            for (int i = 0; i < n; i++)
                data[i] *= gain * Mathf.Min(1f, (n - 1 - i) / (float)tail);

            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        const float Tau = 2 * Mathf.PI;

        /// <summary>Struck-note envelope: 0 before <paramref name="at"/>, a 5 ms attack, then an exponential ring-out.</summary>
        static float Hit(float t, float at, float decay)
        {
            float d = t - at;
            return d < 0 ? 0 : Mathf.Min(1, d * 200f) * Mathf.Exp(-d * 3f / decay);
        }
    }
}
