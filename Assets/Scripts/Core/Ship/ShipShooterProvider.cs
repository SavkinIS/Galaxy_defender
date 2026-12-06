using System;
using Core.Effects;
using UnityEngine;

namespace Core.Ship
{
    public class ShipShooterProvider
    {
        private readonly EnemyMap _enemyMap;
        private readonly EnemyCellConnector _enemyCellConnector;
        private readonly ShipShotFx _shotFx;
        private readonly Action _onShotResolved;
        private int _pendingShots;

        public ShipShooterProvider(EnemyMap enemyMap, EnemyCellConnector enemyCellConnector,
            ShipShotFx shotFx, Action onShotResolved = null)
        {
            _enemyMap = enemyMap;
            _enemyCellConnector = enemyCellConnector;
            _shotFx = shotFx;
            _onShotResolved = onShotResolved;
        }

        public bool HasPendingShots => _pendingShots > 0;

        public bool CanShoot(PathPoint point, int colorIndex)
        {
            return point != null &&
                   _enemyCellConnector.TryGetLine(point, out var startCellIndex, out var direction) &&
                   _enemyMap.TryGetTargetCellIndex(startCellIndex, direction, colorIndex, out _);
        }

        public bool TryShoot(PathPoint point, int colorIndex, Transform shooter)
        {
            if (shooter == null)
                return false;

            if (!_enemyCellConnector.TryGetLine(point, out var startCellIndex, out var direction))
                return false;

            if (!_enemyMap.TryTakeTargetCell(startCellIndex, direction, colorIndex,
                    out var targetCell, out var targetCellIndex))
                return false;

            Launch(shooter, targetCell, targetCellIndex);
            return true;
        }
        
        public bool TryVolleyShoot(int colorIndex, Transform shooter)
        {
            if (shooter == null)
                return false;

            if (!_enemyMap.TryTakeAnyCell(colorIndex, out var targetCell, out var targetCellIndex))
                return false;

            Launch(shooter, targetCell, targetCellIndex);
            return true;
        }

        private void Launch(Transform shooter, Cell targetCell, (int x, int y) targetCellIndex)
        {
            _pendingShots++;

            if (_shotFx == null)
            {
                _enemyMap.DestroyCell(targetCellIndex);
                ResolveShot();
                return;
            }

            _shotFx.PlayShot(shooter, targetCell, () =>
            {
                _enemyMap.DestroyCell(targetCellIndex);
                ResolveShot();
            });
        }

        private void ResolveShot()
        {
            if (_pendingShots > 0)
                _pendingShots--;

            _onShotResolved?.Invoke();
        }
    }
}
