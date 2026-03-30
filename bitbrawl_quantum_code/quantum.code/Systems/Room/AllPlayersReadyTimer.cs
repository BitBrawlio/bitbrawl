using Photon.Deterministic;

namespace Quantum.Systems.Room
{
    public unsafe class AllPlayersReadyTimerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<AllPlayersReadyTimer>())
            {
                timer->Timer -= f.Global->DeltaTime;
                if (timer->Timer <= FP._0)
                {
                    f.Destroy(entity);
                    f.Signals.OnAllPlayersReadyTimerExpired();
                }
            }
        }
    }
}