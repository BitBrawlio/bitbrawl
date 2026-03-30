using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public partial class CyberpunkSpecialAttackData : SpecialAttackData
    {
        public FP Speed;
        public FP LifeTime;
        public int Damage;
        public int KnockbackForce;
        public FP StunDuration;
        public LayerMask ObstacleMask;
        public VFX Vfx;
        public SFX Sfx;

        [Serializable]
        public struct VFX
        {
            public AssetRefEntityPrototype StunPrototype;
            public AssetRefPrefabContainer Explosion;
        }

        [Serializable]
        public struct SFX
        {
            public AssetRefSoundClip Ball;
            public AssetRefSoundClip Explosion;
        }
    }
}