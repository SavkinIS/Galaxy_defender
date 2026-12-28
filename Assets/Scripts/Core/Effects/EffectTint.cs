using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Core.Effects
{
    public sealed class EffectTint : MonoBehaviour
    {
        private const string TintColorProperty = "_TintColor";

        private static readonly int TintColorId = Shader.PropertyToID(TintColorProperty);

        [SerializeField] private Renderer[] _renderers;

        [SerializeField] private TrailRenderer _trail;

        [SerializeField] private float _trailTime = 0.16f;

        [SerializeField] private float _trailWidth = 0.22f;

        [SerializeField] private float _trailMinVertexDistance = 0.05f;

        private MaterialPropertyBlock _block;

        private Tween _fade;

        private void Awake()
        {
            if (_trail == null)
                _trail = GetComponentInChildren<TrailRenderer>(true);

            if (_renderers == null || _renderers.Length == 0)
                _renderers = CollectRenderers();
        }

        public void Configure(Renderer[] renderers, TrailRenderer trail)
        {
            if (renderers != null && renderers.Length > 0)
                _renderers = renderers;

            if (trail != null)
                _trail = trail;
        }

        public void Apply(Color color, float radius)
        {
            SetColor(color);
            ApplyTrail(color, radius);
        }

        public void SetColor(Color color)
        {
            ApplyToRenderers(color);
        }

        public void ApplyTrail(Color color, float radius)
        {
            if (_trail == null)
                return;

            _trail.time = _trailTime;
            _trail.minVertexDistance = radius * _trailMinVertexDistance;
            _trail.startWidth = radius * _trailWidth;
            _trail.endWidth = 0f;
            _trail.colorGradient = EffectGradient.CreateFade(color);
            _trail.emitting = true;
        }

        public void FadeOut(Color color, float duration)
        {
            ResetState();

            var tint = color;

            _fade = DOTween.To(() => tint.a, alpha =>
                {
                    tint.a = alpha;
                    ApplyToRenderers(tint);
                }, 0f, duration)
                .SetTarget(this)
                .SetUpdate(true)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject);
        }

        public void ResetState()
        {
            if (_fade != null)
            {
                _fade.Kill();
                _fade = null;
            }

            _trail?.Clear();
        }

        private void ApplyToRenderers(Color color)
        {
            if (_renderers == null)
                return;

            _block ??= new MaterialPropertyBlock();

            for (var index = 0; index < _renderers.Length; index++)
            {
                var renderer = _renderers[index];

                if (renderer == null)
                    continue;

                _block.Clear();
                _block.SetColor(TintColorId, color);
                renderer.SetPropertyBlock(_block);
            }
        }

        private Renderer[] CollectRenderers()
        {
            var found = GetComponentsInChildren<Renderer>(true);
            var result = new List<Renderer>(found.Length);

            for (var index = 0; index < found.Length; index++)
            {
                if (found[index] is TrailRenderer)
                    continue;

                result.Add(found[index]);
            }

            return result.ToArray();
        }
    }
}
