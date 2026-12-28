using System;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Core.Ad
{
    public class GameOverPopup : MonoBehaviour
    {
        [SerializeField] private Button _endBtn;

        [SerializeField] private Button _retryBtn;

        private Action _onClickCallBack;

        private Action _onRetryCallBack;

        private IInputLockService _inputLock;

        private void Start()
        {
            _endBtn.onClick.RemoveAllListeners();
            _endBtn.onClick.AddListener(OnClick);

            if (_retryBtn != null)
            {
                _retryBtn.onClick.RemoveAllListeners();
                _retryBtn.onClick.AddListener(OnRetryClick);
            }
        }

        private void OnDestroy()
        {
            _inputLock?.Unlock(this);
        }

        [Inject]
        public void Construct(IInputLockService inputLock)
        {
            _inputLock = inputLock;
        }

        public void Show()
        {
            _inputLock?.Lock(this);
            gameObject.SetActive(true);
        }

        public void SetToLobbyCallback(Action changeScene)
        {
            _onClickCallBack = changeScene;
        }

        public void SetRetryCallback(Action retry)
        {
            _onRetryCallBack = retry;
        }

        private void OnClick()
        {
            _onClickCallBack?.Invoke();
        }

        private void OnRetryClick()
        {
            _onRetryCallBack?.Invoke();
        }
    }
}
