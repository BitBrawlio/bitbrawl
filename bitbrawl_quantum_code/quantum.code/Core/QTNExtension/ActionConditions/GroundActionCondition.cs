namespace Quantum.Core.QTNExtension.ActionConditions
{
    public class GroundActionCondition : BaseActionCondition
    {
        public override bool CanUse(Frame f, EntityRef entity)
        {
            return f.Has<IsGroundColliding>(entity);
        }
    }
}