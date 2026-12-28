using System;
using System.Collections.Generic;
using Galaxy.Data.Levels;
using UnityEditor;
using UnityEngine;

public class MapBatchParserWindow : EditorWindow
{
    private const string DefaultOutputFolder = "Assets/MapData";

    private const string DefaultCatalogPath = "Assets/Resources/LevelCatalog.asset";

    private const string WindowTitle = "Batch Map Parser";

    private const string LogPrefix = "[MapBatchParser]";

    private const string AssetsFolderName = "Assets";

    private const string LevelDataAssetSuffix = "_LevelData.asset";

    private const string TextureAssetFilter = "t:Texture2D";

    private const string LevelCatalogAssetFilter = "t:LevelCatalogSO";

    private const string EnemiesPropertyName = "_enemies";

    private const string DropAreaStyleName = "box";

    private const float MinColorTolerance = 0.001f;

    private const float MaxColorTolerance = 0.3f;

    private const float SectionSpacing = 6f;

    private const float MinWindowWidth = 430f;

    private const float MinWindowHeight = 520f;

    private const float DropAreaHeight = 46f;

    private const float AddFolderButtonWidth = 150f;

    private const float ClearButtonWidth = 90f;

    private const float CounterLabelWidth = 200f;

    private const float ScrollAreaHeight = 210f;

    private const float EntryToggleWidth = 18f;

    private const float ReadWriteLabelWidth = 130f;

    private const float RemoveEntryButtonWidth = 22f;

    private const float BrowseFolderButtonWidth = 28f;

    private const float AddToCatalogToggleWidth = 180f;

    private const float ParseButtonHeight = 34f;

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    [SerializeField] private float _colorTolerance = 0.08f;

    [SerializeField] private string _outputFolder = DefaultOutputFolder;

    [SerializeField] private LevelCatalogSO _catalog;

    [SerializeField] private bool _addToCatalog = true;

    [SerializeField] private bool _autoEnableReadWrite = true;

    private Vector2 _listScroll;

    private GUIStyle _dropStyle;

    private bool _catalogResolved;

    private void OnEnable()
    {
        ResolveCatalog();
    }

    private void OnGUI()
    {
        GUILayout.Label("Batch parse maps to LevelDataSO", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Перетащите спрайты или папки. На каждую текстуру будет создан отдельный LevelDataSO " +
            "со своей палитрой. Палитра не редактируется — цвета берутся из текстуры.",
            MessageType.Info);

        DrawDropArea();
        DrawToolbar();
        DrawEntryList();
        EditorGUILayout.Space(SectionSpacing);
        DrawSettings();
        EditorGUILayout.Space(SectionSpacing);
        DrawFooter();
    }

    [MenuItem("Tools/Map Batch Parser")]
    public static void ShowWindow()
    {
        var window = GetWindow<MapBatchParserWindow>(true, WindowTitle, true);
        window.minSize = new Vector2(MinWindowWidth, MinWindowHeight);
    }

    private static string ToProjectPath(string absolute)
    {
        string dataPath = Application.dataPath.Replace('\\', '/');
        string normalized = absolute.Replace('\\', '/').TrimEnd('/');

        if (!normalized.StartsWith(dataPath, StringComparison.Ordinal))
            return normalized;

        return AssetsFolderName + normalized.Substring(dataPath.Length);
    }

    private void DrawDropArea()
    {
        if (_dropStyle == null)
        {
            _dropStyle = new GUIStyle(DropAreaStyleName)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                fontStyle = FontStyle.Italic
            };
        }

        Rect rect = GUILayoutUtility.GetRect(0f, DropAreaHeight, GUILayout.ExpandWidth(true));
        GUI.Box(rect, "Перетащите спрайты или папки сюда", _dropStyle);

        Event evt = Event.current;
        if (!rect.Contains(evt.mousePosition)) return;

        if (evt.type == EventType.DragUpdated)
        {
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            evt.Use();
        }
        else if (evt.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();
            AddObjects(DragAndDrop.objectReferences);
            evt.Use();
        }
    }

    private void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Добавить папку...", GUILayout.Width(AddFolderButtonWidth)))
        {
            string absolute = EditorUtility.OpenFolderPanel("Папка с картами", Application.dataPath, string.Empty);
            if (!string.IsNullOrEmpty(absolute))
            {
                string projectPath = ToProjectPath(absolute);
                if (AssetDatabase.IsValidFolder(projectPath))
                    AddFolder(projectPath);
                else
                    Debug.LogWarning($"{LogPrefix} Папка {absolute} находится вне проекта.");
            }
        }

        if (GUILayout.Button("Очистить", GUILayout.Width(ClearButtonWidth)))
        {
            _entries.Clear();
        }

        GUILayout.FlexibleSpace();
        EditorGUILayout.LabelField($"Текстур: {_entries.Count}, выбрано: {EnabledCount()}", EditorStyles.miniBoldLabel,
            GUILayout.Width(CounterLabelWidth));

        EditorGUILayout.EndHorizontal();
    }

    private void DrawEntryList()
    {
        if (_entries.Count == 0)
        {
            EditorGUILayout.HelpBox("Список пуст.", MessageType.Info);
            return;
        }

        _listScroll = EditorGUILayout.BeginScrollView(_listScroll, GUILayout.Height(ScrollAreaHeight));

        for (int i = _entries.Count - 1; i >= 0; i--)
        {
            Entry entry = _entries[i];

            EditorGUILayout.BeginHorizontal();

            entry.Enabled = EditorGUILayout.Toggle(entry.Enabled, GUILayout.Width(EntryToggleWidth));

            if (entry.Texture == null)
            {
                EditorGUILayout.LabelField("<потерянная ссылка>", EditorStyles.miniBoldLabel);
            }
            else
            {
                EditorGUILayout.LabelField(
                    $"{entry.Texture.name}   {entry.Texture.width}×{entry.Texture.height}",
                    GUILayout.ExpandWidth(true));

                if (!entry.Texture.isReadable)
                {
                    EditorGUILayout.LabelField(
                        _autoEnableReadWrite ? "Read/Write включим" : "Нет Read/Write",
                        EditorStyles.miniLabel, GUILayout.Width(ReadWriteLabelWidth));
                }
            }

            bool remove = GUILayout.Button("×", GUILayout.Width(RemoveEntryButtonWidth));
            EditorGUILayout.EndHorizontal();

            if (remove)
                _entries.RemoveAt(i);
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawSettings()
    {
        _colorTolerance = EditorGUILayout.Slider("Color tolerance", _colorTolerance, MinColorTolerance, MaxColorTolerance);

        EditorGUILayout.BeginHorizontal();
        _outputFolder = EditorGUILayout.TextField("Папка вывода", _outputFolder);
        if (GUILayout.Button("...", GUILayout.Width(BrowseFolderButtonWidth)))
        {
            string absolute = EditorUtility.OpenFolderPanel("Папка для LevelDataSO", Application.dataPath, string.Empty);
            if (!string.IsNullOrEmpty(absolute))
                _outputFolder = ToProjectPath(absolute);
        }

        EditorGUILayout.EndHorizontal();

        _autoEnableReadWrite = EditorGUILayout.Toggle("Включать Read/Write", _autoEnableReadWrite);

        EditorGUILayout.BeginHorizontal();
        _addToCatalog = EditorGUILayout.Toggle("Дописать в каталог", _addToCatalog, GUILayout.Width(AddToCatalogToggleWidth));
        using (new EditorGUI.DisabledScope(!_addToCatalog))
        {
            _catalog = (LevelCatalogSO)EditorGUILayout.ObjectField(_catalog, typeof(LevelCatalogSO), false);
        }

        EditorGUILayout.EndHorizontal();

        if (_addToCatalog && _catalog == null)
            EditorGUILayout.HelpBox("Каталог не найден — ассеты создадутся без записи в каталог.", MessageType.Warning);
    }

    private void DrawFooter()
    {
        int count = EnabledCount();
        EditorGUILayout.LabelField($"Будет создано LevelDataSO: {count}", EditorStyles.boldLabel);

        using (new EditorGUI.DisabledScope(count == 0))
        {
            if (GUILayout.Button($"Parse & Save ({count})", GUILayout.Height(ParseButtonHeight)))
                ParseAll();
        }
    }

    private void ParseAll()
    {
        var targets = new List<Texture2D>(_entries.Count);
        foreach (Entry entry in _entries)
        {
            if (entry.Enabled && entry.Texture != null)
                targets.Add(entry.Texture);
        }

        if (targets.Count == 0) return;
        if (!EnsureFolder(_outputFolder)) return;

        var created = new List<LevelDataSO>(targets.Count);
        int failed = 0;
        bool cancelled = false;

        try
        {
            for (int i = 0; i < targets.Count; i++)
            {
                Texture2D texture = targets[i];

                if (EditorUtility.DisplayCancelableProgressBar(
                        WindowTitle,
                        $"{texture.name} ({i + 1}/{targets.Count})",
                        (float)i / targets.Count))
                {
                    cancelled = true;
                    break;
                }

                try
                {
                    LevelDataSO level = ParseTexture(texture);
                    if (level != null)
                        created.Add(level);
                    else
                        failed++;
                }
                catch (Exception exception)
                {
                    failed++;
                    Debug.LogError($"{LogPrefix} Ошибка на {texture.name}: {exception.Message}");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (_addToCatalog && _catalog != null && created.Count > 0)
            AppendToCatalog(created);

        if (created.Count > 0)
        {
            Selection.objects = created.ToArray();
            EditorGUIUtility.PingObject(created[created.Count - 1]);
        }

        string summary = $"{LogPrefix} Создано {created.Count} из {targets.Count}.";
        if (failed > 0) summary += $" Пропущено: {failed}.";
        if (cancelled) summary += " Отменено пользователем.";

        if (failed > 0 || cancelled)
            Debug.LogWarning(summary);
        else
            Debug.Log(summary);
    }

    private LevelDataSO ParseTexture(Texture2D texture)
    {
        if (!EnsureReadable(texture))
        {
            Debug.LogWarning($"{LogPrefix} {texture.name}: нет Read/Write, пропущена.");
            return null;
        }

        List<ColorMapping> mappings = SpriteMapParser.ParsePalette(texture, _colorTolerance);
        if (mappings.Count == 0)
        {
            Debug.LogWarning($"{LogPrefix} {texture.name}: пустая палитра (все пиксели прозрачные).");
            return null;
        }

        var colorPoints = new LevelDataSO.ColorPoint[mappings.Count];
        for (int i = 0; i < mappings.Count; i++)
        {
            var point = new LevelDataSO.ColorPoint();
            point.Set(mappings[i].TargetColor);
            colorPoints[i] = point;
        }

        LevelDataSO level = ScriptableObject.CreateInstance<LevelDataSO>();
        level.SetMappings(colorPoints);
        level.SetGridData(
            texture.width,
            texture.height,
            SpriteMapParser.GenerateGridCells(texture, mappings, _colorTolerance));
        level.SetTexture(texture);

        string path = AssetDatabase.GenerateUniqueAssetPath($"{_outputFolder}/{texture.name}{LevelDataAssetSuffix}");
        AssetDatabase.CreateAsset(level, path);
        return level;
    }

    private bool EnsureReadable(Texture2D texture)
    {
        if (texture.isReadable) return true;
        if (!_autoEnableReadWrite) return false;

        string path = AssetDatabase.GetAssetPath(texture);
        if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return false;

        importer.isReadable = true;
        importer.SaveAndReimport();
        return texture.isReadable;
    }

    private void AppendToCatalog(List<LevelDataSO> created)
    {
        var serialized = new SerializedObject(_catalog);
        SerializedProperty list = serialized.FindProperty(EnemiesPropertyName);
        if (list == null)
        {
            Debug.LogError($"{LogPrefix} В каталоге не найдено поле {EnemiesPropertyName}.");
            return;
        }

        int added = 0;
        int alreadyPresent = 0;

        foreach (LevelDataSO level in created)
        {
            bool exists = false;
            for (int i = 0; i < list.arraySize; i++)
            {
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == level)
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                alreadyPresent++;
                continue;
            }

            int index = list.arraySize;
            list.InsertArrayElementAtIndex(index);
            list.GetArrayElementAtIndex(index).objectReferenceValue = level;
            added++;
        }

        serialized.ApplyModifiedProperties();
        EditorUtility.SetDirty(_catalog);
        AssetDatabase.SaveAssets();

        Debug.Log($"{LogPrefix} Каталог: добавлено {added}, уже было {alreadyPresent}.");
    }

    private void AddObjects(UnityEngine.Object[] objects)
    {
        foreach (UnityEngine.Object item in objects)
        {
            if (item == null) continue;

            string path = AssetDatabase.GetAssetPath(item);
            if (string.IsNullOrEmpty(path)) continue;

            if (AssetDatabase.IsValidFolder(path))
            {
                AddFolder(path);
                continue;
            }

            var sprite = item as Sprite;
            AddTexture(sprite != null ? sprite.texture : item as Texture2D);
        }
    }

    private void AddFolder(string folderPath)
    {
        string[] guids = AssetDatabase.FindAssets(TextureAssetFilter, new[] { folderPath });
        if (guids.Length == 0)
        {
            Debug.LogWarning($"{LogPrefix} В папке {folderPath} нет текстур.");
            return;
        }

        var found = new List<Texture2D>(guids.Length);
        foreach (string guid in guids)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid));
            if (texture != null)
                found.Add(texture);
        }

        found.Sort((a, b) => EditorUtility.NaturalCompare(a.name, b.name));

        foreach (Texture2D texture in found)
            AddTexture(texture);
    }

    private void AddTexture(Texture2D texture)
    {
        if (texture == null) return;

        foreach (Entry entry in _entries)
        {
            if (entry.Texture == texture) return;
        }

        _entries.Add(new Entry { Texture = texture, Enabled = true });
    }

    private int EnabledCount()
    {
        int count = 0;
        for (int i = 0; i < _entries.Count; i++)
        {
            if (_entries[i].Enabled && _entries[i].Texture != null)
                count++;
        }

        return count;
    }

    private bool EnsureFolder(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
        {
            Debug.LogError(LogPrefix + " Не задана папка вывода.");
            return false;
        }

        folder = folder.Replace('\\', '/').Trim().TrimEnd('/');
        if (!folder.StartsWith(AssetsFolderName, StringComparison.Ordinal))
        {
            EditorUtility.DisplayDialog(WindowTitle,
                $"Папка вывода должна находиться внутри {AssetsFolderName}.\nСейчас: {folder}", "OK");
            return false;
        }

        if (AssetDatabase.IsValidFolder(folder)) return true;

        string[] parts = folder.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = $"{current}/{parts[i]}";
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }

        return AssetDatabase.IsValidFolder(folder);
    }

    private void ResolveCatalog()
    {
        if (_catalogResolved) return;
        _catalogResolved = true;

        if (_catalog != null) return;

        _catalog = AssetDatabase.LoadAssetAtPath<LevelCatalogSO>(DefaultCatalogPath);
        if (_catalog != null) return;

        string[] guids = AssetDatabase.FindAssets(LevelCatalogAssetFilter);
        if (guids.Length > 0)
            _catalog = AssetDatabase.LoadAssetAtPath<LevelCatalogSO>(AssetDatabase.GUIDToAssetPath(guids[0]));
    }

    [Serializable]
    private class Entry
    {
        public Texture2D Texture;

        public bool Enabled = true;
    }
}
