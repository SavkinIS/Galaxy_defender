using UnityEngine;

namespace Core
{
    public sealed class GameTimeHandler
    {
        private const float DefaultTimeScale = 1f;

        private const float MinimumPositiveTimeScale = 0.01f;

        private readonly float _initialTimeScale;

        private readonly float _parkingEmptyTimeScale;

        private readonly float _fullBattleTimeScale;

        private readonly GamePauseService _pauseService;

        private float _currentMultiplier = DefaultTimeScale;

        public GameTimeHandler(float parkingEmptyTimeScale, float fullBattleTimeScale,
            GamePauseService pauseService = null)
        {
            // A leftover zero scale (an interrupted session) must not freeze the next one.
            _initialTimeScale = Time.timeScale > MinimumPositiveTimeScale
                ? Time.timeScale
                : DefaultTimeScale;
            _parkingEmptyTimeScale = Mathf.Max(DefaultTimeScale, parkingEmptyTimeScale);
            _fullBattleTimeScale = Mathf.Max(DefaultTimeScale, fullBattleTimeScale);
            _pauseService = pauseService;
        }

        public void Reset()
        {
            _currentMultiplier = DefaultTimeScale;
            Apply();
        }

        public void UpdateAcceleration(bool allBattleSlotsOccupied, bool shipsRemainOnParking)
        {
            _currentMultiplier = !shipsRemainOnParking
                ? _parkingEmptyTimeScale
                : allBattleSlotsOccupied ? _fullBattleTimeScale : DefaultTimeScale;

            Apply();
        }

        private void Apply()
        {
            var targetTimeScale = _initialTimeScale * _currentMultiplier;

            if (_pauseService != null)
            {
                _pauseService.ApplyTimeScale(targetTimeScale);
                return;
            }

            Time.timeScale = targetTimeScale;
        }
    }
}
