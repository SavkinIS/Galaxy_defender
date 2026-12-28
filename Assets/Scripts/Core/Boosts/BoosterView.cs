using System;
using Galaxy.Data.Infrastructure;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Boosts
{
    public class BoosterView : MonoBehaviour
    {
        [SerializeField] private BoosterType _boosterType;

        [SerializeField] private Button _button;

        [SerializeField] private GameObject _countRoot;

        [SerializeField] private TMPro.TextMeshProUGUI _countText;

        //[SerializeField] private TMPro.TextMeshProUGUI _nameText;
        [SerializeField] private GameObject _priceRoot;

        [SerializeField] private TMPro.TextMeshProUGUI _priceText;

        [SerializeField] private GameObject _activeRoot;

        [SerializeField, Min(0.05f)] private float _refreshInterval = 0.25f;

        private IBoosterPanel _panel;

        private float _nextRefreshTime;

        public BoosterType Type => _boosterType;

        private void Update()
        {
            if (_panel == null)
                return;

            if (Time.unscaledTime < _nextRefreshTime)
                return;

            _nextRefreshTime = Time.unscaledTime + _refreshInterval;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_button != null)
                _button.onClick.RemoveListener(OnClick);

            if (_panel != null)
                _panel.StateChanged -= OnStateChanged;
        }

        public void Init(IBoosterPanel panel)
        {
            if (_panel != null)
                _panel.StateChanged -= OnStateChanged;

            _panel = panel;

            if (_button != null)
            {
                _button.onClick.RemoveListener(OnClick);
                _button.onClick.AddListener(OnClick);
            }

            if (_panel != null)
                _panel.StateChanged += OnStateChanged;

            Refresh();
        }

        private void OnClick()
        {
            _panel?.Click(_boosterType);
        }

        private void OnStateChanged(BoosterType type)
        {
            if (type == _boosterType)
                Refresh();
        }

        private void Refresh()
        {
            if (_panel == null)
                return;

            if (!_panel.IsAvailable(_boosterType))
            {
                if (gameObject.activeSelf)
                    gameObject.SetActive(false);

                return;
            }
            
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);

            var count = _panel.GetCount(_boosterType);
            var hasStock = count > 0;

            if (_countRoot != null)
                _countRoot.SetActive(hasStock);

            if (_countText != null)
                _countText.text = count.ToString();

            if (_priceRoot != null)
                _priceRoot.SetActive(!hasStock);

            if (_priceText != null)
                _priceText.text = _panel.GetPrice(_boosterType).ToString();

            if (_activeRoot != null)
                _activeRoot.SetActive(_panel.IsWaitingTarget(_boosterType) && _panel.CanClick(_boosterType));

            if (_button != null)
                _button.interactable = _panel.CanClick(_boosterType);
        }
    }
}
