using System;
using UnityEngine;
using UnityEngine.UI;

public class ExitButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private Action _onClickCallback;

    private void OnEnable()
    {
        if (_button != null)
            _button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        if (_button != null)
            _button.onClick.RemoveListener(OnClick);
    }

    public void SetClickCallback(Action callback)
    {
        _onClickCallback = callback;
    }

    private void OnClick()
    {
        _onClickCallback?.Invoke();
    }
}
