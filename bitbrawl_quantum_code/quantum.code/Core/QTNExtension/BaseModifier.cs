using System;

namespace Quantum
{
    [Serializable]
    public abstract class BaseModifier
    {
        public abstract void SetActiveModifier(Frame f, EntityRef entity, bool active);
    }
}