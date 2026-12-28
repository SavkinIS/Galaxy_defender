using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private const int LeftMouseButton = 0;

    private const float TouchMouseDuplicateWindow = 0.5f;

    private float _lastTouchTime = float.NegativeInfinity;

    public event Action<Vector2> MouseClicked;

    private void Update()
    {
        if (HandleTouch())
            return;

        if (Input.GetMouseButtonDown(LeftMouseButton) &&
            Time.unscaledTime - _lastTouchTime > TouchMouseDuplicateWindow)
        {
            MouseClicked?.Invoke(Input.mousePosition);
        }
    }

    private bool HandleTouch()
    {
        if (Input.touchCount <= 0)
            return false;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began)
            return false;

        _lastTouchTime = Time.unscaledTime;
        MouseClicked?.Invoke(touch.position);
        return true;
    }
}