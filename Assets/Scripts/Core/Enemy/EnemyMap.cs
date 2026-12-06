using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Block order used by the volley booster. Kept switchable so both sweeps can be compared.
/// </summary>
public enum VolleySweep
{
    /// <summary>Perimeter first, then ring by ring towards the centre.</summary>
    Rings = 0,

    /// <summary>Plain row-by-row walk, the original behaviour.</summary>
    Rows = 1
}

public class EnemyMap : MonoBehaviour
{
    [SerializeField] private List<Cell> _cells =  new List<Cell>();
    [SerializeField] private LevelDataSO _levelData;
    [SerializeField] private VolleySweep _volleySweep = VolleySweep.Rings;

    private struct CellLink
    {
        public Cell Cell;
        public int ColorIndex;
        public bool IsActive;
        public bool IsTargeted;
        public int Left;
        public int Right;
        public int Down;
        public int Up;
    }

    private CellLink[] _cellLinks;
    private int[] _firstInRows;
    private int[] _lastInRows;
    private int[] _firstInColumns;
    private int[] _lastInColumns;
    private int _width;
    private int _height;
    private int[] _volleyOrder;
   
    public VolleySweep Sweep
    {
        get => _volleySweep;
        set => _volleySweep = value;
    }

    public LevelDataSO LevelData => _levelData;

    private void Awake()
    {
        Build();
    }
    
    public bool ApplyLevelData(LevelDataSO levelData)
    {
        if (levelData == null)
        {
            Log.Error("[EnemyMap] Level data is missing");
            return false;
        }

        var sceneCells = _cells?.Count ?? 0;
        var expectedCells = levelData.Width * levelData.Height;

        if (expectedCells <= 0 || sceneCells != expectedCells)
        {
            Log.Error($"[EnemyMap] Level '{levelData.name}' is {levelData.Width}x{levelData.Height} " +
                      $"({expectedCells} cells), but the scene has {sceneCells}. Layout not applied.");
            return false;
        }

        _levelData = levelData;
        Build();
        return true;
    }

    private void Build()
    {
        if (_levelData == null)
        {
            Log.Error("[EnemyMap] No level data assigned");
            return;
        }

        _width = _levelData.Width;
        _height = _levelData.Height;
        _cellLinks = new CellLink[_width * _height];
        _volleyOrder = null;

        for (var index = 0; index < _cells.Count; index++)
        {
            var cell = _cells[index];

            if (cell.X < 0 || cell.X >= _width || cell.Y < 0 || cell.Y >= _height)
            {
                Log.Error($"[EnemyMap] Cell {cell.X},{cell.Y} is outside the {_width}x{_height} grid");
                continue;
            }

            var data = _levelData.GetCell(cell.X, cell.Y);

            cell.SetColor(_levelData.GetColor(data.ColorIndex), data.HasColor);

            if (!data.HasColor)
                continue;

            _cellLinks[cell.Y * _width + cell.X] = new CellLink
            {
                Cell = cell,
                ColorIndex = data.ColorIndex,
                IsActive = true,
                Left = -1,
                Right = -1,
                Down = -1,
                Up = -1
            };
        }

        BuildLineIndex();
    }

    private void BuildLineIndex()
    {
        _firstInRows = new int[_height];
        _lastInRows = new int[_height];
        _firstInColumns = new int[_width];
        _lastInColumns = new int[_width];

        for (var x = 0; x < _width; x++)
        {
            _firstInColumns[x] = -1;
            _lastInColumns[x] = -1;
        }

        for (var y = 0; y < _height; y++)
        {
            _firstInRows[y] = -1;
            _lastInRows[y] = -1;

            for (var x = 0; x < _width; x++)
            {
                var cellIndex = y * _width + x;

                if (!_cellLinks[cellIndex].IsActive)
                    continue;

                var left = _lastInRows[y];
                var down = _lastInColumns[x];
                _cellLinks[cellIndex].Left = left;
                _cellLinks[cellIndex].Down = down;

                if (left >= 0)
                    _cellLinks[left].Right = cellIndex;
                else
                    _firstInRows[y] = cellIndex;

                if (down >= 0)
                    _cellLinks[down].Up = cellIndex;
                else
                    _firstInColumns[x] = cellIndex;

                _lastInRows[y] = cellIndex;
                _lastInColumns[x] = cellIndex;
            }
        }
    }
    
    public void SetCell(Cell cell)
    {
        if (cell == null)
            throw new ArgumentNullException(nameof(cell));

        if (_cells.Contains(cell) == false)
        {
            _cells.Add(cell);
        }
    }

    public bool TryGetTargetCellIndex((int x, int y) startCellIndex,
        (int x, int y) direction, int colorIndex, out (int x, int y) targetCellIndex)
    {
        targetCellIndex = (-1, -1);

        if (!TryResolveTargetIndex(startCellIndex, direction, colorIndex, out var cellIndex))
            return false;

        targetCellIndex = (cellIndex % _width, cellIndex / _width);
        return true;
    }

    public bool TryTakeTargetCell((int x, int y) startCellIndex, (int x, int y) direction,
        int colorIndex, out Cell cell, out (int x, int y) targetCellIndex)
    {
        cell = null;
        targetCellIndex = (-1, -1);

        if (!TryResolveTargetIndex(startCellIndex, direction, colorIndex, out var cellIndex))
            return false;

        if (_cellLinks[cellIndex].Cell == null)
            return false;

        _cellLinks[cellIndex].IsTargeted = true;
        cell = _cellLinks[cellIndex].Cell;
        targetCellIndex = (cellIndex % _width, cellIndex / _width);
        return true;
    }

    public bool TryTakeAnyCell(int colorIndex, out Cell cell, out (int x, int y) targetCellIndex)
    {
        cell = null;
        targetCellIndex = (-1, -1);

        if (_cellLinks == null || _cellLinks.Length == 0)
            return false;

        var useRings = _volleySweep == VolleySweep.Rings;

        if (useRings && (_volleyOrder == null || _volleyOrder.Length != _cellLinks.Length))
            BuildVolleyOrder();

        for (var offset = 0; offset < _cellLinks.Length; offset++)
        {
            var index = useRings ? _volleyOrder[offset] : offset;

            if (!_cellLinks[index].IsActive || _cellLinks[index].IsTargeted ||
                _cellLinks[index].ColorIndex != colorIndex)
                continue;

            if (_cellLinks[index].Cell == null)
                continue;

            _cellLinks[index].IsTargeted = true;
            cell = _cellLinks[index].Cell;
            targetCellIndex = (index % _width, index / _width);
            return true;
        }

        return false;
    }

    private bool TryResolveTargetIndex((int x, int y) startCellIndex,
        (int x, int y) direction, int colorIndex, out int cellIndex)
    {
        cellIndex = -1;

        if (startCellIndex.x < 0 || startCellIndex.x >= _width ||
            startCellIndex.y < 0 || startCellIndex.y >= _height)
            return false;

        int resolved;

        if (direction.x == 1 && direction.y == 0 && startCellIndex.x == 0)
            resolved = _firstInRows[startCellIndex.y];
        else if (direction.x == -1 && direction.y == 0 && startCellIndex.x == _width - 1)
            resolved = _lastInRows[startCellIndex.y];
        else if (direction.x == 0 && direction.y == 1 && startCellIndex.y == 0)
            resolved = _firstInColumns[startCellIndex.x];
        else if (direction.x == 0 && direction.y == -1 && startCellIndex.y == _height - 1)
            resolved = _lastInColumns[startCellIndex.x];
        else
            return false;

        if (resolved < 0 || !_cellLinks[resolved].IsActive || _cellLinks[resolved].IsTargeted)
            return false;

        if (_cellLinks[resolved].ColorIndex != colorIndex)
            return false;

        cellIndex = resolved;
        return true;
    }

    public void DestroyCell((int x, int y) targetCellIndex)
    {
        if (targetCellIndex.x < 0 || targetCellIndex.x >= _width ||
            targetCellIndex.y < 0 || targetCellIndex.y >= _height)
            return;

        var cellIndex = targetCellIndex.y * _width + targetCellIndex.x;
        var cell = _cellLinks[cellIndex];

        if (!cell.IsActive)
            return;

        _cellLinks[cellIndex].IsActive = false;
        _cellLinks[cellIndex].IsTargeted = false;

        if (cell.Left >= 0)
            _cellLinks[cell.Left].Right = cell.Right;
        else
            _firstInRows[targetCellIndex.y] = cell.Right;

        if (cell.Right >= 0)
            _cellLinks[cell.Right].Left = cell.Left;
        else
            _lastInRows[targetCellIndex.y] = cell.Left;

        if (cell.Down >= 0)
            _cellLinks[cell.Down].Up = cell.Up;
        else
            _firstInColumns[targetCellIndex.x] = cell.Up;

        if (cell.Up >= 0)
            _cellLinks[cell.Up].Down = cell.Down;
        else
            _lastInColumns[targetCellIndex.x] = cell.Down;
      
        cell.Cell.Disable();
    }
   
    public bool TryDestroyAnyCell(int colorIndex)
    {
        if (_cellLinks == null || _cellLinks.Length == 0)
            return false;

        var useRings = _volleySweep == VolleySweep.Rings;

        if (useRings && (_volleyOrder == null || _volleyOrder.Length != _cellLinks.Length))
            BuildVolleyOrder();

        for (var offset = 0; offset < _cellLinks.Length; offset++)
        {
            var index = useRings ? _volleyOrder[offset] : offset;

            if (!_cellLinks[index].IsActive || _cellLinks[index].ColorIndex != colorIndex)
                continue;

            var cell = _cellLinks[index].Cell;
            DestroyCell((cell.X, cell.Y));
            return true;
        }

        return false;
    }

    private void BuildVolleyOrder()
    {
        var total = _width * _height;
        var entries = new List<VolleyEntry>(total);
        var centerX = (_width - 1) * 0.5f;
        var centerY = (_height - 1) * 0.5f;

        for (var y = 0; y < _height; y++)
        {
            for (var x = 0; x < _width; x++)
            {
                var ring = Mathf.Min(Mathf.Min(x, y), Mathf.Min(_width - 1 - x, _height - 1 - y));
                var angle = Mathf.Atan2(y - centerY, x - centerX);
                entries.Add(new VolleyEntry(y * _width + x, ring, angle));
            }
        }

        entries.Sort((left, right) =>
        {
            var byRing = left.Ring.CompareTo(right.Ring);
            return byRing != 0 ? byRing : left.Angle.CompareTo(right.Angle);
        });

        _volleyOrder = new int[entries.Count];

        for (var index = 0; index < entries.Count; index++)
            _volleyOrder[index] = entries[index].Index;
    }

    private struct VolleyEntry
    {
        public readonly int Index;
        public readonly int Ring;
        public readonly float Angle;

        public VolleyEntry(int index, int ring, float angle)
        {
            Index = index;
            Ring = ring;
            Angle = angle;
        }
    }

    public int DestroyColor(int colorIndex)
    {
        if (_cellLinks == null)
            return 0;

        var destroyed = 0;

        for (var index = 0; index < _cellLinks.Length; index++)
        {
            if (!_cellLinks[index].IsActive || _cellLinks[index].ColorIndex != colorIndex)
                continue;

            var cell = _cellLinks[index].Cell;
            DestroyCell((cell.X, cell.Y));
            destroyed++;
        }

        return destroyed;
    }

    public bool TryGetColorIndex(Cell cell, out int colorIndex)
    {
        colorIndex = -1;

        if (cell == null || _cellLinks == null)
            return false;

        if (cell.X < 0 || cell.X >= _width || cell.Y < 0 || cell.Y >= _height)
            return false;

        var index = cell.Y * _width + cell.X;

        if (!_cellLinks[index].IsActive)
            return false;

        colorIndex = _cellLinks[index].ColorIndex;
        return true;
    }

    public IReadOnlyList<int> GetActiveColors()
    {
        var colors = new List<int>();

        if (_cellLinks == null)
            return colors;

        for (var index = 0; index < _cellLinks.Length; index++)
        {
            if (!_cellLinks[index].IsActive)
                continue;

            var colorIndex = _cellLinks[index].ColorIndex;
            if (!colors.Contains(colorIndex))
                colors.Add(colorIndex);
        }

        return colors;
    }
}