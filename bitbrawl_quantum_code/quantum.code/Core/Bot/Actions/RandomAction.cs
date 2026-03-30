using System;
using Photon.Deterministic;
using Quantum.Core;

namespace Quantum
{
    /**
     * Can't be named Random because there is a Quantum Random class :)
     */
    [Serializable]
    [AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
    public unsafe partial class RandomAction : AIAction
    {
        public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            base.Update(f, entity, ref aiContext);

            if (!HasRequiredComponents(f, entity))
                return;
            
            BotController* controller = f.Unsafe.GetPointer<BotController>(entity);

            bool inAir = !f.Has<IsGroundColliding>(entity);
            
            // Starting point for Movement (if not specific movement was found)
            FPVector2 movement = new FPVector2(f.RNG->NextInclusive(-1, 1), f.RNG->NextInclusive(-1, 1));

            // Dash 15%
            if (!f.Has<DashCooldown>(entity) && f.RNG->NextInclusive(1, 100) <= 15)
            {
                Log.Info("Random dash");
                controller->botInput.dash = true;
                movement = new FPVector2(f.RNG->NextInclusive(-1, 1), f.RNG->NextInclusive(0, 1));
            }
            // Jump 15%
            if (!f.Has<JumpCooldown>(entity) && f.RNG->NextInclusive(1, 100) <= 15)
            {
                controller->botInput.jump = true;
            }
            // By default attack
            else
            {
                int randomAction = f.RNG->NextInclusive(1, 100);
                
                // Air
                if (inAir)
                {
                    if (randomAction <= 90 || f.Has<SpecialAtkCooldown>(entity))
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

                    if (randomAction <= specialAttackChance)
                    {
                        controller->botInput.specialAttack = true;
                    }
                    else if (randomAction <= specialAttackChance + heavyAttackChance)
                    {
                        controller->botInput.heavyAttack = true;
                    }
                    else
                    {
                        controller->botInput.lightAttack = true;
                    }
                }
            }
            
            controller->botInput.movement = movement.NormalizeInput();
        }
    }
}