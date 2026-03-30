namespace Quantum.Core.QTNExtension.ActionConditions
{
    public class BackInputDirectionCondition : BaseActionCondition
    {
        public override bool CanUse(Frame f, EntityRef entity)
        {
            var inputDirection = f.Get<InputDirection>(entity).Value;
            return f.Get<FlipDirection>(entity).IsFaceRight ? inputDirection.X < 0 : inputDirection.X > 0;
        }
    }
}