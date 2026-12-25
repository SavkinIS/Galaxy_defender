using System;
using Core.Boosts;
using Core.Currency;
using Galaxy.Data.Levels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Galaxy.Lobby.Screens
{
    public class MainMenuScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Button _changeToGame;
        [SerializeField] private Button _changeToSettings;
        [SerializeField] private Button _changeToShop;
        [SerializeField] private Button _changeToLeaderboard;
        [SerializeField] private SoftCurrencyView _softCurrencyView;
        [SerializeField] private BoosterHolder _boosterHolder;
        [SerializeField] private BoosterBuyPopup _boosterBuyPopup;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private DifficultyView _difficultyView;
        
        public SoftCurrencyView SoftCurrencyView=> _softCurrencyView;
        public BoosterHolder BoosterHolder => _boosterHolder;
        public BoosterBuyPopup BoosterBuyPopup => _boosterBuyPopup;
        
        private Action _changeToGameCallback;
        private Action _openShopCallback;
        private Action _openSettingCallback;
        private Action _openLeaderboardCallback;

        public void OnEnable()
        {
            Subscribe();
        }

        public void OnDisable()
        {
            Unsubscribe();
        }

        public void Show()
        {
            gameObject.SetActive(true);
            _canvasGroup.alpha = 1f;
        }
        
        public void Hide()
        {
            _canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
        }

        public void SetShopVisible(bool isVisible)
        {
            if (_changeToShop != null)
                _changeToShop.gameObject.SetActive(isVisible);
        }

        public void SetLevelInfo(string levelLabel, string difficultyLabel, LevelBand band)
        {
            if (_levelText != null)
                _levelText.text = levelLabel;

            if (_difficultyView != null)
                _difficultyView.SetDifficulty(band, difficultyLabel);
        }

        public void Initialize(Action changeToGameCallback, Action openShopCallback,
            Action openSettingCallback, Action openLeaderboardCallback)
        {
            _changeToGameCallback = changeToGameCallback;
            _openShopCallback = openShopCallback;
            _openSettingCallback = openSettingCallback;
            _openLeaderboardCallback = openLeaderboardCallback;
            gameObject.SetActive(false);
        }

        private void Subscribe()
        {
            Unsubscribe();

            _changeToGame.onClick.AddListener(MoveToGame);
            _changeToSettings.onClick.AddListener(MoveToSetting);
            _changeToShop.onClick.AddListener(MoveToShop);

            if (_changeToLeaderboard != null)
                _changeToLeaderboard.onClick.AddListener(MoveToLeaderboard);
        }

        private void MoveToShop()
        {
            _openShopCallback?.Invoke();
        }

        private void MoveToLeaderboard()
        {
            _openLeaderboardCallback?.Invoke();
        }

        private void MoveToSetting()
        {
            _openSettingCallback?.Invoke();
        }

        private void MoveToGame()
        {
            _changeToGameCallback?.Invoke();
        }

        private void Unsubscribe()
        {
            _changeToGame.onClick.RemoveAllListeners();
            _changeToSettings.onClick.RemoveAllListeners();
            _changeToShop.onClick.RemoveAllListeners();

            if (_changeToLeaderboard != null)
                _changeToLeaderboard.onClick.RemoveAllListeners();
        }
    }
}