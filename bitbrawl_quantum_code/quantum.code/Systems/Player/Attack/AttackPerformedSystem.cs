using Photon.Deterministic;

namespace Quantum.Systems.Player.Attack
{
    /**
     * Attack system that handles "adding" regular attack components to the correct entities
     *  - Light attacks -> handled here as RegularAttack
     *  - Heavy attacks -> handled here as RegularAttack 
     *  - Special attacks -> handled by SpecialAtkCast, SpecialAttack systems
     */
    public unsafe class AttackPerformedSystem : SystemSignalsOnly
            , ISignalOnLightAttackInputPerformed
            , ISignalOnHeavyAttackInputPerformed
    {
        public void OnLightAttackInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<Grabbing>();

            if (f.TryGetPointers<PlayerInitData, PhysicsBody2D>(entity, out var data, out var rigidbody, without))
            {
                if (!f.Has<LightAtkBlocked>(entity))
                    Execute(f, entity, ActionType.Light);
            }
        }

        public void OnHeavyAttackInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<Grabbing>();
            
            if (f.TryGetPointers<PlayerInitData, PhysicsBody2D>(entity, out var data, out var rigidbody, without))
            {
                if (!f.Has<RightAtkBlocked>(entity))
                    Execute(f, entity, ActionType.Heavy);
            }
        }

        private void Execute(Frame f, EntityRef entity, ActionType type)
        {
            var without = ComponentSet.Create<RegularAttack, SpecialAttack, Grabbing, NextRegularAttack>();
            
            Filter result = default;
            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var playerData = f.FindAsset<PlayerData>(result.Data->Value.Id);
                var regularAttackData = f.FindAsset<RegularAttackData>(playerData.Attack.RegularAttack.Id);

                if (regularAttackData.TryGetAction(f, entity, type, regularAttackData, out var actionRef))
                {
                    var actionData = f.FindAsset<AttackAction>(actionRef.Id);

                    RegularAttack regularAttack = new RegularAttack
                    {
                        ActionAsset = actionRef,
                        CurTime = FP._0,
                        TotalDuration = actionData.Duration,
                        OpponentsId = f.AllocateList<EntityRef>()
                    };
                    
                    f.Add(entity, regularAttack);
                }
            }
        }
        
        public struct Filter
        {
            public EntityRef Entity;
            public PlayerInitData* Data;
        }
    }
}