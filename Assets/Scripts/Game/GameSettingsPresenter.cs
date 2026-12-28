using System;
using Galaxy.Infrastructure.Audio;
using Galaxy.Infrastructure.Localization;
using Galaxy.Lobby.Screens;
using VContainer;
using VContainer.Unity;

namespace Galaxy.Game
{
    public sealed class GameSettingsPresenter : IStartable, IDisposable
    {
        private readonly ExitButton _settingsButton;

        private readonly SettingsScreen _screen;

        private readonly IAudioService _audio;

        public GameSettingsPresenter([Key("Settings")] ExitButton settingsButton,
            SettingsScreen screen, IAudioService audio)
        {
            _settingsButton = settingsButton;
            _screen = screen;
            _audio = audio;
        }

        public void Start()
        {
            _screen.Initialize(Hide, SetMusicVolume, SetSfxVolume, SetLanguage);
            _settingsButton.SetClickCallback(Show);

            Subscribe();
        }

        public void Dispose()
        {
            Unsubscribe();

            _settingsButton.SetClickCallback(null);
        }

        private void Subscribe()
        {
            _audio.MusicVolumeChanged += OnMusicVolumeChanged;
            _audio.SfxVolumeChanged += OnSfxVolumeChanged;
            LocalizationService.Changed += OnLanguageChanged;
        }

        private void Unsubscribe()
        {
            _audio.MusicVolumeChanged -= OnMusicVolumeChanged;
            _audio.SfxVolumeChanged -= OnSfxVolumeChanged;
            LocalizationService.Changed -= OnLanguageChanged;
        }

        private void Show()
        {
            RefreshValues();
            _screen.Show();
        }

        private void Hide()
        {
            _screen.Hide();
            _audio.Flush();
        }

        private void RefreshValues()
            => _screen.SetValues(_audio.MusicVolume, _audio.SfxVolume, LocalizationService.Current);

        private void SetMusicVolume(float value) => _audio.SetMusicVolume(value);

        private void SetSfxVolume(float value) => _audio.SetSfxVolume(value);

        private void SetLanguage(Language language) => LocalizationService.SetLanguage(language);

        private void OnMusicVolumeChanged(float value) => RefreshValues();

        private void OnSfxVolumeChanged(float value) => RefreshValues();

        private void OnLanguageChanged(Language language) => RefreshValues();
    }
}
