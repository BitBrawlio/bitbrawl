namespace Quantum.Core.QTNExtension.ActionConditions
{
    public class AirActionCondition : BaseActionCondition
    {
        public override bool CanUse(Frame f, EntityRef entity)
        {
            return !f.Has<IsGroundColliding>(entity);
        }
    }
}