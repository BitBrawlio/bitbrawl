using System;

namespace iLogosEditor.Core
{
    public readonly struct ComponentInfo
    {
        public readonly Type Type;
        public readonly object Input;

        private ComponentInfo(Type type, object input)
        {
            Type = type;
            Input = input;
        }

        public static ComponentInfo Create<TComponent, TInput>(TInput input)
        {
            return new ComponentInfo(typeof(TComponent), input);
        }
    }
}