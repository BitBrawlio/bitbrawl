namespace Quantum.Systems.Player.State.Layer
{
    public abstract unsafe class BaseStateLayerHandler
    {
        public void HandleRequest(Frame f, EntityRef entity, PlayerStatus* status, StateActionFlag flag, QBoolean active)
        {
            if (Filter(flag))
            {
                var value = active ? 1 : -1;
                Execute(f, entity, status, value);
            }
        }

        protected abstract bool Filter(StateActionFlag flag);

        protected abstract void Execute(Frame f, EntityRef entity, PlayerStatus* status, int value);
    }
}