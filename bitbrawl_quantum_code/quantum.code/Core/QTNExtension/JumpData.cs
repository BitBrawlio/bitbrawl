using System;
using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    [Serializable]
    public class JumpData
    {
        [Range(1, 500)] public FP Force = 15;

        [Range(1, 500)] public FP JumpFromWallForceY;

        [Range(1, 500)] public FP JumpFromWallForceX;

        [Range(1, 50)] public FP MaxAirJumps;

        [Range(0.01f, 10f)] public FP DelayBetweenJumps;

        public SFX Sfx;

        [Serializable]
        public struct SFX
        {
            public AssetRefSoundClip DescentJump;
        }
    }
}