using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class MapParserWindow : EditorWindow
{
    private const string LogPrefix = "[MapParser]";

    private const string MapDataFolder = "Assets/MapData";

    private const string LevelDataAssetSuffix = "_LevelData.asset";

    private const string WindowTitle = "Map Parser";

    private const float DefaultColorTolerance = 0.08f;

    private const float MinColorTolerance = 0.001f;

    private const float MaxColorTolerance = 0.3f;

    private const float BatchButtonHeight = 24f;

    private const float SaveButtonHeight = 35f;

    private const float ResetButtonWidth = 200f;

    private const float PaletteLabelWidth = 80f;

    private const float ColorFieldWidth = 50f;

    private const float ArrowLabelWidth = 20f;

    private const float PreviewSidePadding = 40f;

    private const float MaxPreviewSize = 300f;

    private const float ToolbarSpacing = 6f;

    private const float ResetBelowSpacing = 5f;

    private const float ScrollTopSpacing = 10f;

    private const float PreviewTopSpacing = 15f;

    private const float SaveTopSpacing = 10f;

    private List<ColorMapping> _colorMappings = new List<ColorMapping>();

    private Texture2D _sourceTexture;

    private float _colorTolerance = DefaultColorTolerance;

    private Texture2D _previewTexture;

    private Vector2 _scrollPosition;

    private void OnGUI()
    {
        GUILayout.Label("Parser map from sprite", EditorStyles.boldLabel);

        if (GUILayout.Button("Batch parse sprites...", GUILayout.Height(BatchButtonHeight)))
        {
            MapBatchParserWindow.ShowWindow();
        }

        EditorGUILayout.Space(ToolbarSpacing);

        EditorGUI.BeginChangeCheck();
        _sourceTexture = (Texture2D)EditorGUILayout.ObjectField("Map sprite", _sourceTexture, typeof(Texture2D), false);

        EditorGUI.BeginChangeCheck();
        _colorTolerance = EditorGUILayout.Slider("Color tolerance", _colorTolerance, MinColorTolerance, MaxColorTolerance);
        bool toleranceChanged = EditorGUI.EndChangeCheck();

        if ((EditorGUI.EndChangeCheck() || toleranceChanged) && _sourceTexture != null)
        {
            ParsePalette();
        }

        if (_sourceTexture == null)
        {
            EditorGUILayout.HelpBox("Set sprite before parse", MessageType.Info);
            return;
        }

        EditorGUILayout.Space(ScrollTopSpacing);

        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

        DrawPaletteControls();

        EditorGUILayout.Space(PreviewTopSpacing);

        DrawPreviewGrid();

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(SaveTopSpacing);

        if (GUILayout.Button("Save LevelDataSO", GUILayout.Height(SaveButtonHeight)))
        {
            SaveLevelDataAsset();
        }
    }

    [MenuItem("Tools/Map Parser")]
    public static void ShowWindow()
    {
        GetWindow<MapParserWindow>(WindowTitle);
    }

    private void ParsePalette()
    {
        _colorMappings = SpriteMapParser.ParsePalette(_sourceTexture, _colorTolerance);
        UpdatePreview();
    }

    private void ResetColors()
    {
        foreach (var mapping in _colorMappings)
        {
            mapping.TargetColor = mapping.OriginalColor;
        }

        UpdatePreview();
    }

    private void UpdatePreview()
    {
        _previewTexture =
            SpriteMapParser.GeneratePreviewTexture(_sourceTexture, _colorMappings, _colorTolerance, _previewTexture);
    }

    private void DrawPaletteControls()
    {
        EditorGUILayout.LabelField($"Pallete Groups: {_colorMappings.Count}", EditorStyles.boldLabel);

        if (GUILayout.Button("Reset", GUILayout.Width(ResetButtonWidth)))
        {
            ResetColors();
        }

        EditorGUILayout.Space(ResetBelowSpacing);

        for (int i = 0; i < _colorMappings.Count; i++)
        {
            var mapping = _colorMappings[i];

            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.LabelField($"Color_{mapping.PixelCount}", GUILayout.Width(PaletteLabelWidth));

            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.ColorField(GUIContent.none, mapping.OriginalColor, false, false, false,
                GUILayout.Width(ColorFieldWidth));
            EditorGUI.EndDisabledGroup();

            EditorGUILayout.LabelField("➔", GUILayout.Width(ArrowLabelWidth));

            EditorGUI.BeginChangeCheck();
            mapping.TargetColor = EditorGUILayout.ColorField(GUIContent.none, mapping.TargetColor, false, false, false,
                GUILayout.Width(ColorFieldWidth));
            if (EditorGUI.EndChangeCheck())
            {
                UpdatePreview();
            }

            EditorGUILayout.EndHorizontal();
        }
    }

    private void DrawPreviewGrid()
    {
        if (_previewTexture == null) return;

        EditorGUILayout.LabelField("Preview:", EditorStyles.boldLabel);

        float previewSize = Mathf.Min(EditorGUIUtility.currentViewWidth - PreviewSidePadding, MaxPreviewSize);
        Rect rect = GUILayoutUtility.GetRect(previewSize, previewSize, GUILayout.ExpandWidth(false));

        GUI.DrawTexture(rect, _previewTexture, ScaleMode.ScaleToFit);
    }

    private void SaveLevelDataAsset()
    {
        if (_sourceTexture == null)
        {
            Debug.LogError(LogPrefix + " Отсутствует исходная текстура!");
            return;
        }

        string folderPath = MapDataFolder;
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            AssetDatabase.Refresh();
        }

        LevelDataSO levelData = ScriptableObject.CreateInstance<LevelDataSO>();

        LevelDataSO.ColorPoint[] colorPoints = new LevelDataSO.ColorPoint[_colorMappings.Count];
        for (int i = 0; i < _colorMappings.Count; i++)
        {
            var point = new LevelDataSO.ColorPoint();
            point.Set(_colorMappings[i].TargetColor);
            colorPoints[i] = point;
        }

        levelData.SetMappings(colorPoints);

        int width = _sourceTexture.width;
        int height = _sourceTexture.height;
        LevelDataSO.CellData[] gridCells =
            SpriteMapParser.GenerateGridCells(_sourceTexture, _colorMappings, _colorTolerance);

        levelData.SetGridData(width, height, gridCells);
        levelData.SetTexture(_sourceTexture);

        string assetPath = $"{folderPath}/{_sourceTexture.name}{LevelDataAssetSuffix}";
        assetPath = AssetDatabase.GenerateUniqueAssetPath(assetPath);

        AssetDatabase.CreateAsset(levelData, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = levelData;
    }
}