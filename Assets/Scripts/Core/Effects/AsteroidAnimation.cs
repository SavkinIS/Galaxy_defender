using UnityEngine;

namespace Core.Effects
{
    public class AsteroidAnimation : MonoBehaviour
    {
        [SerializeField] private float _driftRadius = 0.35f;
        [SerializeField] private float _smoothTime = 1.8f;
        [SerializeField] private float _minPause = 0.2f;
        [SerializeField] private float _maxPause = 1f;
        [SerializeField] private float _arriveThreshold = 0.05f;

        private Vector3 _basePosition;
        private Vector3 _targetPosition;
        private Vector3 _velocity;
        private float _pauseTimer;

        private void Awake()
        {
            _basePosition = transform.localPosition;
            PickNewTarget();
        }

        private void Update()
        {
            if (_pauseTimer > 0f)
            {
                _pauseTimer -= Time.deltaTime;
                if (_pauseTimer <= 0f)
                    PickNewTarget();
                return;
            }

            transform.localPosition = Vector3.SmoothDamp(
                transform.localPosition, _targetPosition, ref _velocity,
                _smoothTime, Mathf.Infinity, Time.deltaTime);

            if ((transform.localPosition - _targetPosition).sqrMagnitude
                <= _arriveThreshold * _arriveThreshold)
            {
                _velocity = Vector3.zero;
                _pauseTimer = Random.Range(_minPause, _maxPause);
            }
        }

        private void OnDisable()
        {
            transform.localPosition = _basePosition;
        }

        private void PickNewTarget()
        {
            var offset = Random.insideUnitCircle * _driftRadius;
            _targetPosition = _basePosition + new Vector3(offset.x, offset.y, 0f);
        }
    }
}
