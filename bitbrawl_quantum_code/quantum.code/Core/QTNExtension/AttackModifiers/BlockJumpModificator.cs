namespace Quantum
{
    public class BlockJumpModificator : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            f.Signals.OnSetModifiers(entity, StateActionFlag.Jump, active);
        }
    }
}