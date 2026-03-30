namespace Quantum.Systems.Player.Flip
{
    public unsafe class FlipSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var without = ComponentSet.Create<FlipBlocked>();
            var filter = f.Filter<InputDirection, FlipDirection, Transform2D>(without);

            while (filter.NextUnsafe(out var e, out var direction, out var flip, out var transform))
            {
                var dir = direction->Value.X;

                if (dir < 0 && flip->IsFaceRight)
                    flip->IsFaceRight = false;

                if (dir > 0 && !flip->IsFaceRight)
                    flip->IsFaceRight = true;
            }
        }
    }
}