using Galaxy.Lobby.Presenters;
using Galaxy.Lobby.Routing;

namespace Galaxy.Lobby.States
{
    public class LeaderboardState : ILobbyState
    {
        private readonly LeaderboardPresenter _presenter;

        public LeaderboardState(LeaderboardPresenter presenter)
        {
            _presenter = presenter;
        }

        public LobbyStateId Id => LobbyStateId.Leaderboard;

        public void Enter()
        {
            _presenter.Activate();
        }

        public void Exit()
        {
            _presenter.Deactivate();
        }
    }
}
