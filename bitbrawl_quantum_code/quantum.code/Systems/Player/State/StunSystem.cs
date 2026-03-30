using Photon.Deterministic;

namespace Quantum.Systems.Player.State
{
    public unsafe class StunSystem : SystemMainThread, ISignalOnComponentAdded<Stun>,
        ISignalOnComponentRemoved<Stun>, ISignalOnStunRequest, ISignalOnStunRequestDuration
    {
        public void OnStunRequest(Frame f, EntityRef entity)
        {
            f.Add<Stun>(entity);
        }

        public void OnStunRequestDuration(Frame f, EntityRef entity, FP duration)
        {
            f.Add<Stun>(entity);
            f.AddOrGet<StunDuration>(entity, out var stunDuration);
            stunDuration->Timer = duration;
        }

        public void OnAdded(Frame f, EntityRef targetEntity, Stun* component)
        {
            var exceptFlag = StateActionFlag.TakingDamage;
            exceptFlag |= StateActionFlag.Knockback;
            exceptFlag |= StateActionFlag.Gravity;
            f.Signals.OnSetAllModifiersExcept(targetEntity, exceptFlag, true);

            var link = f.Get<PlayerLink>(targetEntity);
            f.Events.StunStart(link.Player);
        }

        public void OnRemoved(Frame f, EntityRef targetEntity, Stun* component)
        {
            var exceptFlag = StateActionFlag.TakingDamage;
            exceptFlag |= StateActionFlag.Knockback;
            exceptFlag |= StateActionFlag.Gravity;
            f.Signals.OnSetAllModifiersExcept(targetEntity, exceptFlag, false);

            var link = f.Get<PlayerLink>(targetEntity);
            f.Events.StunEnd(link.Player);
        }

        public override void Update(Frame f)
        {
            foreach (var (entity, duration) in f.Unsafe.GetComponentBlockIterator<StunDuration>())
            {
                duration->Timer -= f.Global->DeltaTime;

                if (duration->Timer <= FP._0)
                {
                    f.Remove<StunDuration>(entity);
                    f.Remove<Stun>(entity);
                }
            }
        }
    }
}