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

    private const float PanelMargin = 8f;

    private const float PanelPadding = 16f;

    private const float ManualSectionSpacing = 6f;

    private const float ScanSectionSpacing = 8f;

    private const float ResultsSectionSpacing = 4f;

    private const float DifficultyButtonWidth = 110f;

    private const float MapLabelWidth = 48f;

    private const float MapSliderWidth = 250f;

    private const float MapStepButtonWidth = 44f;

    private const float MapSingleStepButtonWidth = 38f;

    private const float ActionButtonHeight = 24f;

    private const float ProgressBarHeight = 18f;

    private const float ProgressBarInset = 2f;

    private const float ResultMapLabelWidth = 240f;

    private const float ResultDifficultyLabelWidth = 85f;

    private const float ResultSlotsLabelWidth = 30f;

    private const float ResultErrorLabelWidth = 280f;

    private const float ShowButtonWidth = 80f;

    private const int MapIndexStep = 10;

    private const int DefaultCampaignLevel = 1;

    private const string HeaderTitle = "Генерация карт · дев-чит";

    private const string CloseHintFormat = "{0} — закрыть";

    private const string CampaignStateFormat = "Уровень кампании {0} (сложность {1}) · карт в каталоге: {2}";

    private const string CheatOverrideFormat = "Чит-оверрайд: карта #{0}, сложность {1}";

    private const string CheatOverrideOffText = "Чит-оверрайд выключен: карту и сложность выбирает игра";

    private const string ManualSectionTitle = "Ручная проверка карты";

    private const string MapCatalogEmptyText = "Каталог карт пуст — проверять нечего.";

    private const string MapLabel = "Карта";

    private const string MapDecreaseFormat = "-{0}";

    private const string MapIncreaseFormat = "+{0}";

    private const string MapDecreaseOneLabel = "-1";

    private const string MapIncreaseOneLabel = "+1";

    private const string ShowMapButton = "Показать эту карту";

    private const string ResetOverrideButton = "Сбросить оверрайд";

    private const string ResetAndRestartButton = "Сбросить и перезапустить";

    private const string ScanSectionTitle = "Прогон всех карт";

    private const string SelectedDifficultyPrefix = "+ ";

    private const string RunButtonFormat = "Прогнать ({0})";

    private const string StopButton = "Остановить";

    private const string CopyReportButton = "Копировать отчёт";

    private const string ScanProgressFormat = "Прогресс {0}/{1} · OK {2} · провалов {3}";

    private const string FailuresHeaderFormat = "Провалы ({0}) — «Показать» открывает карту на этой сложности";

    private const string WaitSlotsPrefix = "P";

    private const string ShowButton = "Показать";

    private const string MissingMapName = "null";

    private const string StatusMapCatalogEmpty = "Каталог карт пуст — прогонять нечего.";

    private const string StatusSelectDifficulty = "Выберите хотя бы одну сложность.";

    private const string StatusLevelSceneRequired = "Прогон доступен только на сцене уровня: откройте игру и повторите.";

    private const string StatusScanRunning = "Прогон...";

    private const string StatusScanStoppedFormat = "Остановлено: проверено {0} из {1} (OK {2}, провалов {3}).";

    private const string StatusScanAborted = "Прогон прерван: сцена уровня выгружена.";

    private const string StatusScanDoneFormat = "Готово: OK {0}, провалов {1} из {2} проверок.";

    private const string StatusNoDifficultySettings = "нет настроек сложности";

    private const string StatusMapCatalogIsEmpty = "Каталог карт пуст.";

    private const string StatusOverrideClearedRestart = "Оверрайд сброшен, запускаю обычный выбор карты.";

    private const string StatusOverrideCleared = "Оверрайд сброшен, применится при следующем запуске уровня.";

    private const string ApplyManualStatusFormat = "Запускаю карту #{0} · {1}";

    private const string ReportHeaderFormat = "Проверка генерации карт: OK {0}, провалов {1} из {2}";

    private const string ReportColumns = "mapIndex\tmap\tdifficulty\tresult\tships\tslots\terror";

    private const string ReportOkToken = "OK";

    private const string ReportFailToken = "FAIL";

    private static readonly Color AccentColor = new Color(0.4f, 0.85f, 0.4f);

    private static readonly PuzzleDifficulty[] AllDifficulties =
    {
        PuzzleDifficulty.Training,
        PuzzleDifficulty.Easy,
        PuzzleDifficulty.Medium,
        PuzzleDifficulty.Hard,
        PuzzleDifficulty.Hardcore
    };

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

    [SerializeField] private KeyCode _toggleKey = KeyCode.M;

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

    private void OnGUI()
    {
        if (_visible == false)
            return;

        Rect panel = new Rect(PanelMargin, PanelMargin, PanelWidth, Screen.height - PanelPadding);
        GUI.Box(panel, GUIContent.none);

        GUILayout.BeginArea(new Rect(panel.x + PanelMargin, panel.y + PanelMargin, panel.width - PanelPadding, panel.height - PanelPadding));

        DrawHeader();
        DrawCurrentState();
        DrawManualControls();
        DrawScanControls();
        DrawScanSummary();
        DrawResults();

        GUILayout.EndArea();
    }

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

    private static void DestroySettings(PuzzleGenerationSettingsSO settings)
    {
        if (settings == null)
            return;

        if (Application.isPlaying)
            Destroy(settings);
        else
            DestroyImmediate(settings);
    }

    private void DrawHeader()
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(HeaderTitle);
        GUILayout.FlexibleSpace();
        GUILayout.Label(string.Format(CloseHintFormat, _toggleKey));
        GUILayout.EndHorizontal();
    }

    private void DrawCurrentState()
    {
        int level = _progressService != null ? _progressService.CurrentLevel : DefaultCampaignLevel;
        GUILayout.Label(string.Format(CampaignStateFormat, level, CampaignDifficulty(), MapCount));

        if (_launchContext == null)
            return;

        GUILayout.Label(_launchContext.HasMapOverride
            ? string.Format(CheatOverrideFormat, _launchContext.MapOverride, _launchContext.DifficultyOverride)
            : CheatOverrideOffText);
    }

    private void DrawManualControls()
    {
        GUILayout.Space(ManualSectionSpacing);
        GUILayout.Label(ManualSectionTitle);

        GUILayout.BeginHorizontal();
        for (int i = 0; i < AllDifficulties.Length; i++)
        {
            PuzzleDifficulty difficulty = AllDifficulties[i];
            if (DrawSelectable(difficulty.ToString(), _manualDifficulty == difficulty, DifficultyButtonWidth))
                _manualDifficulty = difficulty;
        }
        GUILayout.EndHorizontal();

        if (MapCount == 0)
        {
            GUILayout.Label(MapCatalogEmptyText);
            return;
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label(MapLabel, GUILayout.Width(MapLabelWidth));

        if (GUILayout.Button(string.Format(MapDecreaseFormat, MapIndexStep), GUILayout.Width(MapStepButtonWidth)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex - MapIndexStep, 0, MapCount - 1);
        if (GUILayout.Button(MapDecreaseOneLabel, GUILayout.Width(MapSingleStepButtonWidth)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex - 1, 0, MapCount - 1);

        _manualMapIndex = Mathf.RoundToInt(
            GUILayout.HorizontalSlider(_manualMapIndex, 0, MapCount - 1, GUILayout.Width(MapSliderWidth)));

        if (GUILayout.Button(MapIncreaseOneLabel, GUILayout.Width(MapSingleStepButtonWidth)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex + 1, 0, MapCount - 1);
        if (GUILayout.Button(string.Format(MapIncreaseFormat, MapIndexStep), GUILayout.Width(MapStepButtonWidth)))
            _manualMapIndex = Mathf.Clamp(_manualMapIndex + MapIndexStep, 0, MapCount - 1);

        LevelDataSO level = _levelCatalog.Get(_manualMapIndex);
        GUILayout.Label($"#{_manualMapIndex}" + (level != null ? $" {level.name}" : " —"));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button(ShowMapButton, GUILayout.Height(ActionButtonHeight)))
            ApplyManual();
        if (GUILayout.Button(ResetOverrideButton, GUILayout.Height(ActionButtonHeight)))
            ClearOverride(false);
        if (GUILayout.Button(ResetAndRestartButton, GUILayout.Height(ActionButtonHeight)))
            ClearOverride(true);
        GUILayout.EndHorizontal();
    }

    private bool DrawSelectable(string title, bool selected, float width)
    {
        Color previous = GUI.backgroundColor;

        if (selected)
            GUI.backgroundColor = AccentColor;

        bool pressed = GUILayout.Button(title, GUILayout.Width(width));
        GUI.backgroundColor = previous;
        return pressed;
    }

    private void DrawScanControls()
    {
        GUILayout.Space(ScanSectionSpacing);
        GUILayout.Label(ScanSectionTitle);

        GUILayout.BeginHorizontal();
        for (int i = 0; i < AllDifficulties.Length; i++)
        {
            PuzzleDifficulty difficulty = AllDifficulties[i];
            bool selected = _scanDifficulties.Contains(difficulty);

            if (DrawSelectable((selected ? SelectedDifficultyPrefix : "") + difficulty, selected, DifficultyButtonWidth) == false)
                continue;

            if (selected)
                _scanDifficulties.Remove(difficulty);
            else
                _scanDifficulties.Add(difficulty);
        }
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUI.enabled = _scanRunning == false;

        if (GUILayout.Button(string.Format(RunButtonFormat, MapCount * _scanDifficulties.Count), GUILayout.Height(ActionButtonHeight)))
            StartScan();

        GUI.enabled = _scanRunning;
        if (GUILayout.Button(StopButton, GUILayout.Height(ActionButtonHeight)))
            StopScan();
        GUI.enabled = true;

        if (GUILayout.Button(CopyReportButton, GUILayout.Height(ActionButtonHeight)))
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
        GUILayout.Label(string.Format(ScanProgressFormat, _scanDone, _scanTotal, _scanOk, _scanFailed));

        Rect rect = GUILayoutUtility.GetRect(0f, ProgressBarHeight, GUILayout.ExpandWidth(true));
        GUI.Box(rect, GUIContent.none);

        Rect fill = new Rect(rect.x + ProgressBarInset, rect.y + ProgressBarInset,
            (rect.width - ProgressBarInset * 2f) * Mathf.Clamp01(progress), rect.height - ProgressBarInset * 2f);
        Color previous = GUI.color;
        GUI.color = AccentColor;
        GUI.DrawTexture(fill, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private void DrawResults()
    {
        if (_failures.Count == 0)
            return;

        GUILayout.Space(ResultsSectionSpacing);
        GUILayout.Label(string.Format(FailuresHeaderFormat, _failures.Count));

        _scroll = GUILayout.BeginScrollView(_scroll);

        for (int i = 0; i < _failures.Count; i++)
        {
            ScanResult failure = _failures[i];

            GUILayout.BeginHorizontal();
            GUILayout.Label($"#{failure.MapIndex} {failure.MapName}", GUILayout.Width(ResultMapLabelWidth));
            GUILayout.Label(failure.Difficulty.ToString(), GUILayout.Width(ResultDifficultyLabelWidth));
            GUILayout.Label($"{WaitSlotsPrefix}{failure.WaitSlots}", GUILayout.Width(ResultSlotsLabelWidth));
            GUILayout.Label(failure.Error ?? "-", GUILayout.Width(ResultErrorLabelWidth));

            if (GUILayout.Button(ShowButton, GUILayout.Width(ShowButtonWidth)))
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
        int level = _progressService != null ? _progressService.CurrentLevel : DefaultCampaignLevel;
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
            _status = StatusMapCatalogEmpty;
            return;
        }

        if (_scanDifficulties.Count == 0)
        {
            _status = StatusSelectDifficulty;
            return;
        }

        ShipsPuzzle puzzle = ResolvePuzzle();

        if (puzzle == null)
        {
            _status = StatusLevelSceneRequired;
            return;
        }

        _results.Clear();
        _failures.Clear();

        _scanTotal = MapCount * _scanDifficulties.Count;
        _scanDone = 0;
        _scanOk = 0;
        _scanFailed = 0;
        _scanRunning = true;
        _status = StatusScanRunning;

        _scanCoroutine = StartCoroutine(ScanRoutine(puzzle));
    }

    private void StopScan()
    {
        if (_scanRunning == false)
            return;

        _scanRunning = false;
        _status = string.Format(StatusScanStoppedFormat, _scanDone, _scanTotal, _scanOk, _scanFailed);
    }

    private IEnumerator ScanRoutine(ShipsPuzzle puzzle)
    {
        for (int mapIndex = 0; mapIndex < MapCount && _scanRunning; mapIndex++)
        {
            if (puzzle == null)
            {
                _scanRunning = false;
                _scanCoroutine = null;
                _status = StatusScanAborted;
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
                    error = StatusNoDifficultySettings;

                var result = new ScanResult(
                    mapIndex,
                    level != null ? level.name : MissingMapName,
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
            _status = string.Format(StatusScanDoneFormat, _scanOk, _scanFailed, _scanDone);
    }

    private string BuildReportText()
    {
        var text = new StringBuilder();
        text.AppendLine(string.Format(ReportHeaderFormat, _scanOk, _scanFailed, _scanDone));
        text.AppendLine(ReportColumns);

        for (int i = 0; i < _results.Count; i++)
        {
            ScanResult result = _results[i];
            text.Append(result.MapIndex).Append('\t')
                .Append(result.MapName).Append('\t')
                .Append(result.Difficulty).Append('\t')
                .Append(result.Ok ? ReportOkToken : ReportFailToken).Append('\t')
                .Append(result.Ships).Append('\t')
                .Append(result.WaitSlots).Append('\t')
                .Append(result.Error ?? string.Empty)
                .AppendLine();
        }

        return text.ToString();
    }

    private void ApplyManual()
    {
        if (_launchContext == null || _router == null)
            return;

        if (MapCount == 0)
        {
            _status = StatusMapCatalogIsEmpty;
            return;
        }

        _manualMapIndex = Mathf.Clamp(_manualMapIndex, 0, MapCount - 1);

        StopScan();

        int level = _progressService != null ? _progressService.CurrentLevel : DefaultCampaignLevel;
        _launchContext.SetLevel(level);
        _launchContext.SetCheatOverrides(_manualMapIndex, _manualDifficulty);
        _router.ChangeScene(SceneId.Game);

        _status = string.Format(ApplyManualStatusFormat, _manualMapIndex, _manualDifficulty);
    }

    private void ClearOverride(bool restartScene)
    {
        _launchContext?.ClearCheatOverrides();

        if (restartScene && _router != null)
        {
            StopScan();

            int level = _progressService != null ? _progressService.CurrentLevel : DefaultCampaignLevel;
            _launchContext?.SetLevel(level);
            _router.ChangeScene(SceneId.Game);
            _status = StatusOverrideClearedRestart;
            return;
        }

        _status = StatusOverrideCleared;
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
}
#endif
