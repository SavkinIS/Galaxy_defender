using System;
using System.Collections.Generic;
using Core.Boosts;
using Core.Store;
using Galaxy.Infrastructure.Localization;
using Galaxy.Lobby.Screens.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Galaxy.Lobby.Screens
{
    public class ShopOfferItemView : MonoBehaviour
    {
        private readonly List<BoosterRewardView> _boosterRewards = new List<BoosterRewardView>();

        [SerializeField] private string _productId;

        [SerializeField] private PanelType _panel = PanelType.Packs;

        [SerializeField] private Image _background;

        [SerializeField] private Sprite _basicSprite;

        [SerializeField] private Sprite _goldSprite;

        [SerializeField] private Sprite _eliteSprite;

        [SerializeField] private Image _icon;

        [SerializeField] private TMP_Text _titleText;

        [SerializeField] private TMP_Text _priceText;

        [SerializeField] private Button _buyButton;

        [SerializeField] private BoosterRewardView _boosterRewardViewPrefab;

        [SerializeField] private Transform _boosterRewardsHolder;

        [SerializeField] private Transform _grantNoAdsPanel;

        [SerializeField] private SoftRewardView _softRewardView;

        private StoreOfferSO _offer;

        private Action<StoreOfferSO> _onBuy;

        private bool _canBuy;

        public string ProductId => _productId;

        public PanelType Panel => _panel;

        public StoreOfferSO Offer => _offer;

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

        public void Bind(StoreOfferSO offer, string price, bool owned, bool canBuy, bool purchasesEnabled,
            BoosterCatalogSO boosterCatalog, Action<StoreOfferSO> onBuy, int currentLevel = int.MaxValue)
        {
            _offer = offer;
            _onBuy = onBuy;
            _canBuy = canBuy && purchasesEnabled && !owned;

            if (offer == null || owned || !purchasesEnabled)
            {
                _canBuy = false;
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);

            if (_background != null)
            {
                var sprite = GetTierSprite(offer.Tier);
                if (sprite != null)
                    _background.sprite = sprite;
            }

            if (_icon != null)
                _icon.sprite = offer.Icon;

            if (_titleText != null)
            {
                if (_panel == PanelType.Packs)
                {
                    _titleText.text = LocalizationService.Get(offer.Title);
                }
                else
                {
                    _titleText.text = offer.SoftAmount.ToString();
                }
               
            }

            if (_priceText != null)
                _priceText.text = owned ? string.Empty : price;

            if (_buyButton != null)
                _buyButton.interactable = _canBuy;

            if (_softRewardView != null)
                _softRewardView.Bind(offer.SoftAmount);

            if (_grantNoAdsPanel != null)
                _grantNoAdsPanel.gameObject.SetActive(offer.GrantNoAds);

            RefreshBoosterRewards(offer, boosterCatalog, currentLevel);
        }

        private void RefreshBoosterRewards(StoreOfferSO offer, BoosterCatalogSO boosterCatalog, int currentLevel)
        {
            HideTemplate();

            var rewards = offer.Boosters;
            var rewardIndex = 0;

            for (var index = 0; index < rewards.Count; index++)
            {
                var reward = rewards[index];
                if (reward.Count <= 0)
                    continue;

                BoosterConfigSO config = null;
                if (boosterCatalog != null && boosterCatalog.TryGet(reward.Type, out config))
                {
                    if (config.UnlockLevel > currentLevel)
                        continue;
                }

                var view = GetOrCreateReward(rewardIndex);
                
                if (view == null)
                    continue;

                var icon = config != null ? config.Icon : null;

                view.Bind(icon, reward.Count);
                view.gameObject.SetActive(true);
                
                rewardIndex++;
            }

            for (var index = rewardIndex; index < _boosterRewards.Count; index++)
                _boosterRewards[index].gameObject.SetActive(false);
        }

        private BoosterRewardView GetOrCreateReward(int index)
        {
            if (_boosterRewardViewPrefab == null)
                return null;

            var parent = _boosterRewardsHolder != null ? _boosterRewardsHolder : transform;

            while (_boosterRewards.Count <= index)
            {
                var view = Instantiate(_boosterRewardViewPrefab, parent);
                view.gameObject.SetActive(true);
                _boosterRewards.Add(view);
            }

            return _boosterRewards[index];
        }

        private void HideTemplate()
        {
            if (_boosterRewardViewPrefab == null)
                return;

            var template = _boosterRewardViewPrefab.gameObject;
            if (template.scene.IsValid())
                template.SetActive(false);
        }

        private Sprite GetTierSprite(StoreOfferTier tier)
        {
            switch (tier)
            {
                case StoreOfferTier.Gold:
                    return _goldSprite;
                case StoreOfferTier.Elite:
                    return _eliteSprite;
                default:
                    return _basicSprite;
            }
        }

        private void HandleBuy()
        {
            if (_offer != null && _canBuy)
                _onBuy?.Invoke(_offer);
        }
    }
}

