using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public partial class RespawnData
    {
        public FP InvulnerabilityDuration;
        public VFX Vfx;
        public SFX Sfx;

        [Serializable]
        public struct VFX
        {
            public AssetRefPrefabContainer Respawn;
        }

        [Serializable]
        public struct SFX
        {
            public AssetRefSoundClip Respawn;
        }
    }
}