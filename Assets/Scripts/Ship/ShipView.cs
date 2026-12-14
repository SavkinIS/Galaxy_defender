using System;
using System.Collections;
using Core.Effects;
using DG.Tweening;
using UnityEngine;

public class ShipView : MonoBehaviour
{
    private const string EmissionColorProperty = "_EmissionColor";

    [SerializeField] private int _size;
    [SerializeField] private BulletsCounterView _currentBullets;
    [SerializeField] private ShipDirectionArrow _directionArrow;
    [SerializeField] private ShipDisappearEffect _disappearEffect;
    [SerializeField] private ShipColorChanger _colorChanger;
    [SerializeField] private TurbineFireEffect _turbineEffect;
    [SerializeField] private ShipBlockedFeedback _blockedFeedback;
    [SerializeField, Min(0.01f)] private float _waitingMoveDuration = 0.5f;
    [SerializeField, Min(0.01f)] private float _battleMoveDuration = 0.5f;

    private Coroutine _waitingMovement;
    private Coroutine _waitingRoutine;
    private Coroutine _volleyRoutine;
    private Tween _battleMovement;
    private Tween _recoilTween;
    private Vector3 _recoilBaseScale;
    private bool _recoilBaseScaleCaptured;
    private bool _disappearing;
    private ShipData _shipData;
    private RimPlacement _placement;

    public int Size => _size;
    public Renderer VisualRenderer => _colorChanger.VisualRenderer;
    public ShipData Data => _shipData;
    public RimPlacement Placement => _placement;
    public ShipColorChanger ColorChanger => _colorChanger;
    public TurbineFireEffect TurbineEffect => _turbineEffect;

    private void Awake()
    {
        if (_directionArrow == null)
            _directionArrow = GetComponentInChildren<ShipDirectionArrow>(true);

        if (_colorChanger == null)
            _colorChanger = GetComponent<ShipColorChanger>();

        if (_turbineEffect == null)
            _turbineEffect = GetComponentInChildren<TurbineFireEffect>(true);

        if (_blockedFeedback == null)
            _blockedFeedback = GetComponent<ShipBlockedFeedback>();

        EnsureDisappearEffect();
    }

    private void EnsureDisappearEffect()
    {
        if (_disappearEffect == null)
            _disappearEffect = GetComponentInChildren<ShipDisappearEffect>(true);
    }

    public void SetData(ShipData data)
    {
        _shipData = data;
        SetColor(_shipData.Color);
        SetEffectActive(false);
        StopBlockedFeedback();
        gameObject.name = $"{gameObject.name}_bullets{_shipData.CurrentBullets}";
        _currentBullets.SetCount(_shipData.CurrentBullets);
    }

    public void SetColor(Color color)
    {
        _colorChanger?.SetColor(color);
    }

    public void SetEffectActive(bool active)
    {
        _turbineEffect?.SetActive(active);
    }

    public void PlayBlockedFeedback()
    {
        _blockedFeedback?.Play();
    }

    public void StopBlockedFeedback()
    {
        _blockedFeedback?.Stop();
    }

    public void SetPlacement(RimPlacement placement)
    {
        _placement = placement;
    }

    public void Refresh()
    {
        _currentBullets.SetCount(_shipData.CurrentBullets);
    }

    public void EnableCounter()
    {
        _currentBullets.Enable();
    }

    public void HideDirectionArrow()
    {
        _directionArrow?.Hide();
    }

    public void ShowDirectionArrow()
    {
        _directionArrow?.Show();
    }

    public void PlayShotRecoil()
    {
        if (_disappearing)
            return;

        if (!_recoilBaseScaleCaptured)
        {
            _recoilBaseScale = transform.localScale;
            _recoilBaseScaleCaptured = true;
        }

        if (_recoilTween != null)
        {
            _recoilTween.Kill();
            _recoilTween = null;
        }

        transform.localScale = _recoilBaseScale;

        var punch = _recoilBaseScale * 0.04f;
        if (punch.sqrMagnitude <= 0.0000001f)
            punch = Vector3.one * 0.04f;

        _recoilTween = transform
            .DOPunchScale(punch, 0.18f, 6, 0.5f)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                transform.localScale = _recoilBaseScale;
                _recoilTween = null;
            })
            .OnKill(() => transform.localScale = _recoilBaseScale);
    }

    public void StartWaitingRoutine(IEnumerator routine)
    {
        StopWaitingRoutine();
        _waitingRoutine = StartCoroutine(routine);
    }

    public void StopWaitingRoutine()
    {
        if (_waitingRoutine == null)
            return;

        StopCoroutine(_waitingRoutine);
        _waitingRoutine = null;
    }

    public void StartVolleyRoutine(IEnumerator routine)
    {
        StopVolleyRoutine();
        _volleyRoutine = StartCoroutine(routine);
    }

    public void StopVolleyRoutine()
    {
        if (_volleyRoutine == null)
            return;

        StopCoroutine(_volleyRoutine);
        _volleyRoutine = null;
    }

    public void MoveToBattle(Transform target, Action onComplete)
    {
        StopWaitingMovement();
        StopBattleMovement();
        StopBlockedFeedback();
        SetEffectActive(true);
        HideDirectionArrow();
        var duration = Mathf.Max(0.01f, _battleMoveDuration);
        _battleMovement = DOTween.Sequence()
            .Append(transform.DOMove(target.position, duration))
            .Join(transform.DORotateQuaternion(target.rotation, duration))
            .SetEase(Ease.InOutSine)
            .SetAutoKill(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                _battleMovement = null;
                onComplete?.Invoke();
            });
    }

    public void StopBattleMovement()
    {
        if (_battleMovement == null)
            return;

        var movement = _battleMovement;
        _battleMovement = null;
        movement.Kill();
    }

    public void MoveToWaitingZone(Transform target, Action onComplete)
    {
        StopWaitingMovement();
        StopBlockedFeedback();
        SetEffectActive(true);
        HideDirectionArrow();
        _waitingMovement = StartCoroutine(MoveToWaitingZoneRoutine(target, onComplete));
    }

    public void StopWaitingMovement()
    {
        if (_waitingMovement == null)
            return;

        StopCoroutine(_waitingMovement);
        _waitingMovement = null;
    }

    private IEnumerator MoveToWaitingZoneRoutine(Transform target, Action onComplete)
    {
        var startPosition = transform.position;
        var startRotation = transform.rotation;
        var duration = Mathf.Max(0.01f, _waitingMoveDuration);
        var elapsed = 0f;

        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.deltaTime;
            var progress = Mathf.Clamp01(elapsed / duration);
            transform.SetPositionAndRotation(
                Vector3.Lerp(startPosition, target.position, progress),
                Quaternion.Slerp(startRotation, target.rotation, progress));
        }

        _waitingMovement = null;
        SetEffectActive(false);
        onComplete?.Invoke();
    }

    public void CompleteMission()
    {
        StopWaitingRoutine();
        StopVolleyRoutine();
        StopBattleMovement();
        StopWaitingMovement();
        PlayDisappear();
    }

    public void Hide()
    {
        CompleteMission();
    }

    private void PlayDisappear()
    {
        if (_disappearing)
            return;

        _disappearing = true;
        SetEffectActive(false);
        StopBlockedFeedback();
        _directionArrow?.Hide();
        _currentBullets.Disable();
        StopRecoil();

        if (!gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
            return;
        }

        var startScale = _recoilBaseScaleCaptured ? _recoilBaseScale : transform.localScale;
        if (startScale == Vector3.zero)
            startScale = Vector3.one;

        transform.localScale = startScale;

        var material = VisualRenderer != null ? VisualRenderer.material : null;
        var startColor = material != null
            ? material.color
            : (_shipData != null ? _shipData.Color : Color.white);

        if (startColor.a <= 0.001f)
            startColor = Color.white;

        var radius = GetEffectRadius(out _);
        var startPosition = transform.position;

        _disappearEffect?.Play(startColor);

        var hasEmission = material != null && material.HasProperty(EmissionColorProperty);
        var startEmission = hasEmission ? material.GetColor(EmissionColorProperty) : Color.black;

        var sequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetLink(gameObject);

        sequence.Append(transform.DOScale(startScale * 1.12f, 0.07f).SetEase(Ease.OutQuad));
        if (material != null)
            sequence.Join(material.DOColor(Color.Lerp(startColor, Color.white, 0.9f), 0.07f));
        if (hasEmission)
            sequence.Join(material.DOColor(Color.Lerp(startColor, Color.white, 0.85f) * 2f,
                EmissionColorProperty, 0.07f));

        sequence.Append(transform.DOScale(Vector3.zero, 0.17f).SetEase(Ease.InQuad));
        sequence.Join(transform.DOMoveY(startPosition.y + radius * 0.8f, 0.17f)
            .SetEase(Ease.OutQuad));
        if (material != null)
            sequence.Join(material.DOColor(Color.Lerp(startColor, Color.black, 0.6f), 0.17f));
        if (hasEmission)
            sequence.Join(material.DOColor(Color.black, EmissionColorProperty, 0.17f));

        sequence.OnComplete(() => FinishDisappear(startScale, startPosition, startColor,
            startEmission, material));
    }

    private void FinishDisappear(Vector3 startScale, Vector3 startPosition, Color startColor,
        Color startEmission, Material material)
    {
        if (material != null)
        {
            material.color = startColor;

            if (material.HasProperty(EmissionColorProperty))
                material.SetColor(EmissionColorProperty, startEmission);
        }

        transform.SetPositionAndRotation(startPosition, transform.rotation);
        transform.localScale = startScale;
        gameObject.SetActive(false);
    }

    private void StopRecoil()
    {
        if (_recoilTween == null)
            return;

        var recoil = _recoilTween;
        _recoilTween = null;
        recoil.Kill();
    }

    private float GetEffectRadius(out Vector3 center)
    {
        center = transform.position;

        if (VisualRenderer == null)
            return 0.5f;

        var bounds = VisualRenderer.bounds;
        center = bounds.center;

        var size = bounds.size;
        var largestSide = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
        return Mathf.Max(0.05f, largestSide * 0.5f);
    }
}