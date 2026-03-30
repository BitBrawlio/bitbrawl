using System;
using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    [Serializable]
    public class MoveData
    {
        [Range(0.1f, 150f)] public FP MaxSpeed;
        [Range(0.1f, 1000f)] public FP MaxAcceleration;
        [Range(0.1f, 1000f)] public FP MaxAirAcceleration;
    }
}