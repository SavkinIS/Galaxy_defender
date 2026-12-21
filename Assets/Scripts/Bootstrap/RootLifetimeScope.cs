using Core;
using Core.Boosts;
using Core.Currency;
using Core.Store;
using Galaxy.Bootstrap;
using Galaxy.Data.Levels;
using Galaxy.Infrastructure.Ads;
using Galaxy.Infrastructure.Audio;
using Galaxy.Infrastructure.Boosters;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Localization;
using Galaxy.Infrastructure.Parallax;
using Galaxy.Infrastructure.Platform;
using Galaxy.Infrastructure.Routing;
using Galaxy.Infrastructure.Tutorial;
using UnityEngine;
using UnityEngine.Audio;
using VContainer;
using VContainer.Unity;

public class RootLifetimeScope : LifetimeScope
{
    [SerializeField] private LoadingCurtain _loadingCurtain;
    [SerializeField] private TutorialOverlay _tutorialOverlay;
    [SerializeField] private BoosterCatalogSO _boosterCatalog;
    [SerializeField] private StoreCatalogSO _storeCatalog;
    [SerializeField] private ParallaxViewHolder _parallaxViewHolder;
    [SerializeField] private ParallaxSettingSO _parallaxSetting;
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
        builder.RegisterComponentOnNewGameObject<GlobalRouter>(Lifetime.Singleton, "GlobalRouter")
            .DontDestroyOnLoad()
            .As<IGlobalRouter>();
        builder.Register<FileSaveStorage>(Lifetime.Singleton).AsSelf().As<ISaveStorage>();
        builder.Register<SaveService>(Lifetime.Singleton).AsSelf().As<ISaveService>();
        builder.Register<BoosterInventoryService>(Lifetime.Singleton).AsSelf().As<IBoosterInventoryService>();

        RegisterBoosterCatalog(builder);
        RegisterStore(builder);
        RegisterAds(builder);
        RegisterParallax(builder);
        RegisterAudio(builder);
        RegisterLocalization(builder);
        RegisterLevels(builder);
        RegisterTutorial(builder);

        builder.Register<BoosterPurchaseService>(Lifetime.Singleton).AsSelf().As<IBoosterPurchaseService>();

        builder.RegisterEntryPoint<GameReadyNotifier>();

        builder.RegisterComponentOnNewGameObject<SaveOnExitHandler>(Lifetime.Singleton, "SaveOnExitHandler")
            .DontDestroyOnLoad();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        builder.RegisterComponentOnNewGameObject<SoftCurrencyCheat>(Lifetime.Singleton, "SoftCurrencyCheat")
            .DontDestroyOnLoad();

        builder.RegisterComponentOnNewGameObject<LocalizationDebugOverlay>(Lifetime.Singleton,
                "LocalizationDebugOverlay")
            .DontDestroyOnLoad();

        builder.RegisterComponentOnNewGameObject<MapGenerationCheat>(Lifetime.Singleton, "MapGenerationCheat")
            .DontDestroyOnLoad();
#endif

        builder.RegisterBuildCallback(container =>
        {
            container.Resolve<LoadingCurtain>();

            if (_tutorialOverlay != null)
                container.Resolve<TutorialOverlay>();

            container.Resolve<TutorialTargetRegistry>();

            if (_parallaxViewHolder != null)
                container.Resolve<ParallaxViewHolder>();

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
            : Resources.Load<BoosterCatalogSO>("BoosterCatalog");

        if (catalog == null)
        {
            Log.Error("[RootLifetimeScope] BoosterCatalogSO is missing. Assign it in the inspector " +
                      "or place the asset at Assets/Resources/BoosterCatalog.asset");
            catalog = ScriptableObject.CreateInstance<BoosterCatalogSO>();
        }

        builder.RegisterInstance(catalog);
    }

    private void RegisterStore(IContainerBuilder builder)
    {
        StoreCatalogSO catalog = _storeCatalog != null
            ? _storeCatalog
            : Resources.Load<StoreCatalogSO>("StoreCatalog");

        if (catalog == null)
        {
            Log.Error("[RootLifetimeScope] StoreCatalogSO is missing. Assign it in the inspector " +
                      "or place the asset at Assets/Resources/StoreCatalog.asset");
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

    private void RegisterParallax(IContainerBuilder builder)
    {
        ParallaxSettingSO setting = _parallaxSetting != null
            ? _parallaxSetting
            : Resources.Load<ParallaxSettingSO>("ParallaxCatalog");

        if (setting == null)
        {
            Log.Error("[RootLifetimeScope] ParallaxSettingSO is missing. Assign it in the inspector " +
                      "or place the asset at Assets/Resources/ParallaxCatalog.asset");
            setting = ScriptableObject.CreateInstance<ParallaxSettingSO>();
        }

        builder.RegisterInstance(setting);

        if (_parallaxViewHolder == null)
        {
            Log.Error("[RootLifetimeScope] ParallaxViewHolder prefab is missing. Assign " +
                      "Assets/Prefabs/Parallax/Parallaxes.prefab in the inspector");
            return;
        }

        builder.RegisterComponentInNewPrefab(_parallaxViewHolder, Lifetime.Singleton)
            .DontDestroyOnLoad()
            .Build();

        builder.Register<ParallaxSystem>(Lifetime.Singleton).As<IParallaxSystem>().As<IStartable>();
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
            Log.Info("[RootLifetimeScope] AudioMixer is not assigned. " +
                     "Volumes will be stored but not applied to mixer groups.");
    }

    private void RegisterLocalization(IContainerBuilder builder)
    {
        LocalizationTableSO table = _localizationTable != null
            ? _localizationTable
            : Resources.Load<LocalizationTableSO>("LocalizationTable");

        if (table == null)
        {
            Log.Info("[RootLifetimeScope] LocalizationTableSO is missing. " +
                     "Texts will fall back to their keys. Place the asset at " +
                     "Assets/Resources/LocalizationTable.asset");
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
            Log.Error("[RootLifetimeScope] TutorialOverlay prefab is missing. Assign " +
                      "Assets/Prefabs/Tutorial/TutorialOverlay.prefab in the inspector");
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
            : Resources.Load<LevelCatalogSO>("LevelCatalog");

        if (catalog == null)
        {
            Log.Error("[RootLifetimeScope] LevelCatalogSO is missing. Assign it in the inspector " +
                      "or place the asset at Assets/Resources/LevelCatalog.asset");
            catalog = ScriptableObject.CreateInstance<LevelCatalogSO>();
        }

        builder.RegisterInstance(catalog);

        GenerationSettingsCatalogSO generationSettings = _generationSettingsCatalog != null
            ? _generationSettingsCatalog
            : Resources.Load<GenerationSettingsCatalogSO>("GenerationSettingsCatalog");

        if (generationSettings == null)
        {
            Log.Warn("[RootLifetimeScope] GenerationSettingsCatalogSO is missing. " +
                     "Run Tools/Galaxy/Rebuild Generation Settings Catalog, then place the asset at " +
                     "Assets/Resources/GenerationSettingsCatalog.asset");
            generationSettings = ScriptableObject.CreateInstance<GenerationSettingsCatalogSO>();
        }

        builder.RegisterInstance(generationSettings);

        builder.Register<GameLaunchContext>(Lifetime.Singleton).AsSelf().As<IGameLaunchContext>();
        builder.Register<LevelProgressService>(Lifetime.Singleton).AsSelf().As<ILevelProgressService>();
        builder.Register<EnemySelector>(Lifetime.Singleton).AsSelf().As<IEnemySelector>();
    }
}
