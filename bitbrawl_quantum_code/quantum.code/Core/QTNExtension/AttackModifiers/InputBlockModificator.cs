namespace Quantum
{
    public class InputBlockModificator : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            var exceptFlag = StateActionFlag.TakingDamage;
            exceptFlag |= StateActionFlag.Knockback;
            exceptFlag |= StateActionFlag.Gravity;
            exceptFlag |= StateActionFlag.Grab;

            f.Signals.OnSetAllModifiersExcept(entity, exceptFlag, active);
        }
    }
}