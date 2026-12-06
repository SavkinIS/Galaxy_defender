using System;
using DG.Tweening;
using Galaxy.Infrastructure.Audio;
using UnityEngine;
using UnityEngine.Rendering;
using VContainer.Unity;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Core.Effects
{
    public sealed class ShipShotFx : IStartable, IDisposable
    {
        private const int ExplosionParticleCount = 24;
        private const int AudioSourceCount = 4;
        private const float MaxFlightDuration = 0.5f;
        private const float MinFlightDuration = 0.1f;
        private const float ShotVolume = 0.55f;
        private const float ExplosionVolume = 0.75f;

        private static readonly int TintColorId = Shader.PropertyToID("_TintColor");

        private readonly IAudioService _audio;

        private Transform _root;
        private Mesh _sphereMesh;
        private Material _glowMaterial;
        private Material _particleMaterial;
        private Texture2D _particleTexture;
        private EffectPool _flashPool;
        private EffectPool _projectilePool;
        private EffectPool _shardPool;
        private AudioSource[] _audioSources;
        private AudioClip _shotClip;
        private AudioClip _explosionClip;
        private int _nextAudioSource;
        private bool _initialized;

        public ShipShotFx(IAudioService audio)
        {
            _audio = audio;
        }

        public void Start()
        {
            EnsureInitialized();
        }

        public void PlayShot(Transform shooter, Cell target, Action onHit)
        {
            EnsureInitialized();

            if (target == null)
            {
                onHit?.Invoke();
                return;
            }

            var targetPosition = target.transform.position;
            var startPosition = shooter != null ? shooter.position : targetPosition;
            var radius = GetBlockRadius(target);
            var color = GetEffectColor(target);

            var distance = Vector3.Distance(startPosition, targetPosition);
            var muzzle = Vector3.MoveTowards(startPosition, targetPosition,
                Mathf.Min(distance * 0.08f, radius * 0.6f));

            PlaySfx(_shotClip, ShotVolume, 0.08f);
            PlayMuzzleFlash(muzzle, color, radius);
            PunchShooter(shooter);

            LaunchProjectile(muzzle, targetPosition, color, radius, () =>
            {
                PlaySfx(_explosionClip, ExplosionVolume, 0.06f);
                PlayExplosion(targetPosition, color, radius);
                HitBlock(target, color, onHit);
            });
        }

        public void Dispose()
        {
            _initialized = false;

            _flashPool?.Dispose();
            _projectilePool?.Dispose();
            _shardPool?.Dispose();

            if (_shotClip != null)
                Object.Destroy(_shotClip);

            if (_explosionClip != null)
                Object.Destroy(_explosionClip);

            if (_root != null)
                Object.Destroy(_root.gameObject);

            if (_glowMaterial != null)
                Object.Destroy(_glowMaterial);

            if (_particleMaterial != null)
                Object.Destroy(_particleMaterial);

            if (_particleTexture != null)
                Object.Destroy(_particleTexture);

            _flashPool = null;
            _projectilePool = null;
            _shardPool = null;
            _audioSources = null;
            _shotClip = null;
            _explosionClip = null;
            _root = null;
            _glowMaterial = null;
            _particleMaterial = null;
            _particleTexture = null;
        }

        private void EnsureInitialized()
        {
            if (_initialized && _root != null)
                return;

            _initialized = true;

            var rootObject = new GameObject("[FX] Ship shots");
            _root = rootObject.transform;

            _glowMaterial = CreateMaterial("Effects/AdditiveGlow");
            _particleMaterial = CreateMaterial("Effects/ParticleAdditive");

            if (_particleMaterial != null)
            {
                _particleTexture = CreateGlowTexture(64);
                _particleMaterial.mainTexture = _particleTexture;
            }

            _sphereMesh = CreateSphereMesh();

            _flashPool = new EffectPool(_root, CreateFlashObject);
            _projectilePool = new EffectPool(_root, CreateProjectileObject);
            _shardPool = new EffectPool(_root, CreateShardObject);

            _audioSources = CreateAudioSources();
            _shotClip = ProceduralSfx.CreateShotClip();
            _explosionClip = ProceduralSfx.CreateExplosionClip();
        }

        private static Material CreateMaterial(string resourcePath)
        {
            var shader = Resources.Load<Shader>(resourcePath);

            if (shader == null)
            {
                Log.Error($"[ShipShotFx] Shader '{resourcePath}' is missing");
                return null;
            }

            return new Material(shader)
            {
                hideFlags = HideFlags.DontSave
            };
        }

        private static Mesh CreateSphereMesh()
        {
            var primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(primitive);
            return mesh;
        }

        private static Texture2D CreateGlowTexture(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var offsetX = (x + 0.5f) / size * 2f - 1f;
                    var offsetY = (y + 0.5f) / size * 2f - 1f;
                    var distance = Mathf.Sqrt(offsetX * offsetX + offsetY * offsetY);
                    var alpha = Mathf.Clamp01(1f - distance);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha * alpha));
                }
            }

            texture.Apply();
            return texture;
        }

        private GameObject CreateFlashObject()
        {
            return CreateGlowObject("MuzzleFlash");
        }

        private GameObject CreateProjectileObject()
        {
            var effect = CreateGlowObject("Projectile");
            effect.AddComponent<TrailRenderer>();
            return effect;
        }

        private GameObject CreateShardObject()
        {
            var effect = new GameObject("ExplosionShards");
            var particles = effect.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.playOnAwake = false;
            main.loop = false;

            var emission = particles.emission;
            emission.enabled = false;
            emission.rateOverTime = 0f;

            return effect;
        }

        private GameObject CreateGlowObject(string name)
        {
            var effect = new GameObject(name);

            if (_sphereMesh != null)
            {
                var filter = effect.AddComponent<MeshFilter>();
                filter.sharedMesh = _sphereMesh;
            }

            var renderer = effect.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _glowMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            return effect;
        }

        private AudioSource[] CreateAudioSources()
        {
            var sources = new AudioSource[AudioSourceCount];

            for (var index = 0; index < AudioSourceCount; index++)
            {
                var sourceObject = new GameObject($"Sfx{index + 1}");
                sourceObject.transform.SetParent(_root, false);

                var source = sourceObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0f;
                source.ignoreListenerPause = true;

                sources[index] = source;
            }

            return sources;
        }

        private void PlaySfx(AudioClip clip, float volume, float pitchJitter)
        {
            if (clip == null || _audioSources == null || _audioSources.Length == 0)
                return;

            var sfxVolume = _audio != null ? Mathf.Clamp01(_audio.SfxVolume) : 1f;

            if (sfxVolume <= 0.0001f)
                return;

            var source = _audioSources[_nextAudioSource];
            _nextAudioSource = (_nextAudioSource + 1) % _audioSources.Length;

            source.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            source.PlayOneShot(clip, Mathf.Clamp01(volume) * sfxVolume);
        }

        private void LaunchProjectile(Vector3 start, Vector3 end, Color color, float radius,
            Action onArrive)
        {
            var projectile = _projectilePool.Rent(start);

            if (projectile == null)
            {
                onArrive?.Invoke();
                return;
            }

            ConfigureGlow(projectile.gameObject, color, radius * 0.22f);
            AddTrail(projectile.gameObject, color, radius);

            var distance = Vector3.Distance(start, end);
            var duration = Mathf.Clamp(distance / (radius * 70f), MinFlightDuration, MaxFlightDuration);
            var midpoint = Vector3.Lerp(start, end, 0.5f) + Vector3.up * (distance * 0.07f);

            projectile.transform
                .DOPath(new[] { start, midpoint, end }, duration, PathType.CatmullRom)
                .SetEase(Ease.InQuad)
                .SetUpdate(true)
                .SetLink(projectile.gameObject)
                .OnComplete(() =>
                {
                    projectile.ReleaseNow();
                    onArrive?.Invoke();
                });
        }

        private void PlayMuzzleFlash(Vector3 position, Color color, float radius)
        {
            var flash = _flashPool.Rent(position);

            if (flash == null)
                return;

            ConfigureGlow(flash.gameObject, color, radius * 0.55f);

            flash.transform
                .DOScale(Vector3.one * radius * 1.1f, 0.14f)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(flash.gameObject);

            Fade(flash.GetComponent<MeshRenderer>(), color, 0.14f);
            flash.ReleaseAfter(0.2f);
        }

        private void PlayExplosion(Vector3 position, Color color, float radius)
        {
            var flash = _flashPool.Rent(position);

            if (flash != null)
            {
                ConfigureGlow(flash.gameObject, Color.Lerp(color, Color.white, 0.65f), radius * 0.9f);

                flash.transform
                    .DOScale(Vector3.one * radius * 2.4f, 0.24f)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetLink(flash.gameObject);

                Fade(flash.GetComponent<MeshRenderer>(), color, 0.24f);
                flash.ReleaseAfter(0.32f);
            }

            SpawnShards(position, color, radius);
        }

        private void SpawnShards(Vector3 position, Color color, float radius)
        {
            if (_particleMaterial == null)
                return;

            var shards = _shardPool.Rent(position);

            if (shards == null)
                return;

            if (!shards.TryGetComponent(out ParticleSystem particles))
            {
                shards.ReleaseNow();
                return;
            }

            ConfigureShards(particles, color, radius);

            particles.Play();
            shards.ReleaseAfter(0.9f);
        }

        private void ConfigureShards(ParticleSystem particles, Color color, float radius)
        {
            var main = particles.main;
            main.duration = 0.25f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(radius * 1.2f, radius * 3.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(radius * 0.14f, radius * 0.36f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                Color.Lerp(color, Color.white, 0.25f), color);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.useUnscaledTime = true;
            main.gravityModifier = 0f;
            main.maxParticles = ExplosionParticleCount * 2;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[]
            {
                new ParticleSystem.Burst(0f, (short)ExplosionParticleCount)
            });

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius * 0.35f;

            var sizeOverLifetime = particles.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.05f)));

            var colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            colorOverLifetime.color = CreateFadeGradient(color);

            var particleRenderer = particles.GetComponent<ParticleSystemRenderer>();

            if (particleRenderer == null)
                return;

            particleRenderer.sharedMaterial = _particleMaterial;
            particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
            particleRenderer.alignment = ParticleSystemRenderSpace.View;
            particleRenderer.shadowCastingMode = ShadowCastingMode.Off;
            particleRenderer.receiveShadows = false;
        }

        private void AddTrail(GameObject projectile, Color color, float radius)
        {
            if (_particleMaterial == null)
                return;

            if (!projectile.TryGetComponent(out TrailRenderer trail))
                trail = projectile.AddComponent<TrailRenderer>();

            trail.sharedMaterial = _particleMaterial;
            trail.time = 0.16f;
            trail.minVertexDistance = radius * 0.05f;
            trail.startWidth = radius * 0.22f;
            trail.endWidth = 0f;
            trail.numCapVertices = 2;
            trail.textureMode = LineTextureMode.Stretch;
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.colorGradient = CreateFadeGradient(color);
            trail.emitting = true;
            trail.Clear();
        }

        private static Gradient CreateFadeGradient(Color color)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(color, 0.35f),
                    new GradientColorKey(color, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.9f, 0f),
                    new GradientAlphaKey(0.5f, 0.4f),
                    new GradientAlphaKey(0f, 1f)
                });
            return gradient;
        }

        private static void ConfigureGlow(GameObject effect, Color color, float diameter)
        {
            effect.transform.localScale = Vector3.one * Mathf.Max(0.001f, diameter);

            if (effect.TryGetComponent(out MeshRenderer renderer))
                SetTint(renderer, color);
        }

        private static void HitBlock(Cell target, Color color, Action onHit)
        {
            var blockTransform = target.transform;
            var startScale = blockTransform.localScale;

            var blockRenderer = target.VisualRenderer;
            var material = blockRenderer != null ? blockRenderer.material : null;
            var blockColor = material != null ? material.color : color;

            var sequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(target.gameObject);

            sequence.Append(blockTransform.DOScale(startScale * 1.15f, 0.06f).SetEase(Ease.OutQuad));
            sequence.Append(blockTransform.DOScale(Vector3.zero, 0.12f).SetEase(Ease.InQuad));

            if (material != null)
                sequence.Join(material.DOColor(Color.Lerp(blockColor, Color.white, 0.8f), 0.18f));

            sequence.OnComplete(() =>
            {
                if (blockTransform != null)
                    blockTransform.localScale = startScale;

                onHit?.Invoke();
            });
        }

        private static void PunchShooter(Transform shooter)
        {
            if (shooter == null)
                return;

            if (shooter.TryGetComponent(out ShipView view))
                view.PlayShotRecoil();
        }

        private static Tween Fade(Renderer renderer, Color color, float duration)
        {
            if (renderer == null)
                return null;

            var block = new MaterialPropertyBlock();
            var tint = color;

            return DOTween.To(() => tint.a, alpha =>
                {
                    if (renderer == null)
                        return;

                    tint.a = alpha;
                    block.SetColor(TintColorId, tint);
                    renderer.SetPropertyBlock(block);
                }, 0f, duration)
                .SetTarget(renderer)
                .SetUpdate(true)
                .SetEase(Ease.OutQuad)
                .SetLink(renderer.gameObject);
        }

        private static void SetTint(Renderer renderer, Color color)
        {
            if (renderer == null)
                return;

            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetColor(TintColorId, color);
            renderer.SetPropertyBlock(block);
        }

        private static Color GetEffectColor(Cell target)
        {
            var color = target.Color;
            return color.a <= 0.001f ? Color.white : color;
        }

        private static float GetBlockRadius(Cell target)
        {
            var renderer = target.VisualRenderer;

            if (renderer == null)
                return 1f;

            var size = renderer.bounds.size;
            var largestSide = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            return Mathf.Max(0.01f, largestSide * 0.5f);
        }
    }
}
