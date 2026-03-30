using System;
using Photon.Deterministic;
using Quantum.Core;

namespace Quantum
{
    [Serializable]
    [AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
    public unsafe partial class Engage : AIAction
    {
        public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            base.Update(f, entity, ref aiContext);
            
            if (!HasRequiredComponents(f, entity))
                return;
            
            BotController* controller = f.Unsafe.GetPointer<BotController>(entity);

            if (!controller->targetRef.IsValid)
                return;
            
            Transform2D t1 = f.Get<Transform2D>(entity);
            Transform2D t2 = f.Get<Transform2D>(controller->targetRef);
            
            //Draw.Rectangle(t1.Position, new FPVector2(FP._0_25, FP._0_25), FP._0, ColorRGBA.Red);
            //Draw.Rectangle(t2.Position, new FPVector2(FP._0_25, FP._0_25), FP._0, ColorRGBA.Red);
        }
    }
}