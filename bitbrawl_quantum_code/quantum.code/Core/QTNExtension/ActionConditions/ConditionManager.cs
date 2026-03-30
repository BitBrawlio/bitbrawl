using Quantum.Core.Patterns;

namespace Quantum.Core.QTNExtension.ActionConditions
{
    public class ConditionManager : Singleton<ConditionManager>
    {
        public BaseActionCondition GetCondition(ActionConditionEnum conditionEnum)
        {
            BaseActionCondition ret = null;
            switch (conditionEnum)
            {
                case ActionConditionEnum.AirActionCondition:
                    ret = new AirActionCondition();
                    break;
                case ActionConditionEnum.BackInputDirectionCondition:
                    ret = new BackInputDirectionCondition();
                    break;
                case ActionConditionEnum.DownInputActionCondition:
                    ret = new DownInputActionCondition();
                    break;
                case ActionConditionEnum.GroundActionCondition:
                    ret = new GroundActionCondition();
                    break;
                case ActionConditionEnum.SideInputDirectionCondition:
                    ret = new SideInputDirectionCondition();
                    break;
                case ActionConditionEnum.UpInputDirectionCondition:
                    ret = new UpInputDirectionCondition();
                    break;
                case ActionConditionEnum.ZeroInputDirectionCondition:
                    ret = new ZeroInputDirectionCondition();
                    break;
                default:
                    ret = null;
                    break;
            }

            return ret;
        }
    }
}