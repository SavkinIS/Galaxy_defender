using UnityEngine;

public class BillboardToCamera : MonoBehaviour
{
    [SerializeField] private Transform[] _targets;

    private Camera _camera;

    private void LateUpdate()
    {
        if (_targets == null || _targets.Length == 0)
            return;

        if (_camera == null)
            _camera = Camera.main;

        if (_camera == null)
            return;

        var cameraTransform = _camera.transform;

        for (var index = 0; index < _targets.Length; index++)
        {
            var target = _targets[index];

            if (target == null || !target.gameObject.activeInHierarchy)
                continue;

            var directionToCamera = cameraTransform.position - target.position;
            if (directionToCamera.sqrMagnitude <= Mathf.Epsilon)
                continue;

            target.rotation = Quaternion.LookRotation(directionToCamera, cameraTransform.up);
        }
    }
}
