using System;
using Galaxy.Data.Infrastructure;
using Galaxy.Infrastructure.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Boosts
{
    public class BoosterBuyPopup : MonoBehaviour
    {
        [SerializeField] private GameObject _root;

        [SerializeField] private TMPro.TextMeshProUGUI _priceText;
        
        [SerializeField] private TMPro.TextMeshProUGUI _headerTxt;

        [SerializeField] private Button _buyButton;

        [SerializeField] private Button _cancelButton;

        private Action _onBuy;

        private Action _onCancel;

        private IInputLockService _inputLock;

        private int _price;

        private BoosterType _boosterType;

        private void Awake()
        {
            if (_buyButton != null)
                _buyButton.onClick.AddListener(OnBuyClicked);

            if (_cancelButton != null)
                _cancelButton.onClick.AddListener(OnCancelClicked);

            Hide();
        }

        private void OnEnable()
        {
            LocalizationService.Changed += OnLanguageChanged;
            RefreshPrice();
            RefreshHeader();
        }

        private void OnDisable()
        {
            LocalizationService.Changed -= OnLanguageChanged;
        }

        private void OnLanguageChanged(Language language)
        {
            RefreshPrice();
            RefreshHeader();
        }

        private void OnDestroy()
        {
            if (_buyButton != null)
                _buyButton.onClick.RemoveListener(OnBuyClicked);

            if (_cancelButton != null)
                _cancelButton.onClick.RemoveListener(OnCancelClicked);

            _inputLock?.Unlock(this);
        }

        public void SetInputLock(IInputLockService inputLock)
        {
            _inputLock = inputLock;
        }

        public void Show(BoosterType boosterType, int price, bool canBuy, Action onBuy, Action onCancel = null)
        {
            _onBuy = onBuy;
            _onCancel = onCancel;
            _inputLock?.Lock(this);

            _boosterType = boosterType;
            _price = price;
            RefreshHeader();
            RefreshPrice();

            if (_buyButton != null)
                _buyButton.interactable = canBuy;

            SetVisible(true);
        }

        private void RefreshPrice()
        {
            if (_priceText != null)
                _priceText.text = LocalizationService.Format(LocalizationKeys.Popup.BoosterBuy, _price);
        }

        private void RefreshHeader()
        {
            if (_headerTxt == null)
                return;

            var key = NameKey(_boosterType);

            if (string.IsNullOrEmpty(key))
                return;

            _headerTxt.text = LocalizationService.Get(key);
        }

        private static string NameKey(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.EscapeSelected: return LocalizationKeys.Shop.BoosterEscape;
                case BoosterType.DeleteColor: return LocalizationKeys.Shop.BoosterDeleteColor;
                case BoosterType.ExtraSlot: return LocalizationKeys.Shop.BoosterExtraSlot;
                case BoosterType.Volley: return LocalizationKeys.Shop.BoosterVolley;
                default: return string.Empty;
            }
        }

        public void Hide()
        {
            _onBuy = null;
            _onCancel = null;
            _inputLock?.Unlock(this);
            SetVisible(false);
        }

        private void SetVisible(bool visible)
        {
            
            gameObject.SetActive(visible);
            
            if (_root != null)
            {
                _root.SetActive(visible);
                
                return;
            }

        }

        private void OnBuyClicked()
        {
            var callback = _onBuy;
            Hide();
            callback?.Invoke();
        }

        private void OnCancelClicked()
        {
            var callback = _onCancel;
            Hide();
            callback?.Invoke();
        }
    }
}
