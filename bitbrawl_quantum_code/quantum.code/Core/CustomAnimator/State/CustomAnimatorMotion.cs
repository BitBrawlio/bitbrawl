using System;
using System.Collections.Generic;
using Photon.Deterministic;

namespace Quantum.Custom.Animator
{
    public unsafe interface IAnimatorMotion
    {
        string name { get; set; }
        bool isEmpty { get; }
        bool isTree { get; }
        bool looped { get; }
        int treeIndex { get; set; }

        void GenerateBlendList(CustomAnimator* a, AnimatorLayer layer, AnimatorState state, FP weight,
            List<AnimatorRuntimeBlendData> list);

        FP CalculateLength(CustomAnimator* a, FP weight);
        void CalculateWeights(Frame f, CustomAnimator* a);
    }

    public abstract unsafe class AnimatorMotion : IAnimatorMotion
    {
        public virtual string name { get; set; }
        public virtual bool isEmpty => false;
        public virtual bool isTree => false;
        public virtual bool looped => false;

        public virtual int treeIndex
        {
            get => -1;
            set { }
        }

        public virtual void GenerateBlendList(CustomAnimator* a, AnimatorLayer layer, AnimatorState state, FP weight,
            List<AnimatorRuntimeBlendData> list)
        {
        }

        public virtual FP CalculateLength(CustomAnimator* a, FP weight)
        {
            return FP._0;
        }

        public virtual void CalculateWeights(Frame f, CustomAnimator* a)
        {
        }
    }

    public unsafe class AnimatorClip : AnimatorMotion
    {
        public int _treeIndex;
        public AnimatorData data;

        public override bool isEmpty => data.frameCount == 0;

        public override bool isTree => false;

        public override bool looped => data.looped;

        public string clipName => data != null ? data.clipName : "";

        public override int treeIndex
        {
            get => _treeIndex;
            set => _treeIndex = value;
        }

        public override void GenerateBlendList(CustomAnimator* a, AnimatorLayer layer, AnimatorState state, FP weight,
            List<AnimatorRuntimeBlendData> list)
        {
            var time = FP._0;
            var lastTime = FP._0;
            var normalizedTime = FP._0;
            var calculatedLength = FP._0;
            var clipWeight = weight;
            var length = data.length;

            if (state.id == a->current_state_id)
            {
                time = a->time;
                lastTime = a->last_time;
                normalizedTime = a->normalized_time;
                calculatedLength = a->length;
            }

            if (state.id == a->from_state_id)
            {
                time = a->from_state_time;
                lastTime = a->from_state_last_time;
                normalizedTime = a->from_state_normalized_time;
                calculatedLength = a->from_length;
            }

            if (state.id == a->to_state_id)
            {
                time = a->to_state_time;
                lastTime = a->to_state_last_time;
                normalizedTime = a->to_state_normalized_time;
                calculatedLength = a->to_length;
            }

            if (a->to_state_id != 0)
            {
                var transitionWeight = FP._0;
                // transition is happening
                try
                {
                    if(a->transition_duration != FP._0)
                    {
                        transitionWeight = FPMath.Clamp(a->transition_time / a->transition_duration, FP._0, FP._1);
                    } 
                }
                catch(Exception e)
                {
                    string exceptionStr = e.ToString();
                }
                
                if (state.id == a->from_state_id)
                {
                    transitionWeight = FP._1 - transitionWeight;
                }

                clipWeight = weight * transitionWeight;
            }

            var blendData = new AnimatorRuntimeBlendData(layer, state, treeIndex, lastTime, time, normalizedTime,
                clipWeight, length, calculatedLength);
            list.Add(blendData);
        }

        public override FP CalculateLength(CustomAnimator* a, FP weight)
        {
            if (data == null)
            {
                return 0;
            }

            return data.length * weight;
        }

        public override void CalculateWeights(Frame f, CustomAnimator* a)
        {
            //not implemented
        }
    }

    public unsafe class AnimatorBlendTree : AnimatorMotion
    {
        public int _treeIndex;

        public int blendParameterIndex = -1;
        public int blendParameterIndexY = -1;
        public int motionCount;

        public AnimatorMotion[] motions;
        public FPVector2[] positions;
        public int resolution;
        public FP[] weights;
        public FP[,][] weightTable;

        public override bool isEmpty => motionCount == 0;

        public override bool isTree => true;

        public override bool looped => true;

        public override int treeIndex
        {
            get => _treeIndex;
            set => _treeIndex = value;
        }

        public override void GenerateBlendList(CustomAnimator* a, AnimatorLayer layer, AnimatorState state, FP weight,
            List<AnimatorRuntimeBlendData> list)
        {
            var zf = FP._0_05;
            for (var i = 0; i < motionCount; i++)
                if (weights[i] > zf)
                {
                    motions[i].GenerateBlendList(a, layer, state, weights[i], list);
                }
        }

        public override FP CalculateLength(CustomAnimator* a, FP weight)
        {
            var output = FP._0;
            var zf = FP._0_05;
            for (var i = 0; i < motionCount; i++)
                if (motions[i] != null && weights[i] > zf)
                {
                    output += motions[i].CalculateLength(a, weights[i]);
                }

            return output;
        }

        public bool Is2D()
        {
            return blendParameterIndex != blendParameterIndexY;
        }

        public override void CalculateWeights(Frame f, CustomAnimator* a)
        {
            ClearWeights();

            if (motionCount == 0)
            {
                Log.Warn("No motions to blend");
                return;
            }

            if (motionCount == 1)
            {
                weights[0] = FP._1;
                return;
            }

            var totalWeight = FP._0;
            if (Is2D())
            {
                // 2d blend calculation
                //ASUMPTION - blend variables are between -1 and 1
                var blendParameterX =
                    FPMath.Clamp(*CustomAnimator.Variable(f, a, blendParameterIndex)->FPValue, -FP._1, FP._1);
                var blendParameterY =
                    FPMath.Clamp(*CustomAnimator.Variable(f, a, blendParameterIndexY)->FPValue, -FP._1, FP._1);

                blendParameterX = blendParameterX / FP._2 + FP._0_50;
                blendParameterY = blendParameterY / FP._2 + FP._0_50;

                FP res = resolution - 2;
                var blendIndexXLerp = blendParameterX * res;
                var blendIndexYLerp = blendParameterY * res;

                var blendIndexXa = FPMath.FloorToInt(blendIndexXLerp);
                var blendIndexXb = blendIndexXa + 1;
                var blendIndexYa = FPMath.FloorToInt(blendIndexYLerp);
                var blendIndexYb = blendIndexYa + 1;

                blendIndexXLerp = blendIndexXLerp - blendIndexXa;
                blendIndexYLerp = blendIndexYLerp - blendIndexYa;

                for (var z = 0; z < motionCount; z++)
                {
                    var weightA = weightTable[blendIndexXa, blendIndexYa][z];
                    var weightB = weightTable[blendIndexXb, blendIndexYa][z];
                    var weightC = weightTable[blendIndexXa, blendIndexYb][z];
                    var weightD = weightTable[blendIndexXb, blendIndexYb][z];

                    var lerpa = FPMath.Lerp(weightA, weightB, blendIndexXLerp);
                    var lerpb = FPMath.Lerp(weightA, weightC, blendIndexYLerp);
                    var lerpc = FPMath.Lerp(weightB, weightD, blendIndexYLerp);
                    var lerpd = FPMath.Lerp(weightC, weightD, blendIndexXLerp);
                    weights[z] = (lerpa + lerpb + lerpc + lerpd) / 4;
                    totalWeight += weights[z];
                }
            }
            else
            {
                var blendParameter =
                    FPMath.Clamp(*CustomAnimator.Variable(f, a, blendParameterIndex)->FPValue / FP._2 + FP._0_50, -1,
                        1);
                var lerp = blendParameter * (resolution - 2);
                var indexA = FPMath.CeilToInt(lerp);
                var indexB = indexA + 1;
                lerp = lerp - indexA;

                for (var z = 0; z < motionCount; z++)
                {
                    var weightA = weightTable[indexA, 0][z];
                    var weightB = weightTable[indexB, 0][z];
                    weights[z] = FPMath.Lerp(weightA, weightB, lerp);
                    totalWeight += weights[z];
                }
            }
        }

        private void ClearWeights()
        {
            if (weights.Length != motionCount)
            {
                weights = new FP[motionCount];
            }

            for (var i = 0; i < motionCount; ++i)
                weights[i] = FP._0;
        }

        public void CalculateWeightTable(int res)
        {
            resolution = res;
            var xLength = res;
            var yLength = Is2D() ? res : 1;
            var zLength = positions.Length;

            weightTable = new FP[xLength, yLength][];

            if (!Is2D())
            {
                //1D
                for (var x = 0; x < xLength; x++)
                {
                    //FP xTarget = ((FP)x) / (((FP)xLength) - FP._1) - FP._1 * FP._2;
                    var xTarget = (FP)x / ((FP)xLength - FP._1) * FP._2 - FP._1;
                    var weightValues = Calculate_1D(xTarget, positions);
                    weightTable[x, 0] = new FP[zLength];
                    for (var z = 0; z < zLength; z++) weightTable[x, 0][z] = weightValues[z];
                }
            }
            else
            {
                //2d
                FP xDiv = xLength - 1;
                FP yDiv = yLength - 1;
                for (var x = 0; x < xLength; x++)
                for (var y = 0; y < yLength; y++)
                {
                    var blendParameterX = (FP)x / xDiv * FP._2 - FP._1;
                    var blendParameterY = (FP)y / yDiv * FP._2 - FP._1;
                    var fix = new FPVector2(blendParameterX, blendParameterY);
                    var weightValues = calculate_2d(fix, positions);
                    weightTable[x, y] = new FP[zLength];
                    for (var z = 0; z < zLength; z++) weightTable[x, y][z] = weightValues[z];
                }
            }
        }

        private FP[] Calculate_1D(FP targetPoint, FPVector2[] points)
        {
            var pointCount = points.Length;
            var output = new FP[pointCount];
            var closest = FP._1;
            var closestIndexA = 1;
            var closestIndexB = -1;
            for (var i = 0; i < pointCount; ++i)
            {
                output[i] = FP._0;
                //find negative
                var point = points[i].X;

                var comparePoint = FPMath.Abs(targetPoint - point);
                if (closest > comparePoint)
                {
                    closest = comparePoint;
                    closestIndexB = closestIndexA;
                    closestIndexA = i;
                }
            }

            if (closestIndexA == -1)
            {
                closestIndexA = pointCount - 1;
                closestIndexB = pointCount - 2;
                closest = FP._0;
            }

            if (closestIndexB == -1 || (closestIndexA == 1 && closestIndexB == 1))
            {
                output[closestIndexA] = FP._1;
                return output;
            }

            var totalWeight = FP._0;
            output[closestIndexA] = FP._1 - FPMath.Clamp(closest, FP._0, FP._1);
            totalWeight += output[closestIndexA];
            output[closestIndexB] = FPMath.Clamp(closest, FP._0, FP._1);
            totalWeight += output[closestIndexB];

            output[closestIndexA] = output[closestIndexA] / totalWeight;
            output[closestIndexB] = output[closestIndexB] / totalWeight;

            return output;
        }

        private FP[] calculate_2d(FPVector2 targetPoint, FPVector2[] points)
        {
            var pointCount = points.Length;
            var output = new FP[pointCount];
            var totalWeight = FP._0;

            for (var i = 0; i < pointCount; ++i)
            {
                var firstPoint = points[i];
                var comparePoint = targetPoint - firstPoint;

                var weight = FP._1;

                for (var j = 0; j < pointCount; ++j)
                {
                    if (j == i)
                    {
                        continue;
                    }

                    var secondPoint = points[j] - firstPoint;
                    var sqrLen = FPVector2.Dot(secondPoint, secondPoint);
                    if (sqrLen > FP.Epsilon)
                    {
                        weight = FPMath.Min(weight,
                            FPMath.Clamp(FP._1 - FPVector2.Dot(comparePoint, secondPoint) / sqrLen, FP._0, FP._1));
                    }
                }

                output[i] = weight;
                totalWeight += weight;
            }

            if (totalWeight > FP.Epsilon)
            {
                for (var i = 0; i < pointCount; ++i)
                    output[i] = output[i] / totalWeight;
            }

            return output;
        }
    }

//class that we will use for serialization
    [Serializable]
    public struct SerializableMotion
    {
        public bool isAnimation;
        public string name;
        public AnimatorData animatorData;

        public int blendParameterIndex;
        public int blendParameterIndexY;
        public FPVector2[] positions;

        public int resolution;
        public SerializableWeightDimentionX weightTable;

        public int childCount;
        public int indexOfFirstChild;
    }

    [Serializable]
    public struct SerializableWeightDimentionX
    {
        public SerializableWeightDimentionY[] data;
    }

    [Serializable]
    public struct SerializableWeightDimentionY
    {
        public SerializableWeightDimentionZ[] data;
    }

    [Serializable]
    public struct SerializableWeightDimentionZ
    {
        public FP[] data;
    }
}