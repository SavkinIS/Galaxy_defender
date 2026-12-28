using UnityEngine;

namespace Core.Waiting
{
    public class WaitingZonesWidth : MonoBehaviour
    {
        [SerializeField] private WaitingZonesHandler _zonesHandler;

        [SerializeField] private Transform _widthTarget;

        [SerializeField, Min(0f)] private float _widthPerZone;

        [SerializeField, HideInInspector] private float _fullWidth;

        private int _totalZones;

        private int _lastVisibleCount = -1;

        private Transform Target => _widthTarget != null ? _widthTarget : transform;

        private void Awake()
        {
            if (_zonesHandler == null)
                _zonesHandler = GetComponent<WaitingZonesHandler>();

            if (_zonesHandler == null)
            {
                enabled = false;
                return;
            }

            Refresh(force: true);
        }

        private void OnEnable()
        {
            WaitingZoneView.VisibilityChanged += OnZoneVisibilityChanged;
        }

        private void OnDisable()
        {
            WaitingZoneView.VisibilityChanged -= OnZoneVisibilityChanged;
        }

        private void LateUpdate()
        {
            Refresh(force: false);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
                return;

            if (_zonesHandler == null)
                _zonesHandler = GetComponent<WaitingZonesHandler>();

            if (_zonesHandler == null)
                return;

            CacheLayout();

            var visibleCount = CountVisibleZones();
            _lastVisibleCount = visibleCount;
            Apply(visibleCount);

            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif

        private void OnZoneVisibilityChanged(WaitingZoneView view, bool isVisible)
        {
            if (view == null || !IsOurZone(view))
                return;

            Refresh(force: false);
        }

        private bool IsOurZone(WaitingZoneView view)
        {
            var zones = _zonesHandler != null ? _zonesHandler.Zones : null;
            if (zones == null)
                return false;

            for (var index = 0; index < zones.Count; index++)
            {
                if (ReferenceEquals(zones[index], view))
                    return true;
            }

            return false;
        }

        private void Refresh(bool force)
        {
            if (_zonesHandler == null)
                return;

            CacheLayout();

            var visibleCount = CountVisibleZones();
            if (!force && visibleCount == _lastVisibleCount)
                return;

            _lastVisibleCount = visibleCount;
            Apply(visibleCount);

#if UNITY_EDITOR
            if (!Application.isPlaying)
                UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        private void CacheLayout()
        {
            var zones = _zonesHandler != null ? _zonesHandler.Zones : null;
            _totalZones = zones?.Count ?? 0;

            if (_fullWidth > 0f)
                return;

            var currentWidth = Target.localScale.x;
            var visibleCount = CountVisibleZones();

            _fullWidth = visibleCount > 0 && _totalZones > 0
                ? currentWidth / visibleCount * _totalZones
                : currentWidth;
        }

        private int CountVisibleZones()
        {
            var zones = _zonesHandler != null ? _zonesHandler.Zones : null;
            if (zones == null)
                return 0;

            var count = 0;

            for (var index = 0; index < zones.Count; index++)
            {
                var zone = zones[index];
                if (zone != null && zone.isActiveAndEnabled)
                    count++;
            }

            return count;
        }

        private void Apply(int visibleCount)
        {
            var widthPerZone = _widthPerZone > 0f
                ? _widthPerZone
                : _totalZones > 0
                    ? _fullWidth / _totalZones
                    : _fullWidth;

            var target = Target;
            var scale = target.localScale;
            scale.x = widthPerZone * visibleCount;
            target.localScale = scale;
        }
    }
}
