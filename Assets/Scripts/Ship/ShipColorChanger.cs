using Core.Effects;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ShipColorChanger : MonoBehaviour
{
    [SerializeField] private MeshRenderer _shipRenderer;
    [SerializeField] private TurbineFireEffect _turbineEffect;

    private Color _currentColor = Color.white;
    private Material _baseVisualMaterial;

    public Color CurrentColor => _currentColor;
    public Renderer VisualRenderer => _shipRenderer;

    private void Awake()
    {
        if (_shipRenderer == null)
            _shipRenderer = GetComponentInChildren<MeshRenderer>(true);

        if (_turbineEffect == null)
            _turbineEffect = GetComponentInChildren<TurbineFireEffect>(true);

        if (_shipRenderer != null)
        {
            Material[] materials = _shipRenderer.sharedMaterials;
            if (materials.Length > 0)
                _baseVisualMaterial = materials[0];
        }
    }

    public void SetColor(Color color)
    {
        _currentColor = color;

        if (_shipRenderer != null)
            ApplySharedMaterial(color);

    }

    private void ApplySharedMaterial(Color color)
    {
        Material[] materials = _shipRenderer.sharedMaterials;
        if (materials.Length == 0)
            return;

        Material prototype = _baseVisualMaterial != null ? _baseVisualMaterial : materials[0];
        Material bodyMaterial = SharedMaterialPalette.GetMaterial(prototype, color);
        if (bodyMaterial == null)
            return;

        if (materials[0] != bodyMaterial)
        {
            materials[0] = bodyMaterial;
            _shipRenderer.sharedMaterials = materials;
        }

        _shipRenderer.SetPropertyBlock(null, 0);
    }
}
