using Galaxy.Infrastructure.Audio;
using Galaxy.Infrastructure.Localization;
using Galaxy.Lobby.Routing;
using Galaxy.Lobby.Screens;
using VContainer.Unity;

namespace Galaxy.Lobby.Presenters
{
    public class SettingPresenter : IInitializable
    {
        private readonly LobbyStateMachine _lobbyStateMachine;

        private readonly SettingsScreen _screen;

        private readonly IAudioService _audio;

        public SettingPresenter(SettingsScreen screen,
            LobbyStateMachine lobbyStateMachine,
            IAudioService audio)
        {
            _screen = screen;
            _lobbyStateMachine = lobbyStateMachine;
            _audio = audio;
        }

        public void Initialize()
        {
            _screen.Initialize(ToMainMenu, SetMusicVolume, SetSfxVolume, SetLanguage);
        }

        public void Activate()
        {
            _screen.SetValues(_audio.MusicVolume, _audio.SfxVolume, LocalizationService.Current);
            _screen.Show();
        }

        public void Deactivate()
        {
            _screen.Hide();
            
            _audio.Flush();
        }

        private void SetMusicVolume(float value) => _audio.SetMusicVolume(value);

        private void SetSfxVolume(float value) => _audio.SetSfxVolume(value);

        private void SetLanguage(Language language) => LocalizationService.SetLanguage(language);

        private void ToMainMenu()
            => ChangeState(LobbyStateId.MainMenu);

        private void ChangeState(LobbyStateId stateId)
        {
            _lobbyStateMachine.ChangeState(stateId);
        }
    }
}
