using DG.Tweening;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ShipBlockedFeedback : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _pushDistance = 0.12f;

    [SerializeField, Min(0f)] private float _shakeAngle = 14f;

    [SerializeField, Min(0.01f)] private float _pushDuration = 0.08f;

    [SerializeField, Min(0.01f)] private float _returnDuration = 0.12f;

    [SerializeField, Min(0.01f)] private float _shakeDuration = 0.28f;

    [SerializeField, Min(1)] private int _shakeVibrato = 16;

    [SerializeField, Min(1)] private float _randomness = 60f;

    private Tween _feedbackTween;

    private Vector3 _basePosition;

    private Quaternion _baseRotation;

    private bool _hasBase;

    private void OnDisable()
    {
        Stop();
    }

    public void Play()
    {
        Stop();

        _basePosition = transform.position;
        _baseRotation = transform.rotation;
        _hasBase = true;

        var targetPosition = _basePosition + transform.forward * _pushDistance;

        _feedbackTween = DOTween.Sequence()
            .SetUpdate(true)
            .SetLink(gameObject)
            .Append(transform.DOMove(targetPosition, _pushDuration).SetEase(Ease.OutQuad))
            .Append(transform.DOMove(_basePosition, _returnDuration).SetEase(Ease.InQuad))
            .Join(transform.DOShakeRotation(duration: _shakeDuration, strength: new Vector3(0f, _shakeAngle, 0f),
                vibrato: _shakeVibrato, _randomness, fadeOut: false, randomnessMode: ShakeRandomnessMode.Full))
            .OnComplete(Restore)
            .OnKill(Restore);
    }

    public void Stop()
    {
        if (_feedbackTween != null)
        {
            var tween = _feedbackTween;
            _feedbackTween = null;
            tween.Kill();
        }

        Restore();
    }

    private void Restore()
    {
        if (!_hasBase)
            return;

        _hasBase = false;
        _feedbackTween = null;
        transform.SetPositionAndRotation(_basePosition, _baseRotation);
    }
}
