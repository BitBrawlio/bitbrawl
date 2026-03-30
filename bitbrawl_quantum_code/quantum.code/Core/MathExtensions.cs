using System;
using Photon.Deterministic;

namespace Quantum.Core
{
    public static class MathExtensions
    {
        public static T Clamp<T>(this T val, T min, T max) where T : IComparable<T>
        {
            if (val.CompareTo(min) < 0) return min;
            if (val.CompareTo(max) > 0) return max;
            return val;
        }

        public static FP GetAngle(this FPVector2 dir)
        {
            var value = FPMath.Atan2(dir.Y, dir.X) * FP.Rad2Deg;
            return value;
        }
    }
}