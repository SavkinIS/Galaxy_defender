using System;
using Core.Boosts;
using Galaxy.Data.Infrastructure;
using Galaxy.Infrastructure.Localization;
using Galaxy.Lobby.Screens.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Galaxy.Lobby.Screens
{
    public class ShopItemView : MonoBehaviour
    {
        private const string IdentityHeader = "Identity";

        private const string VisualsHeader = "Visuals";

        private const string InteractionHeader = "Interaction";

        private const float DisabledAlpha = 0.4f;

        [Header(IdentityHeader)]
        [SerializeField] private BoosterType _type;

        [SerializeField] private PanelType _panel = PanelType.Boosters;

        [Header(VisualsHeader)]
        [SerializeField] private Image _icon;

        [SerializeField] private TMP_Text _nameText;

        [SerializeField] private TMP_Text _countText;

        [SerializeField] private TMP_Text _priceText;

        [SerializeField] private CanvasGroup _canvasGroup;

        [Header(InteractionHeader)]
        [SerializeField] private Button _buyButton;

        private Action<BoosterType> _onBuy;

        private bool _hasConfig;

        public BoosterType Type => _type;

        public PanelType Panel => _panel;

        private void OnEnable()
        {
            if (_buyButton != null)
                _buyButton.onClick.AddListener(HandleBuy);
        }

        private void OnDisable()
        {
            if (_buyButton != null)
                _buyButton.onClick.RemoveListener(HandleBuy);
        }

        public void Bind(BoosterConfigSO config, int count, int maxCount, bool canPurchase,
            Action<BoosterType> onBuy)
        {
            _onBuy = onBuy;
            _hasConfig = config != null;

            if (_icon != null)
                _icon.sprite = config != null ? config.Icon : null;

            if (_nameText != null)
            {
                string nameKey = NameKey(_type);
                _nameText.text = string.IsNullOrEmpty(nameKey)
                    ? (config != null ? config.name : _type.ToString())
                    : LocalizationService.Get(nameKey);
            }

            if (_countText != null)
                _countText.text = config != null ? $"{count}/{maxCount}" : string.Empty;

            if (_priceText != null)
                _priceText.text = config != null ? config.Price.ToString() : string.Empty;

            if (_buyButton != null)
                _buyButton.interactable = config != null && canPurchase;

            if (_canvasGroup != null)
                _canvasGroup.alpha = config != null ? 1f : DisabledAlpha;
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

        private void HandleBuy()
        {
            if (!_hasConfig)
                return;

            _onBuy?.Invoke(_type);
        }
    }
}
