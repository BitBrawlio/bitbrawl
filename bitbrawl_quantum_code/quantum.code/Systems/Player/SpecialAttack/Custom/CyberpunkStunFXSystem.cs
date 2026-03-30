using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack.Projectiles
{
    public unsafe class CyberpunkStunFXSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<CyberpunkStunFX, Transform2D>();

            while (filter.NextUnsafe(out var entity, out var stunFx, out var transform))
            {
                if (f.Unsafe.TryGetPointer<Transform2D>(stunFx->TargetEntity, out var targetTransform))
                    transform->Position = targetTransform->Position;

                stunFx->Duration -= f.Global->DeltaTime;

                if (stunFx->Duration <= FP._0)
                    f.Destroy(entity);
            }
        }
    }
}