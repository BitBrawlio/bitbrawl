using Photon.Deterministic;

namespace Quantum.Systems.PrefabSpawn
{
    public class PrefabStartDelaySpawnTimerSystem : SystemSignalsOnly, ISignalOnPerformPrefabSpawn,
        ISignalOnPerformParentedPrefabSpawn, ISignalOnPerformPrefabSpawnInsideRect
    {
        public void OnPerformParentedPrefabSpawn(Frame f, EntityRef targetEntity, AssetRefPrefabContainer prefab)
        {
            var vfxEntity = f.Create();

            f.Add(vfxEntity, new SpawnParentedPrefab
            {
                PrefabContainer = prefab,
                Owner = targetEntity,
                PrefabRef = vfxEntity
            });

            SetCastTimer(f, vfxEntity, prefab);
        }

        public void OnPerformParentedDirectionPrefabSpawn(Frame f, EntityRef targetEntity, AssetRefPrefabContainer prefab, FPVector2 direction)
        {
            var vfxEntity = f.Create();

            f.Add(vfxEntity, new SpawnParentedDirectionPrefab
            {
                Owner = targetEntity,
                PrefabContainer = prefab,
                Direction = direction,
                PrefabRef = vfxEntity
            });

            SetCastTimer(f, vfxEntity, prefab);
        }

        public void OnPerformPrefabSpawn(Frame f, FPVector2 position, AssetRefPrefabContainer prefabContainer,
            FPVector2 direction)
        {
            var vfxEntity = f.Create();

            f.Add(vfxEntity, new SpawnPrefab
            {
                PrefabContainer = prefabContainer,
                Direction = direction,
                Position = position,
                PrefabRef = vfxEntity
            });

            SetCastTimer(f, vfxEntity, prefabContainer);
        }

        public void OnPerformPrefabSpawnInsideRect(Frame f, FPVector2 position, AssetRefPrefabContainer prefab)
        {
            var vfxEntity = f.Create();

            f.Add(vfxEntity, new SpawnPrefabInsideBounds
            {
                PrefabContainer = prefab,
                Position = position,
                PrefabRef = vfxEntity
            });

            SetCastTimer(f, vfxEntity, prefab);
        }

        private static void SetCastTimer(Frame f, EntityRef vfxEntity, AssetRefPrefabContainer assetRefPrefabContainer)
        {
            var prefabContainer = f.FindAsset<PrefabContainer>(assetRefPrefabContainer.Id);

            f.Add(vfxEntity, new SpawnCastTimer
            {
                Value = prefabContainer.Delay
            });
        }
    }
}