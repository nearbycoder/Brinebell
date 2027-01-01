using System;
using System.Collections.Generic;
using UnityEngine;

namespace Brinebell
{
    public sealed class Chimes : MonoBehaviour
    {
        const int Rate = 22050;
        const int BiteVoices = 4;
        const double D = 293.665, E = 329.628, Fs = 369.994, A = 440, B = 493.883;

        readonly AudioSource[] voices = new AudioSource[BiteVoices + 2];
        readonly AudioClip[,] bites = new AudioClip[3, 2];
        readonly List<AudioClip> clips = new List<AudioClip>(11);
        readonly System.Random variation = new System.Random(731);
        AudioClip buy, frenzy, ascend, win, denied;
        int nextBite, nextCue;

        void Awake()
        {
            for (int i = 0; i < voices.Length; i++)
            {
                var voice = gameObject.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.spatialBlend = 0f;
                voice.dopplerLevel = 0f;
                voices[i] = voice;
            }

            double[] roots = { D, Fs, A };
            for (int i = 0; i < roots.Length; i++)
            {
                double root = roots[i];
                var snap = Buffer(0.14);
                Tone(snap, 0, 0.13, root / 2, 0.29, 1.4);
                Crunch(snap, 2, 0.13);
                bites[i, 0] = Bake("Snap " + i, snap);

                var gulp = Buffer(0.28);
                Tone(gulp, 0, 0.15, D / 2, 0.35, 1.6);
                Crunch(gulp, 5 + i, 0.27);
                Tone(gulp, 0.037, 0.22, root, 0.33, -0.46);
                Tone(gulp, 0.085, 0.18, root * 2, 0.12);
                bites[i, 1] = Bake("Gulp " + i, gulp);
            }

            var shell = Buffer(0.38);
            Tone(shell, 0, 0.16, Fs * 2, 0.30, -0.12);
            Tone(shell, 0.065, 0.31, A * 2, 0.27);
            Tone(shell, 0.075, 0.25, D * 4, 0.13);
            buy = Bake("Shell", shell);

            var rush = Buffer(0.59);
            Crunch(rush, 10, 0.23);
            Tone(rush, 0, 0.42, D / 2, 0.39, -0.55);
            Tone(rush, 0.03, 0.23, Fs, 0.27, -0.48);
            Tone(rush, 0.07, 0.28, A, 0.24, -0.48);
            Tone(rush, 0.12, 0.46, D * 2, 0.31, -0.48);
            frenzy = Bake("Feeding rush", rush);

            var spray = Buffer(0.88);
            double[] bubbles = { D, E, Fs, A, B, D * 2, Fs * 2, A * 2 };
            for (int i = 0; i < bubbles.Length; i++)
                Tone(spray, 0.052 * i, 0.50, bubbles[i], 0.24, -0.4);
            ascend = Bake("Surface", spray);

            var bloom = Buffer(1.24);
            Tone(bloom, 0, 0.86, D, 0.30, -0.2);
            Tone(bloom, 0.04, 0.78, A, 0.26);
            Tone(bloom, 0.12, 1.10, D * 2, 0.28);
            Tone(bloom, 0.15, 0.95, Fs * 2, 0.21);
            Tone(bloom, 0.16, 0.80, A * 2, 0.17);
            Tone(bloom, 0.22, 0.90, D * 4, 0.12);
            win = Bake("Pearl bloom", bloom);

            var thud = Buffer(0.29);
            Tone(thud, 0, 0.12, A / 2, 0.30, 0.5);
            Tone(thud, 0.09, 0.19, D / 2, 0.36, 0.65);
            denied = Bake("Thud", thud);
        }

        static float[] Buffer(double seconds) => new float[(int)(Rate * seconds)];

        // A short pitch bend settles onto the note as the upper partials fade.
        static void Tone(float[] data, double delay, double length, double hz,
                         double gain, double bend = 0)
        {
            int start = (int)(delay * Rate);
            int count = Math.Min((int)(length * Rate), data.Length - start);
            double phase = 0;
            double step = 2 * Math.PI * hz / Rate;
            double decay = Math.Exp(-5.0 / count);
            double glide = Math.Exp(-1.0 / (Rate * 0.018));
            double level = gain;
            for (int j = 0; j < count; j++)
            {
                double edge = Math.Min(1.0, Math.Min(j, count - 1 - j) / 55.0);
                double wave = Math.Sin(phase) + 0.18 * Math.Sin(2 * phase) * level / gain;
                data[start + j] += (float)(edge * level * wave);
                phase += step * (1 + bend);
                bend *= glide;
                level *= decay;
            }
        }

        // Stagger little filtered noise bursts like a brittle shell cracking.
        static void Crunch(float[] data, int bursts, double gain)
        {
            var noise = new System.Random(1709 + bursts);
            for (int i = 0; i < bursts; i++)
            {
                int start = 8 + i * 230 + noise.Next(90);
                double low = 0, high = 0;
                double level = gain * (1 - 0.65 * i / bursts);
                for (int j = 0; j < 360 && start + j < data.Length; j++)
                {
                    high += 0.58 * (2 * noise.NextDouble() - 1 - high);
                    low += 0.12 * (high - low);
                    data[start + j] += (float)((high - low) * level * Math.Min(1.0, j / 12.0));
                    level *= 0.984;
                }
            }
        }

        AudioClip Bake(string label, float[] data)
        {
            var clip = AudioClip.Create(label, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            clips.Add(clip);
            return clip;
        }

        public void Bite(int flavor, bool swallowed)
        {
            var clip = bites[Mathf.Clamp(flavor, 0, 2), swallowed ? 1 : 0];
            Play(nextBite, clip, 0.035);
            nextBite = (nextBite + 1) % BiteVoices;
        }

        public void Buy() => Cue(buy);
        public void Frenzy() => Cue(frenzy);
        public void Ascend() => Cue(ascend);
        public void Win() => Cue(win);
        public void Denied() => Cue(denied);

        // Reserve two voices so rapid bites never interrupt a reward.
        void Cue(AudioClip clip)
        {
            Play(BiteVoices + nextCue, clip, 0.008);
            nextCue = 1 - nextCue;
        }

        void Play(int index, AudioClip clip, double spread)
        {
            if (!clip || !isActiveAndEnabled) return;
            var voice = voices[index];
            voice.Stop();
            voice.clip = clip;
            voice.pitch = (float)(1 + spread * (2 * variation.NextDouble() - 1));
            voice.volume = 0.65f;
            voice.Play();
        }

        void OnDestroy()
        {
            foreach (var voice in voices)
            {
                if (!voice) continue;
                voice.Stop();
                voice.clip = null;
                Destroy(voice);
            }
            foreach (var clip in clips)
                if (clip) Destroy(clip);
        }
    }
}
