using System;
using System.Collections.Generic;
using Galaxy.Infrastructure.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Galaxy.Lobby.Screens
{
    public class SettingsScreen : MonoBehaviour
    {
        private static readonly Language[] Languages =
        {
            Language.Ru,
            Language.En,
            Language.Tr
        };

        [SerializeField] private CanvasGroup _canvasGroup;

        [SerializeField] private Button _toMainMenuBtn;

        [SerializeField] private Slider _musicSlider;

        [SerializeField] private Slider _sfxSlider;

        [SerializeField] private TMP_Dropdown _languageDropdown;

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

            SetupLanguageDropdown();

            gameObject.SetActive(false);
        }

        public void SetValues(float musicVolume, float sfxVolume, Language language)
        {
            if (_musicSlider != null)
                _musicSlider.SetValueWithoutNotify(Mathf.Clamp01(musicVolume));

            if (_sfxSlider != null)
                _sfxSlider.SetValueWithoutNotify(Mathf.Clamp01(sfxVolume));

            if (_languageDropdown != null)
            {
                int index = Array.IndexOf(Languages, language);

                if (index >= 0)
                    _languageDropdown.SetValueWithoutNotify(index);
            }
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

            if (_languageDropdown != null)
                _languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
        }

        private void Unsubscribe()
        {
            if (_toMainMenuBtn != null)
                _toMainMenuBtn.onClick.RemoveListener(ToMainMenu);

            if (_musicSlider != null)
                _musicSlider.onValueChanged.RemoveListener(OnMusicChanged);

            if (_sfxSlider != null)
                _sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);

            if (_languageDropdown != null)
                _languageDropdown.onValueChanged.RemoveListener(OnLanguageChanged);
        }

        private void OnMusicChanged(float value) => _musicChanged?.Invoke(value);

        private void OnSfxChanged(float value) => _sfxChanged?.Invoke(value);

        private void OnLanguageChanged(int index)
        {
            if (index < 0 || index >= Languages.Length)
                return;

            _languageChanged?.Invoke(Languages[index]);
        }

        private void SetupLanguageDropdown()
        {
            if (_languageDropdown == null)
                _languageDropdown = GetComponentInChildren<TMP_Dropdown>(true);

            if (_languageDropdown == null)
                return;

            List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();

            foreach (Language language in Languages)
                options.Add(new TMP_Dropdown.OptionData(language.ToDisplayName()));

            _languageDropdown.ClearOptions();
            _languageDropdown.AddOptions(options);
        }

        private void ToMainMenu() => _toMainMenu?.Invoke();
    }
}
