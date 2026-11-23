using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Infrastructure.Parallax
{
    /// <summary>
    /// Container of every parallax background. It is created once by the root scope from its
    /// prefab, survives scene changes and keeps all backgrounds disabled except the active one.
    /// </summary>
    public sealed class ParallaxViewHolder : MonoBehaviour
    {
        [SerializeField] private List<SpriteParallax> _parallaxes = new List<SpriteParallax>();

        private int _activeIndex = -1;

        public IReadOnlyList<SpriteParallax> Parallaxes => _parallaxes;
        public int Count => _parallaxes.Count;
        public int ActiveIndex => _activeIndex;

        private void Awake()
        {
            Collect();
            DisableAll();
        }

        public bool IsValidIndex(int index)
        {
            return index >= 0 && index < _parallaxes.Count;
        }

        /// <summary>Fills the list from children when it was not set in the inspector.</summary>
        public void Collect()
        {
            _parallaxes.RemoveAll(parallax => parallax == null);

            if (_parallaxes.Count == 0)
                _parallaxes.AddRange(GetComponentsInChildren<SpriteParallax>(true));
        }

        /// <summary>Enables exactly one background and disables every other one.</summary>
        public void Show(int index)
        {
            if (!IsValidIndex(index))
            {
                Log.Error($"[ParallaxViewHolder] Background index {index} is out of range " +
                          $"(count: {_parallaxes.Count})");
                return;
            }

            if (_activeIndex == index)
                return;

            DisableAll();

            SpriteParallax parallax = _parallaxes[index];
            if (!parallax.gameObject.activeSelf)
                parallax.gameObject.SetActive(true);

            parallax.OnShown();

            _activeIndex = index;
        }

        public void HideAll()
        {
            DisableAll();
            _activeIndex = -1;
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            Collect();

            for (int i = 0; i < _parallaxes.Count; i++)
            {
                if (_parallaxes[i] != null)
                    _parallaxes[i].SetSpeedMultiplier(multiplier);
            }
        }

        /// <summary>Switches every background to the given motion source.</summary>
        public void SetMotionSource(ParallaxMotionSource source)
        {
            Collect();

            for (int i = 0; i < _parallaxes.Count; i++)
            {
                if (_parallaxes[i] != null)
                    _parallaxes[i].SetMotionSource(source);
            }
        }

        /// <summary>Sets the constant scroll used by <see cref="ParallaxMotionSource.AutoScroll"/>.</summary>
        public void SetAutoScroll(Vector2 direction, float speed)
        {
            Collect();

            for (int i = 0; i < _parallaxes.Count; i++)
            {
                if (_parallaxes[i] != null)
                    _parallaxes[i].SetAutoScroll(direction, speed);
            }
        }

        private void DisableAll()
        {
            for (int i = 0; i < _parallaxes.Count; i++)
            {
                SpriteParallax parallax = _parallaxes[i];
                if (parallax != null && parallax.gameObject.activeSelf)
                    parallax.gameObject.SetActive(false);
            }
        }
    }
}
