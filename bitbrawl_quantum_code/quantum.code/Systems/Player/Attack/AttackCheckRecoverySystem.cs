using Photon.Deterministic;

namespace Quantum.Systems.Player.Attack
{
    public unsafe class AttackCheckRecoverySystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var without = ComponentSet.Create<NextRegularAttack>();
            var filter = f.Filter<RegularAttack>(without);

            while (filter.NextUnsafe(out var entity, out var curAttack))
            {
                if (curAttack->Recovery)
                    continue;

                var actionData = f.FindAsset<AttackAction>(curAttack->ActionAsset.Id);

                var normalizedTime = curAttack->CurTime / curAttack->TotalDuration;
                
                // Not configured we'll skip
                if (actionData.NormalizedTimeToRecovery == FP._0)
                    continue;

                if (normalizedTime <= actionData.NormalizedTimeToRecovery)
                    continue;
                
                f.Signals.OnAttackRecovery(entity);
            }
        }
    }
}