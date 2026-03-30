using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack.Projectiles
{
    /**
     * System to execute the "special wave" (read projectile/attack) 
     */
    public unsafe class SpecialWaveSystem : SystemMainThread, ISignalOnTriggerEnter2D
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<SpecialWave>();

            while (filter.NextUnsafe(out var entity, out var wave))
            {
                wave->LifeTime -= f.Global->DeltaTime;

                if (wave->LifeTime <= FP._0)
                    f.Destroy(entity);
            }
        }

        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            if (!(info.Other.IsValid && f.Unsafe.TryGetPointer<SpecialWave>(info.Other, out var wave) &&
                  f.Has<PlayerInitData>(info.Entity) && wave->Caster != info.Entity))
                return;

            f.Unsafe.TryGetPointer<Transform2D>(info.Other, out var transform);

            DealDamage(f, info.Entity, wave);
            Knockback(f, info.Entity, wave, transform);
        }

        private void DealDamage(Frame f, EntityRef targetEntity, SpecialWave* wave)
        {
            f.Signals.OnTakeDamage(wave->Damage, wave->Caster, targetEntity, TakeDamageAttackType.Heavy);
        }

        private void Knockback(Frame f, EntityRef targetEntity, SpecialWave* wave, Transform2D* transform)
        {
            f.Unsafe.TryGetPointer<Transform2D>(wave->Caster, out var casterTransform);
            f.Unsafe.TryGetPointer<Transform2D>(targetEntity, out var targetTransform);
            
            var direction = (targetTransform->Position - casterTransform->Position).Normalized;
            direction.Y = 1;
            
            var knockForce = wave->KnockbackForce;

            f.Signals.OnKnockbackVerifyExecution(targetEntity, direction, knockForce);
        }
    }
}