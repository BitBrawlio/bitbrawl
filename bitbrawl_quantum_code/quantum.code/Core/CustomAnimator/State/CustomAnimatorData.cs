using System;
using Photon.Deterministic;

namespace Quantum.Custom.Animator
{
    [Serializable]
    public class AnimatorData
    {
        public string clipName;
        public int frameCount;
        public int frameRate;
        public AnimatorFrame[] frames;
        public int index;
        public FP length;

        public bool looped;
        public bool mirror;

        public AnimatorFrame CalculateDelta(FP lastTime, FP currentTime)
        {
            return GetFrameAtTime(lastTime) - GetFrameAtTime(currentTime);
        }

        public AnimatorFrame GetFrameAtTime(FP time)
        {
            var output = new AnimatorFrame();
            if (length == FP._0)
            {
                return frames[0];
            }

            while (time > length)
            {
                time -= length;
                output += frames[frameCount - 1];
            }

            var timeIndex = frameCount - 1;
            for (var f = 1; f < frameCount; f++)
                if (frames[f].time > time)
                {
                    timeIndex = f;
                    break;
                }

            var frameA = frames[timeIndex - 1];
            var frameB = frames[timeIndex];
            var currentTime = time - frameA.time;
            var frameTime = frameB.time - frameA.time;
            var lerp = currentTime / frameTime;
            //      Log.Info(clipName+" "+time.AsFloat()+" "+ frame_a + " "+ frame_b + " "+lerp.AsFloat());
            return output + AnimatorFrame.Lerp(frameA, frameB, lerp);
        }
    }
}