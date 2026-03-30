using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public class PrefabSpawnDirectionTrigger : PrefabSpawnAnimatorTriggerBehaviour
    {
        protected override unsafe bool OnTriggerBehaviour(Frame f, EntityRef entity, CustomAnimator* animator,
            Transform2D* transform)
        {
            if (f.Unsafe.TryGetPointers<InputDirection, FlipDirection>(entity, out var inputDirection,
                    out var flipDirection))
            {
                var direction = inputDirection->Value == FPVector2.Zero
                    ? flipDirection->IsFaceRight ? FPVector2.Right : FPVector2.Left
                    : inputDirection->Value;

                var vfxEntity = f.Create();

                f.Add(vfxEntity, new SpawnPrefab
                {
                    PrefabContainer = AssetRefPrefabContainer,
                    Direction = direction,
                    Position = transform->Position,
                    PrefabRef = vfxEntity
                });

                f.Signals.SpawnPrefab(vfxEntity);

                return false;
            }

            return false;
        }
    }
}