using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public partial class PrefabData
    {
        public AssetRefPrefabContainer PrefabContainer;
        public FPVector2 Offset;
        public FPVector3 Rotation;
        public FP Delay;
    }
}