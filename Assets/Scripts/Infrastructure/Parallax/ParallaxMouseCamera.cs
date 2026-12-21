using UnityEngine;

namespace Galaxy.Infrastructure.Parallax
{
    /// <summary>
    /// Moves the camera after the mouse cursor. Any <see cref="SpriteParallax"/> in the scene reads
    /// the camera delta and shifts its planes accordingly, which produces the parallax effect.
    /// Replaces the third-party CameraFollow component.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class ParallaxMouseCamera : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Maximum camera offset from its start position, in world units.")]
        [Min(0f)]
        private float _maxOffset = 2f;

        [SerializeField]
        [Tooltip("How fast the camera follows the cursor. Higher values feel snappier.")]
        [Min(0f)]
        private float _followSpeed = 5f;

        private Camera _camera;
        private Vector3 _homePosition;
        private Vector3 _currentOffset;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _homePosition = transform.position;
        }

        private void Update()
        {
            Vector2 pointerPosition = Input.touchCount > 0
                ? Input.GetTouch(0).position
                : (Vector2)Input.mousePosition;
            Vector3 viewportMouse = _camera.ScreenToViewportPoint(pointerPosition);

            Vector3 targetOffset = new Vector3(
                (viewportMouse.x - 0.5f) * 2f * _maxOffset,
                (viewportMouse.y - 0.5f) * 2f * _maxOffset,
                0f);

            _currentOffset = Vector3.Lerp(_currentOffset, targetOffset, _followSpeed * Time.deltaTime);
            transform.position = _homePosition + _currentOffset;
        }
    }
}
