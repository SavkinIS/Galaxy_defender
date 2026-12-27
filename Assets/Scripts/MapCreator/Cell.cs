using System;
using UnityEngine;

public class Cell : MonoBehaviour
{
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private int _x = 0;
    [SerializeField] private int _y = 0;
    public int Y => _y;
    public int X => _x;
    public bool IsActive => gameObject.activeSelf;
    public Color Color { get; private set; }
    public MeshRenderer VisualRenderer => _meshRenderer;

    private Material _baseMaterial;

    private void Awake()
    {
        if (_meshRenderer != null)
            _baseMaterial = _meshRenderer.sharedMaterial;
    }

    public void SetIndex(int x, int y)
    {
        _x = x;
        _y = y;
    }
    
    public void SetColor(Color color, bool hasColor)
    {
        if (_meshRenderer == null)
            throw new NullReferenceException();

        Color = color;

        if (!hasColor)
        {
            Disable();
            return;
        }

        if (_baseMaterial == null)
            _baseMaterial = _meshRenderer.sharedMaterial;

        Material material = SharedMaterialPalette.GetMaterial(_baseMaterial, color);
        if (material != null && _meshRenderer.sharedMaterial != material)
            _meshRenderer.sharedMaterial = material;

        _meshRenderer.SetPropertyBlock(null);

        Enable();
    }

    public void Enable()
    {
        gameObject.SetActive(true);
    }
    
    public void Disable()
    {
        gameObject.SetActive(false);
    }
}