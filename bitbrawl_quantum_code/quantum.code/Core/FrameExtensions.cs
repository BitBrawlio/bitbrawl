using Quantum.Core;

namespace Quantum
{
    public static unsafe class FrameExtensions
    {
        /// <summary>
        ///     Adding or removing component. NOTE: Suitable only for flags!
        /// </summary>
        /// <param name="f">Current frame</param>
        /// <param name="entity">Target entity</param>
        /// <param name="value">If True = Trying to add component, if False = Trying to remove component</param>
        /// <typeparam name="T">Type of component</typeparam>
        public static void AddOrRemove<T>(this Frame f, EntityRef entity, bool value) where T : unmanaged, IComponent
        {
            if (value && !f.Has<T>(entity))
                f.Add<T>(entity);
            else if (!value && f.Has<T>(entity))
                f.Remove<T>(entity);
        }

        public static bool TryGetPointer<TValue1>(this Frame f, EntityRef entity, out TValue1* value1,
            ComponentSet without = default, ComponentSet any = default)
            where TValue1 : unmanaged, IComponent
        {
            value1 = default;

            var components = f.GetComponentSet(entity);

            if (components.Overlaps(in without) || (!any.IsEmpty && !components.Overlaps(in any)))
                return false;

            if (f.Unsafe.TryGetPointer(entity, out value1))
                return true;

            return false;
        }

        public static bool TryGetPointers<TValue1, TValue2>(this Frame f, EntityRef entity, out TValue1* value1,
            out TValue2* value2, ComponentSet without = default, ComponentSet any = default)
            where TValue1 : unmanaged, IComponent
            where TValue2 : unmanaged, IComponent
        {
            value1 = default;
            value2 = default;

            var components = f.GetComponentSet(entity);

            if (components.Overlaps(in without) || (!any.IsEmpty && !components.Overlaps(in any)))
                return false;

            if (f.Unsafe.TryGetPointer(entity, out value1) && f.Unsafe.TryGetPointer(entity, out value2))
                return true;

            return false;
        }

        public static bool TryGetPointers<TValue1, TValue2, TValue3>(this Frame f, EntityRef entity,
            out TValue1* value1,
            out TValue2* value2, out TValue3* value3, ComponentSet without = default, ComponentSet any = default)
            where TValue1 : unmanaged, IComponent
            where TValue2 : unmanaged, IComponent
            where TValue3 : unmanaged, IComponent
        {
            value1 = default;
            value2 = default;
            value3 = default;

            var components = f.GetComponentSet(entity);

            if (components.Overlaps(in without) || (!any.IsEmpty && !components.Overlaps(in any)))
                return false;

            if (f.Unsafe.TryGetPointer(entity, out value1) && f.Unsafe.TryGetPointer(entity, out value2) &&
                f.Unsafe.TryGetPointer(entity, out value3))
                return true;

            return false;
        }

        public static bool TryGetPointers<TValue1, TValue2, TValue3, TValue4>(this Frame f, EntityRef entity,
            out TValue1* value1, out TValue2* value2, out TValue3* value3, out TValue4* value4,
            ComponentSet without = default, ComponentSet any = default)
            where TValue1 : unmanaged, IComponent
            where TValue2 : unmanaged, IComponent
            where TValue3 : unmanaged, IComponent
            where TValue4 : unmanaged, IComponent
        {
            value1 = default;
            value2 = default;
            value3 = default;
            value4 = default;

            var components = f.GetComponentSet(entity);

            if (components.Overlaps(in without) || (!any.IsEmpty && !components.Overlaps(in any)))
                return false;

            if (f.Unsafe.TryGetPointer(entity, out value1) && f.Unsafe.TryGetPointer(entity, out value2) &&
                f.Unsafe.TryGetPointer(entity, out value3) && f.Unsafe.TryGetPointer(entity, out value4))
                return true;

            return false;
        }

        public static bool HasAny(this Frame f, EntityRef entity, ComponentSet any)
        {
            var components = f.GetComponentSet(entity);
            return components.Overlaps(in any);
        }
    }

    public static unsafe class ComponentGetterExtenstion
    {
        public static bool TryGet<T>(this ComponentGetter<T> getter, FrameBase f, EntityRef entity, T* result,
            ComponentSet without = default, ComponentSet any = default) where T : unmanaged
        {
            var components = f.GetComponentSet(entity);

            if (components.Overlaps(in without) || (!any.IsEmpty && !components.Overlaps(in any)))
                return false;

            if (getter.TryGet(f, entity, result))
                return true;

            return false;
        }
    }

    public static unsafe class FrameUnsafeExtensions
    {
        public static bool TryGetPointers<TValue1, TValue2>(this FrameBase.FrameBaseUnsafe f, EntityRef entity,
            out TValue1* value1, out TValue2* value2)
            where TValue1 : unmanaged, IComponent
            where TValue2 : unmanaged, IComponent
        {
            value1 = default;
            value2 = default;

            if (f.TryGetPointer(entity, out value1) && f.TryGetPointer(entity, out value2))
                return true;

            return false;
        }

        public static bool TryGetPointers<TValue1, TValue2, TValue3>(this FrameBase.FrameBaseUnsafe f, EntityRef entity,
            out TValue1* value1, out TValue2* value2, out TValue3* value3)
            where TValue1 : unmanaged, IComponent
            where TValue2 : unmanaged, IComponent
            where TValue3 : unmanaged, IComponent
        {
            value1 = default;
            value2 = default;
            value3 = default;

            if (f.TryGetPointer(entity, out value1) && f.TryGetPointer(entity, out value2) &&
                f.TryGetPointer(entity, out value3))
                return true;

            return false;
        }

        public static bool TryGetPointers<TValue1, TValue2, TValue3, TValue4>(this FrameBase.FrameBaseUnsafe f,
            EntityRef entity, out TValue1* value1, out TValue2* value2, out TValue3* value3, out TValue4* value4)
            where TValue1 : unmanaged, IComponent
            where TValue2 : unmanaged, IComponent
            where TValue3 : unmanaged, IComponent
            where TValue4 : unmanaged, IComponent
        {
            value1 = default;
            value2 = default;
            value3 = default;
            value4 = default;

            if (f.TryGetPointer(entity, out value1) && f.TryGetPointer(entity, out value2) &&
                f.TryGetPointer(entity, out value3) && f.TryGetPointer(entity, out value4))
                return true;

            return false;
        }
    }
}