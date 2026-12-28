using System;
using Galaxy.Infrastructure.Routing;
using VContainer.Unity;

namespace Galaxy.Infrastructure.Platform
{
    public sealed class GameReadyNotifier : IStartable, IDisposable
    {
        private const string LogPrefix = "[GameReady]";

        private readonly IGlobalRouter _router;

        private readonly IPlatformService _platform;

        public GameReadyNotifier(IGlobalRouter router, IPlatformService platform)
        {
            _router = router;
            _platform = platform;

            _router.OnSceneLoaded += OnSceneLoaded;
        }

        public void Start()
        {
           
        }

        public void Dispose()
        {
            _router.OnSceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(bool success)
        {
            if (success == false)
                return;

            _router.OnSceneLoaded -= OnSceneLoaded;

            Log.Info($"{LogPrefix} signal sent");
            _platform.NotifyGameReady();
        }
    }
}
