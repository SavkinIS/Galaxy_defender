#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using Galaxy.Infrastructure.Localization;
using UnityEngine;

public sealed class LocalizationDebugOverlay : MonoBehaviour
{
    private const float PanelWidth = 640f;
    private const float KeyColumnWidth = 220f;

    [SerializeField] private KeyCode _toggleKey = KeyCode.L;

    private readonly List<string> _filtered = new();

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

    private void OnLanguageChanged(Language language) => _language = language;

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

        Rect panel = new Rect(8f, 8f, PanelWidth, Screen.height - 16f);
        GUI.Box(panel, GUIContent.none);

        GUILayout.BeginArea(new Rect(panel.x + 8f, panel.y + 8f, panel.width - 16f, panel.height - 16f));

        DrawHeader();
        DrawTools();
        DrawList();

        GUILayout.EndArea();
    }

    private void DrawHeader()
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label($"Локализация · {_language}");
        GUILayout.FlexibleSpace();
        GUILayout.Label($"{_toggleKey} — закрыть");
        GUILayout.EndHorizontal();
    }

    private void DrawTools()
    {
        GUILayout.BeginHorizontal();

        if (DrawLanguageButton("RU", Language.Ru))
            LocalizationService.SetLanguage(Language.Ru);

        if (DrawLanguageButton("EN", Language.En))
            LocalizationService.SetLanguage(Language.En);

        if (DrawLanguageButton("TR", Language.Tr))
            LocalizationService.SetLanguage(Language.Tr);

        GUILayout.FlexibleSpace();

        if (GUILayout.Button($"Сбросить ({LocalizationService.OverrideCount})", GUILayout.Width(130)))
            LocalizationService.ClearAllOverrides();

#if UNITY_EDITOR
        if (GUILayout.Button("Сохранить в ассет", GUILayout.Width(160)))
            LocalizationService.SaveToTable();
#endif

        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Поиск", GUILayout.Width(48));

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
            GUI.backgroundColor = new Color(0.4f, 0.85f, 0.4f);

        bool pressed = GUILayout.Button(title, GUILayout.Width(48));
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
        GUILayout.Label(overridden ? key + " *" : key, GUILayout.Width(KeyColumnWidth));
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
