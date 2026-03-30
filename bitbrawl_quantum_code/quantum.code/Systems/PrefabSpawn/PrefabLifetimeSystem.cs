using Photon.Deterministic;

namespace Quantum.Systems.PrefabSpawn
{
    public class PrefabLifetimeSystem : SystemMainThread
    {
        public override unsafe void Update(Frame f)
        {
            var filter = f.Filter<PrefabLifetime>();

            while (filter.NextUnsafe(out var entity, out var lifetime))
            {
                if (!f.Exists(entity))
                {
                    continue;
                }

                lifetime->Value -= f.Global->DeltaTime;

                if (lifetime->Value <= FP._0)
                {
                    f.Remove<PrefabLifetime>(entity);
                    f.Signals.DespawnPrefab(entity);
                }
            }
        }
    }
}