namespace Quantum.Systems.PrefabSpawn
{
    public class PrefabSpawnSystem : SystemSignalsOnly, ISignalSpawnPrefab
    {
        public unsafe void SpawnPrefab(Frame f, EntityRef entity)
        {
            if (!f.Exists(entity))
            {
                return;
            }

            if (f.TryGet(entity, out SpawnPrefab prefab))
            {
                f.Events.SpawnPrefab(prefab.Position, prefab.PrefabContainer, prefab.Direction, prefab.PrefabRef);

                SetPrefabLifetime(entity, prefab.PrefabContainer);
            }

            if (f.TryGet(entity, out SpawnParentedDirectionPrefab parentedDirectionPrefab))
            {
                f.Events.SpawnParentedDirectionPrefab(parentedDirectionPrefab.Owner, parentedDirectionPrefab.PrefabContainer, parentedDirectionPrefab.Direction, parentedDirectionPrefab.PrefabRef);

                SetPrefabLifetime(entity, parentedDirectionPrefab.PrefabContainer);

                //Log.Error("SPAWNED!! PrefabSpawnSystem.cs");
            }

            if (f.TryGet(entity, out SpawnParentedPrefab parentedPrefab))
            {
                f.Events.SpawnParentedPrefab(parentedPrefab.Owner, parentedPrefab.PrefabContainer, parentedPrefab.PrefabRef);

                SetPrefabLifetime(entity, parentedPrefab.PrefabContainer);
            }

            if (f.TryGet(entity, out SpawnPrefabInsideBounds prefabInsideRect))
            {
                f.Events.SpawnPrefabInsideBounds(prefabInsideRect.Position, prefabInsideRect.PrefabContainer, f.Global->MapBounds, prefabInsideRect.PrefabRef);

                SetPrefabLifetime(entity, prefabInsideRect.PrefabContainer);
            }

            void SetPrefabLifetime(EntityRef entityRef, AssetRefPrefabContainer prefabAssetRef)
            {
                var lifetime = f.FindAsset<PrefabContainer>(prefabAssetRef.Id).Lifetime;

                f.Add(entityRef, new PrefabLifetime
                {
                    Value = lifetime
                });
            }
        }
    }
}