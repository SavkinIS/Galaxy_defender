using Core;
using Core.Boosts;
using Core.Currency;
using Core.Store;
using Galaxy.Bootstrap;
using Galaxy.Data.Levels;
using Galaxy.Infrastructure.Ads;
using Galaxy.Infrastructure.Audio;
using Galaxy.Infrastructure.Boosters;
using Galaxy.Infrastructure.Leaderboards;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Localization;
using Galaxy.Infrastructure.Platform;
using Galaxy.Infrastructure.Routing;
using Galaxy.Infrastructure.Tutorial;
using UnityEngine;
using UnityEngine.Audio;
using VContainer;
using VContainer.Unity;

public class RootLifetimeScope : LifetimeScope
{
    private const string LogPrefix = "[RootLifetimeScope]";

    private const string BoosterCatalogResourceName = "BoosterCatalog";

    private const string StoreCatalogResourceName = "StoreCatalog";

    private const string LocalizationCatalogResourceName = "LocalizationCatalog";

    private const string LevelCatalogResourceName = "LevelCatalog";

    private const string GenerationSettingsCatalogResourceName = "GenerationSettingsCatalog";

    private const string GlobalRouterObjectName = "GlobalRouter";

    private const string BoosterCatalogAssetPath = "Assets/Resources/BoosterCatalog.asset";

    private const string StoreCatalogAssetPath = "Assets/Resources/StoreCatalog.asset";

    private const string LocalizationTableAssetPath = "Assets/Resources/LocalizationTable.asset";

    private const string LevelCatalogAssetPath = "Assets/Resources/LevelCatalog.asset";

    private const string GenerationSettingsCatalogAssetPath = "Assets/Resources/GenerationSettingsCatalog.asset";

    private const string TutorialOverlayPrefabPath = "Assets/Prefabs/Tutorial/TutorialOverlay.prefab";

    [SerializeField] private LoadingCurtain _loadingCurtain;

    [SerializeField] private TutorialOverlay _tutorialOverlay;

    [SerializeField] private BoosterCatalogSO _boosterCatalog;

    [SerializeField] private StoreCatalogSO _storeCatalog;

    [SerializeField] private AudioMixer _audioMixer;

    [SerializeField] private AudioClip _backgroundMusic;

    [SerializeField] private LocalizationTableSO _localizationTable;

    [SerializeField] private LevelCatalogSO _levelCatalog;

    [SerializeField] private GenerationSettingsCatalogSO _generationSettingsCatalog;

    protected override void Configure(IContainerBuilder builder)
    {
        new PlatformInstaller().Install(builder);

        builder.RegisterComponentInNewPrefab(_loadingCurtain, Lifetime.Singleton)
            .DontDestroyOnLoad().Build();

        builder.Register<GamePauseService>(Lifetime.Singleton);
        builder.Register<InputLockService>(Lifetime.Singleton).AsSelf().As<IInputLockService>();
        builder.Register<TutorialProgress>(Lifetime.Singleton).AsSelf().As<ITutorialProgress>();
        builder.Register<SoftCurrencyService>(Lifetime.Singleton).As<ISoftCurrencyService>();
        builder.RegisterComponentOnNewGameObject<GlobalRouter>(Lifetime.Singleton, GlobalRouterObjectName)
            .DontDestroyOnLoad()
            .As<IGlobalRouter>();
        builder.Register<FileSaveStorage>(Lifetime.Singleton).AsSelf().As<ISaveStorage>();
        builder.Register<SaveService>(Lifetime.Singleton).AsSelf().As<ISaveService>();
        builder.Register<BoosterInventoryService>(Lifetime.Singleton).AsSelf().As<IBoosterInventoryService>();

        RegisterBoosterCatalog(builder);
        RegisterStore(builder);
        RegisterAds(builder);
        RegisterAudio(builder);
        builder.Register<YandexLeaderboardService>(Lifetime.Singleton).AsSelf().As<ILeaderboardService>();
        RegisterLocalization(builder);
        RegisterLevels(builder);
        RegisterTutorial(builder);

        builder.Register<BoosterPurchaseService>(Lifetime.Singleton).AsSelf().As<IBoosterPurchaseService>();

        builder.RegisterEntryPoint<GameReadyNotifier>();

        builder.RegisterComponentOnNewGameObject<SaveOnExitHandler>(Lifetime.Singleton, typeof(SaveOnExitHandler).ToString())
            .DontDestroyOnLoad();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        builder.RegisterComponentOnNewGameObject<SoftCurrencyCheat>(Lifetime.Singleton, typeof(SoftCurrencyCheat).ToString())
            .DontDestroyOnLoad();

        builder.RegisterComponentOnNewGameObject<LocalizationDebugOverlay>(Lifetime.Singleton,
                typeof(LocalizationDebugOverlay).ToString())
            .DontDestroyOnLoad();

        builder.RegisterComponentOnNewGameObject<MapGenerationCheat>(Lifetime.Singleton, typeof(MapGenerationCheat).ToString())
            .DontDestroyOnLoad();
#endif

        builder.RegisterBuildCallback(container =>
        {
            container.Resolve<LoadingCurtain>();

            if (_tutorialOverlay != null)
                container.Resolve<TutorialOverlay>();

            container.Resolve<TutorialTargetRegistry>();

            container.Resolve<SaveOnExitHandler>();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            container.Resolve<SoftCurrencyCheat>();
            container.Resolve<LocalizationDebugOverlay>();
            container.Resolve<MapGenerationCheat>();
#endif
        });
    }

    private void RegisterBoosterCatalog(IContainerBuilder builder)
    {
        BoosterCatalogSO catalog = _boosterCatalog != null
            ? _boosterCatalog
            : Resources.Load<BoosterCatalogSO>(BoosterCatalogResourceName);

        if (catalog == null)
        {
            Log.Error($"{LogPrefix} BoosterCatalogSO is missing. Assign it in the inspector " +
                      $"or place the asset at {BoosterCatalogAssetPath}");
            catalog = ScriptableObject.CreateInstance<BoosterCatalogSO>();
        }

        builder.RegisterInstance(catalog);
    }

    private void RegisterStore(IContainerBuilder builder)
    {
        StoreCatalogSO catalog = _storeCatalog != null
            ? _storeCatalog
            : Resources.Load<StoreCatalogSO>(StoreCatalogResourceName);

        if (catalog == null)
        {
            Log.Error($"{LogPrefix} StoreCatalogSO is missing. Assign it in the inspector " +
                      $"or place the asset at {StoreCatalogAssetPath}");
            catalog = ScriptableObject.CreateInstance<StoreCatalogSO>();
        }

        builder.RegisterInstance(catalog);

#if UNITY_EDITOR
        builder.Register<EditorStorePlatform>(Lifetime.Singleton).AsSelf().As<IStorePlatform>();
#elif Payments_yg
        builder.Register<YandexStorePlatform>(Lifetime.Singleton).AsSelf().As<IStorePlatform>();
#else
        builder.Register<EditorStorePlatform>(Lifetime.Singleton).AsSelf().As<IStorePlatform>();
#endif

        builder.Register<StorePurchaseService>(Lifetime.Singleton).AsSelf().As<IStorePurchaseService>();
    }

    private void RegisterAds(IContainerBuilder builder)
    {
        builder.Register<YandexAdsService>(Lifetime.Singleton).AsSelf().As<IAdsService>();
        builder.Register<InterstitialAdScheduler>(Lifetime.Singleton)
            .AsSelf().As<IInterstitialAdScheduler>();
    }

    private void RegisterAudio(IContainerBuilder builder)
    {
        builder.Register<IAudioService>(
                container => new AudioService(container.Resolve<ISaveService>(), _audioMixer),
                Lifetime.Singleton);

        builder.Register<SfxLibrary>(Lifetime.Singleton);
        builder.Register<SfxPlayer>(Lifetime.Singleton).AsSelf().As<ISfxPlayer>();

        builder.Register<MusicPlayer>(
                container => new MusicPlayer(container.Resolve<IAudioService>(), _backgroundMusic),
                Lifetime.Singleton)
            .AsSelf().As<IMusicPlayer>().As<IStartable>();

        if (_audioMixer == null)
            Log.Info($"{LogPrefix} AudioMixer is not assigned. " +
                     "Volumes will be stored but not applied to mixer groups.");
    }

    private void RegisterLocalization(IContainerBuilder builder)
    {
        LocalizationTableSO table = _localizationTable != null
            ? _localizationTable
            : Resources.Load<LocalizationTableSO>(LocalizationCatalogResourceName);

        if (table == null)
        {
            Log.Info($"{LogPrefix} LocalizationTableSO is missing. " +
                     "Texts will fall back to their keys. Place the asset at " +
                     $"{LocalizationTableAssetPath}");
            table = ScriptableObject.CreateInstance<LocalizationTableSO>();
        }

        builder.RegisterInstance(table);

        builder.RegisterBuildCallback(container =>
        {
            LocalizationService.Initialize(
                table,
                container.Resolve<ISaveService>(),
                container.Resolve<IPlatformService>());
        });
    }

    private void RegisterTutorial(IContainerBuilder builder)
    {
        builder.Register<TutorialService>(Lifetime.Singleton).AsSelf().As<ITutorialService>();
        builder.Register<TutorialTargetRegistry>(Lifetime.Singleton)
            .AsSelf()
            .As<ITutorialTargetRegistry>();

        if (_tutorialOverlay == null)
        {
            Log.Error($"{LogPrefix} TutorialOverlay prefab is missing. Assign " +
                      $"{TutorialOverlayPrefabPath} in the inspector");
            return;
        }

        builder.RegisterComponentInNewPrefab(_tutorialOverlay, Lifetime.Singleton)
            .DontDestroyOnLoad()
            .Build();
    }

    private void RegisterLevels(IContainerBuilder builder)
    {
        LevelCatalogSO catalog = _levelCatalog != null
            ? _levelCatalog
            : Resources.Load<LevelCatalogSO>(LevelCatalogResourceName);

        if (catalog == null)
        {
            Log.Error($"{LogPrefix} LevelCatalogSO is missing. Assign it in the inspector " +
                      $"or place the asset at {LevelCatalogAssetPath}");
            catalog = ScriptableObject.CreateInstance<LevelCatalogSO>();
        }

        builder.RegisterInstance(catalog);

        
        GenerationSettingsCatalogSO generationSettings = _generationSettingsCatalog != null
            ? _generationSettingsCatalog
            : Resources.Load<GenerationSettingsCatalogSO>(GenerationSettingsCatalogResourceName);

        if (generationSettings == null)
        {
            Log.Warn($"{LogPrefix} GenerationSettingsCatalogSO is missing. " +
                     "Run Tools/Galaxy/Rebuild Generation Settings Catalog, then place the asset at " +
                     $"{GenerationSettingsCatalogAssetPath}");
            generationSettings = ScriptableObject.CreateInstance<GenerationSettingsCatalogSO>();
        }

        builder.RegisterInstance(generationSettings);

        builder.Register<GameLaunchContext>(Lifetime.Singleton).AsSelf().As<IGameLaunchContext>();
        builder.Register<LevelProgressService>(Lifetime.Singleton).AsSelf().As<ILevelProgressService>();
        builder.Register<EnemySelector>(Lifetime.Singleton).AsSelf().As<IEnemySelector>();
    }
}
