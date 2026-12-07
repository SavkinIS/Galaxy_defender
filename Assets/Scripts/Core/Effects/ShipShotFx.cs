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

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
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
                Mathf.Min(distance * 0.08f, radius * 0.6f));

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
                .DOScale(Vector3.one * radius * MuzzleBloomDiameter, 0.14f)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(flash.gameObject);

            flash.FadeOut(color, 0.14f);
            flash.ReleaseAfter(0.2f);
        }

        private void PlayImpact(Vector3 position, Color color, float radius)
        {
            var flash = _pools.ImpactFlash.Rent(position);

            if (flash != null)
            {
                flash.SetSize(radius * ExplosionDiameter);
                flash.SetColor(Color.Lerp(color, Color.white, 0.65f), radius);

                flash.transform
                    .DOScale(Vector3.one * radius * ExplosionBloomDiameter, 0.24f)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetLink(flash.gameObject);

                flash.FadeOut(color, 0.24f);
                flash.ReleaseAfter(0.32f);
            }

            var sparks = _pools.ImpactSparks.Rent(position);

            if (sparks == null)
                return;

            sparks.PlayBurst(color, radius);
            sparks.ReleaseAfter(0.9f);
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

            sequence.Append(blockTransform.DOScale(startScale * 1.15f, 0.06f).SetEase(Ease.OutQuad));
            sequence.Append(blockTransform.DOScale(Vector3.zero, 0.12f).SetEase(Ease.InQuad));

            if (block != null)
            {
                var from = target.Color;
                var to = Color.Lerp(color, Color.white, 0.8f);

                sequence.Join(DOTween.To((float value) =>
                {
                    if (renderer == null)
                        return;

                    renderer.GetPropertyBlock(block);
                    block.SetColor(colorId, Color.Lerp(from, to, value));
                    renderer.SetPropertyBlock(block);
                }, 0f, 1f, 0.18f));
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
