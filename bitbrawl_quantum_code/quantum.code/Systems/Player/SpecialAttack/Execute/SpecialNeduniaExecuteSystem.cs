using Photon.Deterministic;
using Quantum.QTAnimatorSystem;

namespace Quantum.Systems
{
    public unsafe class SpecialNeduniaExecuteSystem : SystemSignalsOnly, ISignalOnSpecialAtkExecute,
        ISignalOnNeduniaHookEnd
    {
        public void OnSpecialAtkExecute(Frame f, EntityRef entity)
        {
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result) &&
                (result.SelectedCharacter->Value == CharacterType.Nedunia || result.SelectedCharacter->Value == CharacterType.Mayc))
            {
                var data = f.FindAsset<NeduniaSpecialAttackData>(result.SpecialAttack->Asset.Id);

                var hookEntity = f.Create(data.Prefab);
                f.Unsafe.TryGetPointer<Transform2D>(hookEntity, out var hookTransform);

                var offset = new FPVector2(
                    result.FlipDirection->IsFaceRight ? data.PrefabOffset.X : -data.PrefabOffset.X,
                    data.PrefabOffset.Y);

                hookTransform->Position = result.Transform->Position + offset;

                hookTransform->Rotation = result.FlipDirection->IsFaceRight ? FP._0 : FP.Rad_180;

                var hookComponent = new NeduniaHook
                {
                    Caster = entity,
                    IsFaceRight = result.FlipDirection->IsFaceRight,
                    HandMoveDistance = data.HandMoveDistance,
                    HandSpeed = data.HandSpeed,
                    MinimumGraplingDistance = data.MinimumGraplingDistance,
                    ObstaclesLayer = data.ObstaclesLayer,
                    RaycastRadius = data.RaycastRadius,
                    RayDistance = data.RayDistance,
                    RayLifetimeDuration = data.RayLifetimeDuration,
                    RaySpeed = data.RaySpeed,
                    StunDuration = data.StunDuration,
                    StartPosition = hookTransform->Position,
                    IsReverse = false,
                    EndOffset = result.FlipDirection->IsFaceRight ? data.TargetHookOffset : -data.TargetHookOffset,
                    StartSFX = data.Sfx.HookStart,
                    HitSFX = data.Sfx.HookHit,
                    EndSFX = data.Sfx.HookEnd
                };

                var rayEntity = f.Create(data.RayPrototype);
                f.Unsafe.TryGetPointer<Transform2D>(rayEntity, out var rayTransform);
                rayTransform->Position = hookTransform->Position;
                rayTransform->Rotation = hookTransform->Rotation;

                var hookRayComponent = new NeduniaHookRay
                {
                    HookEntity = hookEntity,
                    RayDistance = data.RayDistance
                };

                f.Add(hookEntity, hookComponent);
                f.Add(rayEntity, hookRayComponent);

                f.Unsafe.TryGetPointer<PhysicsCollider2D>(hookEntity, out var hookCollider);
                hookCollider->Layer = GameplayUtilities.GetProjectileLayerIndex(f, entity);
                f.Unsafe.TryGetPointer<PhysicsCollider2D>(rayEntity, out var rayCollider);
                rayCollider->Layer = GameplayUtilities.GetProjectileLayerIndex(f, entity);
            }
        }

        public void OnNeduniaHookEnd(Frame f, EntityRef hookEntity, EntityRef casterEntity)
        {
            foreach (var (entity, hookRay) in f.Unsafe.GetComponentBlockIterator<NeduniaHookRay>())
            {
                if (hookRay->HookEntity == hookEntity)
                    f.Destroy(entity);
            }

            f.Destroy(hookEntity);

            var animator = f.Unsafe.GetPointer<CustomAnimator>(casterEntity);
            CustomAnimator.SetTrigger(f, animator, (int)PlayerAnimParams.SpecialAttackRecovery);

            f.Remove<SpecialAttack>(casterEntity);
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