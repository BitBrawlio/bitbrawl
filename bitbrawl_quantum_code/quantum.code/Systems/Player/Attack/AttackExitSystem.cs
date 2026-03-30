using Photon.Deterministic;

namespace Quantum.Systems.Player.Attack
{
    public unsafe class AttackExitSystem : SystemSignalsOnly
        , ISignalOnComponentRemoved<RegularAttack>
    {
        public void OnRemoved(Frame f, EntityRef entity, RegularAttack* component)
        {
            // Remove modifiers of the current attack that is stopped
            var actionData = f.FindAsset<AttackAction>(component->ActionAsset.Id);

            foreach (var modifier in actionData.Modifiers)
            {
                var mod = ModificatorManager.Instance.GetModificator(modifier.Type);
                mod.SetActiveModifier(f, entity, false);
            }
            
            // If configured force the recovery to ensure it happens
            if (actionData.NormalizedTimeToRecovery > FP._0)
                f.Signals.OnAttackRecovery(entity);
            
        }
    }
}