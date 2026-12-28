using System;
using Galaxy.Infrastructure.Platform;
using Galaxy.Infrastructure.Routing;
using VContainer.Unity;

namespace Galaxy.Bootstrap 
{
    public class BootEntryPoint : IStartable, IDisposable
    {
        private const string LogPrefix = "[Boot]";

        private readonly IGlobalRouter _globalRouter;

        private readonly IPlatformService _platformService;

        private readonly ISaveService _saveServce;

        public BootEntryPoint(IGlobalRouter globalRouter, IPlatformService platformService, ISaveService saveService)
        {
            _globalRouter = globalRouter;
            _platformService = platformService;
            _saveServce = saveService;
        }

        public void Start()
        {
            SaveData data = _saveServce.GetSaveData();
            Log.Info($"{LogPrefix} Save ready. Level {data.Level}, soft {data.SoftValue}");

            _platformService.Ready += ChangeScene;
            
            if (_platformService.IsReady)
                ChangeScene();
        }

        public void Dispose()
        {
            _platformService.Ready -= ChangeScene;
        }

        private void ChangeScene()
        {
            _platformService.Ready -= ChangeScene;
            
            Log.Info($"Platform is mobile {_platformService.IsMobile } " +
                     $"Language {_platformService.Language}");
            
            _globalRouter.ChangeScene(SceneId.Lobby);
            
        }
    }
}
