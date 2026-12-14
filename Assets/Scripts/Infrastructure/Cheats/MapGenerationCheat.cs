#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Galaxy.Data.Levels;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Routing;
using UnityEngine;
using VContainer;

public sealed class MapGenerationCheat : MonoBehaviour
{
    private const float PanelWidth = 780f;

    private static readonly PuzzleDifficulty[] AllDifficulties =
    {
        PuzzleDifficulty.Training,
        PuzzleDifficulty.Easy,
        PuzzleDifficulty.Medium,
        PuzzleDifficulty.Hard,
        PuzzleDifficulty.Hardcore
    };

    [SerializeField] private KeyCode _toggleKey = KeyCode.M;

    private readonly List<ScanResult> _results = new();
    private readonly List<ScanResult> _failures = new();
    private readonly HashSet<PuzzleDifficulty> _scanDifficulties = new()
    {
        PuzzleDifficulty.Training,
        PuzzleDifficulty.Easy,
        PuzzleDifficulty.Medium,
        PuzzleDifficulty.Hard,
        PuzzleDifficulty.Hardcore
    };
    private readonly Dictionary<PuzzleDifficulty, PuzzleGenerationSettingsSO> _runtimeSettings = new();

    private ILevelProgressService _progressService;
    private IGameLaunchContext _launchContext;
    private IGlobalRouter _router;
    private LevelCatalogSO _levelCatalog;
    private GenerationSettingsCatalogSO _generationSettingsCatalog;

    private bool _visible;
    private Vector2 _scroll;
    private int _manualMapIndex;
    private PuzzleDifficulty _manualDifficulty = PuzzleDifficulty.Medium;
    private bool _scanRunning;
    private Coroutine _scanCoroutine;
    private PuzzleGenerationSettingsSO _fallbackSettings;
    private int _scanTotal;
    private int _scanDone;
    private int _scanOk;
    private int _scanFailed;
    private string _status = string.Empty;

    [Inject]
    public void Construct(ILevelProgressService progressService,
        IGameLaunchContext launchContext,
        IGlobalRouter router,
        LevelCatalogSO levelCatalog,
        GenerationSettingsCatalogSO generationSettingsCatalog)
    {
        _progressService = progressService;
        _launchContext = launchContext;
        _router = router;
        _levelCatalog = levelCatalog;
        _generationSettingsCatalog = generationSettingsCatalog;
    }

    private int MapCount => _levelCatalog != null ? _levelCatalog.Count : 0;

    private void Update()
    {
        if (Input.GetKeyDown(_toggleKey) == false)
            return;

        if (_visible && GUIUtility.keyboardControl != 0)
            return;

        _visible = !_visible;

        if (_visible)
            SyncManualSelection();
    }

    private void OnDestroy()
    {
        if (_scanCoroutine != null)
        {
            StopCoroutine(_scanCoroutine);
            _scanCoroutine = null;
        }

        foreach (PuzzleGenerationSettingsSO settings in _runtimeSettings.Values)
            DestroySettings(settings);

        _runtimeSettings.Clear();

        DestroySettings(_fallbackSettings);
        _fallbackSettings = null;
    }

    private static void DestroySettings(PuzzleGenerationSettingsSO settings)
    {
        if (settings == null)
            return;

        if (Application.isPlaying)
            Destroy(settings);
        else
            DestroyImmediate(settings);
    }

    private void OnGUI()
    {
        if (_visible == false)
            return;

        Rect panel = new Rect(8f, 8f, PanelWidth, Screen.height - 16f);
        GUI.Box(panel, GUIContent.none);

        GUILayout.BeginArea(new Rect(panel.x + 8f, panel.y + 8f, panel.width - 16f, panel.height - 16f));

        DrawHeader();
        DrawCurrentState();
        DrawManualControls();
        DrawScanControls();
        DrawScanSummary();
        DrawResults();

        GUILayout.EndArea();
    }

    private void DrawHeader()
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label("Генерация карт · дев-чит");
        GUILayout.FlexibleSpace();
        GUILayout.Label($"{_toggleKey} — закрыть");
        GUILayout.EndHorizontal();
    }

    private void DrawCurrentState()
    {
        int level = _progressService != null ? _progressService.CurrentLevel : 1;
        GUILayout.Label($"Уровень кампании {level} (сложность {CampaignDifficulty()}) · карт в каталоге: {MapCount}");

        if (_launchContext == null)
            return;

        GUILayout.Label(_launchContext.HasMapOverride
            ? $"Чит-оверрайд: карта #{_launchContext.MapOverride}, сложность {_launchContext.DifficultyOverride}"
            : "Чит-оверрайд выключен: карту и сложность выбирает игра");
    }

    private void DrawManualControls()
    {
        GUILayout.Space(6);
        GUILayout.Label("Ручная проверка карты");

        GUILayout.BeginHorizontal();
        for (int i = 0; i < AllDifficulties.Length; i++)
        {
            PuzzleDifficulty difficulty = AllDifficulties[i];
            if (DrawSelectable(difficulty.ToString(), _manualDifficulty == difficulty, 110f))
                _manualDifficulty = difficulty;
        }
        GUILayout.EndHorizontal();

        if (MapCount == 0)
        {
            GUILayout.Label("Каталог карт пуст — проверять нечего.");
            return;
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label("Карта", GUILayout.Width(48));

        if (GUILayout.Button("-10", GUILayout.Width(44)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex - 10, 0, MapCount - 1);
        if (GUILayout.Button("-1", GUILayout.Width(38)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex - 1, 0, MapCount - 1);

        _manualMapIndex = Mathf.RoundToInt(
            GUILayout.HorizontalSlider(_manualMapIndex, 0, MapCount - 1, GUILayout.Width(250)));

        if (GUILayout.Button("+1", GUILayout.Width(38)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex + 1, 0, MapCount - 1);
        if (GUILayout.Button("+10", GUILayout.Width(44)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex + 10, 0, MapCount - 1);

        LevelDataSO level = _levelCatalog.Get(_manualMapIndex);
        GUILayout.Label($"#{_manualMapIndex}" + (level != null ? $" {level.name}" : " —"));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Показать эту карту", GUILayout.Height(24)))
            ApplyManual();
        if (GUILayout.Button("Сбросить оверрайд", GUILayout.Height(24)))
            ClearOverride(false);
        if (GUILayout.Button("Сбросить и перезапустить", GUILayout.Height(24)))
            ClearOverride(true);
        GUILayout.EndHorizontal();
    }

    private bool DrawSelectable(string title, bool selected, float width)
    {
        Color previous = GUI.backgroundColor;

        if (selected)
            GUI.backgroundColor = new Color(0.4f, 0.85f, 0.4f);

        bool pressed = GUILayout.Button(title, GUILayout.Width(width));
        GUI.backgroundColor = previous;
        return pressed;
    }

    private void DrawScanControls()
    {
        GUILayout.Space(8);
        GUILayout.Label("Прогон всех карт");

        GUILayout.BeginHorizontal();
        for (int i = 0; i < AllDifficulties.Length; i++)
        {
            PuzzleDifficulty difficulty = AllDifficulties[i];
            bool selected = _scanDifficulties.Contains(difficulty);

            if (DrawSelectable((selected ? "+ " : "") + difficulty, selected, 110f) == false)
                continue;

            if (selected)
                _scanDifficulties.Remove(difficulty);
            else
                _scanDifficulties.Add(difficulty);
        }
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUI.enabled = _scanRunning == false;

        if (GUILayout.Button($"Прогнать ({MapCount * _scanDifficulties.Count})", GUILayout.Height(24)))
            StartScan();

        GUI.enabled = _scanRunning;
        if (GUILayout.Button("Остановить", GUILayout.Height(24)))
            StopScan();
        GUI.enabled = true;

        if (GUILayout.Button("Копировать отчёт", GUILayout.Height(24)))
            GUIUtility.systemCopyBuffer = BuildReportText();

        GUILayout.EndHorizontal();

        if (string.IsNullOrEmpty(_status) == false)
            GUILayout.Label(_status);
    }

    private void DrawScanSummary()
    {
        if (_scanTotal <= 0)
            return;

        float progress = _scanTotal > 0 ? (float)_scanDone / _scanTotal : 0f;
        GUILayout.Label($"Прогресс {_scanDone}/{_scanTotal} · OK {_scanOk} · провалов {_scanFailed}");

        Rect rect = GUILayoutUtility.GetRect(0f, 18f, GUILayout.ExpandWidth(true));
        GUI.Box(rect, GUIContent.none);

        Rect fill = new Rect(rect.x + 2f, rect.y + 2f, (rect.width - 4f) * Mathf.Clamp01(progress), rect.height - 4f);
        Color previous = GUI.color;
        GUI.color = new Color(0.4f, 0.85f, 0.4f);
        GUI.DrawTexture(fill, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private void DrawResults()
    {
        if (_failures.Count == 0)
            return;

        GUILayout.Space(4);
        GUILayout.Label($"Провалы ({_failures.Count}) — «Показать» открывает карту на этой сложности");

        _scroll = GUILayout.BeginScrollView(_scroll);

        for (int i = 0; i < _failures.Count; i++)
        {
            ScanResult failure = _failures[i];

            GUILayout.BeginHorizontal();
            GUILayout.Label($"#{failure.MapIndex} {failure.MapName}", GUILayout.Width(240));
            GUILayout.Label(failure.Difficulty.ToString(), GUILayout.Width(85));
            GUILayout.Label($"P{failure.WaitSlots}", GUILayout.Width(30));
            GUILayout.Label(failure.Error ?? "-", GUILayout.Width(280));

            if (GUILayout.Button("Показать", GUILayout.Width(80)))
            {
                _manualMapIndex = failure.MapIndex;
                _manualDifficulty = failure.Difficulty;
                ApplyManual();
            }

            GUILayout.EndHorizontal();
        }

        GUILayout.EndScrollView();
    }

    private void SyncManualSelection()
    {
        if (_launchContext == null)
            return;

        if (_launchContext.HasMapOverride)
            _manualMapIndex = Mathf.Clamp(_launchContext.MapOverride, 0, Mathf.Max(0, MapCount - 1));

        _manualDifficulty = _launchContext.HasDifficultyOverride
            ? _launchContext.DifficultyOverride
            : CampaignDifficulty();
    }

    private PuzzleDifficulty CampaignDifficulty()
    {
        int level = _progressService != null ? _progressService.CurrentLevel : 1;
        return LevelBandResolver.Resolve(level).Difficulty;
    }

    private ShipsPuzzle ResolvePuzzle()
    {
#if UNITY_2023_1_OR_NEWER
        return UnityEngine.Object.FindFirstObjectByType<ShipsPuzzle>();
#else
        return FindObjectOfType<ShipsPuzzle>();
#endif
    }

    private bool TryGetSettings(PuzzleDifficulty difficulty, ShipsPuzzle puzzle,
        out PuzzleGenerationSettingsSO settings)
    {
        if (_generationSettingsCatalog != null &&
            _generationSettingsCatalog.TryGet(difficulty, out settings) &&
            settings != null)
        {
            return true;
        }

        if (_runtimeSettings.TryGetValue(difficulty, out settings) && settings != null)
            return true;

        PuzzleGenerationSettingsSO baseline = puzzle != null ? puzzle.CurrentGenerationSettings : null;
        if (baseline == null)
        {
            if (_fallbackSettings == null)
                _fallbackSettings = PuzzleGenerationSettingsSO.CreateRuntimeDefault();

            baseline = _fallbackSettings;
        }

        settings = baseline.CreateRuntimeCopy(difficulty);
        _runtimeSettings[difficulty] = settings;
        return true;
    }

    private void StartScan()
    {
        if (_scanRunning)
            return;

        if (MapCount == 0)
        {
            _status = "Каталог карт пуст — прогонять нечего.";
            return;
        }

        if (_scanDifficulties.Count == 0)
        {
            _status = "Выберите хотя бы одну сложность.";
            return;
        }

        ShipsPuzzle puzzle = ResolvePuzzle();

        if (puzzle == null)
        {
            _status = "Прогон доступен только на сцене уровня: откройте игру и повторите.";
            return;
        }

        _results.Clear();
        _failures.Clear();

        _scanTotal = MapCount * _scanDifficulties.Count;
        _scanDone = 0;
        _scanOk = 0;
        _scanFailed = 0;
        _scanRunning = true;
        _status = "Прогон...";

        _scanCoroutine = StartCoroutine(ScanRoutine(puzzle));
    }

    private void StopScan()
    {
        if (_scanRunning == false)
            return;

        _scanRunning = false;
        _status = $"Остановлено: проверено {_scanDone} из {_scanTotal} (OK {_scanOk}, провалов {_scanFailed}).";
    }

    private IEnumerator ScanRoutine(ShipsPuzzle puzzle)
    {
        for (int mapIndex = 0; mapIndex < MapCount && _scanRunning; mapIndex++)
        {
            if (puzzle == null)
            {
                _scanRunning = false;
                _scanCoroutine = null;
                _status = "Прогон прерван: сцена уровня выгружена.";
                yield break;
            }

            LevelDataSO level = _levelCatalog.Get(mapIndex);

            for (int i = 0; i < AllDifficulties.Length && _scanRunning; i++)
            {
                PuzzleDifficulty difficulty = AllDifficulties[i];

                if (_scanDifficulties.Contains(difficulty) == false)
                    continue;

                bool ok = false;
                int shipCount = 0;
                int waitSlots = 0;
                string error = null;

                if (TryGetSettings(difficulty, puzzle, out PuzzleGenerationSettingsSO settings))
                    ok = puzzle.TryBuildDiagnosticTape(level, settings, out shipCount, out waitSlots, out error);
                else
                    error = "нет настроек сложности";

                var result = new ScanResult(
                    mapIndex,
                    level != null ? level.name : "null",
                    difficulty,
                    ok,
                    shipCount,
                    waitSlots,
                    error);

                _results.Add(result);

                if (ok)
                {
                    _scanOk++;
                }
                else
                {
                    _scanFailed++;
                    _failures.Add(result);
                }

                _scanDone++;

                // По одной комбинации за кадр: панель остаётся отзывчивой, прогон можно прервать.
                yield return null;
            }
        }

        _scanRunning = false;
        _scanCoroutine = null;

        if (_scanDone >= _scanTotal)
            _status = $"Готово: OK {_scanOk}, провалов {_scanFailed} из {_scanDone} проверок.";
    }

    private string BuildReportText()
    {
        var text = new StringBuilder();
        text.AppendLine($"Проверка генерации карт: OK {_scanOk}, провалов {_scanFailed} из {_scanDone}");
        text.AppendLine("mapIndex\tmap\tdifficulty\tresult\tships\tslots\terror");

        for (int i = 0; i < _results.Count; i++)
        {
            ScanResult result = _results[i];
            text.Append(result.MapIndex).Append('\t')
                .Append(result.MapName).Append('\t')
                .Append(result.Difficulty).Append('\t')
                .Append(result.Ok ? "OK" : "FAIL").Append('\t')
                .Append(result.Ships).Append('\t')
                .Append(result.WaitSlots).Append('\t')
                .Append(result.Error ?? string.Empty)
                .AppendLine();
        }

        return text.ToString();
    }

    private readonly struct ScanResult
    {
        public readonly int MapIndex;
        public readonly string MapName;
        public readonly PuzzleDifficulty Difficulty;
        public readonly bool Ok;
        public readonly int Ships;
        public readonly int WaitSlots;
        public readonly string Error;

        public ScanResult(int mapIndex, string mapName, PuzzleDifficulty difficulty,
            bool ok, int ships, int waitSlots, string error)
        {
            MapIndex = mapIndex;
            MapName = mapName;
            Difficulty = difficulty;
            Ok = ok;
            Ships = ships;
            WaitSlots = waitSlots;
            Error = error;
        }
    }

    private void ApplyManual()
    {
        if (_launchContext == null || _router == null)
            return;

        if (MapCount == 0)
        {
            _status = "Каталог карт пуст.";
            return;
        }

        _manualMapIndex = Mathf.Clamp(_manualMapIndex, 0, MapCount - 1);

        StopScan();

        int level = _progressService != null ? _progressService.CurrentLevel : 1;
        _launchContext.SetLevel(level);
        _launchContext.SetCheatOverrides(_manualMapIndex, _manualDifficulty);
        _router.ChangeScene(SceneId.Game);

        _status = $"Запускаю карту #{_manualMapIndex} · {_manualDifficulty}";
    }

    private void ClearOverride(bool restartScene)
    {
        _launchContext?.ClearCheatOverrides();

        if (restartScene && _router != null)
        {
            StopScan();

            int level = _progressService != null ? _progressService.CurrentLevel : 1;
            _launchContext?.SetLevel(level);
            _router.ChangeScene(SceneId.Game);
            _status = "Оверрайд сброшен, запускаю обычный выбор карты.";
            return;
        }

        _status = "Оверрайд сброшен, применится при следующем запуске уровня.";
    }
}
#endif
