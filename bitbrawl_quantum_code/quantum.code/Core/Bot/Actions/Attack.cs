using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    [AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
    public unsafe partial class Attack : AIAction
    {
        public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            base.Update(f, entity, ref aiContext);

            if (!HasRequiredComponents(f, entity))
                return;
            
            BotController* controller = f.Unsafe.GetPointer<BotController>(entity);

            bool inAir = !f.Has<IsGroundColliding>(entity);
            int random = f.RNG->NextInclusive(1, 100);
            
            // Air
            if (inAir)
            {
                if (random <= 90 || f.Has<SpecialAtkCooldown>(entity))
                {
                    controller->botInput.lightAttack = true;
                }
                else
                {
                    controller->botInput.specialAttack = true;
                }
            }
            // Grounded
            else
            {
                int specialAttackChance = f.Has<SpecialAtkCooldown>(entity) ? 0 : 15;
                int heavyAttackChance = 25;

                if (random <= specialAttackChance)
                {
                    controller->botInput.specialAttack = true;
                }
                else if (random <= specialAttackChance + heavyAttackChance)
                {
                    controller->botInput.heavyAttack = true;
                }
                else
                {
                    controller->botInput.lightAttack = true;
                }
            }
            
            controller->botInput.movement = FPVector2.Zero;
        }
    }
}