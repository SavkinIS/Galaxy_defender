using System;
using System.Collections;
using Core.Effects;
using DG.Tweening;
using UnityEngine;

public class ShipView : MonoBehaviour
{
    [SerializeField] private int _size;
    [SerializeField] private BulletsCounterView _currentBullets;
    [SerializeField] private ShipDirectionArrow _directionArrow;
    [SerializeField] private ShipDisappearEffect _disappearEffect;
    [SerializeField] private ShipAnimator _shipAnimator;
    [SerializeField] private ShipColorChanger _colorChanger;
    [SerializeField] private TurbineFireEffect _turbineEffect;
    [SerializeField] private ShipBlockedFeedback _blockedFeedback;
    [SerializeField, Min(0.01f)] private float _waitingMoveDuration = 0.5f;
    [SerializeField, Min(0.01f)] private float _battleMoveDuration = 0.5f;

    private Coroutine _waitingMovement;
    private Coroutine _waitingRoutine;
    private Coroutine _volleyRoutine;
    private Tween _battleMovement;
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

        if (_shipAnimator == null)
            _shipAnimator = GetComponent<ShipAnimator>();

        if (_shipAnimator == null)
            _shipAnimator = gameObject.AddComponent<ShipAnimator>();
    }

    private void EnsureDisappearEffect()
    {
        if (_disappearEffect == null)
            _disappearEffect = GetComponentInChildren<ShipDisappearEffect>(true);
    }

    public void SetData(ShipData data)
    {
        _shipData = data;
        _disappearing = false;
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

        _shipAnimator.PlayShotRecoil();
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

        if (!gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
            return;
        }

        var startScale = _shipAnimator.BaseScale;
        if (startScale == Vector3.zero)
            startScale = Vector3.one;

        transform.localScale = startScale;

        var renderer = VisualRenderer;
        var sharedMaterial = renderer != null ? renderer.sharedMaterial : null;
        var startColor = sharedMaterial != null
            ? sharedMaterial.color
            : (_shipData != null ? _shipData.Color : Color.white);

        _disappearEffect?.Play(startColor);

        _shipAnimator.Play(renderer, startColor, startScale, () => gameObject.SetActive(false));
    }
}