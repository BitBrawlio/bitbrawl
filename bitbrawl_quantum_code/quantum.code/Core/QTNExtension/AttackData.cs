using System;

namespace Quantum
{
    [Serializable]
    public class AttackData
    {
        public AssetRefSpecialAttackData SpecialAttack;
        public AssetRefRegularAttackData RegularAttack;
    }
}