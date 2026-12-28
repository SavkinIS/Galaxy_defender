using Galaxy.Game.Ship;
using UnityEngine;

namespace Core.Ship.States
{
    public class EscapeParkingState : IShipState
    {
        private readonly ShipParkingMover _shipParkingMover;

        private readonly Ship _ship;

        private bool _releasedCells;

        public EscapeParkingState(ShipParkingMover shipParkingMover, Ship ship)
        {
            _shipParkingMover = shipParkingMover;
            _ship = ship;
        }

        public void Enter()
        {
            _releasedCells = false;
            var placement = _ship.Placement;
            bool isMovingAlongX = placement.EndY == -1;
            int line = isMovingAlongX ? placement.FrontY : placement.FrontX;
            bool isPositiveDirection = isMovingAlongX ? placement.EndX == 0 : placement.EndY > 0;

            _shipParkingMover.EscapeFromParking(
                _ship.Transform,
                line,
                isMovingAlongX,
                isPositiveDirection,
                OnComplete, OnPointReached);
        }

        public void Exit()
        {
        }

        private void OnPointReached(PathPoint point)
        {
            if (_releasedCells == false)
            {
                _releasedCells = true;
                _ship.ReleaseParkingCells();
            }
        }

        private void OnComplete()
        {
            _ship.ParkingEscaped();
        }
    }
}