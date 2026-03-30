using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public class WallSlidingData
    {
        public FP MaxSliddingSpeed;
        public FP AccelerationDuration;
        public FP CoolDown;
        public FP DistanceBetweenFX;
        public FPVector2 WallDetectionSize;
        public FPAnimationCurve EasingCurve;
        public VFX Vfx;
        public SFX Sfx;

        [Serializable]
        public struct VFX
        {
            public AssetRefPrefabContainer RightLanding;
            public AssetRefPrefabContainer LeftLanding;
            public AssetRefPrefabContainer RightLoop;
            public AssetRefPrefabContainer LeftLoop;
        }

        [Serializable]
        public struct SFX
        {
            public AssetRefSoundClip Grabbing;
            public AssetRefSoundClip GrabbingExit;
        }
    }
}