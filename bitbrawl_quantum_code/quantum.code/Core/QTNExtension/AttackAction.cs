using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
    public enum ActionType
    {
        Light,
        Heavy
    }

    public enum AttackOrderNumber
    {
        Attack1,
        Attack2,
        Attack3
    }

    public partial class AttackAction
    {
        [Header("General")]
        public string StateName;
        public FP Duration;
        public ActionType ActionType;
        public AttackOrderNumber AttackOrderNumber;

        [Header("Timings")]
        public FP AdditionalTimeToContinueCombo;
        public FP NormalizedTimeToRecovery;
        [Header("Unused for now can put back later")]
        public FP NormalizedTimeToRegisterNextAttackInCombo;
        
        [Header("Interaction")]
        public AttackHitEffects HitEffects;
        public AttackKnockback Knockback;
        public HitboxesData Hitboxes;
        
        [Header("Modifiers")]
        public AttackModifierData[] Modifiers;
        public RecoveryAttackModifierData[] RecoveryDisableModifiers;
        
        [Header("Conditions")]
        public ActionConditionEnum[] ConditionEnums;
        
        [Header("Movement")]
        public AttackVelocityContainer AttackVelocity;
    }
}