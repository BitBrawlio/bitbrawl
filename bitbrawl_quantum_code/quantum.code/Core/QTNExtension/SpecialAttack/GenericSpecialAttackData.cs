using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public partial class GenericSpecialAttackData : SpecialAttackData
    {
        public WaveData[] Waves;
        public FP Lifetime;
        public FP WaveDistanceOffset;
        public FP WaveSpawnDelayOffset;
        public SFX Sfx;
    }
}