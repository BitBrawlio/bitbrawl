using Quantum.Core;
using Quantum.Systems;
using Quantum.Systems.Core;
using Quantum.Systems.Gameplay;
using Quantum.Systems.Gameplay.DeadZone;
using Quantum.Systems.MatchFSM.States;
using Quantum.Systems.Player;
using Quantum.Systems.Player.Animation;
using Quantum.Systems.Player.Attack;
using Quantum.Systems.Player.Collision;
using Quantum.Systems.Player.Dash;
using Quantum.Systems.Player.Descent;
using Quantum.Systems.Player.Flip;
using Quantum.Systems.Player.Grab;
using Quantum.Systems.Player.Health;
using Quantum.Systems.Player.Jump;
using Quantum.Systems.Player.Knockback;
using Quantum.Systems.Player.Locomotion;
using Quantum.Systems.Player.SpecAttack;
using Quantum.Systems.Player.SpecAttack.Projectiles;
using Quantum.Systems.Player.State;
using Quantum.Systems.Player.Stats;
using Quantum.Systems.PrefabSpawn;
using Quantum.Systems.Room;
using Quantum.Systems.SFX;

namespace Quantum
{
    public static class SystemSetup
    {
        public static SystemBase[] CreateSystems(RuntimeConfig gameConfig, SimulationConfig simulationConfig)
        {
            return new[]
            {
                // Culling can happen on predicted frames for performance
                new CullingSystem2D(),
                
                // Adds a broad-phase shape overlap query to the 2D physics scene
                new CollisionRegisterQuerySystem(),
                
                // The physics system after the collision register
                new PhysicsSystem2D(),
                
                // Core Quantum systems
                DebugCommand.CreateSystem(),
                new EntityPrototypeSystem(),
                new PlayerConnectedSystem(),
                new CommandsExecutorSystem(),
                new PrefabSpawnerSystem(),
                
                // Bot debugger
                new BotSDKDebuggerSystem(),

                // Game State Logic
                new RoomStateSystem(),
                new GameStateSystem(),
                new EndGameStateSystem(),

                // DeadZone
                new DeadZoneSystem(),
                new DeathMarkTimerSystem(),

                // Respawn
                new PlayerRespawnSystem(),
                new SpawnMarkSystem(),

                // Entry
                new EntryPointSystem(),

                // Room
                new MapCreationSystem(),
                new RoomPlayerConnectingSystem(),
                new PlayerSpawnerSystem(),
                new RoomTimerSystem(),
                new AllPlayersReadyTimerSystem(),
                
                // Game timers
                new CharacterSelectTimerSystem(),
                new GamePrepareTimerSystem(),
                new GameRoundTimerSystem(),
                new GameEndTimerSystem(),

                // Player
                // Player Collision
                new CollisionGetterQuerySystem(),
                new CollisionMovementGetterQuerySystem(),
                new PlayerModifiersSystem(),
                new PlayerMaskHandlerSystem(),

                // Input
                new PlayerInputSystem(),

                // Jump
                new JumpGroundPerformedSystem(),
                new JumpAirPerformedSystem(),
                new JumpWallPerformedSystem(),
                new JumpCooldownSystem(),
                new JumpLandingSystem(),

                // Flip
                new FlipSystem(),

                // Locomotion
                new MovementSystem(),

                // Descent
                new DescentPerformedSystem(),
                new PlatformColliderSystem(),

                // Dash System
                new DashPerformedSystem(),
                new DashWallPerformedSystem(),
                new DashEnterSystem(),
                new DashExecutorSystem(),
                new DashCooldownSystem(),
                new DashExitSystem(),

                // Grabbing
                new GrabbingCheckerSystem(),
                new GrabbingPerformedSystem(),
                new GrabbingInterruptSystem(),
                new GrabbingExecutorSystem(),

                // Health
                new TakeDamageSystem(),
                new LiveLostSystem(),

                // Status
                new InvulnerabilitySystem(),
                new StunSystem(),

                // Stats
                new DamageStatsSystem(),

                // RegularAttacks
                new AttackPerformedSystem(),
                new AttackEnterSystem(),
                new AttackInterruptSystem(),
                new AttackComboDurationSystem(),
                new AttackDurationSystem(),
                new AttackRecoverySystem(),
                new AttackCheckRecoverySystem(),
                new AttackHitboxCheckerSystem(),
                new AttackVelocityChangerSystem(),
                new AttackExitSystem(),

                // SpecialAttacks
                new SpecialAtkPerformSystem(),
                
                // Special attacks for characters
                new SpecialCyberpunkExecuteSystem(),
                new SpecialCyberpunkExecuteSystem(),
                new GenericSpecialExecuteSystem(),
                new SpecialGhoulExecuteSystem(),
                new SpecialNeduniaExecuteSystem(),

                // Special attack generic systems
                new SpecialAtkCastInterruptSystem(),
                new SpecialAtkCastSystem(),
                new SpecialAtkDurationSystem(),
                new SpecialAtkExitSystem(),
                new SpecialAtkCooldownSystem(),

                // These "Waves" are attack spawners that can possible (but never do) spawn an attack multiple times (in waves)
                new SpecialWaveSystem(),
                new SpecialWaveSpawnerSystem(),
                
                // Other character related systems
                new GhoulBarrelSystem(),
                new CyberpunkBallSystem(),
                new CyberpunkStunFXSystem(),
                new NeduniaHookSystem(),

                // Prefabs Spawner
                new PrefabStartDelaySpawnTimerSystem(),
                new PrefabDelaySpawnTimerSystem(),
                new PrefabSpawnSystem(),
                new PrefabLifetimeSystem(),
                new PrefabDespawnSystem(),
                new PrefabDespawnAllParentedSystem(),

                // SFX Play
                new SFXPerformPlaySystem(),
                new SFXDelayPlaySystem(),
                new SFXPlayAudioSystem(),

                // Player Animation
                new PlayerAnimationSystem(),

                // Platform Collider System
                new PlatformColliderSystem(),

                // Knockback
                new KnockbackVerifyExecutionSystem(),
                new KnockbackExecutionSystem(),
                new KnockbackVelocitySystem(),
                new KnockbackExitSystem(),
                new KnockbackFlipSystem(),
                new KnockbackRotationSystem(),

                // HitStop
                new HitStopSystem(),

                // CustomAnimator (!) should be below all user systems
                new CustomAnimatorSystem(),
                new CustomAnimatorStateSystem(),
            };
        }
    }
}