using Photon.Deterministic;
using System;

namespace Quantum
{
    public abstract partial class SpecialAttackData
    {
        public AssetRefEntityPrototype Prefab;
        public FPVector2 PrefabOffset;
        public FP PrefabRotation;
        public FP CastTime;

        public FP CooldownTime;
        public FP Duration;
    }    
    
    [Serializable]
    public struct SFX
    {
        public AssetRefSoundClip Cast;
        public AssetRefSoundClip Wave;
    }
    
    [Serializable]
    public class WaveData
    {
        public int Damage;
        public int KnockbackForce;
        public bool KnockbackEnabled;
        public FPVector2 KnockbackDirection;
        public FP KnockbackBase;
        public FP KnockbackScale;
    }
    
}