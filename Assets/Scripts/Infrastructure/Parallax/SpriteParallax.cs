﻿using UnityEngine;

namespace Galaxy.Infrastructure.Parallax
{
    /// <summary>
    /// Shifts its planes against a motion source to create a parallax effect along X and Y axes.
    /// The default source is the main camera; a scene without camera movement can drive the same
    /// background with a moving transform or a constant scroll instead.
    /// </summary>
    public class SpriteParallax : MonoBehaviour
    {
        [SerializeField]
        private ParallaxPlane[] planes;

        [SerializeField]
        private bool infiniteMap = true;

        [SerializeField]
        private float mapSizeX = 20.48f;

        [SerializeField]
        private float mapSizeY = 20.48f;

        [SerializeField]
        private float firstPlaneRelativeOffset = 0;

        [SerializeField]
        private float lastPlaneRelativeOffset = 0.9f;

        // Serialized name is kept from the original asset version so existing prefabs keep their data.
        [SerializeField]
        private float[] planeOfsset;

        [SerializeField]
        [Tooltip("Per-prefab parallax speed multiplier. Applied on top of the catalog speed.")]
        private float speedMultiplier = 1f;

        [Header("Motion Source")]
        [SerializeField]
        [Tooltip("What moves the planes: the main camera, a scene transform, or a constant scroll.")]
        private ParallaxMotionSource motionSource = ParallaxMotionSource.Camera;

        [SerializeField]
        [Tooltip("World transform the planes follow when the motion source is Transform.")]
        private Transform motionTarget;

        [SerializeField]
        [Tooltip("World direction of the constant scroll used by the AutoScroll source.")]
        private Vector2 autoScrollDirection = Vector2.down;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Constant scroll speed in world units per second.")]
        private float autoScrollSpeed = 0.5f;

        private Camera _camera;
        private Transform _cameraTransform;
        private Vector3 _observerPosition;
        private Vector3 _autoScrollPosition;
        private bool _planesCreated;

        public ParallaxMotionSource MotionSource => motionSource;

        public float SpeedMultiplier
        {
            get => speedMultiplier;
            set => speedMultiplier = Mathf.Max(0f, value);
        }

        private void OnValidate()
        {
            firstPlaneRelativeOffset = Mathf.Clamp01(firstPlaneRelativeOffset);
            lastPlaneRelativeOffset = Mathf.Clamp01(lastPlaneRelativeOffset);
            speedMultiplier = Mathf.Max(0f, speedMultiplier);
            autoScrollSpeed = Mathf.Max(0f, autoScrollSpeed);
        }

        private void OnEnable()
        {
            CacheOffsets();
            ResetObserver();
        }

        private void LateUpdate()
        {
            if (!TryGetObserverPosition(out Vector3 observerPosition))
                return;

            if (!_planesCreated)
            {
                _planesCreated = true;
                CreateInfinitePlanes(observerPosition);
                _observerPosition = observerPosition;
                return;
            }

            TranslatePlanes(observerPosition - _observerPosition, observerPosition);
            _observerPosition = observerPosition;
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Max(0f, multiplier);
        }

        /// <summary>
        /// Switches what moves the planes. The observer is re-anchored so the background does not
        /// jump on the switch.
        /// </summary>
        public void SetMotionSource(ParallaxMotionSource source)
        {
            if (motionSource == source)
                return;

            motionSource = source;
            ResetObserver();
        }

        /// <summary>Configures the constant scroll used by <see cref="ParallaxMotionSource.AutoScroll"/>.</summary>
        public void SetAutoScroll(Vector2 direction, float speed)
        {
            autoScrollDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.down;
            autoScrollSpeed = Mathf.Max(0f, speed);
        }

        /// <summary>
        /// Called by the holder when this background becomes visible again. Re-takes the current
        /// observer so the planes do not snap by the distance covered while they were disabled.
        /// </summary>
        public void OnShown()
        {
            CacheOffsets();
            ResetObserver();
        }

        private void ResetObserver()
        {
            _camera = Camera.main;
            _cameraTransform = _camera != null ? _camera.transform : null;

            Vector3 anchor;
            switch (motionSource)
            {
                case ParallaxMotionSource.Transform:
                    anchor = motionTarget != null
                        ? motionTarget.position
                        : CameraPositionOrDefault();
                    break;

                case ParallaxMotionSource.AutoScroll:
                    // The scroll lives in world space: keep the background where it already is
                    // instead of snapping it to the scene camera.
                    anchor = _planesCreated ? _observerPosition : transform.position;
                    break;

                default:
                    anchor = CameraPositionOrDefault();
                    break;
            }

            _observerPosition = anchor;
            _autoScrollPosition = anchor;

            if (_planesCreated && infiniteMap)
                UpdateInfinitePlanes(anchor);
        }

        private Vector3 CameraPositionOrDefault()
        {
            return _cameraTransform != null ? _cameraTransform.position : transform.position;
        }

        private bool TryGetObserverPosition(out Vector3 position)
        {
            switch (motionSource)
            {
                case ParallaxMotionSource.Transform:
                    if (motionTarget != null)
                    {
                        position = motionTarget.position;
                        return true;
                    }
                    break;

                case ParallaxMotionSource.AutoScroll:
                    Vector3 direction = new Vector3(autoScrollDirection.x, autoScrollDirection.y, 0f);
                    _autoScrollPosition += direction * (autoScrollSpeed * Time.deltaTime);
                    position = _autoScrollPosition;
                    return true;
            }

            if (TryResolveCamera())
            {
                position = _cameraTransform.position;
                return true;
            }

            position = transform.position;
            return false;
        }

        private bool TryResolveCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
                return false;

            if (mainCamera == _camera)
                return true;

            // The scene camera changed (scene reload): continue from its position instead of
            // snapping the planes by the distance between the two cameras.
            _camera = mainCamera;
            _cameraTransform = mainCamera.transform;
            _observerPosition = _cameraTransform.position;

            if (_planesCreated && infiniteMap)
                UpdateInfinitePlanes(_cameraTransform.position);

            return true;
        }

        private void CacheOffsets()
        {
            if (planes == null || planes.Length == 0)
            {
                planeOfsset = new float[0];
                return;
            }

            int length = planes.Length;
            planeOfsset = new float[length];

            if (length == 1)
            {
                planeOfsset[0] = firstPlaneRelativeOffset;
                return;
            }

            float step = Mathf.Abs(lastPlaneRelativeOffset - firstPlaneRelativeOffset) / (length - 1);
            for (int i = 0; i < length; i++)
                planeOfsset[i] = firstPlaneRelativeOffset + i * step;
        }

        private void TranslatePlanes(Vector3 motionOffset, Vector3 observerPosition)
        {
            if (planes == null)
                return;

            for (int i = 0; i < planes.Length; i++)
            {
                ParallaxPlane plane = planes[i];
                if (plane == null)
                    continue;

                float offset = planeOfsset[i] * speedMultiplier;
                plane.transform.Translate(
                    motionOffset.x * offset,
                    motionOffset.y * offset,
                    0f,
                    Space.World);

                if (infiniteMap)
                    plane.UpdateInfinitePlane(observerPosition);
            }
        }

        private void CreateInfinitePlanes(Vector3 observerPosition)
        {
            if (!infiniteMap || planes == null)
                return;

            for (int i = 0; i < planes.Length; i++)
            {
                if (planes[i] != null)
                    planes[i].CreateInfinitePlane(new Vector2(mapSizeX, mapSizeY), observerPosition);
            }
        }

        private void UpdateInfinitePlanes(Vector3 observerPosition)
        {
            if (!infiniteMap || planes == null)
                return;

            for (int i = 0; i < planes.Length; i++)
            {
                if (planes[i] != null)
                    planes[i].UpdateInfinitePlane(observerPosition);
            }
        }
    }
}
