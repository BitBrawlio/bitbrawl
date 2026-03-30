using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player
{
    public unsafe class PlayerInputSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            // Players
            var filter = f.Filter<PlayerLink, SelectedCharacter>();
            while (filter.NextUnsafe(out var entity, out var link, out var selectedCharacter))
            {
                // Movement direction also saved in component for "Input condition" logic
                f.AddOrGet<InputDirection>(entity, out var inputDirection);

                // When input blocked nullify our current direction to prevent lingering directions
                if (GameplayUtilities.IsInputBlocked(f, entity))
                {
                    inputDirection->Value = FPVector2.Zero;  
                    continue;
                }

                var input = f.GetPlayerInput(link->Player);
                
                int directionX = input->Flag.HasFlag(InputFlag.Left) ? -1 : input->Flag.HasFlag(InputFlag.Right) ? 1 : 0;
                int directionY = input->Flag.HasFlag(InputFlag.Down) ? -1 : input->Flag.HasFlag(InputFlag.Up) ? 1 : 0;
                
                var direction = new FPVector2(directionX, directionY);
                
                // Additional movement blocker (but is not input blocked?)
                if (f.Has<MoveBlocked>(entity))
                {
                    direction = FPVector2.Zero;
                }

                inputDirection->Value = direction;

                if (input->Flag.HasFlag(InputFlag.Jump))
                {
                    if (direction.Y < FP._0)
                    {
                        f.Signals.OnDescentInputPerformed(entity);
                    }
                    else
                    {
                        f.Signals.OnJumpInputPerformed(entity);
                    }
                }

                if (input->Flag.HasFlag(InputFlag.Dash))
                    f.Signals.OnDashInputPerformed(entity);

                if (input->Flag.HasFlag(InputFlag.LightAttack))
                    f.Signals.OnLightAttackInputPerformed(entity);

                if (input->Flag.HasFlag(InputFlag.HeavyAttack))
                    f.Signals.OnHeavyAttackInputPerformed(entity);

                if (input->Flag.HasFlag(InputFlag.SpecialAttack))
                    f.Signals.OnSpecialAttackInputPerformed(entity);
            }
            
            // Bots
            var botFilter = f.Filter<BotController, SelectedCharacter>();
            while (botFilter.NextUnsafe(out var entity, out var controller, out var selectedCharacter))
            {
                // Starting point of input is empty
                controller->botInput = new BotInput();
                
                // Update every frame even when input blocked for timer purposes
                HFSMManager.Update(f, f.DeltaTime, entity);
                
                // Normalise to make sure we have a good input (should be done in each action)
                controller->botInput.movement = controller->botInput.movement.NormalizeInput();
                
                // Component used for input conditions
                f.AddOrGet<InputDirection>(entity, out var inputDirection);
                
                // General block (can skip all input, so continue to next entity)
                if (GameplayUtilities.IsInputBlocked(f, entity))
                {
                    inputDirection->Value = FPVector2.Zero;
                    controller->botInput = new BotInput();
                    continue;
                }
                
                // Additional movement blocker but continue flow
                if (f.Has<MoveBlocked>(entity))
                {
                    controller->botInput.movement = FPVector2.Zero;
                }
                
                // Input component updated
                inputDirection->Value = controller->botInput.movement;

                BotInput input = controller->botInput;
                if (input.jump)
                {
                    if (input.movement.Y < FP._0)
                    {
                        f.Signals.OnDescentInputPerformed(entity);
                    }
                    else
                    {
                        f.Signals.OnJumpInputPerformed(entity);
                    }
                }

                if (input.dash)
                    f.Signals.OnDashInputPerformed(entity);

                if (input.lightAttack)
                    f.Signals.OnLightAttackInputPerformed(entity);

                if (input.heavyAttack)
                    f.Signals.OnHeavyAttackInputPerformed(entity);

                if (input.specialAttack)
                    f.Signals.OnSpecialAttackInputPerformed(entity);
            }
        }
    }
}