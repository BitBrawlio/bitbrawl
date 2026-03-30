using System;
using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    [Serializable]
    public class AttackKnockback
    {        
        public bool Enabled;
        public FPVector2 KnockbackDirection;
        public FP KnockbackBase;
        public FP KnockbackScale;
    }
}