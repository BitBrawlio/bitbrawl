using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack
{
    public unsafe class SpecialAtkCastSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<SpecialAtkCast, PlayerInitData>();

            while (filter.NextUnsafe(out var entity, out var cast, out var data))
            {
                cast->Timer -= f.Global->DeltaTime;

                if (cast->Timer <= FP._0)
                {
                    f.Remove<SpecialAtkCast>(entity);

                    var playerData = f.FindAsset<PlayerData>(data->Value.Id);
                    var specAtkData = f.FindAsset<SpecialAttackData>(playerData.Attack.SpecialAttack.Id);

                    var specialAttackComponent = new SpecialAttack
                    {
                        Asset = playerData.Attack.SpecialAttack,
                        Duration = specAtkData.Duration
                    };

                    var flag = StateActionFlag.Jump;
                    flag |= StateActionFlag.Dash;
                    flag |= StateActionFlag.Knockback;

                    f.Signals.OnSetModifiers(entity, flag, true);

                    f.Add(entity, specialAttackComponent);
                    f.Signals.OnSpecialAtkExecute(entity);
                }
            }
        }
    }
}