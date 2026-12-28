using System;
using System.Collections;
using Core.Currency;
using Galaxy.Infrastructure.Ads;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Core.Ad
{
    public class WinPopup : MonoBehaviour
    {
        private const int DoubleRewardMultiplier = 2;

        [SerializeField] private GameObject _popupRoot;

        [SerializeField] private TMP_Text _rewardText;

        [SerializeField] private Button _finishButton;

        [SerializeField] private Button _doubleButton;

        [SerializeField] private float _doubleCloseDelay = 2f;

        private ISoftCurrencyService _currency;

        private IAdsService _ads;

        private IInputLockService _inputLock;

        private int _reward;

        private bool _hasReward;

        private bool _isDoubled;

        private bool _isShowing;

        private Action _returnToLobbyCallback;

        private Coroutine _closeRoutine;

        public event Action Finished;

        public bool IsShowing => _isShowing;

        private void Awake()
        {
            if (_finishButton != null)
                _finishButton.onClick.AddListener(Finish);

            if (_doubleButton != null)
                _doubleButton.onClick.AddListener(DoubleReward);

            if (_popupRoot != null && _popupRoot != gameObject)
                _popupRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            StopCloseRoutine();

            if (_finishButton != null)
                _finishButton.onClick.RemoveListener(Finish);

            if (_doubleButton != null)
                _doubleButton.onClick.RemoveListener(DoubleReward);

            _inputLock?.Unlock(this);
        }

        [Inject]
        public void Construct(ISoftCurrencyService currency, IAdsService ads, IInputLockService inputLock)
        {
            _currency = currency;
            _ads = ads;
            _inputLock = inputLock;
        }

        public void Show(int reward)
        {
            StopCloseRoutine();

            _reward = Mathf.Max(0, reward);
            _hasReward = _reward > 0;
            _isDoubled = false;
            _isShowing = true;
            _inputLock?.Lock(this);

            if (_finishButton != null)
                _finishButton.interactable = true;

            Grant(_reward);
            RefreshReward();
            RefreshDoubleButton();
            SetVisible(true);
        }

        public void SetToLobbyCallback(Action callback)
        {
            _returnToLobbyCallback = callback;
        }        

        private void DoubleReward()
        {
            if (!_isShowing || _isDoubled || _ads == null)
                return;

            _ads.ShowRewarded(OnDoubleRewardAccepted);
        }

        private void OnDoubleRewardAccepted()
        {
            if (!_isShowing || _isDoubled)
                return;

            _isDoubled = true;
            Grant(_reward);
            RefreshReward();
            RefreshDoubleButton();

            if (_finishButton != null)
                _finishButton.interactable = false;

            StopCloseRoutine();
            _closeRoutine = StartCoroutine(CloseAfterDoubleReward());
        }

        private IEnumerator CloseAfterDoubleReward()
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, _doubleCloseDelay));
            _closeRoutine = null;

            if (!_isShowing)
                yield break;

            Finish();
        }

        private void StopCloseRoutine()
        {
            if (_closeRoutine == null)
                return;

            StopCoroutine(_closeRoutine);
            _closeRoutine = null;
        }

        private void Finish()
        {
            if (!_isShowing)
                return;

            _isShowing = false;
            SetVisible(false);
            _inputLock?.Unlock(this);
            Finished?.Invoke();

            _returnToLobbyCallback?.Invoke();
        }

        private void Grant(int amount)
        {
            if (amount <= 0)
                return;

            _currency?.Add(amount);
        }

        private void RefreshReward()
        {
            if (_rewardText == null)
                return;

            if (!_hasReward)
            {
                _rewardText.gameObject.SetActive(false);
                return;
            }

            _rewardText.gameObject.SetActive(true);

            int shownReward = _isDoubled ? _reward * DoubleRewardMultiplier : _reward;
            _rewardText.text = LocalizationService.Format(LocalizationKeys.Popup.WinReward, shownReward);
        }

        private void RefreshDoubleButton()
        {
            if (_doubleButton == null)
                return;

            _doubleButton.gameObject.SetActive(_hasReward && !_isDoubled);
        }

        private void SetVisible(bool isVisible)
        {
            GameObject root = _popupRoot != null ? _popupRoot : gameObject;

            if (!isVisible)
            {
                root.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            root.SetActive(true);
        }
    }
}
