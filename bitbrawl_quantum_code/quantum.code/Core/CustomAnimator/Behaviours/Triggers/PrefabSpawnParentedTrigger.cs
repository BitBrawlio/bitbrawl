using System;

namespace Quantum
{
    [Serializable]
    public class PrefabSpawnParentedTrigger : PrefabSpawnAnimatorTriggerBehaviour
    {
        public QBoolean DespawnOnAnimationExit;

        protected override unsafe bool OnTriggerBehaviour(Frame frame, EntityRef entity, CustomAnimator* animator,
            Transform2D* transform)
        {
            var vfxEntity = frame.Create();

            frame.Add(vfxEntity, new SpawnParentedPrefab
            {
                PrefabContainer = AssetRefPrefabContainer,
                Owner = entity,
                PrefabRef = vfxEntity
            });

            frame.Signals.SpawnPrefab(vfxEntity);

            return false;
        }

        public override unsafe void OnExit(Frame frame, EntityRef fighterRef, CustomAnimator* animator,
            Transform2D* transform)
        {
            if (DespawnOnAnimationExit)
            {
                frame.Signals.DespawnParentedPrefab(fighterRef);
            }

            base.OnExit(frame, fighterRef, animator, transform);
        }
    }
}