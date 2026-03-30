using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack.Projectiles
{
    public unsafe class NeduniaHookSystem : SystemMainThread, ISignalOnTriggerEnter2D,
        ISignalOnComponentAdded<NeduniaHook>
    {
        public void OnAdded(Frame f, EntityRef entity, NeduniaHook* component)
        {
            f.Signals.PerformSoundClipPlayer(component->StartSFX,
                f.Unsafe.GetPointer<PlayerLink>(component->Caster)->Player);
        }

        public override void Update(Frame f)
        {
            var filter = f.Filter<NeduniaHook, Transform2D>();

            while (filter.NextUnsafe(out var entity, out var hook, out var transform))
            {
                FPVector2 targetPosition = MoveHand(f, hook, transform);

                var targetIsValid = hook->TargetEntity != null && hook->TargetEntity.IsValid;

                if (targetIsValid)
                {
                    f.Unsafe.TryGetPointer<Transform2D>(hook->TargetEntity, out var targetTransform);
                    targetTransform->Position = transform->Position;
                }

                if (transform->Position == targetPosition)
                {
                    if (hook->IsReverse)
                    {
                        if (targetIsValid)
                            f.Add(hook->TargetEntity, new StunDuration { Timer = hook->StunDuration });

                        f.Signals.OnNeduniaHookEnd(entity, hook->Caster);
                        f.Signals.PerformSoundClipPlayer(hook->EndSFX,
                            f.Unsafe.GetPointer<PlayerLink>(hook->Caster)->Player);
                    }
                    else
                    {
                        hook->IsReverse = true;
                    }
                }
            }
        }

        private FPVector2 MoveHand(Frame f, NeduniaHook* hook, Transform2D* transform)
        {
            var startPosition = hook->StartPosition;
            var moveDistance = hook->IsFaceRight ? hook->HandMoveDistance : -hook->HandMoveDistance;

            var endPosition = !hook->IsReverse
                ? startPosition + new FPVector2(moveDistance, FP._0)
                : startPosition + new FPVector2(hook->EndOffset, FP._0);

            var targetPosition =
                FPVector2.MoveTowards(transform->Position, endPosition, f.Global->DeltaTime * hook->HandSpeed);
            transform->Position = targetPosition;

            return endPosition;
        }

        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            if (!info.IsStatic && info.Other.IsValid && f.Unsafe.TryGetPointer<NeduniaHook>(info.Other, out var hook) &&
                f.Has<PlayerInitData>(info.Entity))
            {
                if (hook->Caster == info.Entity || hook->IsReverse || f.Has<Invulnerable>(info.Entity))
                    return;

                hook->IsReverse = true;
                hook->TargetEntity = info.Entity;
                f.Signals.OnStunRequest(info.Entity);
                f.Signals.PerformSoundClipPlayer(hook->HitSFX,
                    f.Unsafe.GetPointer<PlayerLink>(hook->Caster)->Player);
            }
        }
    }
}