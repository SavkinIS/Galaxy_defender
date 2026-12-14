using Core.Effects;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ShipColorChanger : MonoBehaviour
{
    [SerializeField] private MeshRenderer _shipRenderer;
    [SerializeField] private TurbineFireEffect _turbineEffect;

    private Color _currentColor = Color.white;

    public Color CurrentColor => _currentColor;
    public Renderer VisualRenderer => _shipRenderer;

    private void Awake()
    {
        if (_shipRenderer == null)
            _shipRenderer = GetComponentInChildren<MeshRenderer>(true);

        if (_turbineEffect == null)
            _turbineEffect = GetComponentInChildren<TurbineFireEffect>(true);
    }

    public void SetColor(Color color)
    {
        _currentColor = color;

        if (_shipRenderer != null)
            _shipRenderer.material.color = color;

        ApplyToEffect(color);
    }

    private void ApplyToEffect(Color color)
    {
        return;
        var systems = _turbineEffect != null ? _turbineEffect.ParticleSystems : null;
        if (systems == null)
            return;

        var gradient = new ParticleSystem.MinMaxGradient(color);

        for (var index = 0; index < systems.Length; index++)
        {
            var particles = systems[index];
            if (particles == null)
                continue;

            var main = particles.main;
            main.startColor = gradient;
        }
    }
}
