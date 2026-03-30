namespace Quantum.Systems.Player.Attack
{
    /**
     * Is causing some weird bugs where you can't continue combo's and neither can you attack
     * We'll have to investigate how to properly "queue" attacks (NextRegularAttack)
     * and put it back when it's needed
     */
    public unsafe class AttackNextAttackSystem : SystemSignalsOnly, 
        ISignalOnLightAttackInputPerformed,
        ISignalOnHeavyAttackInputPerformed
    {
        public void OnLightAttackInputPerformed(Frame f, EntityRef entity)
        {
            Execute(f, entity, ActionType.Light);
        }

        public void OnHeavyAttackInputPerformed(Frame f, EntityRef entity)
        {
            Execute(f, entity, ActionType.Heavy);
        }

        private void Execute(Frame f, EntityRef entity, ActionType type)
        {
            var without = ComponentSet.Create<NextRegularAttack>();

            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var actionData = f.FindAsset<AttackAction>(result.RegularAttack->ActionAsset.Id);

                var normalizedTime = result.RegularAttack->CurTime / result.RegularAttack->TotalDuration;

                var playerData = f.FindAsset<PlayerData>(result.Data->Value.Id);
                var regularAttackData = f.FindAsset<RegularAttackData>(playerData.Attack.RegularAttack.Id);

                if (regularAttackData.TryGetAction(f, entity, type, regularAttackData, out var action) && 
                    normalizedTime > actionData.NormalizedTimeToRegisterNextAttackInCombo)
                {
                    NextRegularAttack nextAttack = new NextRegularAttack
                    {
                        ActionAsset = action 
                    };
                    
                    f.Add(entity, nextAttack);
                }
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public RegularAttack* RegularAttack;
            public PlayerInitData* Data;
        }
    }
}