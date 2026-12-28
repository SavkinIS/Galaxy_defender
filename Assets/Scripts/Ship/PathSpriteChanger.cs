using UnityEngine;

public class PathSpriteChanger : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private Sprite _activeSprite;

    [SerializeField] private Sprite _baseSprite;

    private bool? _isActive;

    private void Awake()
    {
        if (_spriteRenderer == null)
            _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnValidate()
    {
        if (_spriteRenderer == null)
            _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetActive(bool active)
    {
        if (_isActive == active)
            return;

        _isActive = active;
        _spriteRenderer.sprite = active ? _activeSprite : _baseSprite;
    }
}
