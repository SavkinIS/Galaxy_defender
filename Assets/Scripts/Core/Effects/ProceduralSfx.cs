using UnityEngine;

namespace Core.Effects
{
    /// <summary>
    /// Builds the shot and explosion sounds in code, so the project needs no audio assets.
    /// Clips are generated once and reused for every shot.
    /// </summary>
    public static class ProceduralSfx
    {
        private const int SampleRate = 44100;

        public static AudioClip CreateShotClip()
        {
            const float duration = 0.2f;

            var samples = new float[Mathf.CeilToInt(SampleRate * duration)];
            var random = new System.Random(1337);
            var phase = 0f;

            for (var index = 0; index < samples.Length; index++)
            {
                var time = index / (float)SampleRate;
                var progress = time / duration;

                var frequency = Mathf.Lerp(1600f, 180f, Mathf.Pow(progress, 0.45f));
                phase += 2f * Mathf.PI * frequency / SampleRate;

                var sine = Mathf.Sin(phase);
                var tone = sine * 0.7f + Mathf.Sign(sine) * 0.15f;

                var attack = Mathf.Clamp01(time / 0.004f);
                var decay = Mathf.Exp(-time * 16f);
                var crack = ((float)random.NextDouble() * 2f - 1f) * Mathf.Exp(-time * 90f) * 0.5f;

                samples[index] = (tone * attack * decay + crack) * 0.8f;
            }

            return CreateClip("Sfx_Shot", samples);
        }

        public static AudioClip CreateExplosionClip()
        {
            const float duration = 0.55f;

            var samples = new float[Mathf.CeilToInt(SampleRate * duration)];
            var random = new System.Random(4242);
            var lowPass = 0f;
            var phase = 0f;

            for (var index = 0; index < samples.Length; index++)
            {
                var time = index / (float)SampleRate;
                var progress = time / duration;
                var envelope = Mathf.Exp(-time * 7.5f);

                var white = (float)random.NextDouble() * 2f - 1f;
                lowPass += (white - lowPass) * 0.18f;

                var rumble = Mathf.Sin(phase);
                phase += 2f * Mathf.PI * Mathf.Lerp(110f, 42f, progress) / SampleRate;

                samples[index] = (lowPass * 1.1f + rumble * 0.55f) * envelope;
            }

            Normalize(samples, 0.9f);

            return CreateClip("Sfx_Explosion", samples);
        }

        private static void Normalize(float[] samples, float peak)
        {
            var max = 0f;

            for (var index = 0; index < samples.Length; index++)
                max = Mathf.Max(max, Mathf.Abs(samples[index]));

            if (max <= 0.0001f)
                return;

            var scale = peak / max;

            for (var index = 0; index < samples.Length; index++)
                samples[index] *= scale;
        }

        private static AudioClip CreateClip(string name, float[] samples)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
