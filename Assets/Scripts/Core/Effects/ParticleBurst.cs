using UnityEngine;
using UnityEngine.Rendering;

namespace Core.Effects
{
    public sealed class ParticleBurst : MonoBehaviour
    {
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
            main.startSpeed = new ParticleSystem.MinMaxCurve(radius * 1.2f, radius * 3.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(radius * 0.14f, radius * 0.36f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                Color.Lerp(color, Color.white, 0.25f), color);

            var shape = _particles.shape;
            shape.radius = radius * 0.35f;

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
            main.duration = 0.25f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.useUnscaledTime = true;
            main.gravityModifier = 0f;
            main.maxParticles = _particleCount * 2;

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
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.05f)));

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
