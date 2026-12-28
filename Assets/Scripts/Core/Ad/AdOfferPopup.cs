using System;
using Galaxy.Infrastructure.Ads;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Core.Ad
{
    public abstract class AdOfferPopup : MonoBehaviour
    {
        private const string AlreadyShownMessage = "Already shown, request ignored";

        private const string RewardedNotReadyMessage = "Rewarded is not ready";

        [SerializeField] private GameObject _popupRoot;

        [SerializeField] private TMP_Text _messageText;

        [SerializeField] private Button _acceptButton;

        [SerializeField] private Button _declineButton;

        private IAdsService _ads;

        private GamePauseService _pauseService;

        private IInputLockService _inputLock;

        private Action _onAccepted;

        private Action _onDeclined;

        private bool _isVisible;

        protected abstract AdRequestType Type { get; }

        private void Awake()
        {
            if (_acceptButton != null)
                _acceptButton.onClick.AddListener(Accept);

            if (_declineButton != null)
                _declineButton.onClick.AddListener(Decline);
        }

        private void OnDestroy()
        {
            if (_acceptButton != null)
                _acceptButton.onClick.RemoveListener(Accept);

            if (_declineButton != null)
                _declineButton.onClick.RemoveListener(Decline);

            _inputLock?.Unlock(this);

            if (_isVisible)
                _pauseService?.Resume(this);
        }

        [Inject]
        public void Construct(IAdsService ads, GamePauseService pauseService, IInputLockService inputLock)
        {
            _ads = ads;
            _pauseService = pauseService;
            _inputLock = inputLock;
        }

        public void Show(Action onAccepted, Action onDeclined = null)
        {
            if (_isVisible)
            {
                Log.Warn(FormatLogMessage(AlreadyShownMessage));
                onDeclined?.Invoke();
                return;
            }

            if (_acceptButton == null || _declineButton == null || _ads == null)
            {
                onDeclined?.Invoke();
                return;
            }

            if (!_ads.IsRewardedReady)
            {
                Log.Info(FormatLogMessage(RewardedNotReadyMessage));
                onDeclined?.Invoke();
                return;
            }

            _onAccepted = onAccepted;
            _onDeclined = onDeclined;
            _isVisible = true;
            _inputLock?.Lock(this);

            if (_messageText != null)
                _messageText.text = MessageByType(Type);

            GetPopupRoot().SetActive(true);
            gameObject.SetActive(true);

            _pauseService?.Pause(this);
        }

        private string MessageByType(AdRequestType type)
        {
            switch (type)
            {
                case AdRequestType.UnlockZone:
                    return LocalizationService.Get(LocalizationKeys.Ad.OfferUnlockZone);
                case AdRequestType.Overflow:
                    return LocalizationService.Get(LocalizationKeys.Ad.OfferOverflow);
                default:
                    return LocalizationService.Get(LocalizationKeys.Ad.OfferDefault);
            }
        }

        private void Accept()
        {
            if (!_isVisible || _ads == null)
                return;

            Action onAccepted = _onAccepted;
            Action onDeclined = _onDeclined;

            Hide();
            _ads.ShowRewarded(onAccepted, onDeclined);
        }

        private void Decline()
        {
            if (!_isVisible)
                return;

            Action onDeclined = _onDeclined;

            Hide();
            onDeclined?.Invoke();
        }

        private void Hide()
        {
            _onAccepted = null;
            _onDeclined = null;
            _isVisible = false;

            GetPopupRoot().SetActive(false);
            gameObject.SetActive(false);

            _inputLock?.Unlock(this);
            _pauseService?.Resume(this);
        }

        private GameObject GetPopupRoot()
        {
            return _popupRoot != null ? _popupRoot : gameObject;
        }

        private string FormatLogMessage(string message)
        {
            return $"[{GetType().Name}] {message}";
        }
    }
}
