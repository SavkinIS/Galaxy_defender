namespace Core.Effects
{
    public sealed class EffectPoolSet
    {
        public EffectPoolSet(EffectPool projectile, EffectPool muzzleFlash, EffectPool impactFlash,
            EffectPool impactSparks)
        {
            Projectile = projectile;
            MuzzleFlash = muzzleFlash;
            ImpactFlash = impactFlash;
            ImpactSparks = impactSparks;
        }

        public EffectPool Projectile { get; }

        public EffectPool MuzzleFlash { get; }

        public EffectPool ImpactFlash { get; }

        public EffectPool ImpactSparks { get; }
    }
}
