using System;
using Photon.Deterministic;
using Quantum.Core;

namespace Quantum
{
    [Serializable]
    [AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
    public unsafe partial class Return : AIAction
    {
        public AIBlackboardValueKey TimerCurrent;
        public AIBlackboardValueKey TimerTarget;

        public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            base.Update(f, entity, ref aiContext);

            if (!HasRequiredComponents(f, entity))
                return;
            
            BotController* controller = f.Unsafe.GetPointer<BotController>(entity);
            AIConfig config = f.FindAsset<AIConfig>(f.Get<HFSMAgent>(entity).Config.Id);
            
            var bb = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
            FP timerCurrent = bb->GetFP(f, TimerCurrent.Key);
            FP timerTarget = bb->GetFP(f, TimerTarget.Key);

            timerCurrent += f.DeltaTime;
            bb->Set(f, TimerCurrent.Key, timerCurrent);
            
            FPVector2 p1 = f.Get<Transform2D>(entity).Position;
            FPVector2 p2 = bb->GetVector2(f, AIConstants.BB_POSITION_TARGET);
            
            // Draw.Rectangle(p2, new FPVector2(FP._0_10, FP._1), FP._0, ColorRGBA.Magenta);
            
            // Exit when timer passed for the state or when close to target
            if (timerCurrent >= timerTarget || FPVector2.Distance(p1, p2) <= FP._1)
            {
                HFSMManager.TriggerEvent(f, entity, AIConstants.EVENT_ON_RETURN_COMPLETED);
                return;
            }
            
            FPVector2 direction = p2 - p1;
            
            // Is also done on higher level but well
            controller->botInput.movement = direction.NormalizeInput();
            
            // When returning we're always allowed to jump if we need to go upwards
            controller->botInput.jump = direction.Y > FP._0_10 || f.Has<Grabbing>(entity);
            
            // Dashing
            int dashFrequency = config.Get(AIConstants.AIC_RETURN_DASH_CHANCE).Value.Integer;
            bool randomDash = f.RNG->NextInclusive(0, f.UpdateRate * dashFrequency) == f.UpdateRate * dashFrequency;
            if (!f.Has<DashCooldown>(entity) && timerCurrent >= FP._0_25 && randomDash)
            {
                controller->botInput.dash = true;
                controller->botInput.movement.Y = FPMath.Clamp(controller->botInput.movement.Y, FP._0, FP._1);
            }
        }
    }
}