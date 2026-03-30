using Photon.Deterministic;

namespace Quantum.Systems.Gameplay
{
    public unsafe class GamePrepareTimerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<PrepareGameTimer>())
            {
                timer->Value -= f.Global->DeltaTime;
                f.Events.GamePrepareTimerUpdated(timer->Value);
                if (timer->Value <= FP._0)
                {
                    f.Destroy(entity);
                    f.Signals.OnGamePrepareTimerExpired();
                }
            }
        }
    }
}