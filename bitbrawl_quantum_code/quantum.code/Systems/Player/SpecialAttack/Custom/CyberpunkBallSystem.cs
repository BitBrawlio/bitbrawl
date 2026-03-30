using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack.Projectiles
{
    public unsafe class CyberpunkBallSystem : SystemMainThread, ISignalOnTriggerEnter2D
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<CyberpunkBall, Transform2D>();

            while (filter.NextUnsafe(out var entity, out var ball, out var transform))
            {
                ball->LifeTime -= f.Global->DeltaTime;
                transform->Position += ball->Direction * ball->Speed;

                if (ball->LifeTime <= FP._0)
                {
                    f.Signals.OnPerformPrefabSpawn(transform->Position, ball->ExplosionFX, FPVector2.Zero);
                    f.Signals.PerformSoundClip(ball->ExplosionSFX, true);
                    f.Destroy(entity);
                }
            }
        }

        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            if (!(info.Other.IsValid && f.TryGetPointer<CyberpunkBall>(info.Other, out var ball) &&
                  info.Entity != ball->Caster))
                return;

            var without = ComponentSet.Create<Invulnerable>();

            if (f.TryGetPointers<Transform2D, PlayerInitData>(info.Entity, out var playerTransform, out var data,
                    without))
            {
                var stunFxEntity = f.Create(ball->StunPrototypeFX);
                var stunEntityTransform = f.Unsafe.GetPointer<Transform2D>(stunFxEntity);
                stunEntityTransform->Position = playerTransform->Position;

                f.Add(stunFxEntity, new CyberpunkStunFX
                {
                    TargetEntity = info.Entity,
                    Duration = ball->StunDuration
                });

                f.Signals.OnTakeDamage(ball->Damage, ball->Caster, info.Entity, TakeDamageAttackType.Heavy);
                f.Signals.OnStunRequestDuration(info.Entity, ball->StunDuration);
                f.Signals.OnPerformPrefabSpawn(playerTransform->Position, ball->ExplosionFX, FPVector2.Zero);
                f.Signals.PerformSoundClip(ball->ExplosionSFX, true);
                f.Destroy(info.Other);
            }
        }
    }
}