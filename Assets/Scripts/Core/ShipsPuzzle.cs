using System.Collections.Generic;
using UnityEngine;

public class ShipsPuzzle : MonoBehaviour
{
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
    private int _nextIndex;
    private int _availableWaitingSlots = -1;
    private IReadOnlyList<PathPoint> _battlePoints;
    private EnemyCellConnector _connector;
    private PuzzleGenerationSettingsSO _runtimeSettings;

    private PuzzleGenerationSettingsSO GenerationSettings => _generationSettings != null
        ? _generationSettings
        : _runtimeSettings ?? (_runtimeSettings = PuzzleGenerationSettingsSO.CreateRuntimeDefault());

    public List<ShipData> LaunchTape  => _launchTape;
    public Dictionary<ShipData, ShipView> CreatedShips => _parkingGrid.CreatedShips;
    public int RequestedWaitingSlots => GenerationSettings.ResolvedWaitingSlots;
    public LevelDataSO LevelData => _levelData;
    public PuzzleGenerationSettingsSO CurrentGenerationSettings => GenerationSettings;

    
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
        _availableWaitingSlots = Mathf.Max(0, availableWaitingSlots);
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
            Log.Warn("Гарантированная лента штурмовиков не создана.");
            _nextIndex = -1;
            return;
        }

        if (_parkingGrid.TryPlaceTapeReverse(_launchTape, GetPrefabBySize) == false)
        {
            Log.Error("Solver вернул ленту, но визуальная укладка не прошла.");
            _launchTape = null;
            _nextIndex = -1;
            return;
        }

        _nextIndex = _launchTape.Count - 1;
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
            error = "нет LevelDataSO";
            return false;
        }

        if (_parkingCreator == null)
        {
            error = "ShipParkingCreator не назначен";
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
                error = "solver не нашёл решение";
                return false;
            }

            if (tape.Count == 0)
            {
                error = "на карте нет блоков";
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

    private void PlaceNextShip()
    {
        if (_launchTape == null || _nextIndex < 0)
        {
            Log.Warn("Больше кораблей нет.");
            return;
        }

        ShipData data = _launchTape[_nextIndex];
        
        if (_shipsById.TryGetValue(data.Size, out ShipView prefab) == false || prefab == null)
        {
            Log.Error($"Нет префаба для size={data.Size}");
            _nextIndex--;
            return;
        }

        Log.Info($"Клик: кладу S{_nextIndex + 1}/{_launchTape.Count} size={data.Size} цвет={data.ColorIndex}");

        if (_parkingGrid.TryPlaceOne(data, prefab, _nextIndex) == false)
            Log.Error($"Не удалось поставить S{_nextIndex + 1}");

        _nextIndex--;
        Log.Info(_nextIndex >= 0 ? $"Осталось кликов: {_nextIndex + 1}" : "Лента закончилась.");
    }
}
