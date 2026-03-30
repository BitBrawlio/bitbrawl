using System;
using System.Collections.Generic;
using System.Linq;

namespace Utilities.Extensions
{
    public static class EnumerableExtensions
    {
        public static T Next<T>(this T src) where T : struct
        {
            if (!typeof(T).IsEnum)
                throw new ArgumentException(string.Format("Argument {0} is not an Enum", typeof(T).FullName));

            var Arr = (T[]) Enum.GetValues(src.GetType());
            var j = Array.IndexOf(Arr, src) + 1;
            return Arr.Length == j ? Arr[0] : Arr[j];
        }

        public static IEnumerable<(int index, T item)> Indexed<T>(this IEnumerable<T> source)
        {
            return source.Select((item, index) => (index, item));
        }
    }
}