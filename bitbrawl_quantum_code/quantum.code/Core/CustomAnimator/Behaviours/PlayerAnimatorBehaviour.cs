namespace Quantum
{
    public abstract unsafe class PlayerAnimatorBehaviour : CustomAnimatorBehaviour
    {
        public override void OnEnter(Frame f, EntityRef entity, CustomAnimator* animator)
        {
            GetTransform(f, entity, out var transform);
            OnEnter(f, entity, animator, transform);
        }

        private static void GetTransform(Frame f, EntityRef entity, out Transform2D* transform)
        {
            transform = f.Unsafe.GetPointer<Transform2D>(entity);
        }

        protected static void GetFighter(Frame f, EntityRef entity, out PlayerLink* fighter)
        {
            fighter = f.Unsafe.GetPointer<PlayerLink>(entity);
        }

        protected static PlayerLink* GetFighter(Frame f, EntityRef entity)
        {
            return f.Unsafe.GetPointer<PlayerLink>(entity);

        }

        protected static bool IsPlayer(Frame f, EntityRef entity)
        {
            return f.TryGet<PlayerLink>(entity, out var temp);
        }

        public override bool OnUpdate(Frame f, EntityRef entity, CustomAnimator* animator)
        {
            GetTransform(f, entity, out var transform);
            return OnUpdate(f, entity, animator, transform);
        }

        public override void OnExit(Frame f, EntityRef entity, CustomAnimator* animator)
        {
            GetTransform(f, entity, out var transform);
            OnExit(f, entity, animator, transform);
        }

        public abstract void OnEnter(Frame frame, EntityRef fighterRef, CustomAnimator* animator,
            Transform2D* transform);

        public abstract bool OnUpdate(Frame frame, EntityRef fighterRef, CustomAnimator* animator,
            Transform2D* transform);

        public abstract void OnExit(Frame frame, EntityRef fighterRef, CustomAnimator* animator,
            Transform2D* transform);
    }
}