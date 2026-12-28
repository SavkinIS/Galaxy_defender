using UnityEngine;

public class Rotator
{
    private const float MinDirectionSqrMagnitude = 0.000001f;

    private readonly Transform _transform;

    public Rotator(Transform transform)
    {
        _transform = transform;
    }

    public void LookAtPoint(Vector3 targetPosition)
    {
        var direction = targetPosition - _transform.position;
        if (direction.sqrMagnitude < MinDirectionSqrMagnitude)
            return;

        _transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }
}
