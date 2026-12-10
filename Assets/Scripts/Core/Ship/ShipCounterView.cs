using UnityEngine;
using VContainer;

namespace Core.Ship
{
    public class ShipCounterView : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI _countText;
        [SerializeField] private Color _colorEmpty;
        [SerializeField] private Color _colorFull;
        [SerializeField] private Color _colorsNoEmpty;

        private IShipsController _ships;

        [Inject]
        public void Construct(IShipsController ships)
        {
            if (_ships != null)
                _ships.BattleShipsChanged -= OnBattleShipsChanged;

            _ships = ships;

            if (_ships != null)
                _ships.BattleShipsChanged += OnBattleShipsChanged;

            Refresh();
        }

        private void OnDestroy()
        {
            if (_ships != null)
                _ships.BattleShipsChanged -= OnBattleShipsChanged;
        }

        private void Refresh()
        {
            if (_ships == null)
                return;

            SetCount(_ships.ShipsInBattle, _ships.BattleSlots);
        }

        private void SetCount(int current, int max)
        {
            _countText.text = $"{current}/{max}";

            _countText.color = current <= 0
                ? _colorEmpty
                : current >= max ? _colorFull : _colorsNoEmpty;
        }
        
        private void OnBattleShipsChanged(int current, int max)
        {
            SetCount(current, max);
        }
    }
}