using Photon.Deterministic;

namespace Quantum.Systems.PrefabSpawn
{
    public class PrefabDespawnAllParentedSystem : SystemSignalsOnly, ISignalOnNeedToRespawn,
        ISignalDespawnParentedPrefab
    {
        public void DespawnParentedPrefab(Frame f, EntityRef owner)
        {
            DespawnPrefab(f, owner);
        }

        public void OnNeedToRespawn(Frame f, EntityRef entity)
        {
            DespawnPrefab(f, entity);
        }

        private unsafe void DespawnPrefab(Frame f, EntityRef owner)
        {
            var filter = f.Filter<SpawnParentedPrefab, PrefabLifetime>();

            while (filter.NextUnsafe(out var prefabEntity, out var prefab, out var lifetime))
            {
                if (prefab->Owner != owner)
                {
                    continue;
                }

                lifetime->Value = FP._0;
            }
        }
    }
}