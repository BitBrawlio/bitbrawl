using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class GravityLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.Gravity);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->Gravity = FPMath.Clamp(layer->Gravity + value, 0, int.MaxValue);

            var condition = layer->Gravity > 0;

            if (f.Unsafe.TryGetPointer<PhysicsBody2D>(entity, out var rigidbody) &&
                f.Unsafe.TryGetPointer<SourceGravityScale>(entity, out var sourceGravityScale))
            {
                var targetGravity = condition ? FP._0 : sourceGravityScale->Value;
                rigidbody->GravityScale = targetGravity;
            }

            f.AddOrRemove<GravityBlocked>(entity, condition);
        }
    }
}