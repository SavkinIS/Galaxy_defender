#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using Galaxy.Infrastructure.Localization;
using UnityEngine;

public sealed class LocalizationDebugOverlay : MonoBehaviour
{
    private const float PanelWidth = 640f;

    private const float KeyColumnWidth = 220f;

    private const float PanelMargin = 8f;

    private const float PanelPadding = 16f;

    private const float LanguageButtonWidth = 48f;

    private const float ResetButtonWidth = 130f;

    private const float SaveButtonWidth = 160f;

    private const float SearchLabelWidth = 48f;

    private const string HeaderPrefix = "Локализация · ";

    private const string CloseHintFormat = "{0} — закрыть";

    private const string RussianCodeLabel = "RU";

    private const string EnglishCodeLabel = "EN";

    private const string TurkishCodeLabel = "TR";

    private const string ResetButtonFormat = "Сбросить ({0})";

    private const string SaveButtonText = "Сохранить в ассет";

    private const string SearchLabel = "Поиск";

    private const string OverrideMarker = " *";

    private static readonly Color ActiveLanguageButtonColor = new Color(0.4f, 0.85f, 0.4f);

    private readonly List<string> _filtered = new();

    [SerializeField] private KeyCode _toggleKey = KeyCode.L;

    private bool _visible;

    private string _search = string.Empty;

    private Vector2 _scroll;

    private Language _language;

    private void Awake()
    {
        _language = LocalizationService.Current;
        LocalizationService.Changed += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LocalizationService.Changed -= OnLanguageChanged;
    }

    private void Update()
    {
        if (Input.GetKeyDown(_toggleKey) == false)
            return;

      
        if (_visible && GUIUtility.keyboardControl != 0)
            return;

        _visible = !_visible;

        if (_visible)
            RebuildFilter();
    }

    private void OnGUI()
    {
        if (_visible == false)
            return;

        Rect panel = new Rect(PanelMargin, PanelMargin, PanelWidth, Screen.height - PanelPadding);
        GUI.Box(panel, GUIContent.none);

        GUILayout.BeginArea(new Rect(panel.x + PanelMargin, panel.y + PanelMargin, panel.width - PanelPadding, panel.height - PanelPadding));

        DrawHeader();
        DrawTools();
        DrawList();

        GUILayout.EndArea();
    }

    private void OnLanguageChanged(Language language) => _language = language;

    private void DrawHeader()
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label($"{HeaderPrefix}{_language}");
        GUILayout.FlexibleSpace();
        GUILayout.Label(string.Format(CloseHintFormat, _toggleKey));
        GUILayout.EndHorizontal();
    }

    private void DrawTools()
    {
        GUILayout.BeginHorizontal();

        if (DrawLanguageButton(RussianCodeLabel, Language.Ru))
            LocalizationService.SetLanguage(Language.Ru);

        if (DrawLanguageButton(EnglishCodeLabel, Language.En))
            LocalizationService.SetLanguage(Language.En);

        if (DrawLanguageButton(TurkishCodeLabel, Language.Tr))
            LocalizationService.SetLanguage(Language.Tr);

        GUILayout.FlexibleSpace();

        if (GUILayout.Button(string.Format(ResetButtonFormat, LocalizationService.OverrideCount), GUILayout.Width(ResetButtonWidth)))
            LocalizationService.ClearAllOverrides();

#if UNITY_EDITOR
        if (GUILayout.Button(SaveButtonText, GUILayout.Width(SaveButtonWidth)))
            LocalizationService.SaveToTable();
#endif

        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label(SearchLabel, GUILayout.Width(SearchLabelWidth));

        string search = GUILayout.TextField(_search ?? string.Empty);

        if (search != _search)
        {
            _search = search;
            RebuildFilter();
        }

        GUILayout.EndHorizontal();
    }

    private bool DrawLanguageButton(string title, Language language)
    {
        Color previous = GUI.backgroundColor;

        if (_language == language)
            GUI.backgroundColor = ActiveLanguageButtonColor;

        bool pressed = GUILayout.Button(title, GUILayout.Width(LanguageButtonWidth));
        GUI.backgroundColor = previous;

        return pressed;
    }

    private void DrawList()
    {
        _scroll = GUILayout.BeginScrollView(_scroll);

        for (int i = 0; i < _filtered.Count; i++)
            DrawEntry(_filtered[i]);

        GUILayout.EndScrollView();
    }

    private void DrawEntry(string key)
    {
        bool overridden = LocalizationService.HasOverride(key, _language);
        LocalizationService.TryGetValue(key, _language, out string value);
        string current = value ?? string.Empty;

        GUILayout.BeginHorizontal();
        GUILayout.Label(overridden ? key + OverrideMarker : key, GUILayout.Width(KeyColumnWidth));
        string edited = GUILayout.TextField(current);
        GUILayout.EndHorizontal();

        if (edited != current)
            LocalizationService.SetOverride(key, _language, edited);
    }

    private void RebuildFilter()
    {
        _filtered.Clear();

        IReadOnlyList<string> keys = LocalizationService.Keys;

        for (int i = 0; i < keys.Count; i++)
        {
            string key = keys[i];

            if (string.IsNullOrEmpty(_search) ||
                key.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                _filtered.Add(key);
            }
        }
    }
}
#endif
