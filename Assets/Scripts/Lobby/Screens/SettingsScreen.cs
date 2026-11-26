using System;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Galaxy.Lobby.Screens
{
    public class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Button _toMainMenuBtn;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Button _ruButton;
        [SerializeField] private Button _enButton;
        [SerializeField] private Button _trButton;
        [SerializeField] private TMP_Text _languageLabel;

        private Action _toMainMenu;
        private Action<float> _musicChanged;
        private Action<float> _sfxChanged;
        private Action<Language> _languageChanged;

        public void OnEnable()
        {
            Subscribe();
        }

        public void OnDisable()
        {
            Unsubscribe();
        }

        public void Initialize(Action toMainMenu, Action<float> musicChanged,
            Action<float> sfxChanged, Action<Language> languageChanged)
        {
            _toMainMenu = toMainMenu;
            _musicChanged = musicChanged;
            _sfxChanged = sfxChanged;
            _languageChanged = languageChanged;

            gameObject.SetActive(false);
        }

        public void SetValues(float musicVolume, float sfxVolume, Language language)
        {
            if (_musicSlider != null)
                _musicSlider.SetValueWithoutNotify(Mathf.Clamp01(musicVolume));

            if (_sfxSlider != null)
                _sfxSlider.SetValueWithoutNotify(Mathf.Clamp01(sfxVolume));

            if (_languageLabel != null)
                _languageLabel.text = language.ToDisplayName();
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

        private void Subscribe()
        {
            Unsubscribe();

            if (_toMainMenuBtn != null)
                _toMainMenuBtn.onClick.AddListener(ToMainMenu);

            if (_musicSlider != null)
                _musicSlider.onValueChanged.AddListener(OnMusicChanged);

            if (_sfxSlider != null)
                _sfxSlider.onValueChanged.AddListener(OnSfxChanged);

            if (_ruButton != null)
                _ruButton.onClick.AddListener(SelectRu);

            if (_enButton != null)
                _enButton.onClick.AddListener(SelectEn);

            if (_trButton != null)
                _trButton.onClick.AddListener(SelectTr);
        }

        private void Unsubscribe()
        {
            if (_toMainMenuBtn != null)
                _toMainMenuBtn.onClick.RemoveListener(ToMainMenu);

            if (_musicSlider != null)
                _musicSlider.onValueChanged.RemoveListener(OnMusicChanged);

            if (_sfxSlider != null)
                _sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);

            if (_ruButton != null)
                _ruButton.onClick.RemoveListener(SelectRu);

            if (_enButton != null)
                _enButton.onClick.RemoveListener(SelectEn);

            if (_trButton != null)
                _trButton.onClick.RemoveListener(SelectTr);
        }

        private void OnMusicChanged(float value) => _musicChanged?.Invoke(value);

        private void OnSfxChanged(float value) => _sfxChanged?.Invoke(value);

        private void SelectRu() => SelectLanguage(Language.Ru);

        private void SelectEn() => SelectLanguage(Language.En);

        private void SelectTr() => SelectLanguage(Language.Tr);

        private void SelectLanguage(Language language)
        {
            _languageChanged?.Invoke(language);

            if (_languageLabel != null)
                _languageLabel.text = language.ToDisplayName();
        }

        private void ToMainMenu() => _toMainMenu?.Invoke();
    }
}
