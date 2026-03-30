using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public partial class GhoulSpecialAttackData : SpecialAttackData
    {
        public FP DistanceSpawn;
        public FP Radius;
        public FP YSphereCastOffset;

        public FPVector2 Damage;
        public FPVector2 KnockbackForce;

        public FP ExplosionTime;
        
        public AssetRefPrefabContainer ExplosionFx;
        public SFX Sfx;

        [Serializable]
        public struct SFX
        {
            public AssetRefSoundClip Shot;
            public AssetRefSoundClip Explosion;
        }
    }
}