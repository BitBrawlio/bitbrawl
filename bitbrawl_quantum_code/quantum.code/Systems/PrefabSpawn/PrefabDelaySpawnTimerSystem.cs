using Photon.Deterministic;

namespace Quantum.Systems.PrefabSpawn
{
    public unsafe class PrefabDelaySpawnTimerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<SpawnCastTimer>();

            while (filter.NextUnsafe(out var entity, out var castTimer))
            {
                if (!f.Exists(entity))
                {
                    continue;
                }

                castTimer->Value -= f.Global->DeltaTime;

                if (castTimer->Value <= FP._0)
                {
                    f.Remove<SpawnCastTimer>(entity);
                    f.Signals.SpawnPrefab(entity);
                }
            }
        }
    }
}