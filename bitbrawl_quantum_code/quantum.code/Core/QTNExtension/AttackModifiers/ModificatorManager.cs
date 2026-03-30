using Quantum.Core.Patterns;

namespace Quantum
{
    public class ModificatorManager : Singleton<ModificatorManager>
    {
        public BaseModifier GetModificator(AttackModifierType type)
        {
            BaseModifier ret;
            switch (type)
            {
                case AttackModifierType.NoGravityModifier:
                    ret = new NoGravityModificator();
                    break;
                case AttackModifierType.InputBlockModifier:
                    ret = new InputBlockModificator();
                    break;
                case AttackModifierType.BlockFlipModifier:
                    ret = new BlockFlipModificator();
                    break;
                case AttackModifierType.BlockMoveModifier:
                    ret = new BlockMoveModifier();
                    break;
                case AttackModifierType.BlockDashModifier:
                    ret = new BlockDashModificator();
                    break;
                case AttackModifierType.BlockJumpModifier:
                    ret = new BlockJumpModificator();
                    break;
                case AttackModifierType.BlockRegularAttackModifier:
                    ret = new BlockRegularAttacksModifier();
                    break;
                case AttackModifierType.BlockAllAttackModifier:
                    ret = new BlocksAllAttackModificator();
                    break;
                case AttackModifierType.BlockSpecialAttackModifier:
                    ret = new BlockSpecialAttackModifier();
                    break;
                default:
                    Log.Info($"Modifier not found {type}");
                    ret = null;
                    break;
            }

            return ret;
        }
    }
}