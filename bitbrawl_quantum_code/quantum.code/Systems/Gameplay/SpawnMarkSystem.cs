using Photon.Deterministic;

namespace Quantum.Systems.Gameplay
{
    public unsafe class SpawnMarkSystem : SystemMainThread, ISignalOnSpawnMarkTriggered
    {
        public void OnSpawnMarkTriggered(Frame f, EntityRef entity)
        {
            if (!f.Has<SpawnMark>(entity))
            {
                f.Add(entity, new SpawnMark { Timer = f.RuntimeConfig.SpawnTimer });
            }
        }

        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<SpawnMark>())
            {
                timer->Timer -= f.Global->DeltaTime;

                if (timer->Timer <= FP._0)
                {
                    OnSpawnMarkEnded(f, entity);
                }
            }
        }

        void OnSpawnMarkEnded(Frame f, EntityRef entity)
        {
            if (f.Has<SpawnMark>(entity))
            {
                f.Remove<SpawnMark>(entity);
                f.Signals.OnNeedToRespawn(entity);
            }
        }
    }
}