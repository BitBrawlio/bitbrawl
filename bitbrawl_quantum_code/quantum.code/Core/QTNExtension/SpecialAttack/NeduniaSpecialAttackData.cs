using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public partial class NeduniaSpecialAttackData : SpecialAttackData
    {
        public AssetRefEntityPrototype RayPrototype;

        public LayerMask ObstaclesLayer;
        public FP RaySpeed;
        public FP HandSpeed;
        public FP RayDistance;

        public FP HandMoveDistance;

        public FP RaycastRadius;

        public FP MinimumGraplingDistance;
        public FP StunDuration;
        public FP RayLifetimeDuration;

        public FP TargetHookOffset;
        public SFX Sfx;

        [Serializable]
        public struct SFX
        {
            public AssetRefSoundClip HookStart;
            public AssetRefSoundClip HookHit;
            public AssetRefSoundClip HookEnd;
        }
    }
}