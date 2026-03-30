using System;
using Photon.Deterministic;

namespace Quantum.Custom.Animator
{
    [Serializable]
    public class AnimatorVariable
    {
        public enum VariableType
        {
            Int,
            FP,
            Bool,
            Trigger
        }

        public bool defaultBool;

        public FP defaultFp;
        public int defaultInt;

        public int index = 0;

        public string name = "variable";

        public VariableType type;

        public object GetObject(int objectIndex)
        {
            if (objectIndex == index)
            {
                return this;
            }

            return null;
        }

        public override string ToString()
        {
            return name;
        }
    }
}