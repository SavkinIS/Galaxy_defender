using System;
using UnityEngine;

namespace Galaxy.Infrastructure.Parallax
{
    [Serializable]
    public struct ParallaxSceneConfig
    {
        [SerializeField]
        [Tooltip("What moves the planes: the main camera, a scene transform, or a constant scroll.")]
        private ParallaxMotionSource _motionSource;

        [SerializeField]
        [Tooltip("World direction of the constant scroll (AutoScroll only).")]
        private Vector2 _scrollDirection;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Constant scroll speed in world units per second (AutoScroll only).")]
        private float _scrollSpeed;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Speed multiplier for every parallax layer of this scene.")]
        private float _speedMultiplier;

        public ParallaxSceneConfig(ParallaxMotionSource motionSource, Vector2 scrollDirection,
            float scrollSpeed, float speedMultiplier)
        {
            _motionSource = motionSource;
            _scrollDirection = scrollDirection;
            _scrollSpeed = Mathf.Max(0f, scrollSpeed);
            _speedMultiplier = Mathf.Max(0f, speedMultiplier);
        }

        public static ParallaxSceneConfig Default => new ParallaxSceneConfig(
            ParallaxMotionSource.AutoScroll, Vector2.down, 0.5f, 1f);

        public ParallaxMotionSource MotionSource => _motionSource;

        public Vector2 ScrollDirection => _scrollDirection.sqrMagnitude > 0.0001f
            ? _scrollDirection.normalized
            : Vector2.down;

        public float ScrollSpeed => Mathf.Max(0f, _scrollSpeed);

        public float SpeedMultiplier => _speedMultiplier > 0f ? _speedMultiplier : 1f;
    }
}
