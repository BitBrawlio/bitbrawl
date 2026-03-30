using Photon.Deterministic;

namespace Quantum.Systems.Gameplay
{
    public unsafe class CharacterSelectTimerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<CharacterSelectTimer>())
            {
                timer->Value -= f.Global->DeltaTime;

                if (timer->Value <= FP._0)
                {
                    f.Destroy(entity);
                    if (f.RuntimeConfig.IsTournamentMatch)
                    {
                        f.Signals.OnAllPlayersReady();
                    }
                }
            }
        }
    }
}