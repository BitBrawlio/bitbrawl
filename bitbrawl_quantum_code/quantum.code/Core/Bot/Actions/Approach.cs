using System;
using Photon.Deterministic;
using Quantum.Core;

namespace Quantum
{
    [Serializable]
    [AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
    public unsafe partial class Approach : AIAction
    {
        public AIParamFP ApproachTillDistance = FP._3;
        
        public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            base.Update(f, entity, ref aiContext);
            
            if (!HasRequiredComponents(f, entity))
                return;

            BotController* controller = f.Unsafe.GetPointer<BotController>(entity);
            AIBlackboardComponent* bb = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
            AIConfig config = f.FindAsset<AIConfig>(f.Get<HFSMAgent>(entity).Config.Id);
            
            if (!controller->targetRef.IsValid)
                return;
            
            Transform2D t1 = f.Get<Transform2D>(entity);
            Transform2D t2 = f.Get<Transform2D>(controller->targetRef);
            
            FP approachTillDistance = ApproachTillDistance.Resolve(f, entity, bb, config);
            
            // Approach till distance multiplier when on islands map and enemy is in gap
            if (GameplayUtilities.IsMultiplePlatformMap(f) && 
                GameplayUtilities.IsOnPlatform(f, entity) &&
                !GameplayUtilities.IsOnPlatform(f, controller->targetRef))
            {
                approachTillDistance *= FP._3;
            }
            
            var distance = FPVector2.Distance(t1.Position, t2.Position);
            if (distance < approachTillDistance)
                return;
            
            // When very far away we've a small chance to do dash
            int frequency = config.Get(AIConstants.AIC_APPROACH_DASH_CHANCE).Value.Integer;
            int maxChance = f.UpdateRate * frequency;
            int roll = f.RNG->NextInclusive(0, maxChance);
            bool dashChanceTrue = roll == maxChance;
            
            if (!f.Has<DashCooldown>(entity) && dashChanceTrue && distance > approachTillDistance * FP._3)
            {
                controller->botInput.dash = true;
                controller->botInput.movement.Y = FPMath.Clamp(controller->botInput.movement.Y, FP._0, FP._1);
            }
            
            // Movement based on position difference between our two entities
            FPVector2 direction = t2.Position - t1.Position;
            
            // Set movement of the bot
            controller->botInput.movement = direction.NormalizeInput();
            
            // When approaching we want to "save" our air jump for when returning

            if (f.Has<IsGroundColliding>(entity))
            {
                controller->botInput.jump = direction.Y > FP._0_10 || direction.Y < -FP._1_50;
            }
            // However, in between platforms we'll air jump (after x seconds) or when wall sliding
            else if (bb->GetFP(f, AIConstants.BB_BETWEEN_PLATFORMS_TIMER) >= FP._0_10 ||
                     f.Has<Grabbing>(entity))
            {
                controller->botInput.jump = true;
            }
        }
    }
}