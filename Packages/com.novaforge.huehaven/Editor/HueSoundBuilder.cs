using System;
using System.Collections.Generic;
using System.IO;
using NovaForge.HueHaven.Unity;
using NovaForge.Unity.Audio;
using UnityEditor;
using UnityEngine;

namespace NovaForge.HueHaven.Editor
{
    /// <summary>
    /// Synthesizes Hue Haven's sounds (soft glass and liquid tones) and its ambient music loop into WAV files and the
    /// AudioLibrary asset. Generated from code: reproducible and license-free.
    /// </summary>
    public static class HueSoundBuilder
    {
        public const string Folder = "Packages/com.novaforge.huehaven/Runtime/Audio";
        public const string LibraryPath = Folder + "/HueAudio.asset";
        private const int Rate = 44100;
        private const int MusicRate = 22050;

        [MenuItem("NOVAFORGE/Hue Haven/Regenerate Sounds", priority = 20)]
        public static void Build()
        {
            Directory.CreateDirectory(Folder);
            var sfx = new List<(string id, float[] data, float volume, float pitchVariance)>
            {
                (SoundIds.ButtonClick, Click(), 0.4f, 0.05f),
                (SoundIds.PopupOpen, PopupOpen(), 0.35f, 0f),
                (HueSounds.Select, Tap(), 0.45f, 0.08f),
                (HueSounds.Pour, Pour(), 0.55f, 0.08f),
                (HueSounds.Complete, Complete(), 0.55f, 0.03f),
                (HueSounds.Reject, Reject(), 0.4f, 0.05f),
                (HueSounds.Restore, Restore(), 0.6f, 0f),
                (SoundIds.RewardCollect, Coin(), 0.45f, 0.03f),
                (SoundIds.Win, Win(), 0.55f, 0f),
                (SoundIds.Lose, Lose(), 0.45f, 0f),
            };
            foreach (var s in sfx) WriteWav($"{Folder}/{s.id}.wav", s.data, Rate);
            WriteWav($"{Folder}/{HueSounds.Music}.wav", Music(), MusicRate);
            AssetDatabase.Refresh();

            foreach (var s in sfx) Configure($"{Folder}/{s.id}.wav", false);
            Configure($"{Folder}/{HueSounds.Music}.wav", true);

            var lib = AssetDatabase.LoadAssetAtPath<AudioLibrary>(LibraryPath);
            if (lib == null)
            {
                lib = ScriptableObject.CreateInstance<AudioLibrary>();
                AssetDatabase.CreateAsset(lib, LibraryPath);
            }
            lib.sounds.Clear();
            foreach (var s in sfx)
                lib.sounds.Add(new SoundEntry
                {
                    id = s.id,
                    clips = new[] { AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{s.id}.wav") },
                    volume = s.volume,
                    pitchVariance = s.pitchVariance,
                    cooldown = 0.04f,
                });
            lib.music.Clear();
            lib.music.Add(new MusicEntry
            {
                id = HueSounds.Music,
                clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{HueSounds.Music}.wav"),
                volume = 0.4f,
            });
            EditorUtility.SetDirty(lib);
            AssetDatabase.SaveAssets();
            Debug.Log($"[HueHaven] {sfx.Count} sounds + music written to {Folder}");
        }

        public static AudioLibrary LoadLibrary() => AssetDatabase.LoadAssetAtPath<AudioLibrary>(LibraryPath);

        private static void Configure(string path, bool music)
        {
            if (!(AssetImporter.GetAtPath(path) is AudioImporter imp)) return;
            imp.forceToMono = true;
            imp.loadInBackground = music;
            var settings = imp.defaultSampleSettings;
            settings.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = music ? 0.5f : 0.7f;
            settings.preloadAudioData = !music;
            imp.defaultSampleSettings = settings;
            imp.SaveAndReimport();
        }

        // ------------------------------------------------------------------ sound designs

        private static float[] Click() => Render(0.04f, (t, T) => Bell(t, 2400f, 0.012f) * 0.6f);

        private static float[] PopupOpen() => Render(0.18f, (t, T) => Bell(t, 880f, 0.07f) * 0.5f + Bell(t - 0.05f, 1318.5f, 0.06f) * 0.35f);

        /// <summary>Picking a tube up: a light tap on glass.</summary>
        private static float[] Tap() => Render(0.22f, (t, T) => Bell(t, 1975.5f, 0.05f) * 0.7f + Bell(t, 2960f, 0.03f) * 0.3f);

        /// <summary>Pouring: soft filtered noise with a few rising bubbles.</summary>
        private static float[] Pour()
        {
            var rnd = new System.Random(11);
            float lp = 0f, lp2 = 0f;
            var bubbles = new List<(float at, float f)>();
            for (int i = 0; i < 7; i++) bubbles.Add((0.04f + (float)rnd.NextDouble() * 0.34f, 500f + (float)rnd.NextDouble() * 500f));
            return Render(0.48f, (t, T) =>
            {
                float noise = (float)(rnd.NextDouble() * 2 - 1);
                lp += (noise - lp) * 0.12f;
                lp2 += (lp - lp2) * 0.2f;
                float env = Mathf.Clamp01(t / 0.04f) * Mathf.Clamp01((T - t) / 0.12f);
                float v = lp2 * env * 1.6f;
                foreach (var (at, f) in bubbles)
                {
                    float k = t - at;
                    if (k < 0f || k > 0.06f) continue;
                    double ph = 2 * Math.PI * (f * k + 2600f * k * k);
                    v += (float)Math.Sin(ph) * Mathf.Exp(-k / 0.015f) * 0.35f;
                }
                return v;
            });
        }

        /// <summary>A tube is complete: two soft glass chimes.</summary>
        private static float[] Complete() => Render(0.9f, (t, T) =>
            Bell(t, 1046.5f, 0.3f) * 0.55f + Bell(t - 0.09f, 1568f, 0.35f) * 0.45f + Bell(t - 0.09f, 2093f, 0.2f) * 0.15f);

        private static float[] Reject() => Render(0.14f, (t, T) =>
            (Sin(Sweep(t, 220f, 160f, 0.1f)) * 0.8f) * Decay(t, 0.04f) * Attack(t, 0.003f));

        /// <summary>Restoring a stage: a shimmering rising arpeggio.</summary>
        private static float[] Restore()
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 987.77f, 1174.66f, 1567.98f };
            return Render(1.6f, (t, T) =>
            {
                float v = 0f;
                for (int i = 0; i < notes.Length; i++) v += Bell(t - i * 0.08f, notes[i], 0.5f) * 0.4f;
                return v;
            });
        }

        private static float[] Coin() => Render(0.42f, (t, T) =>
            Bell(t, 1318.5f, 0.09f) * 0.7f + (t > 0.07f ? Bell(t - 0.07f, 1760f, 0.16f) : 0f));

        private static float[] Win()
        {
            // Gentle Cmaj7 arpeggio settling on a chord.
            float[] notes = { 523.25f, 659.25f, 783.99f, 987.77f };
            return Render(1.8f, (t, T) =>
            {
                float v = 0f;
                for (int i = 0; i < notes.Length; i++) v += Bell(t - i * 0.12f, notes[i], 0.6f) * 0.45f;
                if (t >= 0.5f)
                {
                    float k = t - 0.5f;
                    v += (Bell(k, 1046.5f, 0.8f) + Bell(k, 783.99f, 0.8f) * 0.5f) * 0.4f;
                }
                return v;
            });
        }

        private static float[] Lose()
        {
            float[] notes = { 440f, 349.23f, 293.66f };
            return Render(1.1f, (t, T) =>
            {
                float v = 0f;
                for (int i = 0; i < notes.Length; i++)
                {
                    float start = i * 0.18f;
                    if (t < start) continue;
                    float k = t - start;
                    v += Soft(k, notes[i]) * Attack(k, 0.02f) * Decay(k, i == notes.Length - 1 ? 0.4f : 0.16f) * 0.5f;
                }
                return v;
            });
        }

        /// <summary>
        /// Calm 8-bar ambient loop (Fmaj7 - Cmaj7 - Am7 - G6) at 72 bpm: warm pad, sparse glassy notes, soft bass.
        /// Wraps around so the loop is seamless.
        /// </summary>
        private static float[] Music()
        {
            const float bpm = 72f;
            float beat = 60f / bpm, bar = beat * 4;
            int bars = 8;
            int n = Mathf.RoundToInt(bar * bars * MusicRate);
            var buf = new float[n];
            float[][] chords =
            {
                new[] { 174.61f, 220.00f, 261.63f, 329.63f }, // Fmaj7
                new[] { 130.81f, 164.81f, 196.00f, 246.94f }, // Cmaj7
                new[] { 220.00f, 261.63f, 329.63f, 392.00f }, // Am7
                new[] { 196.00f, 246.94f, 293.66f, 329.63f }, // G6
            };
            int[][] melody = { new[] { 3, 2 }, new[] { 2, 3, 1 }, new[] { 3, 1 }, new[] { 2, 0, 3 } };
            for (int b = 0; b < bars; b++)
            {
                var chord = chords[b % 4];
                float barStart = b * bar;
                Add(buf, barStart, bar * 1.5f, k =>
                {
                    float env = Mathf.Clamp01(k / 1.2f) * Mathf.Exp(-Mathf.Max(0f, k - bar * 0.8f) * 2f);
                    float v = 0f;
                    foreach (var f in chord) v += Mathf.Sin(2 * Mathf.PI * f * k) * (1f + 0.002f * Mathf.Sin(2 * Mathf.PI * 0.3f * k)) + 0.1f * Mathf.Sin(4 * Mathf.PI * f * k);
                    return v * env * 0.045f;
                });
                var line = melody[(b + b / 4) % 4];
                for (int e = 0; e < line.Length; e++)
                {
                    float f = chord[line[e]] * 4f;
                    Add(buf, barStart + e * beat * 1.5f + beat * 0.5f, 2.2f, k => Bell(k, f, 0.6f) * 0.05f);
                }
                float bass = chord[0] / 2f;
                Add(buf, barStart, bar, k => Soft(k, bass) * Attack(k, 0.05f) * Decay(k, 1.2f) * 0.12f);
            }
            Normalize(buf, 0.55f);
            return buf;
        }

        // ------------------------------------------------------------------ synthesis helpers

        private static float[] Render(float seconds, Func<float, float, float> sample)
        {
            _phases.Clear();
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = sample(i / (float)Rate, seconds);
            // 3 ms fade-out so no clip ends with a click.
            int fade = Mathf.Min(n, Rate * 3 / 1000);
            for (int i = 0; i < fade; i++) data[n - 1 - i] *= i / (float)fade;
            Normalize(data, 0.89f);
            return data;
        }

        private static void Add(float[] buf, float start, float length, Func<float, float> sample)
        {
            int s = Mathf.RoundToInt(start * MusicRate), len = Mathf.RoundToInt(length * MusicRate);
            for (int i = 0; i < len; i++) buf[(s + i) % buf.Length] += sample(i / (float)MusicRate);
        }

        private static readonly Dictionary<string, double> _phases = new Dictionary<string, double>();

        /// <summary>Integrated phase for a frequency that changes over time (avoids the chirp artefact of sin(2πf(t)t)).</summary>
        private static double Phase(string key, float t, double freq)
        {
            _phases.TryGetValue(key, out var p);
            p += 2 * Math.PI * freq / Rate;
            _phases[key] = p;
            return p;
        }

        /// <summary>Phase of an exponential sweep from f0 to f1 over duration d (held at f1 after), computed analytically.</summary>
        private static double Sweep(float t, float f0, float f1, float d)
        {
            double k = Math.Log(f1 / f0) / d;
            if (t <= d) return 2 * Math.PI * f0 * (Math.Exp(k * t) - 1) / k;
            double atEnd = 2 * Math.PI * f0 * (Math.Exp(k * d) - 1) / k;
            return atEnd + 2 * Math.PI * f1 * (t - d);
        }

        private static float Sin(double phase) => (float)Math.Sin(phase);
        private static float Attack(float t, float a) => a <= 0f ? 1f : Mathf.Clamp01(t / a);
        private static float Decay(float t, float tau) => Mathf.Exp(-t / tau);

        /// <summary>Bell-like tone: fundamental plus quickly decaying upper partials.</summary>
        private static float Bell(float t, float f, float tau)
        {
            if (t < 0f) return 0f;
            float w = 2 * Mathf.PI * f * t;
            return (Mathf.Sin(w) + 0.35f * Mathf.Sin(2 * w) * Mathf.Exp(-t / (tau * 0.4f)) + 0.12f * Mathf.Sin(3.01f * w) * Mathf.Exp(-t / (tau * 0.25f)))
                   * Mathf.Exp(-t / tau) * Mathf.Clamp01(t / 0.003f);
        }

        /// <summary>Soft rounded tone (sine with a touch of the 2nd and 3rd harmonics).</summary>
        private static float Soft(float t, float f)
        {
            float w = 2 * Mathf.PI * f * t;
            return Mathf.Sin(w) + 0.2f * Mathf.Sin(2 * w) + 0.08f * Mathf.Sin(3 * w);
        }

        private static void Normalize(float[] data, float peak)
        {
            float max = 0f;
            foreach (var v in data) max = Mathf.Max(max, Mathf.Abs(v));
            if (max <= 0f) return;
            float k = peak / max;
            for (int i = 0; i < data.Length; i++) data[i] *= k;
        }

        private static void WriteWav(string path, float[] samples, int rate)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var w = new BinaryWriter(fs);
            int bytes = samples.Length * 2;
            w.Write(new[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
            w.Write(36 + bytes);
            w.Write(new[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E', (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
            w.Write(16);
            w.Write((short)1); // PCM
            w.Write((short)1); // mono
            w.Write(rate);
            w.Write(rate * 2);
            w.Write((short)2);
            w.Write((short)16);
            w.Write(new[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
            w.Write(bytes);
            foreach (var s in samples) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(s * 32767f), -32768, 32767));
        }
    }
}
