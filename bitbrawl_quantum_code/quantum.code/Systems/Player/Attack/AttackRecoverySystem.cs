using Quantum.QTAnimatorSystem;

namespace Quantum.Systems.Player.Attack
{
    public unsafe class AttackRecoverySystem : SystemSignalsOnly
        , ISignalOnAttackRecovery
    {
        public void OnAttackRecovery(Frame f, EntityRef entity)
        {
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result))
            {
                if (result.Attack->Recovery)
                    return;

                result.Attack->Recovery = true;

                CustomAnimator.SetTrigger(f, result.Animator, (int)PlayerAnimParams.AttackRecovery);

                var actionData = f.FindAsset<AttackAction>(result.Attack->ActionAsset.Id);
                if (actionData == null)
                    return;
                
                if (actionData.RecoveryDisableModifiers != null)
                {
                    foreach (var modifier in actionData.RecoveryDisableModifiers)
                    {
                        f.Signals.OnApplyModifiersDuration(entity, modifier.Type, modifier.Duration);
                    }
                }
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public RegularAttack* Attack;
            public CustomAnimator* Animator;
        }
    }
}