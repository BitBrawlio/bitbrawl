using Photon.Deterministic;

namespace Quantum.Core.QTNExtension.ActionConditions
{
    public class ZeroInputDirectionCondition : BaseActionCondition
    {
        public override bool CanUse(Frame f, EntityRef entity)
        {
            return f.Get<InputDirection>(entity).Value == FPVector2.Zero;
        }
    }
}