using System;

namespace Core
{
    public interface IGameSessionHandler
    {
        event Action BattleCompleted;

        event Action WaitingZoneOverflow;

        bool IsRunning { get; }

        void UpdateTimeAcceleration(bool allBattleSlotsOccupied, bool shipsRemainOnParking);

        void HandleBattleCompleted();

        void HandleWaitingZoneOverflow();
    }
}
