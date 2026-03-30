using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity
{
    [Serializable]
    public class QuantumTranslatorPlayables
    {
        private const float WeightEpsilon = 0.0001f;

        private readonly Dictionary<int, Animation> animationTable = new(IntEqualityComparer.Instance);

        private readonly Dictionary<AnimationClip, int> clipNameHashCodeTable =
            new(AnimationClipEqualityComparer.Instance);

        public Animator Animator { get; private set; }

        public void Initialize(Animator animator, SkeletonDataAsset skeletonDataAsset)
        {
            Animator = animator;

            animationTable.Clear();
            var data = skeletonDataAsset.GetSkeletonData(true);
            foreach (var a in data.Animations)
                animationTable.Add(a.Name.GetHashCode(), a);

            clipNameHashCodeTable.Clear();
        }

        public bool ResetAnimation(Skeleton skeleton, AnimationClip clip)
        {
            var spineClip = GetAnimation(clip);

            if (spineClip == null)
                return false;
            
            spineClip.Apply(skeleton, 0, 0, false, null, 0, MixBlend.Setup, MixDirection.Out);
            return true;
        }

        public bool ApplyAnimation(Skeleton skeleton, AnimationClip clip, float normalizedTime, float weight,
            MixBlend layerBlendMode)
        {
            var spineClip = GetAnimation(clip);

            if (spineClip == null)
                return false;

            var time = AnimationTime(normalizedTime, clip.length,
                clip.isLooping, false);

            spineClip.Apply(skeleton, 0, time, clip.isLooping, null, weight, layerBlendMode, MixDirection.In);

            return true;
        }


        private bool ApplyAnimation(Skeleton skeleton, AnimatorClipInfo info, AnimatorStateInfo stateInfo,
            int layerIndex, float layerWeight, MixBlend layerBlendMode, bool useClipWeight1 = false)
        {
            var weight = info.weight * layerWeight;
            if (weight < WeightEpsilon)
                return false;

            var clip = GetAnimation(info.clip);
            if (clip == null)
                return false;

            var time = AnimationTime(stateInfo.normalizedTime, info.clip.length,
                info.clip.isLooping, stateInfo.speed < 0);
            weight = useClipWeight1 ? layerWeight : weight;
            clip.Apply(skeleton, 0, time, info.clip.isLooping, null,
                weight, layerBlendMode, MixDirection.In);
            return true;
        }

        private bool ApplyInterruptionAnimation(Skeleton skeleton,
            bool interpolateWeightTo1, AnimatorClipInfo info, AnimatorStateInfo stateInfo,
            int layerIndex, float layerWeight, MixBlend layerBlendMode, float interruptingClipTimeAddition,
            bool useClipWeight1 = false)
        {
            var clipWeight = interpolateWeightTo1 ? (info.weight + 1.0f) * 0.5f : info.weight;
            var weight = clipWeight * layerWeight;
            if (weight < WeightEpsilon)
                return false;

            var clip = GetAnimation(info.clip);
            if (clip == null)
                return false;

            var time = AnimationTime(stateInfo.normalizedTime + interruptingClipTimeAddition,
                info.clip.length, stateInfo.speed < 0);
            weight = useClipWeight1 ? layerWeight : weight;
            clip.Apply(skeleton, 0, time, info.clip.isLooping, null,
                weight, layerBlendMode, MixDirection.In);

            return true;
        }

        private static float AnimationTime(float normalizedTime, float clipLength, bool loop, bool reversed)
        {
            var time = AnimationTime(normalizedTime, clipLength, reversed);
            if (loop) return time;
            const float EndSnapEpsilon = 1f / 30f; // Workaround for end-duration keys not being applied.
            return clipLength - time < EndSnapEpsilon ? clipLength : time; // return a time snapped to clipLength;
        }

        private static float AnimationTime(float normalizedTime, float clipLength, bool reversed)
        {
            if (reversed)
                normalizedTime = 1 - normalizedTime;
            if (normalizedTime < 0.0f)
                normalizedTime = normalizedTime % 1.0f + 1.0f;
            return normalizedTime * clipLength;
        }

        public Animation GetAnimation(AnimationClip clip)
        {
            int clipNameHashCode;
            if (!clipNameHashCodeTable.TryGetValue(clip, out clipNameHashCode))
            {
                clipNameHashCode = clip.name.GetHashCode();
                clipNameHashCodeTable.Add(clip, clipNameHashCode);
            }

            Animation animation;
            animationTable.TryGetValue(clipNameHashCode, out animation);
            return animation;
        }

        private class AnimationClipEqualityComparer : IEqualityComparer<AnimationClip>
        {
            internal static readonly IEqualityComparer<AnimationClip>
                Instance = new AnimationClipEqualityComparer();

            public bool Equals(AnimationClip x, AnimationClip y)
            {
                return x.GetInstanceID() == y.GetInstanceID();
            }

            public int GetHashCode(AnimationClip o)
            {
                return o.GetInstanceID();
            }
        }

        private class IntEqualityComparer : IEqualityComparer<int>
        {
            internal static readonly IEqualityComparer<int> Instance = new IntEqualityComparer();

            public bool Equals(int x, int y)
            {
                return x == y;
            }

            public int GetHashCode(int o)
            {
                return o;
            }
        }
    }
}