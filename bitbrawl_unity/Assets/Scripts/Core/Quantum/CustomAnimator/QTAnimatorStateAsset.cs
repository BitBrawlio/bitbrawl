using UnityEngine;
using Quantum;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor.Animations;
#endif

public partial class PlayerAnimatorStateAsset
{
#if UNITY_EDITOR
    public AnimatorState animatorState;
    public List<CustomAnimatorBehaviourAsset> stateBehaviours;

    [HideInInspector()]
    public string[] nameList;

    void OnValidate()
    {
        if(stateBehaviours == null)
        {
            Debug.LogError("stateBehaviours are null!");
        }

        nameList = new string[stateBehaviours.Count];
        for (int i = 0; i < stateBehaviours.Count; i++)
        {
            //nameList[i] = stateBehaviours[i]?.name;
            if(stateBehaviours[i] != null)
            {
                nameList[i] = stateBehaviours[i]?.name;
            }
        }

        //Debug.Log($" {string.Join(",",nameList)}");

        Settings.Behaviours.Clear();
        for (int i = 0; i < stateBehaviours.Count; i++)
        {
            if (stateBehaviours[i] == null)
                continue;
            Settings.Behaviours.Add((AssetRefCustomAnimatorBehaviour) stateBehaviours[i].AssetObject);
        }
    }

#endif
}