namespace Quantum.Core.QTNExtension.ActionConditions
{
    public class DownInputActionCondition : BaseActionCondition
    {
        public override bool CanUse(Frame f, EntityRef entity)
        {
            return f.Get<InputDirection>(entity).Value.Y < 0;
        }
    }
}