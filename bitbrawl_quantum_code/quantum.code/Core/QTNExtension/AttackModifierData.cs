using System;
using System.Collections.Generic;
using Photon.Deterministic;

namespace Quantum
{
    public enum AttackModifierType
    {
        NoGravityModifier,
        InputBlockModifier,
        BlockFlipModifier,
        BlockMoveModifier,
        BlockDashModifier,
        BlockJumpModifier,
        BlockRegularAttackModifier,
        BlockAllAttackModifier,
        BlockSpecialAttackModifier
    };

    [Serializable]
    public class AttackModifierData
    {
        public AttackModifierType Type;
        public TimeIntervalData[] TimeIntervals;
    }
    [Serializable]
    public class RecoveryAttackModifierData
    {
        public StateActionFlag Type;
        public FP Duration;
    }
}