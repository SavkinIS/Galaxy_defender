using System;
using DG.Tweening;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ShipAnimator : MonoBehaviour
{
    private const float MinAlpha = 0.001f;

    private const float FlashColorWhiten = 0.9f;

    private const float FadeColorDarken = 0.6f;

    private const float FlashEmissionWhiten = 0.85f;

    private const float FlashEmissionIntensity = 2f;

    private const float PunchScaleMultiplier = 1.12f;

    private const float PunchDuration = 0.07f;

    private const float ShrinkDuration = 0.17f;

    private const float LiftHeightFactor = 0.8f;

    private const float DefaultRadius = 0.5f;

    private const float MinRadius = 0.05f;

    private const float RadiusPerSize = 0.5f;

    private const float RecoilPunchMultiplier = 0.04f;

    private const float RecoilMinPunch = 0.04f;

    private const float RecoilPunchThreshold = 0.0000001f;

    private const float RecoilDuration = 0.18f;

    private const int RecoilVibrato = 6;

    private const float RecoilElasticity = 0.5f;

    private const string ColorPropertyName = "_Color";

    private const string EmissionColorPropertyName = "_EmissionColor";

    private static readonly int ColorPropertyId = Shader.PropertyToID(ColorPropertyName);

    private static readonly int EmissionColorPropertyId = Shader.PropertyToID(EmissionColorPropertyName);

    private MaterialPropertyBlock _properties;

    private Sequence _sequence;

    private Tween _recoilTween;

    private Vector3 _recoilBaseScale;

    private bool _recoilBaseScaleCaptured;

    public bool IsPlaying { get; private set; }

    public Vector3 BaseScale => _recoilBaseScaleCaptured ? _recoilBaseScale : transform.localScale;

    public void PlayShotRecoil()
    {
        if (IsPlaying)
            return;

        CaptureBaseScale();

        if (_recoilTween != null)
        {
            _recoilTween.Kill();
            _recoilTween = null;
        }

        transform.localScale = _recoilBaseScale;

        var punch = _recoilBaseScale * RecoilPunchMultiplier;
        if (punch.sqrMagnitude <= RecoilPunchThreshold)
            punch = Vector3.one * RecoilMinPunch;

        _recoilTween = transform
            .DOPunchScale(punch, RecoilDuration, RecoilVibrato, RecoilElasticity)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                transform.localScale = _recoilBaseScale;
                _recoilTween = null;
            })
            .OnKill(() => transform.localScale = _recoilBaseScale);
    }

    public void StopRecoil()
    {
        if (_recoilTween == null)
            return;

        var recoil = _recoilTween;
        _recoilTween = null;
        recoil.Kill();
    }

    public void Play(Renderer renderer, Color startColor, Vector3 startScale, Action onComplete)
    {
        if (IsPlaying)
            return;

        StopRecoil();

        if (startColor.a <= MinAlpha)
            startColor = Color.white;

        IsPlaying = true;

        var startPosition = transform.position;
        var radius = GetRadius(renderer);
        var sharedMaterial = renderer != null ? renderer.sharedMaterial : null;
        var hasEmission = sharedMaterial != null && sharedMaterial.HasProperty(EmissionColorPropertyId);
        var startEmission = hasEmission ? sharedMaterial.GetColor(EmissionColorPropertyId) : Color.black;
        var flashColor = Color.Lerp(startColor, Color.white, FlashColorWhiten);
        var fadeColor = Color.Lerp(startColor, Color.black, FadeColorDarken);
        var flashEmission = Color.Lerp(startColor, Color.white, FlashEmissionWhiten) * FlashEmissionIntensity;

        _sequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetLink(gameObject);

        
       _sequence.Append(transform.DOScale(startScale * PunchScaleMultiplier, PunchDuration).SetEase(Ease.OutQuad));
        
        if (renderer != null)
        {
            _sequence.Join(DOTween.To(
                () => 0f,
                value => ApplyTint(renderer,
                    Color.Lerp(startColor, flashColor, value),
                    Color.Lerp(startEmission, flashEmission, value),
                    hasEmission),
                1f, PunchDuration));
        }

        _sequence.Append(transform.DOScale(Vector3.zero, ShrinkDuration).SetEase(Ease.InQuad));
        _sequence.Join(transform.DOMoveY(startPosition.y + radius * LiftHeightFactor, ShrinkDuration)
            .SetEase(Ease.OutQuad));
        if (renderer != null)
        {
            _sequence.Join(DOTween.To(
                () => 0f,
                value => ApplyTint(renderer,
                    Color.Lerp(flashColor, fadeColor, value),
                    Color.Lerp(flashEmission, Color.black, value),
                    hasEmission),
                1f, ShrinkDuration));
        }

        _sequence.OnComplete(() =>
        {
            _sequence = null;
            IsPlaying = false;
            Finish(startScale, startPosition, renderer);
            onComplete?.Invoke();
        });
    }

    private static float GetRadius(Renderer renderer)
    {
        if (renderer == null)
            return DefaultRadius;

        var size = renderer.bounds.size;
        var largestSide = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
        return Mathf.Max(MinRadius, largestSide * RadiusPerSize);
    }

    private void CaptureBaseScale()
    {
        if (_recoilBaseScaleCaptured)
            return;

        _recoilBaseScale = transform.localScale;
        _recoilBaseScaleCaptured = true;
    }

    private void ApplyTint(Renderer renderer, Color color, Color emission, bool hasEmission)
    {
        if (renderer == null)
            return;

        _properties ??= new MaterialPropertyBlock();
        renderer.GetPropertyBlock(_properties, 0);
        _properties.SetColor(ColorPropertyId, color);
        if (hasEmission)
            _properties.SetColor(EmissionColorPropertyId, emission);
        renderer.SetPropertyBlock(_properties, 0);
    }

    private void Finish(Vector3 startScale, Vector3 startPosition, Renderer renderer)
    {
        if (renderer != null)
            renderer.SetPropertyBlock(null, 0);

        transform.SetPositionAndRotation(startPosition, transform.rotation);
        transform.localScale = startScale;
    }
}
