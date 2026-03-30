namespace Quantum.Core.StateMachine.States
{
    public abstract class BaseStateSystem : SystemMainThread
    {
        public override bool StartEnabled => false;

        public override void OnEnabled(Frame f)
        {
        }

        public override void Update(Frame f)
        {
        }

        public override void OnDisabled(Frame f)
        {
        }
    }
}