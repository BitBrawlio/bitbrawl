namespace Quantum.Systems.Gameplay.DeadZone
{
    public unsafe class DeadZoneSystem : SystemSignalsOnly, ISignalOnTriggerEnter2D
    {
        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            if (!(info.IsStatic && info.StaticData.Tag == f.RuntimeConfig.DeadZoneTriggerTag))
                return;
            
            var entity = info.Entity;
            if (f.Has<PlayerInitData>(entity) && !f.Has<DeathTag>(entity))
            {
                f.AddOrGet<DeathMark>(entity, out var deathMark);
                deathMark->Timer = f.RuntimeConfig.DeathTimerInZone;
                deathMark->Triggered = false;
                f.Signals.OnKnockbackExit(entity);
            }
        }
    }
}