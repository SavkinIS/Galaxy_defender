using DG.Tweening;
using UnityEngine;

namespace Core.Effects
{
    /// <summary>
    /// Marks an effect object as reusable. It returns to its pool after a delay measured in
    /// unscaled time, so the effect finishes even while the battle is paused by a booster.
    /// </summary>
    public sealed class PooledEffect : MonoBehaviour
    {
        private EffectPool _pool;
        private float _releaseTime;
        private bool _scheduled;

        public void Bind(EffectPool pool)
        {
            _pool = pool;
        }

        public void PrepareForReuse()
        {
            _scheduled = false;
            gameObject.SetActive(true);

            DOTween.Kill(transform);

            var renderers = GetComponentsInChildren<Renderer>(true);

            for (var index = 0; index < renderers.Length; index++)
            {
                DOTween.Kill(renderers[index]);

                if (renderers[index] is TrailRenderer trail)
                    trail.Clear();
            }

            var particles = GetComponentsInChildren<ParticleSystem>(true);

            for (var index = 0; index < particles.Length; index++)
                particles[index].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void ReleaseAfter(float seconds)
        {
            _releaseTime = Time.unscaledTime + Mathf.Max(0f, seconds);
            _scheduled = true;
        }

        public void ReleaseNow()
        {
            _scheduled = false;

            if (_pool != null)
                _pool.Return(this);
            else
                Destroy(gameObject);
        }

        private void Update()
        {
            if (!_scheduled || Time.unscaledTime < _releaseTime)
                return;

            ReleaseNow();
        }
    }
}
