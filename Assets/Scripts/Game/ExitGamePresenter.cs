using System;
using Core.UI;
using Galaxy.Infrastructure.Routing;
using Galaxy.Infrastructure.Tutorial;
using VContainer;
using VContainer.Unity;

namespace Galaxy.Game
{
    public sealed class ExitGamePresenter : IStartable, IDisposable
    {
        private const string LogPrefix = "[Exit]";

        private readonly ExitButton _exitButton;

        private readonly ConfirmPopup _confirmPopup;

        private readonly ITutorialService _tutorial;

        private readonly IGlobalRouter _globalRouter;

        [Inject]
        public ExitGamePresenter(ExitButton exitButton, ConfirmPopup confirmPopup,
            ITutorialService tutorial, IGlobalRouter globalRouter)
        {
            _exitButton = exitButton;
            _confirmPopup = confirmPopup;
            _tutorial = tutorial;
            _globalRouter = globalRouter;
        }

        public void Start()
        {
            _exitButton.SetClickCallback(OnExitClicked);
        }

        public void Dispose()
        {
            _exitButton.SetClickCallback(null);
        }

        private void OnExitClicked()
        {
            if (_tutorial != null && _tutorial.IsActive)
            {
                Log.Info(LogPrefix + " Blocked: tutorial is active");
                return;
            }

            _confirmPopup.Show(ConfirmExit);
        }

        private void ConfirmExit()
        {
            _globalRouter.ChangeScene(SceneId.Lobby);
        }
    }
}
