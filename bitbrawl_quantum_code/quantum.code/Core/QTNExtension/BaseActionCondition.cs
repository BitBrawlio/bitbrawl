using System;

namespace Quantum
{
    public enum ActionConditionEnum
    {
        AirActionCondition,
        BackInputDirectionCondition,
        DownInputActionCondition,
        GroundActionCondition,
        SideInputDirectionCondition,
        UpInputDirectionCondition,
        ZeroInputDirectionCondition
    }

    [Serializable]
    public abstract class BaseActionCondition
    {
        public abstract bool CanUse(Frame f, EntityRef entity);
    }
}