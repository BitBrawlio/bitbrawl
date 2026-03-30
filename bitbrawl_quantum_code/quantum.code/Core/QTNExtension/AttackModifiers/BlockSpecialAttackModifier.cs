namespace Quantum
{
    public class BlockSpecialAttackModifier : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            f.Signals.OnSetModifiers(entity, StateActionFlag.SpecialAtk, active);
        }
    }
}