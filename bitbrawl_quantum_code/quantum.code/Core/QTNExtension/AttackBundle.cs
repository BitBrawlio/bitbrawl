using System;
using System.Collections.Generic;

namespace Quantum
{
    public static class Ext
    {
        public static bool TryGetElement<T>(this T[] array, int index, out T element)
        {
            if (index < array.Length)
            {
                element = array[index];
                return true;
            }

            element = default(T);
            return false;
        }
    }

    [Serializable]
    public class AttackBundle
    {
        public string Name;
        public ActionContainer[] Containers;

        public bool TryGetActionsByIndex(int index, out IReadOnlyList<AssetRefAttackAction> actions)
        {
            actions = default;
            if (!Containers.TryGetElement(index, out var curContainer))
                return false;

            actions = curContainer.Actions;
            return true;
        }
    }
}