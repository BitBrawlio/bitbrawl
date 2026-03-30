using Photon.Deterministic;

namespace Quantum.Systems.Gameplay
{
    public unsafe class GameRoundTimerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<RoundGameTimer>())
            {
                timer->Value -= f.Global->DeltaTime;

                if (timer->Value <= FP._0)
                {
                    f.Signals.OnGameRoundTimerExpired();
                    f.Destroy(entity);
                }
            }
        }
    }
}