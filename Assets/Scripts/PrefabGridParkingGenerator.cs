//#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class PrefabGridParkingGenerator : MonoBehaviour
{
    [Header("Источники")]
    [SerializeField] private ParkingCell _prefab;
    [SerializeField] private ParkingGrid _grid;

    [Header("Сетка")]
    [SerializeField, Min(1)] private int _columns = 10;
    [SerializeField, Min(1)] private int _rows = 10;
    [Tooltip("Размер ячейки (масштаб префаба)")]
    [SerializeField, Min(0.01f)] private float _size = 2.5f;
    [Tooltip("Отступ между ячейками: X — вправо, Y — вперёд")]
    [SerializeField] private Vector2 _spacing = Vector2.zero;
    [Tooltip("Строить сетку вокруг позиции объекта, а не от нуля")]
    [SerializeField] private bool _center;

    [Header("Применение")]
    [Tooltip("Перестраивать сетку сразу при изменении параметров выше")]
    [SerializeField] private bool _autoApply = true;

    private void Reset()
    {
        _grid = GetComponent<ParkingGrid>();
    }

    private void OnValidate()
    {
        if (_autoApply == false || Application.isPlaying)
            return;

        if (_grid == null)
            _grid = GetComponent<ParkingGrid>();

        // Создание и удаление объектов нельзя делать внутри OnValidate.
        EditorApplication.delayCall -= ApplyDelayed;
        EditorApplication.delayCall += ApplyDelayed;
    }

    private void ApplyDelayed()
    {
        EditorApplication.delayCall -= ApplyDelayed;

        if (this == null || Application.isPlaying)
            return;

        if (IsGridInSync())
            return;

        GenerateGrid();
    }

    [ContextMenu("Generate Grid")]
    public void GenerateGrid()
    {
        if (Application.isPlaying)
            return;

        if (_grid == null)
            _grid = GetComponent<ParkingGrid>();

        if (_prefab == null)
        {
            Debug.LogError("Prefab не назначен!", this);
            return;
        }

        if (_grid == null)
        {
            Debug.LogError("ParkingGrid не найден на объекте!", this);
            return;
        }

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Generate Parking Grid");
        int undoGroup = Undo.GetCurrentGroup();

        ClearGrid();

        float stepX = _size + _spacing.x;
        float stepY = _size + _spacing.y;
        Vector2 offset = GetCenterOffset(stepX, stepY);
        var prefabs = new List<ParkingCell>(_columns * _rows);

        for (int y = 0; y < _rows; y++)
        {
            for (int x = 0; x < _columns; x++)
            {
                ParkingCell instance = PrefabUtility.InstantiatePrefab(_prefab, transform) as ParkingCell;
                if (instance == null)
                    continue;

                Undo.RegisterCreatedObjectUndo(instance.gameObject, "Generate Parking Grid");

                instance.SetIndex(x, y);
                instance.transform.localPosition = new Vector3(offset.x + x * stepX, 0f, offset.y + y * stepY);
                instance.transform.localRotation = Quaternion.identity;
                instance.transform.localScale = Vector3.one * _size;
                instance.name = $"Cell_{x}_{y}";

                prefabs.Add(instance);
            }
        }

        _grid.SetSize(_columns, _rows);
        _grid.SetCells(prefabs);

        EditorUtility.SetDirty(_grid);
        EditorUtility.SetDirty(this);

        // В Prefab Mode изменения сохраняются при сохранении префаба, сцену трогать не нужно.
        if (PrefabStageUtility.GetCurrentPrefabStage() == null && gameObject.scene.IsValid())
            EditorSceneManager.MarkSceneDirty(gameObject.scene);

        Undo.CollapseUndoOperations(undoGroup);
    }

    [ContextMenu("Clear Grid")]
    public void ClearGrid()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.TryGetComponent(out ParkingCell _) == false)
                continue;

            Undo.DestroyObjectImmediate(child.gameObject);
        }

        if (_grid != null)
            _grid.SetCells(new List<ParkingCell>());
    }

    private bool IsGridInSync()
    {
        if (_prefab == null)
            return true;

        List<ParkingCell> cells = CollectCells();
        if (cells.Count != _columns * _rows)
            return false;

        float stepX = _size + _spacing.x;
        float stepY = _size + _spacing.y;
        Vector2 offset = GetCenterOffset(stepX, stepY);

        for (int i = 0; i < cells.Count; i++)
        {
            ParkingCell cell = cells[i];
            if (cell.X < 0 || cell.X >= _columns || cell.Y < 0 || cell.Y >= _rows)
                return false;

            Vector3 expected = new Vector3(offset.x + cell.X * stepX, 0f, offset.y + cell.Y * stepY);
            if (Vector3.Distance(cell.transform.localPosition, expected) > 0.001f)
                return false;

            if (Mathf.Abs(cell.transform.localScale.x - _size) > 0.001f)
                return false;
        }

        return true;
    }

    private List<ParkingCell> CollectCells()
    {
        var cells = new List<ParkingCell>(transform.childCount);
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).TryGetComponent(out ParkingCell cell))
                cells.Add(cell);
        }

        return cells;
    }

    private Vector2 GetCenterOffset(float stepX, float stepY)
    {
        if (_center == false)
            return Vector2.zero;

        return new Vector2(
            -(_columns - 1) * stepX * 0.5f,
            -(_rows - 1) * stepY * 0.5f
        );
    }
}
//#endif
