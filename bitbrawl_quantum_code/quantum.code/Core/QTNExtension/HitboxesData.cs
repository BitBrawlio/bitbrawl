using System;
using System.Collections.Generic;
using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    [Serializable]
    public class HitboxesData
    {
        public HitboxRecord[] Hitboxes;
    }

    [Serializable]
    public partial class Hitbox
    {
        public FPVector2 Center;
        public FPVector2 Size;
    }

    [Serializable]
    public partial class HitboxRecord
    {
        [Range(0, 1)] public FP FromTime;

        [Range(0, 1)] public FP ToTime;

        public Hitbox Data;
    }
}