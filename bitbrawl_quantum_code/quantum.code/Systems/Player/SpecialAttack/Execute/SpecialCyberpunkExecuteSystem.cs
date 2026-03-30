using Photon.Deterministic;

namespace Quantum.Systems
{
    public unsafe class SpecialCyberpunkExecuteSystem : SystemSignalsOnly, ISignalOnSpecialAtkExecute
    {
        public void OnSpecialAtkExecute(Frame f, EntityRef entity)
        {
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result) &&
                result.SelectedCharacter->Value == CharacterType.Cyberpunk)
            {
                var data = f.FindAsset<CyberpunkSpecialAttackData>(result.SpecialAttack->Asset.Id);

                var ballEntity = f.Create(data.Prefab);
                f.Unsafe.TryGetPointer<Transform2D>(ballEntity, out var ballTransform);

                var offset = new FPVector2(
                    result.FlipDirection->IsFaceRight ? data.PrefabOffset.X : -data.PrefabOffset.X,
                    data.PrefabOffset.Y);

                ballTransform->Position = result.Transform->Position + offset;

                var direction = result.FlipDirection->IsFaceRight ? FPVector2.Right : FPVector2.Left;

                ballTransform->Rotation = result.FlipDirection->IsFaceRight ? FP._0 : FP.Rad_180;

                var ballComponent = new CyberpunkBall
                {
                    Caster = entity,
                    Damage = data.Damage,
                    Direction = direction,
                    KnockbackForce = data.KnockbackForce,
                    LifeTime = data.LifeTime,
                    ObstacleMask = data.ObstacleMask,
                    Speed = data.Speed,
                    StunDuration = data.StunDuration,
                    ExplosionFX = data.Vfx.Explosion,
                    StunPrototypeFX = data.Vfx.StunPrototype,
                    ExplosionSFX = data.Sfx.Explosion
                };

                f.Add(ballEntity, ballComponent);

                f.Unsafe.TryGetPointer<PhysicsCollider2D>(ballEntity, out var collider);
                collider->Layer = GameplayUtilities.GetProjectileLayerIndex(f, entity);

                f.Signals.PerformSoundClip(data.Sfx.Ball, false);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public SelectedCharacter* SelectedCharacter;
            public SpecialAttack* SpecialAttack;
            public Transform2D* Transform;
            public FlipDirection* FlipDirection;
        }
    }
}