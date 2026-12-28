using System;
using DG.Tweening;
using UnityEngine;

namespace Core.Effects
{
    
    public sealed class PooledEffect : MonoBehaviour
    {
        private const float MinDiameter = 0.001f;

        [SerializeField] private EffectTint _tint;

        [SerializeField] private ProjectileMover _mover;

        [SerializeField] private ParticleBurst _burst;

        private Action<PooledEffect> _release;

        private float _releaseTime;

        private bool _scheduled;

        private void Update()
        {
            if (!_scheduled || Time.unscaledTime < _releaseTime)
                return;

            ReleaseNow();
        }

        public void Bind(Action<PooledEffect> release)
        {
            _release = release;
        }

        public void SetSize(float diameter)
        {
            transform.localScale = Vector3.one * Mathf.Max(MinDiameter, diameter);
        }

        public void SetColor(Color color, float radius)
        {
            _tint?.Apply(color, radius);
        }

        public void FadeOut(Color color, float duration)
        {
            _tint?.FadeOut(color, duration);
        }

        public void PlayBurst(Color color, float radius)
        {
            _burst?.Play(color, radius);
        }

        public void Launch(Vector3 end, float radius, Action onArrive)
        {
            if (_mover == null)
            {
                onArrive?.Invoke();
                return;
            }

            _mover.Launch(end, radius, onArrive);
        }

        public void PrepareForReuse()
        {
            _scheduled = false;
            gameObject.SetActive(true);

            DOTween.Kill(transform);

            _mover?.Stop();
            _tint?.ResetState();
            _burst?.ResetState();
        }

        public void ReleaseAfter(float seconds)
        {
            _releaseTime = Time.unscaledTime + Mathf.Max(0f, seconds);
            _scheduled = true;
        }

        public void ReleaseNow()
        {
            _scheduled = false;

            if (_release != null)
                _release.Invoke(this);
            else
                Destroy(gameObject);
        }
    }
}
