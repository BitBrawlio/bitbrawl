namespace Quantum.Systems.PrefabSpawn
{
    public class PrefabDespawnSystem : SystemSignalsOnly, ISignalDespawnPrefab
    {
        public void DespawnPrefab(Frame f, EntityRef entity)
        {
            if (f.DestroyPending(entity))
            {
                return;
            }

            f.Events.DespawnPrefab(entity);
            f.Destroy(entity);
        }
    }
}