using System;
using System.Collections.Generic;
using Galaxy.Infrastructure.Leaderboards;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Galaxy.Lobby.Screens
{
    public class LeaderboardScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        [SerializeField] private Button _toMainMenuBtn;

        [SerializeField] private RectTransform _content;

        [SerializeField] private LeaderboardRowView _rowTemplate;

        [SerializeField] private TMP_Text _messageText;

        public event Action BackRequested;

        private void OnEnable()
        {
            if (_toMainMenuBtn != null)
                _toMainMenuBtn.onClick.AddListener(ToMainMenu);
        }

        private void OnDisable()
        {
            if (_toMainMenuBtn != null)
                _toMainMenuBtn.onClick.RemoveListener(ToMainMenu);
        }

        public void Initialize()
        {
            gameObject.SetActive(false);
        }

        public void Show()
        {
            gameObject.SetActive(true);

            if (_canvasGroup != null)
                _canvasGroup.alpha = 1f;
        }

        public void Hide()
        {
            if (_canvasGroup != null)
                _canvasGroup.alpha = 0f;

            gameObject.SetActive(false);
        }

        public void ShowLoading()
        {
            ClearRows();
            ShowMessage(LocalizationService.Get(LocalizationKeys.Common.Loading));
        }

        public void SetEntries(IReadOnlyList<LeaderboardEntry> entries)
        {
            ClearRows();

            if (entries == null || entries.Count == 0)
            {
                ShowMessage(LocalizationService.Get(LocalizationKeys.Leaderboard.Empty));
                return;
            }

            HideMessage();

            if (_content == null || _rowTemplate == null)
                return;

            for (int i = 0; i < entries.Count; i++)
            {
                LeaderboardRowView row = Instantiate(_rowTemplate, _content);
                row.gameObject.SetActive(true);
                row.Bind(entries[i]);
            }
        }

        private void ShowMessage(string message)
        {
            if (_messageText == null)
                return;

            _messageText.text = message;
            _messageText.gameObject.SetActive(true);
        }

        private void HideMessage()
        {
            if (_messageText != null)
                _messageText.gameObject.SetActive(false);
        }

        private void ClearRows()
        {
            if (_content == null)
                return;

            for (int i = _content.childCount - 1; i >= 0; i--)
            {
                GameObject child = _content.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
        }

        private void ToMainMenu() => BackRequested?.Invoke();
    }
}
