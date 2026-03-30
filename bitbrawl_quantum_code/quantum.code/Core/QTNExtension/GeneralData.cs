using System;
using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    [Serializable]
    public class GeneralData
    {
        [Range(10f, 150f)] public FP Weight = FP._10;
    }
}