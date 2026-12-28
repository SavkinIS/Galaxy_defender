using UnityEngine;

namespace Core.Effects
{
    [DisallowMultipleComponent]
    public sealed class TurbineFireEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] _particleSystems;

        [SerializeField] private bool _playOnAwake = false;

        private bool _isActive;

        public bool IsActive => _isActive;

        public ParticleSystem[] ParticleSystems
        {
            get
            {
                if (_particleSystems == null || _particleSystems.Length == 0)
                    _particleSystems = GetComponentsInChildren<ParticleSystem>(true);

                return _particleSystems;
            }
        }

        private void Awake()
        {
            SetActive(_playOnAwake);
        }

        private void OnDisable()
        {
            _isActive = false;
        }

        public void SetActive(bool active)
        {
            _isActive = active;

            var systems = ParticleSystems;
            if (systems == null)
                return;

            for (var index = 0; index < systems.Length; index++)
            {
                var particles = systems[index];
                if (particles == null)
                    continue;

                if (active)
                {
                    if (!particles.isPlaying)
                        particles.Play(true);
                }
                else if (particles.isPlaying || particles.particleCount > 0)
                {
                    particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }
        }
    }
}
