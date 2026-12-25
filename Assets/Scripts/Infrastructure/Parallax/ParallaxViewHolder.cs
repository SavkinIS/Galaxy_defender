using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Infrastructure.Parallax
{
    public sealed class ParallaxViewHolder_old : MonoBehaviour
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

        public void Collect()
        {
            _parallaxes.RemoveAll(parallax => parallax == null);

            if (_parallaxes.Count == 0)
                _parallaxes.AddRange(GetComponentsInChildren<SpriteParallax>(true));
        }

        public void Show(int index)
        {
            if (!IsValidIndex(index))
            {
                Log.Error($"[ParallaxViewHolder] Background index {index} is out of range " +
                          $"(count: {_parallaxes.Count})");
                return;
            }

            SpriteParallax parallax = _parallaxes[index];

            if (_activeIndex == index && parallax.gameObject.activeSelf)
                return;

            DisableAll();

            if (!parallax.gameObject.activeSelf)
                parallax.gameObject.SetActive(true);

            parallax.OnShown();

            _activeIndex = index;
        }

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible)
                gameObject.SetActive(visible);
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
        
        public void SetMotionSource(ParallaxMotionSource source)
        {
            Collect();

            for (int i = 0; i < _parallaxes.Count; i++)
            {
                if (_parallaxes[i] != null)
                    _parallaxes[i].SetMotionSource(source);
            }
        }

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
