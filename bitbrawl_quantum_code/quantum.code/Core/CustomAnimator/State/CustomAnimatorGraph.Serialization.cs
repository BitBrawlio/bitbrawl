using System.Collections.Generic;
using Photon.Deterministic;
using Quantum.Custom.Animator;

namespace Quantum
{
    public partial class CustomAnimatorGraph
    {
        public override void Loaded(IResourceManager resourceManager, Native.Allocator allocator)
        {
            Deserialize(this);
        }

        public static void Serialize(CustomAnimatorGraph animatorGraph)
        {
            var layerCount = animatorGraph.layers.Length;
            for (var l = 0; l < layerCount; l++)
            {
                var layer = animatorGraph.layers[l];
                if (layer.states == null)
                {
                    layer.states = new AnimatorState[0];
                }

                var stateCount = layer.states.Length;
                for (var s = 0; s < stateCount; s++)
                {
                    var state = layer.states[s];
                    if (state.serialisedMotions == null)
                    {
                        state.serialisedMotions = new List<SerializableMotion>();
                    }

                    state.serialisedMotions.Clear();
                    SerializeObject(state);
                }
            }
        }

        public static void Deserialize(CustomAnimatorGraph animatorGraph)
        {
            var layerCount = animatorGraph.layers.Length;
            for (var l = 0; l < layerCount; l++)
            {
                var layer = animatorGraph.layers[l];
                var stateCount = layer.states.Length;
                for (var s = 0; s < stateCount; s++)
                {
                    var state = layer.states[s];
                    if (state.serialisedMotions.Count > 0)
                    {
                        state.motion = ReadNodeFromSerializedNodes(state, 0);
                    }
                }
            }
        }

        private static void SerializeObject(AnimatorState state, AnimatorMotion mo = null)
        {
            var serialisedBo = new SerializableMotion();

            if (mo == null) //initial blend object will be patched in on first call
            {
                mo = state.motion;
            }

            if (mo is AnimatorClip)
            {
                var anim = mo as AnimatorClip;
                serialisedBo.isAnimation = true;
                serialisedBo.name = anim.data.clipName;
                serialisedBo.animatorData = anim.data;
                serialisedBo.childCount = 0;
                serialisedBo.indexOfFirstChild = state.serialisedMotions.Count + 1;

                state.serialisedMotions.Add(serialisedBo);
            }

            if (mo is AnimatorBlendTree)
            {
                var blend = mo as AnimatorBlendTree;
                serialisedBo.isAnimation = false;
                serialisedBo.name = blend.name; //string.Format("Tree of {0}", blend.motionCount);
                serialisedBo.positions = blend.positions;
                serialisedBo.blendParameterIndex = blend.blendParameterIndex;
                serialisedBo.blendParameterIndexY = blend.blendParameterIndexY;
                serialisedBo.weightTable = SerializeWeightTable(blend.weightTable);
                serialisedBo.resolution = blend.resolution;

                serialisedBo.childCount = blend.motionCount;
                serialisedBo.indexOfFirstChild = state.serialisedMotions.Count + 1;

                state.serialisedMotions.Add(serialisedBo);
                foreach (var child in blend.motions)
                    SerializeObject(state, child);
            }
        }

        private static AnimatorMotion ReadNodeFromSerializedNodes(AnimatorState state, int index)
        {
            var serialisedBo = state.serialisedMotions[index];
            var children = new List<AnimatorMotion>();
            for (var i = 0; i < serialisedBo.childCount; i++)
                children.Add(ReadNodeFromSerializedNodes(state, serialisedBo.indexOfFirstChild + i));

            if (serialisedBo.isAnimation)
            {
                var anim = new AnimatorClip();
                anim.name = serialisedBo.name;
                anim.data = serialisedBo.animatorData;
                anim.treeIndex = index;
                return anim;
            }

            var blend = new AnimatorBlendTree();
            blend.name = serialisedBo.name;
            blend.positions = serialisedBo.positions;
            blend.blendParameterIndex = serialisedBo.blendParameterIndex;
            blend.blendParameterIndexY = serialisedBo.blendParameterIndexY;
            blend.resolution = serialisedBo.resolution;
            blend.weightTable = DeserializeWeightTable(serialisedBo.weightTable);
            blend.motions = children.ToArray();
            blend.motionCount = children.Count;
            blend.weights = new FP[blend.motionCount];
            blend.treeIndex = index;
            return blend;
        }

        private static FP[,][] DeserializeWeightTable(SerializableWeightDimentionX table)
        {
            var xLength = table.data.Length;
            if (xLength == 0)
            {
                return new FP[0, 0][];
            }

            var yLength = table.data[0].data.Length;
            var output = new FP[xLength, yLength][];
            for (var x = 0; x < xLength; x++)
            for (var y = 0; y < yLength; y++)
                output[x, y] = table.data[x].data[y].data;
            return output;
        }

        private static SerializableWeightDimentionX SerializeWeightTable(FP[,][] table)
        {
            var xLength = table.GetLength(0);
            var yLength = table.GetLength(1);
            if (xLength == 0)
            {
                return new SerializableWeightDimentionX();
            }

            var output = new SerializableWeightDimentionX();
            output.data = new SerializableWeightDimentionY[xLength];
            for (var x = 0; x < xLength; x++)
            {
                output.data[x].data = new SerializableWeightDimentionZ[yLength];
                for (var y = 0; y < yLength; y++) output.data[x].data[y].data = table[x, y];
            }

            return output;
        }
    }
}