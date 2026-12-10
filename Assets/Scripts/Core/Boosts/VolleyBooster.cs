using System.Collections;
using System.Collections.Generic;
using Core.Ship;

namespace Core.Boosts
{
    /// <summary>
    /// Pauses the board and lets every ship from the waiting zones shoot its ammo at the blocks of
    /// its own color, ignoring whether a block is exposed. All ships fire at the same time: targets
    /// are reserved one by one, so no two rockets chase the same block. When the volley is over the
    /// ships leave and the battle end is checked once.
    /// </summary>
    public sealed class VolleyBooster : BoosterBase
    {
        private const int MaxVolleyFrames = 60 * 10;

        public VolleyBooster(VolleyBoosterConfigSO config, BoosterContext context)
            : base(config, context)
        {
        }

        public override bool CanApply()
        {
            return Context.WaitingZones != null && Context.WaitingZones.AreAllStarterZonesOccupied;
        }

        public override bool Apply()
        {
            if (!CanApply() || Context.CoroutineRunner == null)
                return false;

            Context.CoroutineRunner.StartCoroutine(RunVolley());
            return true;
        }

        private IEnumerator RunVolley()
        {
            var ships = Context.Ships;

            if (ships == null)
                yield break;

            Context.PauseService?.Pause(this);
            ships.SuspendBattleCompletion(true);

            var targets = CollectTargets(ships);

            // Every ship starts its own volley in the same frame: the ships are independent and the
            // target reservation inside EnemyMap makes sure no two rockets pick the same block.
            for (var index = 0; index < targets.Count; index++)
                targets[index].StartVolley();

            var frames = 0;
            while (AnyVolleyRunning(targets) || ships.HasPendingShots)
            {
                // Safety net: a stuck volley must not leave the board paused forever.
                if (frames++ > MaxVolleyFrames)
                    break;

                yield return null;
            }

            Context.PauseService?.Resume(this);
            ships.SuspendBattleCompletion(false);
            ships.CheckBattleCompletion();
        }

        private static bool AnyVolleyRunning(List<Core.Ship.Ship> targets)
        {
            for (var index = 0; index < targets.Count; index++)
            {
                var ship = targets[index];

                if (ship != null && !ship.IsVolleyFinished)
                    return true;
            }

            return false;
        }

        private List<Core.Ship.Ship> CollectTargets(IShipsController ships)
        {
            var targets = new List<Core.Ship.Ship>();

            if (Context.WaitingZones == null)
                return targets;

            var occupied = Context.WaitingZones.OccupiedShips;

            for (var index = 0; index < occupied.Count; index++)
            {
                if (!ships.TryGetShip(occupied[index], out var ship))
                    continue;

                if (ship == null || !ship.IsNoEmpty)
                    continue;

                targets.Add(ship);
            }

            return targets;
        }
    }
}
