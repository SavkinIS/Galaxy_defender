using System;
using UnityEngine;

public class ExitConnector : MonoBehaviour
{
    private const string PositivePointFormat = "point_{0},{1}_positive";

    private const string NegativePointFormat = "point_{0},{1}_negative";

    private const int OriginCoordinate = 0;

    [SerializeField] private int _line;

    [SerializeField] private PathPoint _pathPointPositive;

    [SerializeField] private PathPoint _pathPointNegative;

    [SerializeField] private bool _isX = true;

    public int Line => _line;

    private void OnValidate()
    {
        if (_pathPointPositive != null)
        {
            _pathPointPositive.name = _isX
                ? string.Format(PositivePointFormat, _line, OriginCoordinate)
                : string.Format(PositivePointFormat, OriginCoordinate, _line);
        }

        if (_pathPointNegative != null)
        {
            _pathPointNegative.name = _isX
                ? string.Format(NegativePointFormat, _line, OriginCoordinate)
                : string.Format(NegativePointFormat, OriginCoordinate, _line);
        }
    }

    public PathPoint GetPathPoint(bool isPositiveDirection)
    {
        return isPositiveDirection ? _pathPointPositive : _pathPointNegative;
    }
}