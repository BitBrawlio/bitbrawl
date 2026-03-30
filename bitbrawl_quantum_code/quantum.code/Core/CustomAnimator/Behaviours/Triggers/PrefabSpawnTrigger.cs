using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public class PrefabSpawnTrigger : PrefabSpawnAnimatorTriggerBehaviour
    {
        protected override unsafe bool OnTriggerBehaviour(Frame f, EntityRef entity, CustomAnimator* animator,
            Transform2D* transform)
        {
            var vfxEntity = f.Create();

            f.Add(vfxEntity, new SpawnPrefab
            {
                PrefabContainer = AssetRefPrefabContainer,
                Direction = FPVector2.Zero,
                Position = transform->Position,
                PrefabRef = vfxEntity
            });

            f.Signals.SpawnPrefab(vfxEntity);

            return false;
        }
    }
}