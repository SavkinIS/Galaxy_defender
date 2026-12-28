using System;
using DG.Tweening;
using UnityEngine;

namespace Core.Effects
{
    public sealed class ProjectileMover : MonoBehaviour
    {
        private const float MinRadius = 0.01f;

        private const float MidpointT = 0.5f;

        [SerializeField] private float _minDuration = 0.1f;

        [SerializeField] private float _maxDuration = 0.5f;

        [SerializeField] private float _speedFactor = 70f;

        [SerializeField] private float _arcHeight = 0.07f;

        private Tween _tween;

        public void Launch(Vector3 end, float radius, Action onArrive)
        {
            Stop();

            var start = transform.position;
            var distance = Vector3.Distance(start, end);
            var duration = Mathf.Clamp(distance / (Mathf.Max(MinRadius, radius) * _speedFactor),
                _minDuration, _maxDuration);
            var midpoint = Vector3.Lerp(start, end, MidpointT) + Vector3.up * (distance * _arcHeight);

            _tween = transform
                .DOPath(new[] { start, midpoint, end }, duration, PathType.CatmullRom)
                .SetEase(Ease.InQuad)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    _tween = null;
                    onArrive?.Invoke();
                });
        }

        public void Stop()
        {
            if (_tween == null)
                return;

            _tween.Kill();
            _tween = null;
        }
    }
}
