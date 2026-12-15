using System.Collections.Generic;
using UnityEngine;

public enum EnemyMapWavePattern
{
    PlaneLeftToRight = 0,
    PlaneRightToLeft = 1,
    PlaneTopToBottom = 2,
    PlaneBottomToTop = 3,
    CircleFromCenter = 4,
    CircleToCenter = 5,
    Diagonal = 6,
    DiagonalReverse = 7,
    DiagonalCross = 8,
    DiamondFromCenter = 9,
    DiamondToCenter = 10,
    Spiral = 11,
    Rings = 12,
    Stripes = 13,
    Checkerboard = 14,
    Random = 15
}

public class EnemyMapWaveAnimator : MonoBehaviour
{
    [SerializeField] private EnemyMap _enemyMap;

    [SerializeField] private bool _playAutomatically = true;
    [SerializeField] private float _startDelay = 1.5f;
    [SerializeField] private Vector2 _intervalRange = new Vector2(4f, 7f);

    [SerializeField] private float _waveDuration = 1.6f;
    [SerializeField] private float _amplitude = 0.35f;
    [SerializeField] private float _travelRatio = 0.55f;

    [SerializeField] private List<EnemyMapWavePattern> _patterns = new List<EnemyMapWavePattern>();

    private struct CellAnimation
    {
        public Cell Cell;
        public Transform Transform;
        public Vector3 BasePosition;
        public float Delay;
        public float Amplitude;
        public bool Participates;
        public bool Moved;
    }

    private static readonly EnemyMapWavePattern[] DefaultPatterns =
    {
        EnemyMapWavePattern.PlaneLeftToRight,
        EnemyMapWavePattern.PlaneRightToLeft,
        EnemyMapWavePattern.PlaneTopToBottom,
        EnemyMapWavePattern.PlaneBottomToTop,
        EnemyMapWavePattern.CircleFromCenter,
        EnemyMapWavePattern.CircleToCenter,
        EnemyMapWavePattern.Diagonal,
        EnemyMapWavePattern.DiagonalReverse,
        EnemyMapWavePattern.DiagonalCross,
        EnemyMapWavePattern.DiamondFromCenter,
        EnemyMapWavePattern.DiamondToCenter,
        EnemyMapWavePattern.Spiral,
        EnemyMapWavePattern.Rings,
        EnemyMapWavePattern.Stripes,
        EnemyMapWavePattern.Checkerboard,
        EnemyMapWavePattern.Random
    };

    private readonly List<EnemyMapWavePattern> _patternOrder = new List<EnemyMapWavePattern>();
    private CellAnimation[] _cells;
    private IReadOnlyList<Cell> _cachedCellList;
    private EnemyMapWavePattern _lastPattern;
    private bool _hasLastPattern;
    private float _cooldown;
    private float _elapsed;
    private float _currentDuration;
    private float _pulseDuration;
    private float _waveSeed;
    private bool _isPlaying;

    private void Awake()
    {
        ResolveMap();
        RebuildPatternOrder();
        EnsureCellCache();
    }

    private void Start()
    {
        if (_playAutomatically)
            _cooldown = Mathf.Max(0f, _startDelay);
    }

    private void OnDisable()
    {
        StopInternal();
    }

    private void Update()
    {
        EnsureCellCache();

        if (_isPlaying)
        {
            _elapsed += Time.deltaTime;
            ApplyWave(_elapsed);

            if (_elapsed >= _currentDuration)
                FinishWave();

            return;
        }

        if (!_playAutomatically)
            return;

        if (_cooldown > 0f)
        {
            _cooldown -= Time.deltaTime;

            if (_cooldown > 0f)
                return;
        }

        StartWave(NextPattern());
    }

    public void PlayNext()
    {
        EnsureCellCache();

        if (_patternOrder.Count == 0)
            RebuildPatternOrder();

        StopInternal();
        _cooldown = 0f;
        StartWave(NextPattern());
    }

    public void Play(EnemyMapWavePattern pattern)
    {
        EnsureCellCache();
        RememberPattern(pattern);
        StopInternal();
        _cooldown = 0f;
        StartWave(pattern);
    }

    public void StopAnimation()
    {
        StopInternal();
        _cooldown = GetRandomInterval();
    }

    private EnemyMap ResolveMap()
    {
        if (_enemyMap == null)
            _enemyMap = GetComponent<EnemyMap>();

        return _enemyMap;
    }

    private void RebuildPatternOrder()
    {
        _patternOrder.Clear();

        if (_patterns != null && _patterns.Count > 0)
        {
            for (var i = 0; i < _patterns.Count; i++)
            {
                var pattern = _patterns[i];

                if (!_patternOrder.Contains(pattern))
                    _patternOrder.Add(pattern);
            }
        }

        if (_patternOrder.Count == 0)
        {
            for (var i = 0; i < DefaultPatterns.Length; i++)
                _patternOrder.Add(DefaultPatterns[i]);
        }
    }

    private EnemyMapWavePattern NextPattern()
    {
        if (_patternOrder.Count == 0)
            RebuildPatternOrder();

        var count = _patternOrder.Count;

        if (count == 1)
            return _patternOrder[0];

        var index = Random.Range(0, count);

        if (_hasLastPattern && _patternOrder[index] == _lastPattern)
            index = (index + Random.Range(1, count)) % count;

        var pattern = _patternOrder[index];
        RememberPattern(pattern);
        return pattern;
    }

    private void RememberPattern(EnemyMapWavePattern pattern)
    {
        _lastPattern = pattern;
        _hasLastPattern = true;
    }

    private void EnsureCellCache()
    {
        var map = ResolveMap();
        var source = map != null ? map.Cells : null;
        var count = source != null ? source.Count : 0;

        if (_cells != null && _cells.Length == count && ReferenceEquals(source, _cachedCellList))
            return;

        RestoreAll();
        _cachedCellList = source;
        _cells = new CellAnimation[count];

        for (var i = 0; i < count; i++)
        {
            var cell = source[i];
            var cellTransform = cell != null ? cell.transform : null;

            _cells[i] = new CellAnimation
            {
                Cell = cell,
                Transform = cellTransform,
                BasePosition = cellTransform != null ? cellTransform.localPosition : Vector3.zero
            };
        }
    }

    private void StartWave(EnemyMapWavePattern pattern)
    {
        EnsureCellCache();

        var map = ResolveMap();

        if (map == null || map.Width <= 0 || map.Height <= 0 || _cells == null || _cells.Length == 0)
            return;

        var width = map.Width;
        var height = map.Height;

        _currentDuration = Mathf.Max(0.05f, _waveDuration);
        var travelWindow = _currentDuration * Mathf.Clamp01(_travelRatio);
        _pulseDuration = Mathf.Max(0.01f, _currentDuration - travelWindow);
        _elapsed = 0f;
        _isPlaying = true;
        _waveSeed = Random.value * 1000f;

        var centerX = (width - 1) * 0.5f;
        var centerY = (height - 1) * 0.5f;
        var maxDistance = Mathf.Sqrt(centerX * centerX + centerY * centerY);
        var maxManhattan = centerX + centerY;

        for (var i = 0; i < _cells.Length; i++)
        {
            var entry = _cells[i];
            entry.Participates = false;
            entry.Delay = 0f;
            entry.Amplitude = _amplitude;
            entry.Moved = false;

            var cell = entry.Cell;

            if (cell != null)
            {
                entry.Participates = true;
                var coordinate = GetPatternCoordinate(pattern, cell.X, cell.Y, width, height,
                    centerX, centerY, maxDistance, maxManhattan);
                entry.Delay = Mathf.Clamp01(coordinate) * travelWindow;
            }

            _cells[i] = entry;
        }
    }

    private float GetPatternCoordinate(EnemyMapWavePattern pattern, int x, int y,
        int width, int height, float centerX, float centerY, float maxDistance, float maxManhattan)
    {
        var nx = width > 1 ? Mathf.Clamp01(x / (float)(width - 1)) : 0.5f;
        var ny = height > 1 ? Mathf.Clamp01(y / (float)(height - 1)) : 0.5f;
        var dx = x - centerX;
        var dy = y - centerY;

        switch (pattern)
        {
            case EnemyMapWavePattern.PlaneLeftToRight:
                return nx;

            case EnemyMapWavePattern.PlaneRightToLeft:
                return 1f - nx;

            case EnemyMapWavePattern.PlaneTopToBottom:
                return 1f - ny;

            case EnemyMapWavePattern.PlaneBottomToTop:
                return ny;

            case EnemyMapWavePattern.CircleFromCenter:
                return GetRadius(dx, dy, maxDistance);

            case EnemyMapWavePattern.CircleToCenter:
                return 1f - GetRadius(dx, dy, maxDistance);

            case EnemyMapWavePattern.Diagonal:
                return (nx + ny) * 0.5f;

            case EnemyMapWavePattern.DiagonalReverse:
                return ((1f - nx) + ny) * 0.5f;

            case EnemyMapWavePattern.DiagonalCross:
                var mainDiagonal = Mathf.Abs(nx - ny);
                var antiDiagonal = Mathf.Abs(nx + ny - 1f);
                return Mathf.Clamp01(Mathf.Min(mainDiagonal, antiDiagonal) * 2f);

            case EnemyMapWavePattern.DiamondFromCenter:
                return GetDiamond(dx, dy, maxManhattan);

            case EnemyMapWavePattern.DiamondToCenter:
                return 1f - GetDiamond(dx, dy, maxManhattan);

            case EnemyMapWavePattern.Spiral:
                var radius = GetRadius(dx, dy, maxDistance);
                var angle = Mathf.Atan2(dy, dx) / (2f * Mathf.PI) + 0.5f;
                return Mathf.Clamp01(radius * 0.6f + angle * 0.4f);

            case EnemyMapWavePattern.Rings:
                return Mathf.Repeat(GetRadius(dx, dy, maxDistance) * 3f, 1f);

            case EnemyMapWavePattern.Stripes:
                return Mathf.Repeat(nx * 4f, 1f);

            case EnemyMapWavePattern.Checkerboard:
                return ((x + y) & 1) == 0 ? 0f : 0.5f;

            case EnemyMapWavePattern.Random:
                return Mathf.Repeat(Mathf.Sin(x * 12.9898f + y * 78.233f + _waveSeed) * 43758.5453f, 1f);

            default:
                return nx;
        }
    }

    private static float GetRadius(float dx, float dy, float maxDistance)
    {
        if (maxDistance <= 0.0001f)
            return 0f;

        return Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / maxDistance);
    }

    private static float GetDiamond(float dx, float dy, float maxManhattan)
    {
        if (maxManhattan <= 0.0001f)
            return 0f;

        return Mathf.Clamp01((Mathf.Abs(dx) + Mathf.Abs(dy)) / maxManhattan);
    }

    private void ApplyWave(float elapsed)
    {
        for (var i = 0; i < _cells.Length; i++)
        {
            var entry = _cells[i];

            if (!entry.Participates || entry.Transform == null)
                continue;

            var offset = 0f;

            if (entry.Cell != null && entry.Cell.IsActive)
            {
                var localTime = (elapsed - entry.Delay) / _pulseDuration;

                if (localTime > 0f && localTime < 1f)
                    offset = Mathf.Sin(localTime * Mathf.PI) * entry.Amplitude;
            }

            if (Mathf.Abs(offset) < 0.0001f)
            {
                if (entry.Moved)
                {
                    entry.Transform.localPosition = entry.BasePosition;
                    entry.Moved = false;
                    _cells[i] = entry;
                }

                continue;
            }

            entry.Transform.localPosition = entry.BasePosition + Vector3.up * offset;
            entry.Moved = true;
            _cells[i] = entry;
        }
    }

    private void FinishWave()
    {
        StopInternal();
        _cooldown = GetRandomInterval();
    }

    private void StopInternal()
    {
        RestoreAll();
        _isPlaying = false;
        _elapsed = 0f;
    }

    private void RestoreAll()
    {
        if (_cells == null)
            return;

        for (var i = 0; i < _cells.Length; i++)
        {
            var entry = _cells[i];

            if (entry.Moved && entry.Transform != null)
                entry.Transform.localPosition = entry.BasePosition;

            entry.Moved = false;
            entry.Participates = false;
            _cells[i] = entry;
        }
    }

    private float GetRandomInterval()
    {
        var min = Mathf.Max(0f, Mathf.Min(_intervalRange.x, _intervalRange.y));
        var max = Mathf.Max(0f, Mathf.Max(_intervalRange.x, _intervalRange.y));
        return Random.Range(min, max);
    }
}
