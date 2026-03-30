using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public class VelocityAttackData
    {
        public FPAnimationCurve Curve;
        public FP Multiplier;
    }
}