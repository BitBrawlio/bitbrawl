namespace Quantum.Systems.Player.Attack
{
    /**
     * When Attack component "Starts"/"Enters", we'll take care of two main things in this system:
     *      1. Add combo components
     *      2. Apply modifiers of the attack
     */
    public unsafe class AttackEnterSystem : SystemSignalsOnly
        , ISignalOnComponentAdded<RegularAttack>
    {
        public void OnAdded(Frame f, EntityRef entity, RegularAttack* component)
        {
            var actionData = f.FindAsset<AttackAction>(component->ActionAsset.Id);
            
            // Combo components on light attacks
            if (actionData.ActionType == ActionType.Light)
            {
                f.AddOrGet<ComboTimer>(entity, out var comboTimer);
                f.AddOrGet<ComboCounter>(entity, out var comboCounter);
                comboTimer->Timer = actionData.Duration + actionData.AdditionalTimeToContinueCombo;
                comboCounter->Count++;
            }
            
            // Apply modifiers
            foreach (var modifierData in actionData.Modifiers)
            {
                var modifier = ModificatorManager.Instance.GetModificator(modifierData.Type);
                modifier.SetActiveModifier(f, entity, true);
            }
        }
    }
}