using System;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Core.UI
{
    public sealed class ConfirmPopup : MonoBehaviour
    {
        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private Button _declineButton;

        private IInputLockService _inputLock;
        private GamePauseService _pauseService;
        private Action _onConfirm;
        private Action _onDecline;
        private bool _isVisible;

        public bool IsVisible => _isVisible;

        [Inject]
        public void Construct(IInputLockService inputLock, GamePauseService pauseService)
        {
            _inputLock = inputLock;
            _pauseService = pauseService;
        }

        private void Awake()
        {
            if (_confirmButton != null)
                _confirmButton.onClick.AddListener(Confirm);

            if (_declineButton != null)
                _declineButton.onClick.AddListener(Decline);
        }

        private void OnDestroy()
        {
            if (_confirmButton != null)
                _confirmButton.onClick.RemoveListener(Confirm);

            if (_declineButton != null)
                _declineButton.onClick.RemoveListener(Decline);

            _inputLock?.Unlock(this);

            if (_isVisible)
                _pauseService?.Resume(this);
        }

        public void Show(Action onConfirm, Action onDecline = null)
            => Show(LocalizationService.Get(LocalizationKeys.Popup.ExitConfirm), onConfirm, onDecline);

        public void Show(string message, Action onConfirm, Action onDecline = null)
        {
            if (_isVisible)
                return;

            _isVisible = true;
            _onConfirm = onConfirm;
            _onDecline = onDecline;

            if (_messageText != null)
                _messageText.text = message;

            GetRoot().SetActive(true);
            gameObject.SetActive(true);

            _inputLock?.Lock(this);
            _pauseService?.Pause(this);
        }

        private void Confirm()
        {
            if (!_isVisible)
                return;

            Action callback = _onConfirm;
            Hide();
            callback?.Invoke();
        }

        private void Decline()
        {
            if (!_isVisible)
                return;

            Action callback = _onDecline;
            Hide();
            callback?.Invoke();
        }

        private void Hide()
        {
            _isVisible = false;
            _onConfirm = null;
            _onDecline = null;

            GetRoot().SetActive(false);

            if (_popupRoot != null && _popupRoot != gameObject)
                gameObject.SetActive(false);

            _inputLock?.Unlock(this);
            _pauseService?.Resume(this);
        }

        private GameObject GetRoot() => _popupRoot != null ? _popupRoot : gameObject;
    }
}
