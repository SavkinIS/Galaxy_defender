using UnityEngine;

namespace Galaxy.Infrastructure.Parallax
{
    [CreateAssetMenu(menuName = "Galaxy/Parallax Catalog", fileName = "ParallaxCatalog")]
    public sealed class ParallaxSettingSO : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        private float _parallaxSpeed = 1f;

        [SerializeField]
        private bool _randomAfterLast = true;

        [Header("Game Scene")]
        [SerializeField]
        [Tooltip("Motion source used while the game scene is loaded. AutoScroll works without a camera.")]
        private ParallaxMotionSource _gameMotionSource = ParallaxMotionSource.AutoScroll;

        [SerializeField]
        [Tooltip("World direction of the constant scroll in the game scene.")]
        private Vector2 _gameScrollDirection = new Vector2(0f, -1f);

        [SerializeField]
        [Min(0f)]
        [Tooltip("Constant scroll speed in world units per second.")]
        private float _gameScrollSpeed = 0.5f;

        public float ParallaxSpeed => Mathf.Max(0f, _parallaxSpeed);

        public bool RandomAfterLast => _randomAfterLast;

        public ParallaxMotionSource GameMotionSource => _gameMotionSource;

        public Vector2 GameScrollDirection => _gameScrollDirection.sqrMagnitude > 0.0001f
            ? _gameScrollDirection.normalized
            : Vector2.down;

        public float GameScrollSpeed => Mathf.Max(0f, _gameScrollSpeed);
    }
}
