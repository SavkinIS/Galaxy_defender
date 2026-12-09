using System.Collections.Generic;
using UnityEngine;

namespace Core.Waiting
{
    public class WaitingZonesHandler :  MonoBehaviour
    {
        [SerializeField] private List<WaitingZoneView> _zones;
        
        public IReadOnlyList<WaitingZoneView> Zones => _zones;

        public void SetVisibleCount(int visibleCount)
        {
            if (_zones == null)
                return;

            var count = Mathf.Clamp(visibleCount, 0, _zones.Count);

            for (var index = 0; index < _zones.Count; index++)
            {
                var zone = _zones[index];
                if (zone == null)
                    continue;

                zone.gameObject.SetActive(index < count);
            }
        }
    }
}