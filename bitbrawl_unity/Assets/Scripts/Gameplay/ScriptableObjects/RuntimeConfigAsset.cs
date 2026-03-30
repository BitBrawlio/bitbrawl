using Quantum;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Gameplay.ScriptableObjects
{
    [CreateAssetMenu(fileName = "RuntimeConfigAssset", menuName = "Quantum/Runtime config")]
    public class RuntimeConfigAsset : SerializedScriptableObject
    {
        public RuntimeConfig Config;
    }
}