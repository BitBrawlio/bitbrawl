using Photon.Deterministic;

namespace Quantum.Systems.Room
{
    public unsafe class RoomTimerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<RoomTimer>())
            {
                timer->Timer -= f.Global->DeltaTime;
                if (timer->Timer <= FP._0)
                {
                    f.Destroy(entity);
                    f.Signals.OnRoomTimerExpired();
                }
            }
        }
    }
}