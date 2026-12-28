using System;
using System.Collections.Generic;
using Galaxy.Infrastructure.Leaderboards;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Localization;
using Galaxy.Lobby.Routing;
using Galaxy.Lobby.Screens;
using VContainer.Unity;

namespace Galaxy.Lobby.Presenters
{
    public class LeaderboardPresenter : IInitializable, IDisposable
    {
        private const int TopPlayersCount = 10;

        private const int AroundPlayersCount = 5;

        private readonly LeaderboardScreen _screen;

        private readonly LobbyStateMachine _stateMachine;

        private readonly ILeaderboardService _leaderboard;

        private readonly ILevelProgressService _progress;

        private IReadOnlyList<LeaderboardEntry> _lastEntries;

        private bool _isActive;

        public LeaderboardPresenter(LeaderboardScreen screen,
            LobbyStateMachine stateMachine,
            ILeaderboardService leaderboard,
            ILevelProgressService progress)
        {
            _screen = screen;
            _stateMachine = stateMachine;
            _leaderboard = leaderboard;
            _progress = progress;
        }

        public void Initialize()
        {
            _screen.BackRequested += ToMainMenu;
            _screen.Initialize();

            _leaderboard.EntriesReceived += OnEntriesReceived;
            LocalizationService.Changed += OnLanguageChanged;
        }

        public void Dispose()
        {
            _screen.BackRequested -= ToMainMenu;

            _leaderboard.EntriesReceived -= OnEntriesReceived;
            LocalizationService.Changed -= OnLanguageChanged;
        }

        public void Activate()
        {
            _isActive = true;
            _lastEntries = null;

            _screen.Show();
            _screen.ShowLoading();

            int completedLevels = Math.Max(0, _progress.CurrentLevel - 1);
            _leaderboard.SubmitCompletedLevels(completedLevels);
            _leaderboard.RequestTop(TopPlayersCount, AroundPlayersCount);
        }

        public void Deactivate()
        {
            _isActive = false;
            _screen.Hide();
        }

        private void OnEntriesReceived(IReadOnlyList<LeaderboardEntry> entries)
        {
            _lastEntries = entries;

            if (_isActive)
                _screen.SetEntries(entries);
        }

        private void OnLanguageChanged(Language language)
        {
            if (!_isActive || _lastEntries == null)
                return;

            _screen.SetEntries(_lastEntries);
        }

        private void ToMainMenu()
            => _stateMachine.ChangeState(LobbyStateId.MainMenu);
    }
}
