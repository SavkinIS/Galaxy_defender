using System;
using DG.Tweening;
using Galaxy.Infrastructure.Audio;
using UnityEngine;

namespace Core.Effects
{
    public sealed class ShipShotFx
    {
        private const float ProjectileDiameter = 0.22f;

        private const float MuzzleDiameter = 0.55f;

        private const float ExplosionDiameter = 0.9f;

        private const float MuzzleBloomDiameter = 1.1f;

        private const float ExplosionBloomDiameter = 2.4f;

        private const float MuzzleDistanceFactor = 0.08f;

        private const float MuzzleRadiusFactor = 0.6f;

        private const float HitScaleFactor = 1.15f;

        private const float HitScaleDuration = 0.06f;

        private const float HitShrinkDuration = 0.12f;

        private const float HitFlashWhiteFactor = 0.8f;

        private const float HitFlashDuration = 0.18f;

        private const float MinVisibleAlpha = 0.001f;

        private const float DefaultBlockRadius = 1f;

        private const float BlockRadiusScale = 0.5f;

        private const float MinBlockRadius = 0.01f;

        private const float MuzzleBloomDuration = 0.14f;

        private const float MuzzleReleaseDelay = 0.2f;

        private const float ImpactFlashWhiteFactor = 0.65f;

        private const float ImpactBloomDuration = 0.24f;

        private const float ImpactReleaseDelay = 0.32f;

        private const float ImpactSparksReleaseDelay = 0.9f;

        private const string BaseColorProperty = "_BaseColor";

        private const string ColorProperty = "_Color";

        private static readonly int BaseColorId = Shader.PropertyToID(BaseColorProperty);

        private static readonly int ColorId = Shader.PropertyToID(ColorProperty);

        private static MaterialPropertyBlock _hitProperties;

        private readonly ISfxPlayer _sfx;

        private readonly EffectPoolSet _pools;

        public ShipShotFx(ISfxPlayer sfx, EffectPoolSet pools)
        {
            _sfx = sfx;
            _pools = pools;
        }

        public void PlayShot(Transform shooter, Cell target, Action onHit)
        {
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
                Mathf.Min(distance * MuzzleDistanceFactor, radius * MuzzleRadiusFactor));

            _sfx?.Play(SfxId.Shot);
            PlayMuzzleFlash(muzzle, color, radius);
            PunchShooter(shooter);

            LaunchProjectile(muzzle, targetPosition, color, radius, () =>
            {
                _sfx?.Play(SfxId.BlockDestroy);
                PlayImpact(targetPosition, color, radius);
                HitBlock(target, color, onHit);
            });
        }

        private static void HitBlock(Cell target, Color color, Action onHit)
        {
            var blockTransform = target.transform;
            var startScale = blockTransform.localScale;
            var renderer = target.VisualRenderer;
            var colorId = ResolveColorId(renderer);
            MaterialPropertyBlock block = null;

            if (renderer != null && colorId != 0)
                block = _hitProperties ??= new MaterialPropertyBlock();

            var completed = false;

            void Complete()
            {
                if (completed)
                    return;

                completed = true;

                if (blockTransform != null)
                    blockTransform.localScale = startScale;

                onHit?.Invoke();
            }

            var sequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(target.gameObject);

            sequence.Append(blockTransform.DOScale(startScale * HitScaleFactor, HitScaleDuration).SetEase(Ease.OutQuad));
            sequence.Append(blockTransform.DOScale(Vector3.zero, HitShrinkDuration).SetEase(Ease.InQuad));

            if (block != null)
            {
                var from = target.Color;
                var to = Color.Lerp(color, Color.white, HitFlashWhiteFactor);

                sequence.Join(DOTween.To((float value) =>
                {
                    if (renderer == null)
                        return;

                    renderer.GetPropertyBlock(block);
                    block.SetColor(colorId, Color.Lerp(from, to, value));
                    renderer.SetPropertyBlock(block);
                }, 0f, 1f, HitFlashDuration));
            }

            sequence.OnComplete(Complete).OnKill(Complete);
        }

        private static int ResolveColorId(Renderer renderer)
        {
            var material = renderer != null ? renderer.sharedMaterial : null;

            if (material == null)
                return 0;

            if (material.HasProperty(BaseColorId))
                return BaseColorId;

            return material.HasProperty(ColorId) ? ColorId : 0;
        }

        private static void PunchShooter(Transform shooter)
        {
            if (shooter == null)
                return;

            if (shooter.TryGetComponent(out ShipView view))
                view.PlayShotRecoil();
        }

        private static Color GetEffectColor(Cell target)
        {
            var color = target.Color;
            return color.a <= MinVisibleAlpha ? Color.white : color;
        }

        private static float GetBlockRadius(Cell target)
        {
            var renderer = target.VisualRenderer;

            if (renderer == null)
                return DefaultBlockRadius;

            var size = renderer.bounds.size;
            var largestSide = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            return Mathf.Max(MinBlockRadius, largestSide * BlockRadiusScale);
        }

        private void LaunchProjectile(Vector3 start, Vector3 end, Color color, float radius,
            Action onArrive)
        {
            var projectile = _pools.Projectile.Rent(start);

            if (projectile == null)
            {
                onArrive?.Invoke();
                return;
            }

            projectile.SetSize(radius * ProjectileDiameter);
            projectile.SetColor(color, radius);

            projectile.Launch(end, radius, () =>
            {
                projectile.ReleaseNow();
                onArrive?.Invoke();
            });
        }

        private void PlayMuzzleFlash(Vector3 position, Color color, float radius)
        {
            var flash = _pools.MuzzleFlash.Rent(position);

            if (flash == null)
                return;

            flash.SetSize(radius * MuzzleDiameter);
            flash.SetColor(color, radius);

            flash.transform
                .DOScale(Vector3.one * radius * MuzzleBloomDiameter, MuzzleBloomDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(flash.gameObject);

            flash.FadeOut(color, MuzzleBloomDuration);
            flash.ReleaseAfter(MuzzleReleaseDelay);
        }

        private void PlayImpact(Vector3 position, Color color, float radius)
        {
            var flash = _pools.ImpactFlash.Rent(position);

            if (flash != null)
            {
                flash.SetSize(radius * ExplosionDiameter);
                flash.SetColor(Color.Lerp(color, Color.white, ImpactFlashWhiteFactor), radius);

                flash.transform
                    .DOScale(Vector3.one * radius * ExplosionBloomDiameter, ImpactBloomDuration)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetLink(flash.gameObject);

                flash.FadeOut(color, ImpactBloomDuration);
                flash.ReleaseAfter(ImpactReleaseDelay);
            }

            var sparks = _pools.ImpactSparks.Rent(position);

            if (sparks == null)
                return;

            sparks.PlayBurst(color, radius);
            sparks.ReleaseAfter(ImpactSparksReleaseDelay);
        }
    }
}
