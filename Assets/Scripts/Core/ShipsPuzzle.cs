using System.Collections.Generic;
using UnityEngine;

public class ShipsPuzzle : MonoBehaviour
{
    private const int UnconfiguredWaitingSlots = -1;

    private const int MinimumWaitingSlots = 0;

    private const string MissingLevelDataMessage = "нет LevelDataSO";

    private const string MissingParkingCreatorMessage = "ShipParkingCreator не назначен";

    private const string SolverNoSolutionMessage = "solver не нашёл решение";

    private const string EmptyMapMessage = "на карте нет блоков";

    private const string LaunchTapeNotCreatedMessage = "Гарантированная лента штурмовиков не создана.";

    private const string VisualPlacementFailedMessage = "Solver вернул ленту, но визуальная укладка не прошла.";

    [SerializeField] private ShipView _shipViewS1;

    [SerializeField] private ShipView _shipViewS2;

    [SerializeField] private ShipView _shipViewS3;

    [SerializeField] private ShipParkingCreator _parkingCreator;

    [SerializeField] private ParkingGrid _parkingGrid;

    [SerializeField] private LevelDataSO _levelData;

    [SerializeField] private PuzzleGenerationSettingsSO _generationSettings;

    [SerializeField] private bool _debugLogs = true;

    private Dictionary<int, ShipView> _shipsById;

    private List<ShipData> _launchTape;

    private int _availableWaitingSlots = UnconfiguredWaitingSlots;

    private IReadOnlyList<PathPoint> _battlePoints;

    private EnemyCellConnector _connector;

    private PuzzleGenerationSettingsSO _runtimeSettings;

    public Dictionary<ShipData, ShipView> CreatedShips => _parkingGrid.CreatedShips;

    public int RequestedWaitingSlots => GenerationSettings.ResolvedWaitingSlots;

    public LevelDataSO LevelData => _levelData;

    public PuzzleGenerationSettingsSO CurrentGenerationSettings => GenerationSettings;

    private PuzzleGenerationSettingsSO GenerationSettings => _generationSettings != null
        ? _generationSettings
        : _runtimeSettings ?? (_runtimeSettings = PuzzleGenerationSettingsSO.CreateRuntimeDefault());

    public void ApplyLevelData(LevelDataSO levelData)
    {
        if (levelData != null)
            _levelData = levelData;
    }

   public void ApplyGenerationSettings(PuzzleGenerationSettingsSO settings)
    {
        if (settings != null)
            _generationSettings = settings;
    }

    public void ConfigureGeneration(int availableWaitingSlots,
        IReadOnlyList<PathPoint> battlePoints, EnemyCellConnector connector)
    {
        _availableWaitingSlots = Mathf.Max(MinimumWaitingSlots, availableWaitingSlots);
        _battlePoints = battlePoints;
        _connector = connector;
    }

    public void Initialize()
    {
        Log.Enabled = _debugLogs && Debug.isDebugBuild;
        _parkingCreator.Configure(GenerationSettings);
        if (_availableWaitingSlots >= 0 && _availableWaitingSlots < RequestedWaitingSlots)
            Log.Warn($"Профиль запрашивает {RequestedWaitingSlots} мест ожидания, доступно {_availableWaitingSlots}. Генерация использует фактический лимит.");

        _shipsById = new Dictionary<int, ShipView>
        {
            { _parkingCreator.SmallShipSize, _shipViewS1 },
            { _parkingCreator.MediumShipSize, _shipViewS2 },
            { _parkingCreator.LargeShipSize, _shipViewS3 },
        };

        var solver = new GuaranteedLaunchTapeSolver(
            _parkingCreator,
            _parkingGrid,
            GenerationSettings,
            _availableWaitingSlots,
            _battlePoints,
            _connector);
        _launchTape = solver.Build(_levelData);

        if (_launchTape == null || _launchTape.Count == 0)
        {
            Log.Warn(LaunchTapeNotCreatedMessage);
            return;
        }

        if (_parkingGrid.TryPlaceTapeReverse(_launchTape, GetPrefabBySize) == false)
        {
            Log.Error(VisualPlacementFailedMessage);
            _launchTape = null;
            return;
        }

        Log.Info($"Гарантированная лента размещена. Кораблей={_launchTape.Count}, слотов={solver.WaitSlots}.");
    }

    public bool HasClearExit(RimPlacement placement)
    {
      return _parkingGrid.HasClearedExit(placement);
    }

    public void ReleaseShipCells(RimPlacement placement, int size)
    {
      _parkingGrid.ReleaseOccupiedCells(placement.FrontX, placement.FrontY, placement.Dx, placement.Dy, size);
    }

    public bool TryBuildDiagnosticTape(LevelDataSO level, PuzzleGenerationSettingsSO settings,
        out int shipCount, out int waitSlots, out string error)
    {
        shipCount = 0;
        waitSlots = 0;
        error = null;

        if (level == null)
        {
            error = MissingLevelDataMessage;
            return false;
        }

        if (_parkingCreator == null)
        {
            error = MissingParkingCreatorMessage;
            return false;
        }

        PuzzleGenerationSettingsSO effective = settings != null ? settings : GenerationSettings;
        bool previousLogEnabled = Log.Enabled;
        Log.Enabled = false;

        try
        {
            var solver = new GuaranteedLaunchTapeSolver(
                _parkingCreator,
                _parkingGrid,
                effective,
                _availableWaitingSlots,
                _battlePoints,
                _connector);

            waitSlots = solver.WaitSlots;

            List<ShipData> tape = solver.Build(level);

            if (tape == null)
            {
                error = SolverNoSolutionMessage;
                return false;
            }

            if (tape.Count == 0)
            {
                error = EmptyMapMessage;
                return false;
            }

            shipCount = tape.Count;
            return true;
        }
        catch (System.Exception exception)
        {
            error = exception.Message;
            return false;
        }
        finally
        {
            Log.Enabled = previousLogEnabled;
        }
    }

    private ShipView GetPrefabBySize(int size)
    {
        return _shipsById.TryGetValue(size, out ShipView prefab) ? prefab : null;
    }
}
