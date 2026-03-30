using Photon.Deterministic;

namespace Quantum.Systems.Gameplay
{
    public unsafe class GameEndTimerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<EndGameTimer>())
            {
                timer->Value -= f.Global->DeltaTime;

                if (timer->Value <= FP._0)
                {
                    f.Signals.OnGameEndTimerExpired();
                    f.Destroy(entity);
                }
            }
        }
    }
}