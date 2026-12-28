using UnityEngine;

public class PathPoint : MonoBehaviour
{
    private const float DefaultOutgoingHandleRatio = 1f / 3f;

    private const float DefaultIncomingHandleRatio = 2f / 3f;

    [SerializeField] private PathPoint _targetPont;

    [SerializeField] private Vector3 _incomingHandle;

    [SerializeField] private Vector3 _outgoingHandle;

    [SerializeField] private bool _hasIncomingHandle;

    [SerializeField] private bool _hasOutgoingHandle;

    private Transform _transform;

    public PathPoint TargetPont => _targetPont;

    public Transform Transform
    {
        get
        {
            if (_transform == null)
                _transform = transform;

            return _transform;
        }
    }

    public static Vector3 EvaluateBezier(Vector3 start, Vector3 control1, Vector3 control2, Vector3 end, float t)
    {
        float inverseT = 1f - t;
        return inverseT * inverseT * inverseT * start
            + 3f * inverseT * inverseT * t * control1
            + 3f * inverseT * t * t * control2
            + t * t * t * end;
    }

    public Vector3 GetOutgoingControlPoint(PathPoint nextPoint)
    {
        if (_hasOutgoingHandle)
            return Transform.TransformPoint(_outgoingHandle);

        return Vector3.Lerp(Transform.position, nextPoint.Transform.position, DefaultOutgoingHandleRatio);
    }

    public Vector3 GetIncomingControlPoint(Vector3 previousPosition)
    {
        if (_hasIncomingHandle)
            return Transform.TransformPoint(_incomingHandle);

        return Vector3.Lerp(previousPosition, Transform.position, DefaultIncomingHandleRatio);
    }

    public void SetOutgoingControlPoint(Vector3 worldPosition)
    {
        _outgoingHandle = Transform.InverseTransformPoint(worldPosition);
        _hasOutgoingHandle = true;
    }

    public void SetIncomingControlPoint(Vector3 worldPosition)
    {
        _incomingHandle = Transform.InverseTransformPoint(worldPosition);
        _hasIncomingHandle = true;
    }
}