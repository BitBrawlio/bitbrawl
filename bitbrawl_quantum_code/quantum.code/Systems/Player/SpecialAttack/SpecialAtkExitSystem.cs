namespace Quantum.Systems.Player.SpecAttack
{
    public unsafe class SpecialAtkExitSystem : SystemSignalsOnly, ISignalOnComponentRemoved<SpecialAttack>
    {
        public void OnRemoved(Frame f, EntityRef entity, SpecialAttack* component)
        {
            f.Signals.OnSetAllModifiersExcept(entity, StateActionFlag.TakingDamage, false);

            var data = f.FindAsset<SpecialAttackData>(component->Asset.Id);
            f.Add(entity, new SpecialAtkCooldown { Value = data.CooldownTime });
        }
    }
}