namespace Quantum
{
    public unsafe class NoGravityModificator : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            f.Signals.OnSetModifiers(entity, StateActionFlag.Gravity, active);
        }
    }
}