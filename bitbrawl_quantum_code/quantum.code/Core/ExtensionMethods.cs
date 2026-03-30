using Photon.Deterministic;

namespace Quantum.Core
{
    public static class ExtensionMethods
    {
        public static bool Inside(this FPBounds2 bound, FPVector2 position)
        {
            var min = bound.Min;
            var max = bound.Max;

            return BetweenValues(position.X, min.X, max.X) && BetweenValues(position.Y, min.Y, max.Y);
        }

        private static bool BetweenValues(FP value, FP min, FP max)
        {
            return value >= min && value <= max;
        }

        public static FPVector2 NormalizeInput(this FPVector2 fpVector2)
        {
            FPVector2 direction = fpVector2.Normalized;
            
            direction.X = 
                direction.X <= -FP._0_50 ? -FP._1 :
                direction.X >= FP._0_50 ? FP._1 :
                FP._0;
            
            direction.Y = 
                direction.Y <= -FP._0_50 ? -FP._1 :
                direction.Y >= FP._0_50 ? FP._1 :
                FP._0;

            return direction;
        }
    }
}