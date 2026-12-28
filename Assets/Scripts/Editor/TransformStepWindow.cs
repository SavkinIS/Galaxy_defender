using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public sealed class TransformStepWindow : EditorWindow
{
    private const int MinTransformCount = 2;

    private const float SwapButtonWidth = 55f;

    private const float RemoveButtonWidth = 65f;

    private const string WindowTitle = "Transform Step";

    private const string UndoGroupName = "Arrange Transforms with Step";

    private const string AddSelectedButtonLabel = "Добавить выделенные";

    private const string AddSlotButtonLabel = "Добавить слот";

    private const string ArrangeButtonLabel = "Расставить с указанным шагом";

    private const string MoveUpButtonLabel = "Вверх";

    private const string MoveDownButtonLabel = "Вниз";

    private const string RemoveButtonLabel = "Удалить";

    [SerializeField] private List<Transform> _transforms = new List<Transform>();

    [SerializeField] private Vector3 _step = Vector3.right;

    private void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Объекты будут расставлены от первого трансформа с указанным шагом в мировых координатах. Первый объект останется на месте.",
            MessageType.Info);

        _step = EditorGUILayout.Vector3Field("Шаг", _step);
        EditorGUILayout.Space();

        for (var index = 0; index < _transforms.Count; index++)
            DrawTransformRow(index);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button(AddSelectedButtonLabel))
            AddSelectedTransforms();
        if (GUILayout.Button(AddSlotButtonLabel))
            _transforms.Add(null);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(_transforms.Count < MinTransformCount || HasMissingTransforms()))
        {
            if (GUILayout.Button(ArrangeButtonLabel))
                ArrangeTransforms();
        }

        if (_transforms.Count < MinTransformCount)
            EditorGUILayout.HelpBox("Добавь минимум два объекта.", MessageType.Warning);
        else if (HasMissingTransforms())
            EditorGUILayout.HelpBox("Заполни или удали пустые слоты перед расстановкой.", MessageType.Warning);
    }

    [MenuItem("Tools/Transform Step")]
    private static void OpenWindow()
    {
        GetWindow<TransformStepWindow>(WindowTitle);
    }

    private void DrawTransformRow(int index)
    {
        EditorGUILayout.BeginHorizontal();
        _transforms[index] = (Transform)EditorGUILayout.ObjectField(
            $"Объект {index + 1}",
            _transforms[index],
            typeof(Transform),
            true);

        using (new EditorGUI.DisabledScope(index == 0))
        {
            if (GUILayout.Button(MoveUpButtonLabel, GUILayout.Width(SwapButtonWidth)))
                SwapTransforms(index, index - 1);
        }

        using (new EditorGUI.DisabledScope(index == _transforms.Count - 1))
        {
            if (GUILayout.Button(MoveDownButtonLabel, GUILayout.Width(SwapButtonWidth)))
                SwapTransforms(index, index + 1);
        }

        if (GUILayout.Button(RemoveButtonLabel, GUILayout.Width(RemoveButtonWidth)))
            _transforms.RemoveAt(index);
        EditorGUILayout.EndHorizontal();
    }

    private void AddSelectedTransforms()
    {
        foreach (var selectedTransform in Selection.transforms)
        {
            if (!_transforms.Contains(selectedTransform))
                _transforms.Add(selectedTransform);
        }
    }

    private bool HasMissingTransforms()
    {
        return _transforms.Exists(transform => transform == null);
    }

    private void SwapTransforms(int firstIndex, int secondIndex)
    {
        var transform = _transforms[firstIndex];
        _transforms[firstIndex] = _transforms[secondIndex];
        _transforms[secondIndex] = transform;
    }

    private void ArrangeTransforms()
    {
        if (_transforms.Count < MinTransformCount || HasMissingTransforms())
            return;

        var startPosition = _transforms[0].position;
        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName(UndoGroupName);
        var undoGroup = Undo.GetCurrentGroup();
        Undo.RecordObjects(_transforms.ToArray(), UndoGroupName);

        for (var index = 1; index < _transforms.Count; index++)
        {
            var transform = _transforms[index];
            transform.position = startPosition + _step * index;
            PrefabUtility.RecordPrefabInstancePropertyModifications(transform);
        }

        Undo.CollapseUndoOperations(undoGroup);
        SceneView.RepaintAll();
    }
}
