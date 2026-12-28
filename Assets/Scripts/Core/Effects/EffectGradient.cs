using UnityEngine;

namespace Core.Effects
{
    internal static class EffectGradient
    {
        private const float MidColorTime = 0.35f;

        private const float StartAlpha = 0.9f;

        private const float MidAlpha = 0.5f;

        private const float MidAlphaTime = 0.4f;

        public static Gradient CreateFade(Color color)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(color, MidColorTime),
                    new GradientColorKey(color, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(StartAlpha, 0f),
                    new GradientAlphaKey(MidAlpha, MidAlphaTime),
                    new GradientAlphaKey(0f, 1f)
                });
            return gradient;
        }
    }
}
