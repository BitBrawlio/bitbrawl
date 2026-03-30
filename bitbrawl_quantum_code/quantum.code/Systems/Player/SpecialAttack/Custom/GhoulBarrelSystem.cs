using Photon.Deterministic;
using Quantum.Physics2D;
using Quantum.Systems.Logger;

namespace Quantum.Systems.Player.SpecAttack.Projectiles
{
    public unsafe class GhoulBarrelSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, barrel) in f.Unsafe.GetComponentBlockIterator<GhoulBarrel>())
            {
                barrel->ExplosionTimer -= f.Global->DeltaTime;

                if (barrel->ExplosionTimer <= FP._0)
                    Explosion(f, entity, barrel);
            }
        }

        private void Explosion(Frame f, EntityRef entity, GhoulBarrel* barrel)
        {
            f.Unsafe.TryGetPointer<Transform2D>(entity, out var transform);
            f.Signals.OnPerformPrefabSpawn(transform->Position, barrel->ExplosionFX, FPVector2.Zero);

            var sphereShape =
                Shape2D.CreateCircle(barrel->ExplosionRadius, new FPVector2(FP._0, barrel->YSphereCastOffset));

            var options = QueryOptions.HitDynamics;
            options |= QueryOptions.ComputeDetailedInfo;

            var mask = GameplayUtilities.GetAllPlayerLayerMaskIndex(f);
            //var mask = GameplayUtilities.GetPlayerLayerHitMaskIndex(f, barrel->Caster);

            var hits = f.Physics2D.OverlapShape(transform->Position, FP._0, sphereShape, mask,
                options);

            for (int i = 0; i < hits.Count; i++)
            {
                var hit = hits[i];
                
                if (GameplayUtilities.IsSameTeam(f, barrel->Caster, hit.Entity)) continue;

                if (!f.Has<PlayerInitData>(hit.Entity))
                    return;

                DealDamage(f, transform->Position, hit, barrel);
                AddKnockback(f, transform->Position, hit, barrel);
                f.Signals.PerformSoundClip(barrel->ExplosionSFX, false);
            }

            f.Destroy(entity);
        }

        private void DealDamage(Frame f, FPVector2 sphereOriginPos, Hit hit, GhoulBarrel* barrel)
        {
            f.Log("deal damage barrel");
            var distance = FPVector2.Distance(sphereOriginPos, hit.Point);

            var interpolationValue = FPMath.InverseLerp(barrel->ExplosionRadius, FP._0, distance);

            var damagePercentage = FPMath.Lerp(barrel->Damage.X, barrel->Damage.X, interpolationValue);
            var roundedPercentage = FPMath.FloorToInt(damagePercentage);

            f.Unsafe.TryGetPointer<PlayerInitData>(hit.Entity, out var data);
            var healthData = f.FindAsset<PlayerData>(data->Value.Id).Health;
            var damage = (int)(healthData.Health * (roundedPercentage / 100f));
            //Hit
            f.Signals.OnTakeDamage(damage, barrel->Caster, hit.Entity, TakeDamageAttackType.Heavy);
        }

        private void AddKnockback(Frame f, FPVector2 sphereOriginPos, Hit hit, GhoulBarrel* barrel)
        {
            var distance = FPVector2.Distance(sphereOriginPos, hit.Point);
            var direction = (hit.Point - sphereOriginPos).Normalized;
            var interpolationValue = FPMath.InverseLerp(barrel->ExplosionRadius, 0, distance);
            var knockback = FPMath.Lerp(barrel->KnockbackForce.X, barrel->KnockbackForce.Y, interpolationValue);
            var initialForce = FPMath.FloorToInt(knockback);

            f.Signals.OnKnockbackVerifyExecution(hit.Entity, direction, initialForce);
        }
    }
}