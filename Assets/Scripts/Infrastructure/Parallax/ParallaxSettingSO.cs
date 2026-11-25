using UnityEngine;

namespace Galaxy.Infrastructure.Parallax
{
    [CreateAssetMenu(menuName = "Galaxy/Parallax Catalog", fileName = "ParallaxCatalog")]
    public sealed class ParallaxSettingSO : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("Speed multiplier of the lobby background.")]
        private float _parallaxSpeed = 1f;

        [SerializeField]
        [Tooltip("After the last background, pick a random one instead of starting over.")]
        private bool _randomAfterLast = true;

        public float ParallaxSpeed => Mathf.Max(0f, _parallaxSpeed);

        public bool RandomAfterLast => _randomAfterLast;
    }
}
