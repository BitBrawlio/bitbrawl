namespace Quantum.Systems.Player.Attack
{
    public unsafe class AttackDurationSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var without = ComponentSet.Create<HitStop>();
            var filter = f.Filter<RegularAttack>(without);
            while (filter.NextUnsafe(out var entity, out var attack))
            { 
                attack->CurTime += f.Global->DeltaTime;
                if (attack->CurTime >= attack->TotalDuration)
                {
                    f.FreeList(attack->OpponentsId);
                    f.Remove<RegularAttack>(entity);
                }
            }
        }
    }
}