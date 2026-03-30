namespace Quantum
{
    public static class StateActionFlagExtensions
    {
        public static StateActionFlag Flip(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.Flip;
        }

        public static StateActionFlag Jump(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.Jump;
        }

        public static StateActionFlag Movement(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.Movement;
        }

        public static StateActionFlag Dash(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.Dash;
        }

        public static StateActionFlag Grab(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.Grab;
        }

        public static StateActionFlag Gravity(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.Gravity;
        }

        public static StateActionFlag LightAtk(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.LightAtk;
        }

        public static StateActionFlag RightAtk(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.RightAtk;
        }

        public static StateActionFlag SpecialAtk(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.SpecialAtk;
        }

        public static StateActionFlag TakingDamage(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.TakingDamage;
        }

        public static StateActionFlag Knockback(this StateActionFlag myFlags)
        {
            return myFlags | StateActionFlag.Knockback;
        }
    }
}