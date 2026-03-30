using System;
using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    [Serializable]
    public class DashData
    {
        [Range(1, 500)] public FP Speed;

        [Range(0.01f, 20f)] public FP Duration;

        [Range(0.1f, 20f)] public FP DashCooldown;
    }
}