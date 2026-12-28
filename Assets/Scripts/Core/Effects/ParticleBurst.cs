using UnityEngine;
using UnityEngine.Rendering;

namespace Core.Effects
{
    public sealed class ParticleBurst : MonoBehaviour
    {
        private const float MinStartSpeedFactor = 1.2f;

        private const float MaxStartSpeedFactor = 3.4f;

        private const float MinStartSizeFactor = 0.14f;

        private const float MaxStartSizeFactor = 0.36f;

        private const float ColorLerpFactor = 0.25f;

        private const float ShapeRadiusFactor = 0.35f;

        private const float BurstDuration = 0.25f;

        private const float MinLifetime = 0.2f;

        private const float MaxLifetime = 0.5f;

        private const int MaxParticlesMultiplier = 2;

        private const float StartSizeScale = 1f;

        private const float EndSizeScale = 0.05f;

        [SerializeField] private ParticleSystem _particles;

        [SerializeField] private int _particleCount = 24;

        private bool _configured;

        private ParticleSystemRenderer _renderer;

        private void Awake()
        {
            if (_particles == null)
                _particles = GetComponent<ParticleSystem>();

            if (_particles == null)
                _particles = gameObject.AddComponent<ParticleSystem>();

            _renderer = _particles.GetComponent<ParticleSystemRenderer>();
            
            ConfigureSystem();
        }

        public void Play(Color color, float radius)
        {
            ConfigureSystem();

            if (_particles == null)
                return;

            var main = _particles.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(
                radius * MinStartSpeedFactor, radius * MaxStartSpeedFactor);
            main.startSize = new ParticleSystem.MinMaxCurve(
                radius * MinStartSizeFactor, radius * MaxStartSizeFactor);
            main.startColor = new ParticleSystem.MinMaxGradient(
                Color.Lerp(color, Color.white, ColorLerpFactor), color);

            var shape = _particles.shape;
            shape.radius = radius * ShapeRadiusFactor;

            var colorOverLifetime = _particles.colorOverLifetime;
            colorOverLifetime.color = EffectGradient.CreateFade(color);

            _particles.Clear(true);
            _particles.Play(true);
        }

        public void ResetState()
        {
            if (_particles != null)
                _particles.Clear(true);
        }

        private void ConfigureSystem()
        {
            if (_configured || _particles == null)
                return;

            _configured = true;

            // duration нельзя менять у играющей системы: добавленный в Awake
            // ParticleSystem стартует сразу (playOnAwake по умолчанию), поэтому
            // останавливаем и очищаем перед записью настроек.
            if (_particles.isPlaying || _particles.particleCount > 0)
                _particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = _particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = BurstDuration;
            main.startLifetime = new ParticleSystem.MinMaxCurve(MinLifetime, MaxLifetime);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.useUnscaledTime = true;
            main.gravityModifier = 0f;
            main.maxParticles = _particleCount * MaxParticlesMultiplier;

            var emission = _particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[]
            {
                new ParticleSystem.Burst(0f, (short)_particleCount)
            });

            var shape = _particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;

            var sizeOverLifetime = _particles.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(StartSizeScale,
                new AnimationCurve(new Keyframe(0f, StartSizeScale), new Keyframe(1f, EndSizeScale)));

            var colorOverLifetime = _particles.colorOverLifetime;
            colorOverLifetime.enabled = true;

           

            if (_renderer == null)
                return;

            _renderer.renderMode = ParticleSystemRenderMode.Billboard;
            _renderer.alignment = ParticleSystemRenderSpace.View;
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
        }
    }
}
