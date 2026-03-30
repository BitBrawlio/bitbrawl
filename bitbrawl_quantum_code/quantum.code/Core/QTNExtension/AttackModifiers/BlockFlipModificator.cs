namespace Quantum
{
    public class BlockFlipModificator : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            f.Signals.OnSetModifiers(entity, StateActionFlag.Flip, active);
        }
    }
}