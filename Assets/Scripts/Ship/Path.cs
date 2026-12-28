using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Game.Ship
{
    public class Path : MonoBehaviour
    {
        [SerializeField] private List<PathPoint> _points;

        [SerializeField] private PathPoint _pointPrefab;

        public PathPoint PointPrefab => _pointPrefab;

        public int PointCount => _points == null ? 0 : _points.Count;

        public List<PathPoint> Points => _points;

        public PathPoint GetPoint(int index)
        {
            return _points[index];
        }

        public List<PathPoint> GetPathPoints(PathPoint startPoint)
        {
            List<PathPoint> points = new List<PathPoint>();

            points.Add(startPoint);
            var target = startPoint.TargetPont;

            while (target != null)
            {
                points.Add(target);
                target = target.TargetPont;
            }

            return points;
        }
    }
}