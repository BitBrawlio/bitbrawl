namespace Quantum
{
    public class BlockMoveModifier : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            f.Signals.OnSetModifiers(entity, StateActionFlag.Movement, active);
        }
    }
}