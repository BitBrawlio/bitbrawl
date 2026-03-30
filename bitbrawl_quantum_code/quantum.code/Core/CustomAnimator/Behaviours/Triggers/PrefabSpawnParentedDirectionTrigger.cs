using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public class PrefabSpawnParentedDirectionTrigger : PrefabSpawnAnimatorTriggerBehaviour
    {
        protected override unsafe bool OnTriggerBehaviour(Frame f, EntityRef entity, CustomAnimator* animator,
            Transform2D* transform)
        {
            //Log.Error("PrefabSpawnParentedDirectionTrigger triggered.");
            if (f.Unsafe.TryGetPointers<InputDirection, FlipDirection>(entity, out var inputDirection,
                    out var flipDirection))
            {
                //Log.Error("PrefabSpawnParentedDirectionTrigger triggered with out var!");

                var direction = inputDirection->Value == FPVector2.Zero
                    ? flipDirection->IsFaceRight ? FPVector2.Right : FPVector2.Left
                    : inputDirection->Value;

                var vfxEntity = f.Create();

                f.Add(vfxEntity, new SpawnParentedDirectionPrefab
                {
                    Owner = entity,
                    PrefabContainer = AssetRefPrefabContainer,
                    Direction = direction,
                    PrefabRef = vfxEntity
                });

                //Log.Error("SPAWNED!! PrefabSpawnParentedDirectionTrigger.cs");

                f.Signals.SpawnPrefab(vfxEntity);

                return false;
            }

            return false;
        }
    }
}