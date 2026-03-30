namespace Quantum
{
    public class BlockRegularAttacksModifier : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            var flag = StateActionFlag.LightAtk;
            flag |= StateActionFlag.RightAtk;

            f.Signals.OnSetModifiers(entity, flag, active);
        }
    }
}