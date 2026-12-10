using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public sealed class GamePauseService
    {
        private readonly HashSet<object> _owners = new HashSet<object>();

        private float _desiredTimeScale = 1f;

        public bool IsPaused => _owners.Count > 0;

        public event Action<bool> PauseChanged;

        public void ApplyTimeScale(float timeScale)
        {
            _desiredTimeScale = Mathf.Max(0f, timeScale);

            if (IsPaused)
                return;

            Time.timeScale = _desiredTimeScale;
        }

        public void Pause(object owner)
        {
            if (owner == null)
                return;

            var wasPaused = IsPaused;

            if (!_owners.Add(owner))
                return;

            if (wasPaused)
                return;

            Time.timeScale = 0f;
            PauseChanged?.Invoke(true);
        }

        public void Resume(object owner)
        {
            if (owner == null)
                return;

            if (!_owners.Remove(owner))
                return;

            if (IsPaused)
                return;

            Time.timeScale = _desiredTimeScale;
            PauseChanged?.Invoke(false);
        }

        public void ForceResume()
        {
            if (!IsPaused)
                return;

            _owners.Clear();
            Time.timeScale = _desiredTimeScale;
            PauseChanged?.Invoke(false);
        }
    }
}
