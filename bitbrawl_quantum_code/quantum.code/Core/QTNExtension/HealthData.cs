using System;
using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    [Serializable]
    public class HealthData
    {
        [Range(1, 100)] public int Health = 100;

        [Range(1, 10)] public int Lives = 3;
    }
}