using System;
using Photon.Deterministic;

namespace Quantum
{
    /**
     * Used for cross state update logic
     */
    [Serializable]
    [AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
    public unsafe partial class Main : AIAction
    {
        public AIBlackboardValueKey OffstageTimer;
        
        public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            base.Update(f, entity, ref aiContext);
            
            if (!HasRequiredComponents(f, entity))
                return;
            
            var bb = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
            var agent = f.Unsafe.GetPointer<HFSMAgent>(entity);
            var config = agent->GetConfig(f);
            
            // RETURN

            FP offstageTimer = !GameplayUtilities.IsOnStageWithMargin(f, entity) ? bb->GetFP(f, OffstageTimer.Key) + f.DeltaTime : FP._0;
            if (offstageTimer >= config.Get(AIConstants.AIC_MAX_OFFSTAGE_TIME).Value.FP)
            {
                HFSMManager.TriggerEvent(f, entity, AIConstants.EVENT_ON_RETURN);
                offstageTimer = FP._0;
            }
            bb->Set(f, OffstageTimer.Key, offstageTimer);
            
            // IN BETWEEN ISLANDS

            FP betweenPlatformsTimer = GameplayUtilities.IsMultiplePlatformMap(f) && GameplayUtilities.IsBetweenPlatforms(f, entity)
                ? bb->GetFP(f, AIConstants.BB_BETWEEN_PLATFORMS_TIMER) + f.DeltaTime : FP._0;
            if (betweenPlatformsTimer >= config.Get(AIConstants.AIC_MAX_BETWEEN_PLATFORMS_TIME).Value.FP)
            {
                HFSMManager.TriggerEvent(f, entity, AIConstants.EVENT_ON_RETURN);
                betweenPlatformsTimer = FP._0;
            }
            bb->Set(f, AIConstants.BB_BETWEEN_PLATFORMS_TIMER, betweenPlatformsTimer);
            
            // RANDOM
            
            int randomFrequency = config.Get(AIConstants.AIC_RANDOM_CHANCE).Value.Integer;
            bool randomAction = f.RNG->NextInclusive(0, f.UpdateRate * randomFrequency) == f.UpdateRate * randomFrequency;
            if (randomAction)
            {
                HFSMManager.TriggerEvent(f, entity, AIConstants.EVENT_ON_RANDOM);
            }
        }
    }
}