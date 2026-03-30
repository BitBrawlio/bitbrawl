using System.Collections.Generic;
using System.Linq;
using Quantum.Core.QTNExtension.ActionConditions;

namespace Quantum
{
    public partial class RegularAttackData
    {
        public AttackBundle[] Bundles;

        public unsafe bool TryGetAction(Frame f, EntityRef entity, ActionType type, RegularAttackData data, out AssetRefAttackAction outActionRef)
        {
            outActionRef = default;
            int comboCount = 0;
            
            if (f.Unsafe.TryGetPointer<ComboCounter>(entity, out var comboCounter))
                comboCount = comboCounter->Count;
            
            foreach (var bundle in data.Bundles)
            {
                if (bundle.TryGetActionsByIndex(comboCount, out var actionRefs))
                {
                    foreach (var actionRef in actionRefs)
                    {
                        var actionData = f.FindAsset<AttackAction>(actionRef.Id);

                        if (actionData.ActionType == type)
                        {
                            var conditions = new List<BaseActionCondition>();

                            foreach (var conditionEnum in actionData.ConditionEnums)
                            {
                                conditions.Add(ConditionManager.Instance.GetCondition(conditionEnum));
                            }

                            if (conditions.All(x => x.CanUse(f, entity)))
                            {
                                outActionRef = actionRef;
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }
    }
}