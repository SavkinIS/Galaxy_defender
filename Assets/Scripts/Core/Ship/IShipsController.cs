using System;
using UnityEngine;

namespace Core.Ship
{
    public interface IShipsController
    {
        int BattleSlots { get; }
        int ShipsInBattle { get; }
        event Action<int, int> BattleShipsChanged;
        event Action<Ship> ShipClicked;
        event Action<Ship> ShipSentToBattle;
        event Action<Ship> ShipEnteredWaiting;
        bool HasShipsOnParking { get; }
        bool HasFreeBattleSlot { get; }
        bool HasPendingShots { get; }
        bool TryEnterBattle(Ship ship, bool ignoreSlotLimit = false);
        void ReleaseBattleSlot(Ship ship);
        void IncreaseBattleSlots(int delta);
        void TryReserveWaitingZone(Ship ship, Action<Transform> onReserved, Action onFailed = null);
        void ReleaseWaitingReservation(Ship ship);
        void OnShipWaiting(Ship ship);
        void OnShipCompleted(Ship ship);
        void OnShipLeftParking();
        void SuspendBattleCompletion(bool suspended);
        void CheckBattleCompletion();
        bool TryGetShip(Transform shipTransform, out Ship ship);
        bool TryForceEscape(ShipView shipView);
        int RemoveShipsByColor(int colorIndex);
        void MouseClicked(Vector2 screenPosition);
        void Initialize();
    }
}
