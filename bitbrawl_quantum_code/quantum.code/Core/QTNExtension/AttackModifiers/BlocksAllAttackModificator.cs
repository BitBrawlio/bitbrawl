namespace Quantum
{
    public class BlocksAllAttackModificator : BaseModifier
    {
        public override void SetActiveModifier(Frame f, EntityRef entity, bool active)
        {
            var flag = StateActionFlag.LightAtk;
            flag |= StateActionFlag.RightAtk;
            flag |= StateActionFlag.SpecialAtk;
            f.Signals.OnSetModifiers(entity, flag, active);
        }
    }
}