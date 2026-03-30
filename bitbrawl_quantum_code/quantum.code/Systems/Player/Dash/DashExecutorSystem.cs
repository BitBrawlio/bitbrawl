using Photon.Deterministic;
using Quantum.Prototypes;

namespace Quantum.Systems.Player.Dash
{
    public unsafe class DashExecutorSystem : SystemMainThread, ISignalOnCollisionExit2D
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<Dashing, PhysicsBody2D, PlayerInitData>();

            while (filter.NextUnsafe(out var entity, out var dashing, out var rigidbody, out var data))
            {
                var dashData = f.FindAsset<PlayerData>(data->Value.Id).Dash;
                rigidbody->Velocity = dashing->Direction * dashData.Speed;
                dashing->Duration -= f.Global->DeltaTime;
                
                if (dashing->Duration <= FP._0)
                {
                    rigidbody->Velocity = FPVector2.Zero;  
                    f.Remove<Dashing>(entity);
                }
            }
        }

        public void OnCollisionExit2D(Frame f, ExitInfo2D info)
        {
            var filter = f.Filter<Dashing, PhysicsBody2D, PlayerInitData>();
            
            while (filter.NextUnsafe(out var entity, out var dashing, out var rigidbody, out var data))
            {
                    //rigidbody->Velocity = FPVector2.Zero;  
                    //f.Remove<Dashing>(entity);
            }
        }
    }
}