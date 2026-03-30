namespace Quantum
{
    public class BlockDashModificator : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            f.Signals.OnSetModifiers(entity, StateActionFlag.Dash, active);
        }
    }
}