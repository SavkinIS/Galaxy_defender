using System.Collections;
using UnityEngine;

namespace Core.Ship.States
{
    /// <summary>
    /// Volley booster state: the ship spends its ammo hitting any block of its color and then
    /// leaves through <see cref="EscapeFromBattle"/>. Runs on unscaled time because the board is
    /// paused while the volley plays.
    /// </summary>
    public class VolleyState : IShipState
    {
        private const float ShotInterval = 0.08f;

        private const float MinStartDelay = 0f;

        private const float MaxStartDelay = 0.18f;

        private readonly Ship _ship;

        public VolleyState(Ship ship)
        {
            _ship = ship;
        }

        public void Enter()
        {
            _ship.StartVolleyRoutine(VolleyRoutine());
        }

        public void Exit()
        {
            _ship.StopVolleyRoutine();
        }

        private IEnumerator VolleyRoutine()
        {
            // Volleys from different ships start in the same frame; a random offset keeps them from
            // firing in lockstep.
            var startDelay = Random.Range(MinStartDelay, MaxStartDelay);

            if (startDelay > 0f)
                yield return new WaitForSecondsRealtime(startDelay);

            var interval = new WaitForSecondsRealtime(ShotInterval);

            while (_ship.IsNoEmpty)
            {
                if (!_ship.TryVolleyShoot())
                    break;

                yield return interval;
            }

            _ship.LeaveAfterVolley();
        }
    }
}
