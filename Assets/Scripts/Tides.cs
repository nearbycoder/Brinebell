using System;
using UnityEngine;

namespace Brinebell
{
    public sealed class Tides : MonoBehaviour
    {
        const int Rate = 16000;
        const int Eighth = Rate * 3 / 8; // 80 BPM

        // Keep the parts running in time as the reef gives way to sky and stars.
        // Columns are wooden bars, swell and upper voices.
        static readonly float[,] Levels =
        {
            { 0.16f, 0.12f, 0.00f },
            { 0.14f, 0.10f, 0.08f },
            { 0.09f, 0.15f, 0.13f }
        };

        readonly AudioSource[] parts = new AudioSource[3];
        readonly AudioClip[] clips = new AudioClip[3];
        int current = -1;
        bool fading;

        public void PlayStage(int stage)
        {
            stage = Mathf.Clamp(stage, 0, 2);
            if (current == stage) return;
            current = stage;
            if (!isActiveAndEnabled) return;
            if (parts[0] == null) StartMusic();
            else fading = true;
        }

        void OnEnable()
        {
            if (current >= 0) StartMusic();
        }

        void StartMusic()
        {
            if (parts[0] == null)
            {
                AddPart(0, "Driftwood", Marimba());
                AddPart(1, "Undertow", Swell());
                AddPart(2, "Starlight", Shimmer());
            }

            double start = AudioSettings.dspTime + 0.05;
            foreach (AudioSource part in parts)
            {
                part.volume = 0f;
                part.PlayScheduled(start);
            }
            fading = true;
        }

        void AddPart(int index, string title, float[] samples)
        {
            AudioClip clip = AudioClip.Create(title, samples.Length, 1, Rate, false);
            clips[index] = clip;
            clip.SetData(samples, 0);
            AudioSource part = gameObject.AddComponent<AudioSource>();
            parts[index] = part;
            part.playOnAwake = false;
            part.loop = true;
            part.spatialBlend = 0f;
            part.dopplerLevel = 0f;
            part.clip = clip;
        }

        void Update()
        {
            if (!fading) return;
            fading = false;
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) * 0.08f;
            for (int i = 0; i < parts.Length; i++)
            {
                float target = Levels[current, i];
                float gain = Mathf.MoveTowards(parts[i].volume, target, step);
                parts[i].volume = gain;
                if (gain != target) fading = true;
            }
        }

        void OnDisable()
        {
            foreach (AudioSource part in parts)
                if (part != null) part.Stop();
        }

        void OnDestroy()
        {
            foreach (AudioSource part in parts)
                if (part != null) Destroy(part);
            foreach (AudioClip clip in clips)
                if (clip != null) Destroy(clip);
        }

        static double Hz(int midi)
        {
            return 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);
        }

        // A damped sine recurrence avoids per-sample trig. Wrap releases back
        // into the first bar so the seam carries the previous phrase's tails.
        static void Tone(float[] mix, int start, int length, double hz, double gain, bool struck)
        {
            double angle = 2.0 * Math.PI * hz / Rate;
            double decay = struck ? Math.Exp(-5.0 / length) : 1.0;
            double a = 2.0 * decay * Math.Cos(angle);
            double b = decay * decay;
            double previous = 0.0;
            double sample = gain * Math.Sin(angle);
            int cursor = start % mix.Length;
            int attack = struck ? Rate / 125 : length / 2;
            for (int i = 0; i < length; i++)
            {
                double t = i < attack ? (double)i / attack : (double)(length - i) / (length - attack);
                mix[cursor] += (float)(sample * t * t * (3.0 - 2.0 * t));
                if (++cursor == mix.Length) cursor = 0;
                double next = a * sample - b * previous;
                previous = sample;
                sample = next;
            }
        }

        static float[] Marimba()
        {
            // Eight bars in D major pentatonic. Zero leaves room for the answer.
            int[] notes =
            {
                62,  0, 69, 66,  0, 64,  0,  0,
                59,  0,  0, 66, 69,  0, 71,  0,
                64,  0,  0, 69,  0, 66, 64,  0,
                57,  0, 62,  0,  0,  0,  0, 64,
                66,  0, 69,  0, 74,  0,  0, 71,
                69,  0,  0, 66,  0, 62,  0,  0,
                64,  0, 71, 69,  0,  0, 66,  0,
                62,  0,  0, 64,  0,  0,  0, 57
            };
            float[] mix = new float[notes.Length * Eighth];
            for (int i = 0; i < notes.Length; i++)
            {
                if (notes[i] == 0) continue;
                int start = i * Eighth + (i % 2) * (Eighth / 12);
                double pitch = Hz(notes[i]);
                double gain = i % 8 == 0 ? 0.42 : 0.31;
                Tone(mix, start, 4 * Eighth, pitch, gain, true);
                Tone(mix, start, Eighth, pitch * 4.01, gain * 0.21, true);
                Tone(mix, start + 3 * Eighth / 2, 3 * Eighth, pitch, gain * 0.13, true);
            }
            return mix;
        }

        static float[] Swell()
        {
            int[,] chords = { { 50, 57, 66 }, { 47, 54, 62 }, { 52, 59, 66 }, { 45, 52, 62 } };
            float[] mix = new float[32 * Eighth];
            var noise = new System.Random(817);
            float wash = 0f;
            for (int bar = 0; bar < 4; bar++)
            {
                int start = bar * 8 * Eighth;
                // Begin half a bar early so each swell crests mid-bar.
                int onset = start + mix.Length - 4 * Eighth;
                for (int voice = 0; voice < 3; voice++)
                {
                    double pitch = Hz(chords[bar, voice]);
                    Tone(mix, onset, 16 * Eighth, pitch, voice == 0 ? 0.23 : 0.12, false);
                    Tone(mix, onset, 16 * Eighth, pitch * 1.003, 0.045, false);
                }

                // Filtered air rises and falls with the chord.
                for (int i = 0; i < 8 * Eighth; i++)
                {
                    wash += 0.12f * ((float)noise.NextDouble() - 0.5f - wash);
                    float t = i / (8f * Eighth);
                    mix[start + i] += wash * t * (1f - t) * 0.48f;
                }
            }
            return mix;
        }

        static float[] Shimmer()
        {
            // Six bars against eight shift the response on each repeat.
            int[] notes = { 69, 74, 71, 66, 76, 74, 69, 71, 78, 76, 74, 66 };
            float[] mix = new float[notes.Length * 4 * Eighth];
            for (int i = 0; i < notes.Length; i++)
            {
                int start = i * 4 * Eighth;
                double pitch = Hz(notes[i]);
                Tone(mix, start, 8 * Eighth, pitch, 0.14, false);
                Tone(mix, start, 8 * Eighth, pitch * 2.002, 0.036, false);
            }
            return mix;
        }
    }
}
