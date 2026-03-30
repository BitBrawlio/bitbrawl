using Photon.Deterministic;
using Quantum.Inspector;

namespace Quantum
{
  [AssetObjectConfig(CustomCreateAssetMenuName = "Quantum/Knockback")]
  public partial class KnockbackDataContainer
  {
    [Header("Knockback Time")]
    
    [Tooltip("Multiplier on knockback to calculate stunned frames which decide how long character is in knockback")]
    public FP StunnedFramesPerPower;
    [Tooltip("Base value for all stuns")]
    public FP StunnedFramesBase;

    [Header("Knockback Flinch vs Flying")]
    [Tooltip("This value will be used to decide whether the knockback is a flying (above threshold) or flinch (below threshold) knockback")]
    public FP FlyingKnockbackThreshold;
    
    [Header("Knockback Velocity")]
    [Tooltip("Velocity multiplier, example this value is set to 0.5, power is 100, knockback velocity will be 50")]
    public FP VelocityPerPower;
    
    [Tooltip("The base drag (slows down) the character during knockback")]
    public FP DragBase;
    
    [Tooltip("Extra drag that can scale with velocity")]
    public FP DragPerVelocity;
    
    [Tooltip("The gravity of the knockback per second")]
    public FP Gravity;
    
    [Space]
    
    [Tooltip("Exit condition based on velocity magnitude of character")]
    public FP ExitVelocityMagnitude;
    
    [Header("Knockback power formula")]
    
    [Tooltip("DeathPercentage influence, lower means more ko power on higher DeathPercentage")]
    public FP CurrentDamageDivider;
    
    [Tooltip("AttackDamage influence, lower means more ko power on higher AttackDamage")]
    public FP AttackDamageDivider;

    [Tooltip("Global multiplier to KO power")]
    public FP GlobalScaling;

    [Tooltip("Global addition to KO power")]
    public FP GlobalAdd;

    [Tooltip("WeightDivideOn / Weight of character + WeightAdd")]
    public FP WeightDivideOn;

    [Tooltip("WeightDivideOn / Weight of character + WeightAdd")]
    public FP WeightAdd;

    [Header("Interactions")]
    
    [Tooltip("Multiply when knockback but a colliding object is found in that direction")]
    public FP CollisionMultiplier;
    
    [Header("Effects (need to implement)")]
    public AssetRefPrefabContainer TrailVFX;
    public AssetRefPrefabContainer ExplosionVFX;
    public AssetRefSoundClip SFX;
  }
}