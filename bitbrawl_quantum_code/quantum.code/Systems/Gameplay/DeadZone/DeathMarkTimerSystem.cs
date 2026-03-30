using Photon.Deterministic;

namespace Quantum.Systems.Gameplay.DeadZone
{
    public unsafe class DeathMarkTimerSystem : SystemMainThread, ISignalOnDeathMarkTriggered
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, deathMark) in f.Unsafe.GetComponentBlockIterator<DeathMark>())
            {
                deathMark->Timer -= f.Global->DeltaTime;

                if (deathMark->Timer <= FP._0 && !deathMark->Triggered)
                {
                    deathMark->Triggered = true;
                    f.Signals.OnDeathMarkTriggered(entity);
                }
            }
        }
        
        public void OnDeathMarkTriggered(Frame f, EntityRef entity)
        {
            f.Remove<DeathMark>(entity);

            f.Signals.OnPlayerLostLive(entity);
            f.Signals.OnKnockbackExit(entity);

            f.Events.OnCharacterDead(entity);
        }
    }
}